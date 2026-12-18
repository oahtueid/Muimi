using System;
using System.Collections.Generic;
using Ink.Runtime;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;

public struct DialogueData
{
    public string speakerName;
    public string content;
    public string speakerPortraitPath;
    public bool isNarrator;
    public List<Choice> choices;
}

public class DialogueManager : PersistentManager<DialogueManager>, IDataPersistence
{
    public TextAsset inkJson;
    public Story CurrentStory { get; private set; }
    public string CurrentKnotName { get; private set; }
    public Action OnEnterDialogue;
    public Action OnExitDialogue;
    public Action OnFinishDialogue;
    public Action OnAdvanceInput;
    public Action<DialogueData> OnProceedDialogue;
    public Action<string> OnChangeSceneImage;
    public Action<string> OnChangePortrait;
    AudioSource audioSource;
    DialogueStateData currentState = new();

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void LoadFile(string inkFileName, string section = null)
    {
        inkJson = Resources.Load<TextAsset>($"Dialogue/{inkFileName}");
        CurrentStory = new Story(inkJson.text);

        if (section != null && section != "")
            CurrentStory.ChoosePathString(section);
        BindFunctions();
    }

    public void StartDialogue()
    {
        InputStateManager.Instance.PushState(new DialogueState(this));
        OnEnterDialogue?.Invoke();
        Continue();
    }

    public void RequestAdvance()
    {
        OnAdvanceInput?.Invoke();
    }

    public void Continue()
    {
        List<Choice> choices = CurrentStory.currentChoices;
        if (CurrentStory.canContinue)
        {
            string text = CurrentStory.Continue();
            choices = CurrentStory.currentChoices;

            Debug.Log("Current: " + text);
            DialogueData data = BuildDialogueData(text, choices, CurrentStory.currentTags);
            OnProceedDialogue?.Invoke(data);
            if (choices.Count > 0)
            {
                InputStateManager.Instance.PushState(new StoryChoiceState());
            }
        }
        else if (choices.Count == 0)
        {
            OnExitDialogue?.Invoke();
            // OnFinishDialogue?.Invoke();
            EventBus.Publish(new DialogueFinishedEvent(CurrentKnotName));
        }
    }

    DialogueData BuildDialogueData(string content, List<Choice> choices, List<string> currentTags)
    {
        DialogueData data = new DialogueData
        {
            speakerName = "",
            speakerPortraitPath = "",
            content = content,
            isNarrator = false,
            choices = choices,
        };
        OnEnterDialogue?.Invoke();

        foreach (string tag in currentTags)
        {
            Debug.Log("Tag: " + tag);
            string[] splitTag = tag.Split(":");
            if (splitTag.Length != 2)
            {
                Debug.LogError("Tag could not be appropriate parsed: " + tag);
            }
            string tagKey = splitTag[0].Trim();
            string tagValue = splitTag[1].Trim();
            switch (tagKey)
            {
                case StoryConstants.POTRAIT_TAG:
                    currentState.potraitId = tagValue;
                    OnChangePortrait?.Invoke(tagValue);
                    break;
                case StoryConstants.SPEAKER_TAG:
                    if (tagValue == StoryConstants.NARRATOR)
                    {
                        data.isNarrator = true;
                    }
                    else
                    {
                        data.speakerName = tagValue;
                        data.isNarrator = false;
                    }
                    break;
                case StoryConstants.EFFECT_TAG:
                    if (tagValue != StoryConstants.NONE)
                    {
                        EffectManager.Instance.Play(tagValue);
                    }
                    else
                        EffectManager.Instance.StopAll();
                    break;
                case StoryConstants.BACKGROUND_TAG:
                    ChangeBackground(tagValue);
                    break;
                case StoryConstants.SFX_TAG:
                    currentState.soundId = tagValue;
                    Addressables
                        .LoadAssetAsync<AudioClip>($"{StoryConstants.SFX_TAG}_{tagValue}")
                        .Completed += obj =>
                    {
                        audioSource.PlayOneShot(obj.Result);
                    };
                    break;
            }
        }
        return data;
    }

    public void GoToPath(string pathName, string fileName = null, Action onFinish = null)
    {
        if (fileName != null && fileName != "")
        {
            LoadFile(fileName);
        }
        if (CurrentStory == null)
        {
            LoadFile("main");
        }
        CurrentStory.ChoosePathString(pathName);
        StartDialogue();
        OnFinishDialogue = onFinish;
    }

    void BindFunctions()
    {
        CurrentStory.BindExternalFunction(
            "AddObjective",
            (string id) =>
            {
                ObjectiveManager.Instance.AddObjective(id);
            }
        );
        CurrentStory.BindExternalFunction(
            "CompleteObjective",
            (string id) =>
            {
                ObjectiveManager.Instance.CompleteObjective(id);
            }
        );
        CurrentStory.BindExternalFunction(
            "StartMinigame",
            (string name) =>
            {
                InputStateManager.Instance.PopState();
                switch (name)
                {
                    case "Rhythm":
                        SceneManager.LoadScene("Rhythm");
                        break;
                    case "Exam":
                        SceneManager.LoadScene("Exercise");
                        break;
                }
            }
        );
        CurrentStory.BindExternalFunction(
            "PlayCutscene",
            (string name) =>
            {
                CutsceneManager.Instance.PlayCutscene(name);
            }
        );
    }

    public void SaveData(ref SaveData data)
    {
        if (!CurrentStory)
        {
            Debug.LogError("No Story to save!");
            return;
        }
        data.currentStoryJson = CurrentStory.state.ToJson();
        data.dialogueStateData = currentState;
    }

    public void LoadData(SaveData data)
    {
        currentState = data.dialogueStateData;
        if (data.currentStoryJson == "")
            return;
        if (CurrentStory == null)
        {
            LoadFile("main");
        }
        CurrentStory.state.LoadJson(data.currentStoryJson);
        string text = CurrentStory.currentText;
        List<Choice> choices = CurrentStory.currentChoices;
        if (text != "" || choices.Count > 0)
        {
            if(InputStateManager.Instance.CurrentState.GetType() != typeof(DialogueState))
            {
                InputStateManager.Instance.PushState(new DialogueState(this));
            }
            DialogueData dialogueData = BuildDialogueData(text, choices, CurrentStory.currentTags);
            OnProceedDialogue?.Invoke(dialogueData);
            if (choices.Count > 0)
            {
                InputStateManager.Instance.PushState(new StoryChoiceState());
            }
        }
        else
        {
            OnExitDialogue?.Invoke();
        }
    }

    public void ChangeBackground(string backgroundId)
    {
        currentState.backgroundId = backgroundId;
        OnChangeSceneImage?.Invoke(backgroundId);
    }
}
