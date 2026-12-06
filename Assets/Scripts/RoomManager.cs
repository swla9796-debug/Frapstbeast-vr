using UnityEngine;

public class RoomManager : MonoBehaviour
{
    public string roomCode;
    public bool isPrivate = true;
    public int maxPlayers = 10;

    public void CreateRoom()
    {
        roomCode = Random.Range(100000, 999999).ToString();
        Debug.Log("Room Created: " + roomCode);
    }

    public void JoinRoom(string code)
    {
        roomCode = code;
        Debug.Log("Joining Room: " + code);
    }
}
