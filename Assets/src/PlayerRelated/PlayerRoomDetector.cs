using UnityEngine;

public class PlayerRoomDetector : MonoBehaviour
{
    private RoomCamera2D roomCam;

    void Start()
    {
        roomCam = Camera.main.GetComponent<RoomCamera2D>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (roomCam == null) return;

        Room enteredRoom = other.GetComponent<Room>();
        if (enteredRoom != null && enteredRoom.cameraCenter != null)
        {
            roomCam.MoveToRoom(enteredRoom.cameraCenter, instantSnap: false);
        }
    }
}
