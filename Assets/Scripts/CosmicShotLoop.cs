
using UnityEngine;
using System.Collections;

public class CosmicShotLoop : MonoBehaviour
{
    public BasketballShot basketballShot;
    public Animator curryAnimator;

    public GameObject moon;
    public GameObject discoBall;
    public ParticleSystem confetti;

    public float danceDuration = 10f;
    public string shootingState = "Basketball Shot";

    private bool resetting = false;

    public void StartResetCountdown()
    {
        if (!resetting)
            StartCoroutine(ResetSequence());
    }

    IEnumerator ResetSequence()
    {
        resetting = true;

        // Let Curry dance
        yield return new WaitForSeconds(danceDuration);

        // Stop and clear confetti
        if (confetti != null)
            confetti.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );

        // Restore original moon
        discoBall.SetActive(false);
        moon.SetActive(true);

        // Reset basketball to Curry's hand
        basketballShot.ResetBall();

        // Clear remaining dance trigger
        curryAnimator.ResetTrigger("Dance");

        // Restart the original shooting animation
        curryAnimator.Play(shootingState, 0, 0f);

        resetting = false;
    }
}
