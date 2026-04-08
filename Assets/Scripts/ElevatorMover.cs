using System.Collections;
using System;
using UnityEngine;

public class ElevatorMover : MonoBehaviour
{
    public float floorHeight;
    public float speed;
    public int presentFloor = 0;

    public Action<int> OnFloorChanged;   

    //Coroutine for the Elevator Movement
    public IEnumerator MoveTo(int targetFloor)
    {
        Vector3 startPos = transform.position;
        Vector3 targetPos = new Vector3(
            transform.position.x,
            transform.position.y + (targetFloor - presentFloor) * floorHeight,
            0f
        );

        float distance = Vector3.Distance(startPos, targetPos);
        float duration = distance / speed;
        float elapsed = 0f;

        int lastReportedFloor = presentFloor;
        bool movingUp = targetFloor > presentFloor;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float smooth = t * t * (3f - 2f * t);          
            transform.position = Vector3.Lerp(startPos, targetPos, smooth);

            float relativeY = transform.position.y - startPos.y
                              + (presentFloor * floorHeight);
            int crossedFloor = movingUp
                ? Mathf.FloorToInt(relativeY / floorHeight)
                : Mathf.CeilToInt(relativeY / floorHeight);

            if (crossedFloor != lastReportedFloor)
            {
                lastReportedFloor = crossedFloor;
                OnFloorChanged?.Invoke(crossedFloor);       
            }

            yield return null;
        }

        transform.position = targetPos;
        presentFloor = targetFloor;
        OnFloorChanged?.Invoke(targetFloor);               
    }
}