using UnityEngine;

public class FloorCallPanel : MonoBehaviour
{
    public void CallElevator(int floor)
    {
        ElevatorManager.Instance.RequestElevator(floor);
        Debug.Log($"Floor {floor} called an elevator.");
    }
}