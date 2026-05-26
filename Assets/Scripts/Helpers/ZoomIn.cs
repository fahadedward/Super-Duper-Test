using System.Collections;
using UnityEngine;

public class ZoomIn : MonoBehaviour
{
    [SerializeField]
    private float speed = 7f;

    [SerializeField]
    private Vector3 startScale;

    [SerializeField]
    private Vector3 endScale;

    [SerializeField]
    private float timer = 2f;

    void OnEnable() 
    {
        transform.localScale = startScale;
        StartCoroutine(StartAnimation());
    }

    // Starting our animation from start scale
    private IEnumerator StartAnimation() 
    {
        yield return StartCoroutine(AnimateScale(startScale, endScale));

        yield return new WaitForSeconds(timer);

        yield return StartCoroutine(AnimateScale(endScale, startScale));
        gameObject.SetActive(false);
    }

    // Animating while our scale doesn't = the end scale
    private IEnumerator AnimateScale(Vector3 start, Vector3 end)
    {
        transform.localScale = start;
        while (transform.localScale != end)
        {
            transform.localScale = Vector3.MoveTowards(transform.localScale, end, speed * Time.deltaTime);
            yield return null;
        }
    }
}
