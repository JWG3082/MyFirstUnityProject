using UnityEngine;
using System.Collections;

public class NPCMove : MonoBehaviour
{
    private bool isGameOver = false;
    public bool isAnimating = false;
    Vector3 originalPosition;
    
    void Start()
    {
        StartCoroutine(StartMove());
        transform.position = originalPosition;
    }

    IEnumerator StartMove()
    {
        while (!isGameOver)
        {
            if (!isAnimating)
            {
                originalPosition = transform.position;
                yield return null;
            }
            else if (isAnimating)
            {
                transform.Translate(Vector3.up  * 10f * Time.deltaTime);
                yield return new WaitForSeconds(0.5f);
                transform.Translate(Vector3.down * 10f * Time.deltaTime);
                yield return new WaitForSeconds(0.5f);
            } 
        }
    }
}
