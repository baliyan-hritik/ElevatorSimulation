using System.Collections.Generic;
using UnityEngine;

public class ElevatorManager : MonoBehaviour
{
    public static ElevatorManager Instance;
    public ElevatorController[] elevators;

    private HashSet<int> servedFloors = new HashSet<int>();

    void Awake()
    {
        Instance = this;
    }

    //Request call for the Elevators
    public void RequestElevator(int targetFloor)
    {
        if (servedFloors.Contains(targetFloor)) return;     

        ElevatorController best = FindNearestAvailable(targetFloor);
        if (best != null)
        {
            best.AddRequest(targetFloor);
        }
    }


    public void OnElevatorRequested(int floor)
    {
        servedFloors.Add(floor);                        
    }

    public void OnElevatorArrived(int floor)
    {
        servedFloors.Remove(floor);                        
    }


    //For the Entered Floor Request find the Nearest Elevator
    ElevatorController FindNearestAvailable(int floor)
    {
        ElevatorController nearest = null;
        int minDist = int.MaxValue;

        foreach (var e in elevators)
        {
            if (!e.IsAvailable()) continue;
            int dist = Mathf.Abs(e.CurrentFloor - floor);
            if (dist < minDist) { minDist = dist; nearest = e; }
        }

        if (nearest == null)
        {
            minDist = int.MaxValue;
            foreach (var e in elevators)
            {
                int dist = Mathf.Abs(e.TargetFloor - floor);   
                if (dist < minDist) { minDist = dist; nearest = e; }
            }
        }

        return nearest;
    }
}