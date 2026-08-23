using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class PhotonConnector : MonoBehaviourPunCallbacks
{
    public static PhotonConnector Instance { get; private set; }

    [Header("Photon")]
    [SerializeField] private string defaultNickname = "Player";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        PhotonNetwork.AutomaticallySyncScene = true;
    }

    private void Start()
    {
        Connect();
    }

    public void Connect()
    {
        if (PhotonNetwork.IsConnected || PhotonNetwork.IsConnectedAndReady)
            return;

        PhotonNetwork.ConnectUsingSettings();
    }

    public override void OnConnectedToMaster()
    {
        Debug.Log("Photon: Connected to Master.");
        PhotonNetwork.JoinLobby();
    }

    public override void OnJoinedLobby()
    {
        Debug.Log("Photon: Joined Lobby.");
    }

    public override void OnDisconnected(DisconnectCause cause)
    {
        Debug.LogWarning($"Photon: Disconnected. Cause: {cause}");
    }

    public void SetNickname(string nickname)
    {
        PhotonNetwork.NickName = string.IsNullOrWhiteSpace(nickname)
            ? GenerateDefaultNickname()
            : nickname.Trim();
    }

    private string GenerateDefaultNickname()
    {
        return $"{defaultNickname}{Random.Range(1000, 10000)}";
    }
}