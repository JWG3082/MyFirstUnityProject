using UnityEngine;

public class Test : MonoBehaviour
{
    public GameObject target;
    public Color color;
    private SpriteRenderer r;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    { 
        r =  target.GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        r.color = color;
    }
}
