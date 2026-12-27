# AgentRunner

**AgentRunner** is a 3D endless runner game developed using Unity, featuring an autonomous AI player trained through Deep Reinforcement Learning.

Unlike traditional games that rely on predefined movement rules, AgentRunner uses an AI agent that learns how to navigate obstacles, make decisions, and survive through trial and error.

This project explores the integration of **Deep Learning, Reinforcement Learning, and Game Development** using Unity ML-Agents.

## 🎮 Game Overview

AgentRunner is inspired by the endless runner genre, where the objective is to survive as long as possible by avoiding incoming obstacles.

The player is controlled by an autonomous AI agent that observes its surroundings and selects actions based on the current environment.

### Core Gameplay

- Navigate through a 3D endless runner environment.
- Avoid various obstacles, including cars, chairs, fallen lamps, and traffic lights.
- Perform different actions to avoid collisions.
- Survive as long as possible to maximize the accumulated reward.
- Allow an AI agent to independently learn an effective obstacle-avoidance strategy.

### Available Actions

The agent uses a discrete action space consisting of five possible actions:

| Action | Description |
|---|---|
| Stay | Maintain the current lane. |
| Left | Move to the left lane. |
| Right | Move to the right lane. |
| Jump | Jump over obstacles. |
| Roll | Roll to avoid certain obstacles. |

## 🧠 AI & Deep Learning

AgentRunner uses **Deep Reinforcement Learning (DRL)** to train an autonomous agent.

Instead of learning from labeled datasets, the agent learns by interacting with the game environment and receiving rewards or penalties based on its actions.

### 1. Reinforcement Learning Algorithm: PPO

The project uses **Proximal Policy Optimization (PPO)**, a policy-gradient reinforcement learning algorithm.

PPO is an Actor-Critic-based algorithm that optimizes an agent's policy while restricting excessively large policy updates to improve training stability.

The learning process can be summarized as follows:

1. **Observation:** The agent receives information about its surroundings.
2. **Action Selection:** The policy network selects an action based on the current observation.
3. **Environment Interaction:** The selected action is executed in the Unity environment.
4. **Reward Calculation:** The environment provides rewards or penalties depending on the agent's behavior.
5. **Policy Optimization:** PPO updates the neural network using collected experience.
6. **Iteration:** The process repeats, allowing the agent to gradually improve its decision-making.

### 2. Neural Network Architecture

The agent uses a fully connected neural network (Multi-Layer Perceptron / MLP) to process environmental observations and generate action decisions.

The network configuration consists of:

- **Network Type:** Fully Connected Neural Network (MLP)
- **Hidden Layers:** 2
- **Neurons per Hidden Layer:** 256
- **Normalization:** Disabled

The neural network learns a policy that maps environmental observations to action probabilities.

### 3. Observation System

The agent receives environmental information through Ray Perception Sensors and player-state observations.

The observation system includes:

- **Ray Perception:** Four Raycasts are used to detect nearby environmental objects and obstacles.
- **Player State:** Additional information about the player's current condition is provided to the agent.

These observations help the agent understand its current situation and select an appropriate action.

### 4. Action Space

The agent uses a discrete action space consisting of five possible actions:

- Stay
- Left
- Right
- Jump
- Roll

The policy network determines which action should be performed based on the current observation.

### 5. Reward System

A reward system is implemented to encourage desirable behavior and discourage mistakes.

| Event | Reward |
|---|---:|
| Surviving a decision step | +0.01 |
| Colliding with an obstacle | -1.0 |
| Jump or roll | -0.005 |

The survival reward encourages the agent to remain alive, while the collision penalty discourages risky decisions.

The objective is to maximize the cumulative reward over an episode.

## ⚙️ Training Configuration

The agent is trained using Unity ML-Agents with the PPO algorithm.

The following configuration is used for training:

| Parameter | Value |
|---|---:|
| Trainer Type | PPO |
| Batch Size | 1,024 |
| Buffer Size | 20,480 |
| Learning Rate | 0.0003 |
| Beta | 0.005 |
| Epsilon | 0.2 |
| Lambda (GAE) | 0.95 |
| Number of Epochs | 3 |
| Learning Rate Schedule | Linear |
| Gamma | 0.99 |
| Extrinsic Reward Strength | 1.0 |
| Time Horizon | 128 |
| Hidden Units | 256 |
| Number of Hidden Layers | 2 |
| Normalize | False |
| Max Steps | 4,000,000 |
| Summary Frequency | 10,000 |
| Keep Checkpoints | 5 |

### Training Environment

Training is performed using multiple parallel Unity environments to increase experience collection throughput.

The training setup includes:

- Multiple parallel environment instances.
- Accelerated simulation using Unity's Time Scale.
- Reduced game resolution to improve training efficiency.
- CPU-based PyTorch training.

### Training Monitoring

TensorBoard is used to monitor training progress and analyze the agent's learning behavior.

Important metrics include:

- **Cumulative Reward:** Measures the total reward collected by the agent during an episode.
- **Episode Length:** Measures how long the agent survives, expressed in environment steps rather than seconds.
- **Policy Loss:** Tracks the policy optimization process.
- **Value Loss:** Measures the error in the critic's value predictions.
- **Entropy:** Indicates the level of randomness in the agent's action distribution.

These metrics help evaluate learning progress and identify potential training issues, such as reward plateaus or unstable learning.

## 🛠️ Technologies & Tools

The project uses the following technologies:

| Technology | Purpose |
|---|---|
| Unity 6 | Game development and simulation environment |
| C# | Gameplay programming and agent implementation |
| Unity ML-Agents | Reinforcement learning integration |
| PPO | Reinforcement learning algorithm |
| PyTorch | Neural network training backend |
| Python | Training execution and environment management |
| TensorBoard | Training visualization and monitoring |
| ONNX | Neural network model interchange and inference workflow |

### Development Environment

The training environment uses the following tools and packages:

- Python ML-Agents: 1.1.0
- ML-Agents Environment Package: 1.1.0
- Unity ML-Agents Package: 4.2.0
- Communicator API: 1.5.0
- PyTorch: 2.8.0 (CPU)

## 🚀 Getting Started

### Prerequisites

Before running the project, make sure you have:

- Unity 6
- Python environment with compatible ML-Agents dependencies
- Unity ML-Agents package
- PyTorch
- TensorBoard (optional, for monitoring training)

### Training the Agent

1. Open the Unity project.
2. Open the AgentRunner scene.
3. Configure the agent and its Behavior Parameters.
4. Build the Unity environment or prepare the environment executable.
5. Run the ML-Agents training command.

Example:

```bash
mlagents-learn path/to/architecture.yaml \
    --run-id=AgentRunner_Train \
    --env="PATH_TO_ENVIRONMENT_EXECUTABLE" \
    --num-envs=16 \
    --time-scale=10 \
    --no-graphics
```

To resume an existing training run:

```bash
mlagents-learn path/to/architecture.yaml \
    --run-id=AgentRunner_Train \
    --resume
```

### Monitoring Training

To visualize training metrics using TensorBoard:

```bash
tensorboard --logdir results
```

Open the TensorBoard URL displayed in the terminal to monitor the training process.

## 📌 Assets & Credits

This project uses the following assets from the Unity Asset Store:

- [Car Track City Lite](https://assetstore.unity.com/packages/3d/environments/urban/car-track-city-lite-403556)
- [MINIMO Starter Pack — Unity Asset Store](https://assetstore.unity.com/packages/3d/characters/minimo-starter-pack-free-character-essential-controls-363332)
- [Simple Button Set 02](https://assetstore.unity.com/packages/2d/gui/icons/simple-button-set-02-184903)
- [Fatality FPS Gaming Font](https://assetstore.unity.com/packages/2d/fonts/fatality-fps-gaming-font-216954)
- [Free - Casual & Relaxing Game Music Pack](https://assetstore.unity.com/packages/audio/music/free-casual-relaxing-game-music-pack-262740)
- [FREE Casual Game SFX Pack](https://assetstore.unity.com/packages/audio/sound-fx/free-casual-game-sfx-pack-54116)

All asset rights belong to their respective creators.

## 👨‍💻 Project Information

| Category | Details |
|---|---|
| Project Name | AgentRunner |
| Game Genre | 3D Endless Runner |
| Game Engine | Unity 6 |
| Programming Language | C# |
| AI Approach | Deep Reinforcement Learning |
| RL Algorithm | Proximal Policy Optimization (PPO) |
| Neural Network | Multi-Layer Perceptron (MLP) |
| Framework | Unity ML-Agents |

---

*AgentRunner demonstrates the integration of Deep Reinforcement Learning into game development, where an autonomous AI agent learns to navigate a 3D endless runner environment through experience and interaction rather than predefined gameplay rules.*
