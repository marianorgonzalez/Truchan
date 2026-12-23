using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] GameObject[] buttonContainer;

    [SerializeField] Button[] levels;

    private void Start()
    {
        int actUnlocked = GameProgressManager.Instance.GetActUnlocked();
        if(levels!= null)
        for (int i = 0; i < levels.Length; i++)
        {
            levels[i].interactable = i + 1 <= actUnlocked;
        }
    }
    public void SelectLevel(int level)
    {
        GameProgressManager.Instance.SaveProgress(level);
        GoToMainScene("MainScene");
    }
    public void NewGame()
    {
        GameProgressManager.Instance.SaveProgress(1);
    }

    public void GoToMainScene(string sceneName)
    {
        foreach (var btn in buttonContainer)
        {
            btn.SetActive(false);
        }
        StopAllCoroutines();
        StartCoroutine(GoToMainSceneCoroutine(sceneName));
    }

    private IEnumerator GoToMainSceneCoroutine(string sceneName)
    {
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(sceneName);
    }
}
