using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public class TutorialSlides : MonoBehaviour
{
    [SerializeField] InputAction nextKey = new InputAction("Next", InputActionType.Button, "<Keyboard>/rightArrow");
    [SerializeField] InputAction backKey = new InputAction("Back", InputActionType.Button, "<Keyboard>/leftArrow");
    [SerializeField] GameObject[] slides = new GameObject[0];
    [SerializeField] Text page, nextLabel;
    [SerializeField] Button nextButton, backButton;
    [SerializeField] string nextText = "NEXT >";
    [SerializeField] string startText = "START!";
    [SerializeField] Behaviour[] startAfterTutorial = new Behaviour[0];
    static bool seen;
    int index;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ForgetSeen() => seen = false;
    void Awake()
    {
        if (seen)
        {
            gameObject.SetActive(false);
            return;
        }
        foreach (Behaviour behaviour in startAfterTutorial)
            behaviour.enabled = false;
        foreach (GameObject slide in slides)
            slide.SetActive(false);
        nextKey.performed += context => Next();
        backKey.performed += context => Back();
        nextButton.onClick.AddListener(Next);
        backButton.onClick.AddListener(Back);
        Show(0);
    }
    void OnEnable()
    {
        nextKey.Enable();
        backKey.Enable();
    }
    void OnDisable()
    {
        nextKey.Disable();
        backKey.Disable();
    }
    void Next()
    {
        if (index < slides.Length - 1)
            Show(index + 1);
        else
            Begin();
    }
    void Back()
    {
        if (index > 0) Show(index - 1);
    }
    void Show(int newIndex)
    {
        slides[index].SetActive(false);
        index = newIndex;
        slides[index].SetActive(true);
        page.text = index + 1 + " / " + slides.Length;
        backButton.gameObject.SetActive(index > 0);
        if (index < slides.Length - 1)
            nextLabel.text = nextText;
        else
            nextLabel.text = startText;
    }
    void Begin()
    {
        seen = true;
        gameObject.SetActive(false);
        foreach (Behaviour behaviour in startAfterTutorial)
            behaviour.enabled = true;
    }
}
