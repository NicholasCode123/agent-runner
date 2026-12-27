
using UnityEngine;
using Unity.MLAgents.Sensors;

public class AgentSensor : MonoBehaviour
{
    public Transform player;

    [Header("Raycast Settings")]
    public float detectionDistance = 20f;
    public float horizontalRayHeight = 1f;
    public float lowRayHeight = 0.3f;

    [Header("Lane Positions")]
    public float[] lanePositions = { 0.1f, 0.75f, 1.6f };

    public void CollectSensorObservations(VectorSensor sensor)
    {

        for (int i = 0; i < lanePositions.Length; i++)
        {
            Vector3 origin = new Vector3(
                lanePositions[i],
                player.position.y + horizontalRayHeight,
                player.position.z
            );

            AddRayObservation(sensor, origin);
        }

   
        Vector3 lowOrigin = new Vector3(
            player.position.x,
            player.position.y + lowRayHeight,
            player.position.z
        );

        AddRayObservation(sensor, lowOrigin);
    }


    private void AddRayObservation(
        VectorSensor sensor,
        Vector3 origin
    )
    {
        bool hitObstacle = Physics.Raycast(
            origin,
            Vector3.forward,
            out RaycastHit hit,
            detectionDistance
        );

        // 1. Hit status
        sensor.AddObservation(hitObstacle ? 1f : 0f);

        // 2. One-hot obstacle type
        float[] obstacleTypes = new float[4];

        // 3. Normalized distance
        float normalizedDistance = 1f;

        if (hitObstacle)
        {
            Obstacle obstacle =
                hit.collider.GetComponentInParent<Obstacle>();

            if (obstacle != null)
            {
                obstacleTypes[(int)obstacle.obstacleType] = 1f;
            }

            normalizedDistance =
                hit.distance / detectionDistance;
        }

        foreach (float type in obstacleTypes)
        {
            sensor.AddObservation(type);
        }

        sensor.AddObservation(normalizedDistance);

        Color rayColor = hitObstacle ? Color.red : Color.green;

        Debug.DrawRay(
            origin,
            Vector3.forward *
            (hitObstacle ? hit.distance : detectionDistance),
            rayColor
        );
    }

}
