using Photon.Pun;         // gives access to Photon commands
using UnityEngine;
using Photon.Realtime;  // gives access to DisconnectCause
using UnityEngine.UI;   // allows InputField and Text access



public class MultiplayerLobby : MonoBehaviourPunCallbacks
{
    public GameObject textPrefab;         // your Text prefab
    public Transform insideRoomPlayerList; // the Content transform
    public Transform loginPanel;
    public Transform selectionPanel;
    public Transform createRoomPanel;
    public Transform insideRoomPanel;
    public Transform roomListPanel;
    public InputField roomNameInput;
    public InputField playerNameInput;


    void Start()
    {
        playerNameInput.text = "Player" + Random.Range(1000, 9999);
    }


    public void LoginButtonClicked()
    {
        PhotonNetwork.NickName = playerNameInput.text;
        PhotonNetwork.ConnectUsingSettings();  // try to connect to the Photon Cloud
    }

    public override void OnConnectedToMaster()
    {
        Debug.Log("✅ Connected to Master Server!");
        ActivatePanel("Selection");

    }

    public void ActivatePanel(string panelName)
    {
        // Hide all panels first
        loginPanel.gameObject.SetActive(false);
        selectionPanel.gameObject.SetActive(false);
        createRoomPanel.gameObject.SetActive(false);
        insideRoomPanel.gameObject.SetActive(false);
        roomListPanel.gameObject.SetActive(false);

        // Show only the one we asked for
        switch (panelName)
        {
            case "Login": loginPanel.gameObject.SetActive(true); break;
            case "Selection": selectionPanel.gameObject.SetActive(true); break;
            case "CreateRoom": createRoomPanel.gameObject.SetActive(true); break;
            case "InsideRoom": insideRoomPanel.gameObject.SetActive(true); break;
            case "RoomList": roomListPanel.gameObject.SetActive(true); break;
        }
    }

    public void DisconnectButtonClicked()
    {
        PhotonNetwork.Disconnect();
    }

    public override void OnDisconnected(DisconnectCause cause)
    {
        ActivatePanel("Login");
    }

    public void CreateARoom()
    {
        string roomName = roomNameInput.text;

        Photon.Realtime.RoomOptions options = new Photon.Realtime.RoomOptions();
        options.MaxPlayers = 4; // only 4 players allowed
        PhotonNetwork.CreateRoom(roomName, options);
    }

    public override void OnCreatedRoom()
    {
        Debug.Log("✅ Room created successfully!");
    }

    public override void OnCreateRoomFailed(short returnCode, string message)
    {
        Debug.Log("❌ Room creation failed: " + message);
    }

    public override void OnJoinedRoom()
    {
        Debug.Log("🎮 Joined room successfully.");
        ActivatePanel("InsideRoom");
        foreach (Photon.Realtime.Player player in PhotonNetwork.PlayerList)
        {
            GameObject entry = Instantiate(textPrefab, insideRoomPlayerList);
            entry.GetComponent<Text>().text = player.NickName;
        }

    }

    public void LeaveRoom()
    {
        PhotonNetwork.LeaveRoom();
    }

    public override void OnLeftRoom()
    {
        ActivatePanel("CreateRoom");
    }


}
