using System;
using System.Collections.Generic;
using Ink.Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour, IDataPersistence
{
    [Header("Dialogue UI")]
    public CanvasGroup root;
    public CanvasGroup speakerCG;
    public TextMeshProUGUI speaker;
    public Image speakerImg;
    public Button choiceBtnPrefab;
    public Transform choiceBtnContainer;
    public Image sceneImage;

    [SerializeField]
    SlidingText contentText;

    [SerializeField]
    GameObject continueHint;

    [Header("Narrator UI")]
    [SerializeField]
    Image narratorBackground;

    [SerializeField]
    SlidingText narratorText;
    SlidingText currentText;
    GameObject lastSelectedBtn;

    const string NONE = "none";

    const string SCENE_IMAGE_PATH = "Assets/Arts/Story/Scenes/";

    const string POTRAIT_IMAGE_PATH = "Assets/Arts/Story/Potraits/";

    public void OnEnable()
    {
        DialogueManager.Instance.OnEnterDialogue += Show;
        DialogueManager.Instance.OnExitDialogue += Hide;
        DialogueManager.Instance.OnAdvanceInput += HandleAdvanceInput;
        DialogueManager.Instance.OnProceedDialogue += ProceedDialogue;
        DialogueManager.Instance.OnChangePortrait += UpdatePortrait;
        DialogueManager.Instance.OnChangeSceneImage += UpdateSceneImage;
        contentText.OnFinishTyping += DisplayContinueHint;
        narratorText.OnFinishTyping += DisplayContinueHint;
        MenuManager.Instance.OnOpenMenu += HandleChoiceButtonsInteraction;
    }

    public void OnDisable()
    {
        DialogueManager.Instance.OnEnterDialogue -= Show;
        DialogueManager.Instance.OnExitDialogue -= Hide;
        DialogueManager.Instance.OnAdvanceInput -= HandleAdvanceInput;
        DialogueManager.Instance.OnProceedDialogue -= ProceedDialogue;
        DialogueManager.Instance.OnChangePortrait -= UpdatePortrait;
        DialogueManager.Instance.OnChangeSceneImage -= UpdateSceneImage;
        contentText.OnFinishTyping -= DisplayContinueHint;
        narratorText.OnFinishTyping -= DisplayContinueHint;
        MenuManager.Instance.OnOpenMenu -= HandleChoiceButtonsInteraction;
    }

    void Start()
    {
        currentText = contentText;
    }

    private void Show()
    {
        root.gameObject.SetActive(true);
        sceneImage.gameObject.SetActive(true);
    }

    private void Hide()
    {
        root.gameObject.SetActive(false);
        sceneImage.gameObject.SetActive(false);
        InputStateManager.Instance.PopState();
    }

    void HandleAdvanceInput()
    {
        if (currentText.isTyping)
        {
            currentText.SkipTypeText();
        }
        else
        {
            DialogueManager.Instance.Continue();
        }
    }

    void ProceedDialogue(DialogueData data)
    {
        continueHint.SetActive(false);

        if (data.isNarrator)
        {
            narratorBackground.gameObject.SetActive(true);
            speakerCG.gameObject.SetActive(false);
            Hide();
            currentText = narratorText;
        }
        else
        {
            narratorBackground.gameObject.SetActive(false);
            speakerCG.gameObject.SetActive(true);
            currentText = contentText;
            speaker.text = data.speakerName;
        }
        if (data.content != "")
        {
            root.alpha = 1;
            currentText.TypeText(data.content);
        }
        else
            root.alpha = 0;
        foreach (Transform choiceBtn in choiceBtnContainer.GetComponentInChildren<Transform>())
        {
            Destroy(choiceBtn.gameObject);
        }

        if (data.choices.Count > 0)
        {
            choiceBtnContainer.gameObject.SetActive(true);
            for (int i = 0; i < data.choices.Count; i++)
            {
                Choice choice = data.choices[i];
                Button button = CreateChoiceView(choice.text.Trim());
                button.onClick.AddListener(() =>
                {
                    DialogueManager.Instance.currentStory.ChooseChoiceIndex(choice.index);
                    DialogueManager.Instance.Continue();
                    InputStateManager.Instance.PopState();
                });
                if (i == 0)
                {
                    EventSystem.current.SetSelectedGameObject(button.gameObject);
                }
            }
        }
    }

    Button CreateChoiceView(string text)
    {
        Button choice = Instantiate(choiceBtnPrefab);
        choice.transform.SetParent(choiceBtnContainer, false);

        TextMeshProUGUI choiceText = choice.GetComponentInChildren<TextMeshProUGUI>();
        choiceText.text = text;

        // Make the button expand to fit the text
        HorizontalLayoutGroup layoutGroup = choice.GetComponent<HorizontalLayoutGroup>();
        layoutGroup.childForceExpandHeight = false;

        return choice;
    }

    void DisplayContinueHint()
    {
        continueHint.SetActive(true);
    }

    void UpdateSceneImage(string imageName)
    {
        Color sceneColor = sceneImage.color;
        if (imageName != NONE)
        {
            sceneImage.enabled = true;
            Addressables.LoadAssetAsync<Sprite>($"{SCENE_IMAGE_PATH}{imageName}").Completed +=
                obj =>
                {
                    sceneImage.sprite = obj.Result;
                };
        }
        else
        {
            sceneImage.enabled = false;
            sceneImage.sprite = null;
        }
        sceneImage.color = sceneColor;
    }

    void UpdatePortrait(string portraitName)
    {
        if (portraitName == NONE)
        {
            speakerImg.gameObject.SetActive(false);
            return;
        }
        speakerImg.gameObject.SetActive(true);
        Addressables.LoadAssetAsync<Sprite>($"{POTRAIT_IMAGE_PATH}{portraitName}").Completed += obj =>
        {
            speakerImg.sprite = obj.Result;
        };
    }

    void HandleChoiceButtonsInteraction(bool open)
    {
        if (open)
        {
            lastSelectedBtn = EventSystem.current.currentSelectedGameObject;
        }
        else
        {
            if (lastSelectedBtn)
                EventSystem.current.SetSelectedGameObject(lastSelectedBtn);
            else
            {
                GameObject firstBtn = choiceBtnContainer
                    .GetComponentInChildren<Button>()
                    ?.gameObject;
                if (firstBtn)
                    EventSystem.current.SetSelectedGameObject(firstBtn);
            }
        }
        choiceBtnContainer.gameObject.SetActive(!open);
    }

    public void SaveData(ref SaveData data)
    {
        data.lastSceneImage = sceneImage.sprite;
    }

    public void LoadData(SaveData data)
    {
        if(data.lastSceneImage != null)
        {
            sceneImage.enabled = true;
            sceneImage.sprite = data.lastSceneImage;
        }
        else
        {
            sceneImage.enabled = false;
        }
    }
}
