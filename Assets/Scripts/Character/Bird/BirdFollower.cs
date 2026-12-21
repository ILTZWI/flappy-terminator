 using UnityEngine;

public class BirdFollower : MonoBehaviour
{
    [SerializeField] Bird _bird;
    [SerializeField] float _xOffset;

    private void Update()
    {
        FollowBird();
    }

    private void FollowBird()
    {
        Vector3 position = transform.position;
        position.x = _bird.transform.position.x + _xOffset;
        transform.position = position;
    }
}
