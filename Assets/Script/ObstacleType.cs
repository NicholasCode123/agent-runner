using UnityEngine;

public enum ObstacleType
{
    Car,
    Chair,
    FallenLamp,
    TrafficLight
}

public class Obstacle : MonoBehaviour
{
    public ObstacleType obstacleType;
}