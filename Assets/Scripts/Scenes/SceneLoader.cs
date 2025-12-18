using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneLoader : MonoBehaviour {
    [SerializeField] private List<GameObject> knobs;
    [SerializeField] private Slider difficultySlider;
    private int activeCharacter = 0;

    public void PressButton(int index) {
        foreach (var knob in knobs) knob.SetActive(false);
        knobs[index].SetActive(true);
        activeCharacter = index;
    }

    private PlayerController playerController;

    private void Start()
    {
        playerController = FindObjectOfType<PlayerController>();
    }

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.P) && SceneManager.GetActiveScene().name == "GameOver")
        {
            SceneManager.LoadScene("MainScene");
        }
        if (playerController != null && playerController.Health <= 0)
        {
            SceneManager.LoadScene("GameOver");
            DestroyPersistentObjects();
        }
    }

    private void DestroyPersistentObjects()
    {
        GameObject[] allObjects = FindObjectsOfType<GameObject>(true);

        foreach (GameObject obj in allObjects)
        {
            if (obj.scene.buildIndex == -1)
            {
                Destroy(obj);
            }

        }
    }

    public void StartGame() {
        GameInfo.Character = activeCharacter;
        GameInfo.Difficulty = (int) difficultySlider.value;
        SceneManager.LoadScene(1);
    }

    public void EndGame() {
        Debug.Log("This does not work inside the editor!");
        Application.Quit();
    }
}
