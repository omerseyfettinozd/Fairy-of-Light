using UnityEngine;
using Unity.Netcode;

public class GameSpawner : NetworkBehaviour
{
    [Header("Karakter Prefablar")]
    public GameObject humanPrefab;
    public GameObject fairyPrefab;

    [Header("Doum Noktalar")]
    public Transform humanSpawnPoint;
    public Transform fairySpawnPoint;

    public override void OnNetworkSpawn()
    {
        // Sadece Server (Kurucu) karakterleri doyturmaya yetkilidir
        if (!IsServer) return;

        // Balar balamaz o srada bal olan tm oyuncular iin karakterleri olutur
        foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
        {
            SpawnPlayerForClient(client.ClientId);
        }

        // Oyundayken yeni biri balanrsa onun iin de olutur
        NetworkManager.Singleton.OnClientConnectedCallback += SpawnPlayerForClient;
    }

    private void SpawnPlayerForClient(ulong clientId)
    {
        GameObject prefabToSpawn;
        Vector3 spawnPos;

        // Host (Kurucu = Genellikle ClientId 0 olur) nsan karakterini alr
        if (clientId == NetworkManager.ServerClientId)
        {
            prefabToSpawn = humanPrefab;
            spawnPos = humanSpawnPoint != null ? humanSpawnPoint.position : Vector3.zero;
        }
        else // Dier katlmclar Peri karakterini alr
        {
            prefabToSpawn = fairyPrefab;
            spawnPos = fairySpawnPoint != null ? fairySpawnPoint.position : Vector3.zero;
        }

        // Oyuncuyu saniye iinde instantiate ediyoruz
        GameObject playerInstance = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
        
        // Netcode'a bu objenin ilgili istemciye ait bir Oyuncu (Player) objesi olduunu sylyoruz
        playerInstance.GetComponent<NetworkObject>().SpawnAsPlayerObject(clientId, true);
    }

    public override void OnNetworkDespawn()
    {
        if (IsServer)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= SpawnPlayerForClient;
        }
    }
}
