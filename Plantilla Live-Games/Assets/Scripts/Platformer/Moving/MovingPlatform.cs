using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public Transform start;
    public Transform end;

    public float speed;

    // Update is called once per frame
    void Update()
    {

        if (end.position.x <= transform.position.x)
        {
            speed = speed * -1;
        } else if (start.position.x >= transform.position.x)
        {
            speed = speed * -1;
        }

        gameObject.transform.position = new Vector3(transform.position.x + speed, transform.position.y, transform.position.z);
    }
}
