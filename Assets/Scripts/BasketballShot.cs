
using UnityEngine;
using System.Collections;
using UnityEngine.Events;

public class BasketballShot : MonoBehaviour
{
    public Transform basketball;
    public Transform holdPoint;
    public Transform leftHoldPoint;
    public Transform moonTarget;

    public GameObject fireEffect;

    public float flightDuration = 4f;
    public float arcHeight = 2f;
    public float spinSpeed = 540f;

    public UnityEvent onMoonImpact;
    public UnityEvent onHalfwayFlight;

    private bool shooting = false;

    public Transform dribbleFloor;
    public float dribbleDuration = 0.6f;

    private bool dribbling = false;

    void Start()
    {
        if (fireEffect != null)
            fireEffect.SetActive(false);
    }

    public void ReleaseBall()
    {
        if (!shooting)
            StartCoroutine(FlyToMoon());
    }


IEnumerator FlyToMoon()
{
    shooting = true;

    basketball.SetParent(null, true);

    if (fireEffect != null)
        fireEffect.SetActive(true);

    Vector3 start = basketball.position;
    Vector3 end = moonTarget.position;

    float elapsed = 0f;
    bool halfwayTriggered = false;

    while (elapsed < flightDuration)
    {
        elapsed += Time.deltaTime;

        float t = Mathf.Clamp01(
            elapsed / flightDuration
        );

        Vector3 position = Vector3.Lerp(
            start, end, t
        );

        position += Vector3.up *
            (4f * arcHeight * t * (1f - t));

        basketball.position = position;

        basketball.Rotate(
            Vector3.right,
            spinSpeed * Time.deltaTime
        );

        // Launch professor halfway through flight
        if (t >= 0.3f && !halfwayTriggered)
        {
            halfwayTriggered = true;
            onHalfwayFlight?.Invoke();
        }

        yield return null;
    }

    basketball.position = end;

    if (fireEffect != null)
        fireEffect.SetActive(false);

    onMoonImpact?.Invoke();
}


    public void ResetBall()
    {
        StopAllCoroutines();

        // Reset fire effect
        if (fireEffect != null)
            fireEffect.SetActive(false);

        basketball.SetParent(holdPoint, false);
        basketball.localPosition = Vector3.zero;
        basketball.localRotation = Quaternion.identity;

        shooting = false;
        dribbling = false;
    }

    public void DribbleRight()
    {
        if (!dribbling && !shooting)
            StartCoroutine(Dribble(holdPoint));
    }

    public void DribbleLeft()
    {
        if (!dribbling && !shooting)
            StartCoroutine(Dribble(leftHoldPoint));
    }

    IEnumerator Dribble(Transform catchPoint)
    {
        dribbling = true;

        basketball.SetParent(null, true);

        Vector3 start = basketball.position;

        Vector3 bottom = Vector3.Lerp(
            start, catchPoint.position, 0.5f
        );

        bottom.y = dribbleFloor.position.y;

        float elapsed = 0f;

        while (elapsed < dribbleDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / dribbleDuration
            );

            if (t < 0.5f)
            {
                float u = t * 2f;

                basketball.position = Vector3.Lerp(
                    start, bottom, u * u
                );
            }
            else
            {
                float u = (t - 0.5f) * 2f;

                basketball.position = Vector3.Lerp(
                    bottom,
                    catchPoint.position,
                    1f - (1f - u) * (1f - u)
                );
            }

            yield return null;
        }

        basketball.SetParent(catchPoint, true);
        basketball.localPosition = Vector3.zero;

        dribbling = false;
    }
}
