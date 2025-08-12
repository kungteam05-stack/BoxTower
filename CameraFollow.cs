using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Vector3 targetPos;
    private float smooth = 1f;
    private float yOffset = 3f; // ความสูงที่กล้องจะขยับขึ้นต่อครั้ง

    void Start()
    {
        targetPos = transform.position;
    }

    void Update()
    {
        transform.position = Vector3.Lerp(transform.position, targetPos, smooth * Time.deltaTime);
    }

    public void MoveCameraUp()
    {
        targetPos = new Vector3(transform.position.x, targetPos.y + yOffset, transform.position.z);
    }
}
