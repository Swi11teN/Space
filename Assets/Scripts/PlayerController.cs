using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private float speed = 40f;
    private float horizontal;
    private float vertical;
    public GameManager gm;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        horizontal = Input.GetAxis("Horizontal");
        vertical = Input.GetAxis("Vertical");

        transform.Translate(Vector3.forward * speed * Time.deltaTime);
        transform.Translate(Vector3.right * speed * Time.deltaTime * horizontal);
        transform.Translate(Vector3.up * speed * Time.deltaTime * vertical);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ring"))
        {
            gm.AddRing();
            Destroy(other.gameObject);
        }

        if (other.CompareTag("NextLevel"))
        {
            gm.isNext = true;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Obstacle"))
        {
            gm.isNext = true;
        }
        if (collision.collider.CompareTag("Finish"))
        {
            gm.Victory();
        }
    }
}
