
using UnityEngine;

public class RandomDance : MonoBehaviour
{
    public Animator animator;
    public int numberOfDances = 3;

    public void PlayRandomDance()
    {
        int danceIndex = Random.Range(0, numberOfDances);

        animator.SetInteger("DanceIndex", danceIndex);
        animator.SetTrigger("Dance");
    }
}
