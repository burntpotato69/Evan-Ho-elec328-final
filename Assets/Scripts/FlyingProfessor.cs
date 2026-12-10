
using UnityEngine;
using System.Collections;

public class FlyingProfessor : MonoBehaviour
{
    public GameObject professor;
    public Transform startPoint;
    public Transform endPoint;

    public float flightDuration = 4f;
    public float arcHeight = 0.5f;
    public float spinSpeed = 90f;

    void Start()
    {
        professor.SetActive(false);
    }

    public void Launch()
    {
        StopAllCoroutines();
        StartCoroutine(Fly());
    }

    IEnumerator Fly()
    {
        professor.transform.position = startPoint.position;
        professor.transform.rotation = startPoint.rotation;
        professor.SetActive(true);

        float elapsed = 0f;

        while (elapsed < flightDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / flightDuration
            );

            Vector3 position = Vector3.Lerp(
                startPoint.position,
                endPoint.position,
                t
            );

            // Curved flight path
            position += Vector3.up *
                (4f * arcHeight * t * (1f - t));

            professor.transform.position = position;

            // Spin like a flying head
            professor.transform.Rotate(
                Vector3.forward,
                spinSpeed * Time.deltaTime,
                Space.Self
            );

            yield return null;
        }

        professor.SetActive(false);
    }
}
