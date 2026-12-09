using UnityEngine;
using System.Collections;

public class LawnMover : MonoBehaviour
{
    [SerializeField]
    private string tagToCheck = "Zombie";
    [SerializeField]
    private float moveSpeed = 5f;
    private bool isRunning = false;
    private void Update()
    {
        if (isRunning)
        {
            transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(tagToCheck))
        {
            if (other.TryGetComponent<Health>(out Health health))
            {
                health.Die();
                isRunning = true;
            }
        }
    }

}
