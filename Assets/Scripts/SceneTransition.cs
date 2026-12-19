using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    public static SceneTransition Instance { get; private set; }
    public static string NextSpawnId { get; private set; }
    public bool IsTransitioning { get; private set; }

    [SerializeField] private CanvasGroup fadeGroup;
    [SerializeField] private float fadeDuration = .6f;

    private void Awake()
    {
        fadeGroup.alpha = 0f;
        fadeGroup.blocksRaycasts = false;

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        fadeGroup.alpha = 0f;
    }

    public void LoadScene(string sceneName, string spawnId)
    {
        if (!IsTransitioning) StartCoroutine(TransitionRoutine(sceneName, spawnId));
    }

    private IEnumerator TransitionRoutine(string sceneName, string spawnId)
    {
        IsTransitioning = true;
        NextSpawnId = spawnId;
        fadeGroup.blocksRaycasts = true;

        yield return Fade(0f, 1f);
        yield return SceneManager.LoadSceneAsync(sceneName);
        yield return null;
        yield return Fade(1f, 0f);

        fadeGroup.blocksRaycasts = false;
        IsTransitioning = false;
    }

    private IEnumerator Fade(float from, float to)
    {
        for (float t = 0f; t < fadeDuration; t += Time.unscaledDeltaTime)
        {
            float normalizedTime = Mathf.Clamp01(t / fadeDuration);
            fadeGroup.alpha = Mathf.Lerp(from, to, normalizedTime);
            yield return null;
        }

        fadeGroup.alpha = to;
    }
}
