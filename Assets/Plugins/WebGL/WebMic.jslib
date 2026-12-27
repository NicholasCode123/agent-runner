
mergeInto(LibraryManager.library, {

    // ==========================================
    // WEB MICROPHONE DATA
    // ==========================================

    $WebMic: {
        queue: [],
        ctx: null,
        stream: null,
        node: null,
        status: 0,
        maxQueue: 32000,

        // ==========================================
        // INTERNAL FUNCTION: START MICROPHONE
        // ==========================================

        start: function (rate) {

            if (WebMic.status === 1 || WebMic.status === 2)
                return;

            WebMic.status = 1;
            WebMic.queue = [];

            var AudioContextClass =
                window.AudioContext || window.webkitAudioContext;

            if (!AudioContextClass) {
                WebMic.status = -1;
                console.error("AudioContext is not supported.");
                return;
            }

            var ctx = new AudioContextClass();
            WebMic.ctx = ctx;

            ctx.resume();

            if (!navigator.mediaDevices ||
                !navigator.mediaDevices.getUserMedia) {

                WebMic.status = -1;
                console.error("Microphone API is not supported.");
                ctx.close();
                WebMic.ctx = null;
                return;
            }

            navigator.mediaDevices.getUserMedia({
                audio: {
                    channelCount: 1,
                    echoCancellation: false,
                    noiseSuppression: false,
                    autoGainControl: false
                }
            })
            .then(function (stream) {

                WebMic.stream = stream;

                var processor = ctx.createScriptProcessor(
                    2048, 1, 1
                );

                var source = ctx.createMediaStreamSource(stream);

                var ratio = ctx.sampleRate / rate;

                var position = 0;
                var sum = 0;
                var count = 0;

                processor.onaudioprocess = function (event) {

                    var input =
                        event.inputBuffer.getChannelData(0);

                    var output =
                        event.outputBuffer.getChannelData(0);

                    // Mencegah suara microphone keluar ke speaker.
                    output.fill(0);

                    // Resampling menuju 16 kHz.
                    for (var i = 0; i < input.length; i++) {

                        sum += input[i];
                        count++;
                        position++;

                        if (position >= ratio) {

                            var sample = sum / count;

                            WebMic.queue.push(sample);

                            position -= ratio;
                            sum = 0;
                            count = 0;
                        }
                    }

                    // Membatasi antrean audio.
                    while (WebMic.queue.length > WebMic.maxQueue) {
                        WebMic.queue.shift();
                    }
                };

                source.connect(processor);
                processor.connect(ctx.destination);

                WebMic.node = processor;
                WebMic.status = 2;

                console.log(
                    "Web microphone ready. Sample rate: " +
                    ctx.sampleRate
                );
            })
            .catch(function (error) {

                console.error("Microphone error:", error);

                WebMic.status = -1;

                if (WebMic.stream) {
                    WebMic.stream.getTracks().forEach(
                        function (track) {
                            track.stop();
                        }
                    );
                }

                if (WebMic.ctx) {
                    WebMic.ctx.close();
                }

                WebMic.ctx = null;
                WebMic.stream = null;
                WebMic.node = null;
            });
        }
    },

    // ==========================================
    // DETECT FIRST USER CLICK
    // ==========================================

    WebMicInstallClick__deps: ['$WebMic'],
    WebMicInstallClick: function (rate) {

        function startOnFirstClick() {

            if (WebMic.status !== 0)
                return;

            console.log(
                "First click detected. Requesting microphone..."
            );

            WebMic.start(rate);
        }

        document.addEventListener(
            "pointerdown",
            startOnFirstClick,
            { once: true }
        );
    },

    // ==========================================
    // START MICROPHONE FROM C#
    // ==========================================

    WebMicStart__deps: ['$WebMic'],
    WebMicStart: function (rate) {
        WebMic.start(rate);
    },

    // ==========================================
    // GET MICROPHONE STATUS
    // ==========================================

    WebMicGetStatus__deps: ['$WebMic'],
    WebMicGetStatus: function () {
        return WebMic.status;
    },

    // ==========================================
    // SEND AUDIO TO C#
    // ==========================================

    WebMicRead__deps: ['$WebMic'],
    WebMicRead: function (ptr, length) {

        if (WebMic.status !== 2)
            return 0;

        if (WebMic.queue.length < length)
            return 0;

        var samples = WebMic.queue.splice(0, length);

        HEAPF32.set(samples, ptr >> 2);

        return length;
    },

    // ==========================================
    // STOP MICROPHONE
    // ==========================================

    WebMicStop__deps: ['$WebMic'],
    WebMicStop: function () {

        if (WebMic.node) {
            WebMic.node.disconnect();
        }

        if (WebMic.stream) {
            WebMic.stream.getTracks().forEach(
                function (track) {
                    track.stop();
                }
            );
        }

        if (WebMic.ctx) {
            WebMic.ctx.close();
        }

        WebMic.queue = [];
        WebMic.ctx = null;
        WebMic.stream = null;
        WebMic.node = null;
        WebMic.status = 0;

        console.log("Web microphone stopped.");
    }
});
