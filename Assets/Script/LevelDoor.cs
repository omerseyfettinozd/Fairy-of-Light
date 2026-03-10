using UnityEngine;
using Unity.Netcode;

public class LevelDoor : NetworkBehaviour
{
    [Header("Bölüm Ayarlar")]
    public string nextSceneName = "Level1";

    private bool isHumanAtDoor = false;
    private bool isFairyAtDoor = false;
    
    // Geri bildirim iin ufak bir gsterge (rnein kapnn stnde k veya uyanma efekti)
    public SpriteRenderer doorGlow;

    private void Start()
    {
        if (doorGlow != null)
        {
            doorGlow.color = new Color(1, 1, 1, 0.2f); // Kap kapal/snk
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!IsServer) return; // Sadece sunucu bu kontrolleri yapar

        if (collision.CompareTag("Human"))
        {
            isHumanAtDoor = true;
        }
        else if (collision.CompareTag("Fairy"))
        {
            isFairyAtDoor = true;
        }

        CheckDoorCondition();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!IsServer) return;

        if (collision.CompareTag("Human"))
        {
            isHumanAtDoor = false;
        }
        else if (collision.CompareTag("Fairy"))
        {
            isFairyAtDoor = false;
        }

        CheckDoorCondition();
    }

    private void CheckDoorCondition()
    {
        UpdateGlowClientRpc(isHumanAtDoor, isFairyAtDoor);

        // nsan ve Peri ayn anda kapdaysa yeni blme ge
        if (isHumanAtDoor && isFairyAtDoor)
        {
            Debug.Log("ki karakter de kapda! Blm ykleniyor: " + nextSceneName);
            LoadNextLevel();
        }
    }

    [ClientRpc]
    private void UpdateGlowClientRpc(bool human, bool fairy)
    {
        if (doorGlow == null) return;

        if (human && fairy)
        {
            doorGlow.color = new Color(0, 1, 0, 1f); // Yeil (Geilebilir)
        }
        else if (human || fairy)
        {
            doorGlow.color = new Color(1, 1, 0, 0.8f); // Sar (Biri geldi)
        }
        else
        {
            doorGlow.color = new Color(1, 1, 1, 0.2f); // Snk
        }
    }

    private void LoadNextLevel()
    {
        if (!IsServer) return;
        
        // Tm a ile beraber yeni sahneye ge
        NetworkManager.Singleton.SceneManager.LoadScene(nextSceneName, UnityEngine.SceneManagement.LoadSceneMode.Single);
    }
}
