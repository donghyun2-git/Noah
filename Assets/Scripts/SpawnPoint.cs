using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    [SerializeField] private string id;

    private void Start()
    {
        if (id != SceneTransition.NextSpawnId) return;
        var player = FindAnyObjectByType<Player>();
        if (player != null) player.transform.position = transform.position;
    }
}
