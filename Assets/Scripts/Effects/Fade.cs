using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Fade : Effect
{
    private static readonly int FADE_IN = Animator.StringToHash("FadeIn");
    private static readonly int FADE_OUT = Animator.StringToHash("FadeOut");
    public Animator transition;
    [SerializeField] Image image;
    Action onCompleteFadeIn;
    void Start()
    {
        image.enabled = false;
    }

    public override void StartEffect(Action onComplete = null)
    {
        onCompleteFadeIn = onComplete;
        image.enabled = true;
        StartCoroutine(StartTransition());
    }

    public override void StopEffect()
    {
        image.enabled = false;
    }

    IEnumerator StartTransition()
    {
       transition.SetTrigger(FADE_IN);
       yield return new WaitForSeconds(duration);
       transition.SetTrigger(FADE_OUT);
    }
    public void OnCompleteFadeIn()
    {
        onCompleteFadeIn?.Invoke();
    }
    
}
