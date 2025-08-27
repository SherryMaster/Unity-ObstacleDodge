using UnityEngine;

public class ProjectileTrigger : MonoBehaviour
{
    [SerializeField] GameObject obj1;
    [SerializeField] GameObject obj2;
    [SerializeField] GameObject obj3;
    [SerializeField] GameObject obj4;
    [SerializeField] GameObject obj5;

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            if (obj1)
            {
                obj1.SetActive(true);
            }
            if (obj2)
            {
                obj2.SetActive(true);
            }
            if (obj3)
            {
                obj3.SetActive(true);
            }
            if (obj4)
            {
                obj4.SetActive(true);
            }
            if (obj5)
            {
                obj5.SetActive(true);
            }
        }
    }
}
