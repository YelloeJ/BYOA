using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class AnimatorController : MonoBehaviour
{
    public UnityEvent OnInActiveTrigger;

    public UnityEvent OnSectionTrigger;
    public UnityEvent OnSectionTrigger2;
    public UnityEvent OnSectionTrigger3;

    public void DestroySelf()
    {
        Destroy(gameObject);
    }

    public void SetInactive()
    {
        OnInActiveTrigger?.Invoke();

        gameObject.SetActive(false);
    }

    public void SectionTrigger()
    {
        OnSectionTrigger?.Invoke();
    }

    public void SectionTrigger2()
    {
        OnSectionTrigger2?.Invoke();
    }

    public void SectionTrigger3()
    {
        OnSectionTrigger3?.Invoke();
    }
}
