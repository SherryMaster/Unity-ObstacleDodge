using UnityEngine;

public class ObjectHit : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            GetComponent<MeshRenderer>().material.color = Color.black;
            Debug.Log("Collided with: " + collision.gameObject.name);

            gameObject.tag = "Hit";
        }
    }
}
