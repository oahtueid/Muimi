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
    public Story currentStory { get; private set; }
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
        currentStory = new Story(inkJson.text);

        if (section != null && section != "")
            currentStory.ChoosePathString(section);
        BindFunctions();
    }

    public void StartDialogue()
    {
        UIManager.Instance.Show("ScriptUI");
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
        List<Choice> choices = currentStory.currentChoices;
        if (currentStory.canContinue)
        {
            string text = currentStory.Continue();
            choices = currentStory.currentChoices;

            Debug.Log("Current: " + text);
            DialogueData data = BuildDialogueData(text, choices, currentStory.currentTags);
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
        if (currentStory == null)
        {
            LoadFile("main");
        }
        currentStory.ChoosePathString(pathName);
        StartDialogue();
        OnFinishDialogue = onFinish;
    }

    void BindFunctions()
    {
        currentStory.BindExternalFunction(
            "AddObjective",
            (string id) =>
            {
                ObjectiveManager.Instance.AddObjective(id);
            }
        );
        currentStory.BindExternalFunction(
            "CompleteObjective",
            (string id) =>
            {
                ObjectiveManager.Instance.CompleteObjective(id);
            }
        );
        currentStory.BindExternalFunction(
            "StartMinigame",
            (string name) =>
            {
                if (name == "Rhythm")
                {
                    SceneManager.LoadScene("Rhythm");
                }
                if (name == "Exam")
                {
                    Debug.Log("play exam game");
                    SceneManager.LoadScene("Exercise");
                }
            }
        );
        currentStory.BindExternalFunction(
            "PlayCutscene",
            (string name) =>
            {
                CutsceneManager.Instance.PlayCutscene(name);
            }
        );
    }

    public void SaveData(ref SaveData data)
    {
        if (!currentStory)
        {
            Debug.LogError("No Story to save!");
            return;
        }
        data.currentStoryJson = currentStory.state.ToJson();
        data.dialogueStateData = currentState;
    }

    public void LoadData(SaveData data)
    {
        currentState = data.dialogueStateData;
        if (data.currentStoryJson == "")
            return;

        currentStory.state.LoadJson(data.currentStoryJson);
        string text = currentStory.currentText;
        List<Choice> choices = currentStory.currentChoices;
        if (text != "" || choices.Count > 0)
        {
            DialogueData dialogueData = BuildDialogueData(text, choices, currentStory.currentTags);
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
