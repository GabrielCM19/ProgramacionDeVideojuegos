using UnityEngine;

public class reloj_idle : MonoBehaviour

{
    public float rotationSpeed = 60f;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, rotationSpeed * Time.deltaTime,0);
    }
}
