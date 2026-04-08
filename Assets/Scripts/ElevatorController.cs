using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ElevatorController : MonoBehaviour
{
    public int CurrentFloor { get; private set; } = 0;
    public int TargetFloor { get; private set; } = 0;
    public TMP_Text floorDisplay;
    public ElevatorMover mover;

    private Queue<int> requestQueue = new Queue<int>();
    private bool isMoving = false;

    void Start()
    {
        //Enable Action on Floor Changed
        mover.OnFloorChanged += HandleFloorChanged;    
    }

    void OnDestroy()
    {
        //Disable Action on Floor Changed
        mover.OnFloorChanged -= HandleFloorChanged;    
    }

    private void HandleFloorChanged(int floor)
    {
        CurrentFloor = floor;
        UpdateDisplay();
    }

    //Request the Elevator to move to the Given Floor
    public void AddRequest(int floor)
    {
        if (requestQueue.Contains(floor)) return;
        if (floor == CurrentFloor && !isMoving) return;

        requestQueue.Enqueue(floor);
        TargetFloor = floor;   
        ElevatorManager.Instance.OnElevatorRequested(floor);
    }

    public bool IsAvailable() => !isMoving;

    void Update()
    {
        if (!isMoving && requestQueue.Count > 0)
            StartCoroutine(MoveToFloor(requestQueue.Dequeue()));
    }

    //Coroutine for sequential order of the Elevator movement
    System.Collections.IEnumerator MoveToFloor(int targetFloor)
    {
        isMoving = true;
        yield return mover.MoveTo(targetFloor);
        isMoving = false;
        ElevatorManager.Instance.OnElevatorArrived(targetFloor);
    }

    void UpdateDisplay()
    {
        if (floorDisplay != null)
            floorDisplay.text = CurrentFloor == 0 ? "G" : CurrentFloor.ToString();
    }
}