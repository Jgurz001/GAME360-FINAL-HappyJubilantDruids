using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class BossRevealTrigger : MonoBehaviour
{
    private const string CutsceneName = "BossReveal_Test";
    private bool triggered;

    private void OnTriggerEnter(Collider other)
    {
        GameObject enteringObject = other.attachedRigidbody != null
            ? other.attachedRigidbody.gameObject
            : other.gameObject;

        if (triggered || !enteringObject.CompareTag("Player"))
            return;

        triggered = true;
        StartCoroutine(PlayCutscene());
    }

    private IEnumerator PlayCutscene()
    {
        Scene gameplayScene = gameObject.scene;

        // Load the cutscene without unloading the level.
        yield return SceneManager.LoadSceneAsync(CutsceneName, LoadSceneMode.Additive);
        Scene cutsceneScene = SceneManager.GetSceneByName(CutsceneName);

        PlayableDirector director = null;
        foreach (GameObject root in cutsceneScene.GetRootGameObjects())
        {
            if (root.name == "BossReveal")
            {
                director = root.GetComponent<PlayableDirector>();
                break;
            }
        }

        if (director == null)
        {
            Debug.LogError("Could not find the Playable Director on BossReveal.");
            yield return SceneManager.UnloadSceneAsync(cutsceneScene);
            triggered = false;
            yield break;
        }

        // Keep the trigger active, and only restore objects that were on.
        var hiddenObjects = new List<GameObject>();
        foreach (GameObject root in gameplayScene.GetRootGameObjects())
        {
            if (root == gameObject || !root.activeSelf)
                continue;

            hiddenObjects.Add(root);
            root.SetActive(false);
        }

        SceneManager.SetActiveScene(cutsceneScene);

        bool finished = false;
        void OnStopped(PlayableDirector _) => finished = true;

        director.stopped += OnStopped;
        director.Play();
        yield return new WaitUntil(() => finished);
        director.stopped -= OnStopped;

        SceneManager.SetActiveScene(gameplayScene);
        yield return SceneManager.UnloadSceneAsync(cutsceneScene);

        foreach (GameObject root in hiddenObjects)
        {
            if (root != null)
                root.SetActive(true);
        }
    }
}