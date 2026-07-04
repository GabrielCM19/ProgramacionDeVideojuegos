using UnityEngine;

public class camera_follow : MonoBehaviour
{
    public Transform target; // el objetivo que seguirá la cámara
    private void LateUpdate()
    {
        transform.position = new Vector3(target.position.x, target.position.y, transform.position.z);
    }
}
