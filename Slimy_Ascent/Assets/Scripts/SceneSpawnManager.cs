using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSpawnManager : MonoBehaviour
{
    public SlimeData slimeData;

    void Start()
    {
        SetSpawnPoint();
    }

    void SetSpawnPoint()
    {
        string sceneName = SceneManager.GetActiveScene().name;

        switch (sceneName)
        {
            case "Scene1":
                slimeData.spawnPoint = new Vector3(-0.3f, 4.5f, 0f);
                break;
            case "Scene2":
                slimeData.spawnPoint = new Vector3(1.0f, 2.0f, 0f);
                break;
            case "Scene3":
                slimeData.spawnPoint = new Vector3(-2.0f, 3.0f, 0f);
                break;
            default:
                slimeData.spawnPoint = new Vector3(0f, 0f, 0f);
                break;
        }
    }
}
