using UnityEngine;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;

public class MainMenuManager : MonoBehaviour
{
    [Header("Paneller")]
    public GameObject mainMenuPanel;
    public GameObject playSelectionPanel;
    public GameObject onlineContentPanel;
    public GameObject lanContentPanel;
    public GameObject LANLobbyWaitingPanel;

    [Header("Input Alanlarý")]
    public TMP_InputField onlineCodeInput;
    public TMP_InputField lanIpInput;

    [Header("Lobi Detaylarý")]
    public TMP_Text LANLobbyCodeText;

    private void Start()
    {
        mainMenuPanel.SetActive(true);
        playSelectionPanel.SetActive(false);

        // Baðlantý koptuðunda veya baþarýsýz olduðunda ana menüye dön
        NetworkManager.Singleton.OnClientDisconnectCallback += (id) => {
            if (!NetworkManager.Singleton.IsServer) // Eðer biz host deðilsek
            {
                LANLobbyWaitingPanel.SetActive(false);
                mainMenuPanel.SetActive(true);
                Debug.Log("Baðlantý koptu veya kurulamadý.");
            }
        };
    }

    // --- PANEL GEÇÝÞLERÝ ---

    public void OpenPlaySelection()
    {
        mainMenuPanel.SetActive(false);
        playSelectionPanel.SetActive(true);
        OpenOnlineTab(); // Varsayýlan sekme
    }

    public void ClosePlaySelection()
    {
        playSelectionPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void OpenOnlineTab()
    {
        onlineContentPanel.SetActive(true);
        lanContentPanel.SetActive(false);
    }

    public void OpenLanTab()
    {
        onlineContentPanel.SetActive(false);
        lanContentPanel.SetActive(true);
    }

    // --- NETWORK BUTONLARI ---

    public void StartHostLAN()
    {
        Debug.Log("Butona basýldý!"); // Konsolda bu yazýyý görüyor musun?
        if (NetworkManager.Singleton == null) return;

        if (NetworkManager.Singleton.StartHost())
        {
            Debug.Log("Host Baþlatýldý, Panel Açýlýyor: " + LANLobbyWaitingPanel.name);
            //playSelectionPanel.SetActive(false);
            LANLobbyWaitingPanel.SetActive(true);
        }
    }

    public void StartClientLAN()
    {
        if (NetworkManager.Singleton == null) return;

        string ip = lanIpInput.text;
        if (string.IsNullOrEmpty(ip)) ip = "127.0.0.1";

        var transport = NetworkManager.Singleton.GetComponent<Unity.Netcode.Transports.UTP.UnityTransport>();

        if (transport != null)
        {
            transport.SetConnectionData(ip, 7777);
            Debug.Log("Baðlantý adresi ayarlandý: " + ip);
        }

        // Baðlantýyý baþlat
        if (NetworkManager.Singleton.StartClient())
        {
            // ÖNEMLÝ: Baðlantý isteði baþladýðý an paneli deðiþtiriyoruz
            playSelectionPanel.SetActive(false);
            LANLobbyWaitingPanel.SetActive(true);
            Debug.Log("Client lobiye yönlendiriliyor...");
        }
        else
        {
            Debug.LogError("Client baþlatýlamadý!");
        }
    }

    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Oyundan çýkýldý.");
    }

    public void LANLeaveLobby()
    {
        NetworkManager.Singleton.Shutdown(); // Baðlantýyý tamamen koparýr
        LANLobbyWaitingPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }
}