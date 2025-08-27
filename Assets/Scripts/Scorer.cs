using UnityEngine;

public class Scorer : MonoBehaviour
{
    int times = 0;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag != "Hit")
        {
            times++;
            Debug.Log("You Bumped this many times: " + times);
        }
    }
}
