using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class LobbySelectionManager : NetworkBehaviour
{
    public NetworkVariable<int> hostPos = new NetworkVariable<int>(1);
    public NetworkVariable<int> clientPos = new NetworkVariable<int>(1);
    
    // Sadece mteri(client)in hazr olma durumuna ihtiyacmz var
    public NetworkVariable<bool> isClientReady = new NetworkVariable<bool>(false);

    [Header("Grsel Referanslar")]
    public RectTransform icon1;
    public RectTransform icon2;
    public Transform[] slots;
    
    [Header("Hazr Olma Grselleri / Metinleri")]
    public TMP_Text clientReadyText; // Inspector'dan atanmal (Client'n hazr olduunu sylecek)

    [Header("Oyun Balatma")]
    public Button startGameButton; 
    public string gameSceneName = "GameScene";

    void Update()
    {
        if (slots == null || slots.Length < 3) return;

        Vector3 hostTarget = slots[hostPos.Value].position;
        Vector3 clientTarget = slots[clientPos.Value].position;

        hostTarget.y += 60f;
        clientTarget.y -= 60f;

        if (icon1 != null) icon1.position = Vector3.Lerp(icon1.position, hostTarget, Time.deltaTime * 15f);
        if (icon2 != null) icon2.position = Vector3.Lerp(icon2.position, clientTarget, Time.deltaTime * 15f);

        HandleInput();
        UpdateReadyUI();

        if (IsServer)
        {
            CheckStartCondition();
        }
    }
    
    private void UpdateReadyUI()
    {
        if (clientReadyText != null)
        {
            // Eer bu Client ise ve hazr deilse "Space'e Bas" gibi bir ipucu verebiliriz
            // ya da sadece "Hazr!" veya "Bekleniyor..." yazabiliriz.
            clientReadyText.text = isClientReady.Value ? "Client Hazr!" : "Client Bekleniyor...";
            clientReadyText.color = isClientReady.Value ? Color.green : Color.red;
        }
    }

    private void CheckStartCondition()
    {
        if (startGameButton == null) return;

        // ki oyuncu da yer semeli (1 olmamal) ve ayn yeri sememeli
        bool isPositionsValid = (hostPos.Value != 1 && clientPos.Value != 1) && (hostPos.Value != clientPos.Value);
        
        // Hostun butonunun aktif olmas iin Client'n mutlaka HAZIR olmas gerek
        bool isClientReadyToPlay = isClientReady.Value;

        startGameButton.interactable = isPositionsValid && isClientReadyToPlay;
    }

    public void StartGame()
    {
        if (!IsServer) return;
        NetworkManager.Singleton.SceneManager.LoadScene(gameSceneName, UnityEngine.SceneManagement.LoadSceneMode.Single);
    }

    private void HandleInput()
    {
        if (Keyboard.current == null) return;
        
        // Hareket Etme Inputlar
        if (Keyboard.current.leftArrowKey.wasPressedThisFrame || Keyboard.current.aKey.wasPressedThisFrame) MoveLeft();
        if (Keyboard.current.rightArrowKey.wasPressedThisFrame || Keyboard.current.dKey.wasPressedThisFrame) MoveRight();
        
        // Hazr Olma: SADECE Client iin (Space veya Enter tuu)
        if (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.enterKey.wasPressedThisFrame) 
        {
            if (!IsServer) // Host deilse, yani Client ise...
            {
                ToggleReadyServerRpc();
            }
        }
    }

    public void MoveLeft() { MoveServerRpc(-1); }
    public void MoveRight() { MoveServerRpc(1); }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    void ToggleReadyServerRpc(RpcParams rpcParams = default)
    {
        ulong clientId = rpcParams.Receive.SenderClientId;
        bool isHost = clientId == NetworkManager.ServerClientId;

        // Sadece Client hazr olabilir, hostun hazr olmasna gerek yok nk o oyunu balatacak
        if (!isHost)
        {
            if (clientPos.Value == 1) return; // Ortadaysa hazr olamaz
            isClientReady.Value = !isClientReady.Value;
        }
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    void MoveServerRpc(int direction, RpcParams rpcParams = default)
    {
        ulong clientId = rpcParams.Receive.SenderClientId;
        bool isHost = clientId == NetworkManager.ServerClientId;

        // Client eger hazr ise artk yer deitiremesin! nce hazr iptal etmeli.
        if (!isHost && isClientReady.Value) return;

        if (isHost)
        {
            int newPos = Mathf.Clamp(hostPos.Value + direction, 0, 2);
            if (newPos != 1 && newPos == clientPos.Value) return;
            hostPos.Value = newPos;
        }
        else
        {
            int newPos = Mathf.Clamp(clientPos.Value + direction, 0, 2);
            if (newPos != 1 && newPos == hostPos.Value) return;
            clientPos.Value = newPos;
        }
    }
}
