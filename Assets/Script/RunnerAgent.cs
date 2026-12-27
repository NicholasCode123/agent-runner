using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;

public class RunnerAgent : Agent
{
    public PlayerController player;
    public TileManager tileManager;
    public AgentSensor agentSensor;

    private bool episodeEnded;

    public override void Initialize()
    {
 
    }

    public override void OnEpisodeBegin()
    {
        episodeEnded = false;
        player.ResetRunner();


        tileManager.ResetTrack();
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        
        sensor.AddObservation(player.CurrentLane/2f);
        sensor.AddObservation(player.IsGrounded);
        sensor.AddObservation(player.IsRolling);
        agentSensor.CollectSensorObservations(sensor);
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
   
        AddReward(0.01f);
        int action = actions.DiscreteActions[0];

        switch (action)
        {
            case 0:
                // Stay
                break;

            case 1:
                // Move Left
                player.MoveLeft();
                break;

            case 2:
                // Move Right
                player.MoveRight();
                break;

            case 3:
                AddReward(-0.005f);
                player.Jump();
                break;

            case 4:
                AddReward(-0.005f);
                player.Roll();
                break;
        }
    }

    public void HandleObstacleCollision()
    {
        if (episodeEnded)
            return;

        episodeEnded = true;

        AddReward(-1f);
        EndEpisode();
    }
}