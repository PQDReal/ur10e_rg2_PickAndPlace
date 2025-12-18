using UnityEngine;
using RosMessageTypes.Moveit;

public class TestRosMessages : MonoBehaviour
{
    void Start()
    {
        // If this compiles, Unity definitely sees the message types.
        RobotTrajectoryMsg test = new RobotTrajectoryMsg();
        Debug.Log("RobotTrajectoryMsg is visible: " + test.RosMessageName);
    }
}

