using UnityEngine;

public class RoomCamera2D : MonoBehaviour
{
    public Transform currentRoomCenter;
    public float transitionSpeed = 10f;
    public Vector3 offset = new Vector3(0f, 0f, -10f);

    void LateUpdate()
    {
        if (currentRoomCenter == null) return;

        Vector3 targetPos = currentRoomCenter.position + offset;
        transform.position = Vector3.Lerp(transform.position, targetPos, transitionSpeed * Time.deltaTime);
    }

    public void MoveToRoom(Transform newRoomCenter, bool instantSnap = false)
    {
        currentRoomCenter = newRoomCenter;
        if (instantSnap)
        {
            transform.position = newRoomCenter.position + offset;
        }
    }
}
