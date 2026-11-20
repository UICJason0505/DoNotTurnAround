using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class ResultPanel : MonoBehaviour, Result
{
    [SerializeField] bool shown;
    [SerializeField] Grade grade = Grade.Pass;
    [SerializeField, Range(0f, 100f)] float eaten = 80f;
    [SerializeField] int warnings;
    [SerializeField] string note = "";
    [SerializeField] InputAction retryKey = new InputAction("Retry", InputActionType.Button, "<Keyboard>/r");
    [SerializeField] Button retryButton;
    [SerializeField] Text title;
    [SerializeField] Text eatenText;
    [SerializeField] Text warningsText;
    [SerializeField] Text noteText;
    [SerializeField] Image[] stars = new Image[3];
    [SerializeField] Sprite starOn;
    [SerializeField] Sprite starOff;
    [SerializeField] Image[] ruleMarks = new Image[3];
    [SerializeField] Sprite metSprite;
    [SerializeField] Sprite missedSprite;
    [SerializeField] string[] titles = { "CAUGHT!", "NOT FINISHED", "PASS", "CLEAN PLATE", "GHOST" };
    [SerializeField] Color failColor = new Color(0.91f, 0.6f, 0.6f);
    [SerializeField] Color passColor = new Color(0.96f, 0.85f, 0.42f);
    void Awake()
    {
        retryKey.performed += context => Retry();
        retryButton.onClick.AddListener(Retry);
    }
    void OnEnable() => retryKey.Enable();
    void OnDisable() => retryKey.Disable();
    public void ShowResult(Grade newGrade, float newEaten, int newWarnings, string newNote)
    {
        grade = newGrade;
        eaten = newEaten;
        warnings = newWarnings;
        note = newNote;
        Show(true);
    }
    public void HideResult() => Show(false);
    void Show(bool visible)
    {
        shown = visible;
        Apply();
        gameObject.SetActive(shown);
    }
    void Retry()
    {
        Scene scene = SceneManager.GetActiveScene();
#if UNITY_EDITOR
        UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(scene.path, new LoadSceneParameters(LoadSceneMode.Single));
#else
        SceneManager.LoadScene(scene.buildIndex);
#endif
    }
    void OnValidate()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.delayCall -= ApplyAfterValidate;
        UnityEditor.EditorApplication.delayCall += ApplyAfterValidate;
#endif
    }
#if UNITY_EDITOR
    void ApplyAfterValidate()
    {
        if (this != null && !Application.isPlaying) Show(shown);
    }
#endif
    void Apply()
    {
        int starCount = 0;
        if (grade == Grade.Pass) starCount = 1;
        else if (grade == Grade.CleanPlate) starCount = 2;
        else if (grade == Grade.Ghost) starCount = 3;
        if (title != null)
        {
            title.text = titles[(int)grade];
            if (starCount > 0)
                title.color = passColor;
            else
                title.color = failColor;
        }
        for (int i = 0; i < stars.Length; i++)
        {
            if (stars[i] == null) continue;
            if (i < starCount)
                stars[i].sprite = starOn;
            else
                stars[i].sprite = starOff;
        }
        for (int i = 0; i < ruleMarks.Length; i++)
        {
            if (ruleMarks[i] == null) continue;
            if (i < starCount)
                ruleMarks[i].sprite = metSprite;
            else
                ruleMarks[i].sprite = missedSprite;
        }
        if (eatenText != null) eatenText.text = "Swallowed " + Mathf.FloorToInt(eaten) + "%";
        if (warningsText != null) warningsText.text = "Warnings " + warnings;
        if (noteText != null) noteText.text = note;
    }
}
