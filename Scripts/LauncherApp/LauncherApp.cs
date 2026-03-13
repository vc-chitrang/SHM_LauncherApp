using UnityEngine;
using UnityEngine.UI;

public class LauncherApp:MonoBehaviour {
    [SerializeField] private Button dusGuruAppButton;
    [SerializeField] private Button theGuruPeriodAppButton;
    [SerializeField] private Button goldenTempleAppButton;
    [SerializeField] private Button closeAppButton;
    private void Awake() {
        dusGuruAppButton.onClick.RemoveAllListeners();
        dusGuruAppButton.onClick.AddListener(OnDusGuruAppButtonClicked);

        theGuruPeriodAppButton.onClick.RemoveAllListeners();
        theGuruPeriodAppButton.onClick.AddListener(OnTheGuruPeriodAppButtonClicked);

        goldenTempleAppButton.onClick.RemoveAllListeners();
        goldenTempleAppButton.onClick.AddListener(OnGoldenTempleAppButtonClicked);

        closeAppButton.onClick.RemoveAllListeners();
        closeAppButton.onClick.AddListener(OnCloseAppButtonClicked);
    }
    internal void OnCloseAppButtonClicked() {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
        Debug.Log("[LOG]: Quitting app");
    }
    private void OnDusGuruAppButtonClicked() {
        Application.OpenURL($"dusGurus://");
        OnCloseAppButtonClicked();
    }
    private void OnTheGuruPeriodAppButtonClicked() {
        Application.OpenURL($"theGuruPeriod://");
        OnCloseAppButtonClicked();
    }
    private void OnGoldenTempleAppButtonClicked() {
        Application.OpenURL($"goldenTemple://");
        OnCloseAppButtonClicked();
    }
}//LauncherApp class end.
