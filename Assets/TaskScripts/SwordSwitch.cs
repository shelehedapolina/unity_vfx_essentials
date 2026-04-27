using UnityEngine;

public class SwordSwitch : MonoBehaviour
{
    public ParticleSystem effect;
    public KeyCode toggleKey;

    private bool isActive = true;

    void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleEffect();
        }
    }

    public void ToggleEffect()
    {
        isActive = !isActive;

        if (isActive)
        {
            effect.Play();
        }
        else
        {
            effect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }
}
