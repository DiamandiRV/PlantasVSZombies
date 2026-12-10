using UnityEngine;
using System.Collections;

public class DanceZombie : Zombie
{
    [SerializeField]
    private float laneDistance;
    [SerializeField]
    private float changeLaneSpeed = 2f;
    [SerializeField]
    private string spinAnimationName = "Spin";
    private float distanceToMove;
    public void ChangeLane()
    {
        StopAllCoroutines();
        currentTarget = null;
        if (currentLane == 0)
        {
            MoveDown();
        }
        else if (currentLane == 4)
        {
            MoveUp();
        }
        else
        {
            if (Random.value > 0.5f)
                MoveUp();
            else
                MoveDown();
        }
        StartCoroutine(MoveToLane(distanceToMove));
    }
    private void MoveUp()
    {
        currentLane--;
        distanceToMove = laneDistance;
    }
    private void MoveDown()
    {
        currentLane++;
        distanceToMove = -laneDistance;
    }
    private IEnumerator MoveToLane(float positionToMove)
    {
        characterCollider.enabled = false;
        ActiveTargetDetection(false);
        StartCoroutine(PlayMovingAction(spinAnimationName));
        Vector3 currentPosition = transform.position;
        Vector3 finalPosition = transform.position + new Vector3(0, 0, positionToMove);
        while (currentPosition.z != finalPosition.z)
        {
            currentPosition = Vector3.MoveTowards(currentPosition, finalPosition, changeLaneSpeed * Time.deltaTime);
            transform.position = currentPosition;
            yield return null;
        }
        canAttack = true;
        characterCollider.enabled = true;
        ActiveTargetDetection(true);
    }
}
