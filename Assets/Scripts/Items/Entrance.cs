using Unity.VisualScripting;
using UnityEngine;

public class Entrance : MonoBehaviour
{
    [SerializeField]
    Transform destination;

    [SerializeField]
    Collider2D confiner;

    [SerializeField]
    Direction direction;

    [SerializeField]
    float moveDistance = 2.0f;

    enum Direction
    {
        Up,
        Down,
        Left,
        Right,
        Teleport,
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            EffectManager.Instance.Play(
                "fade",
                () =>
                {
                    CameraManager.Instance.ChangeScene(destination.position, confiner);
                    MoveToDestination(other.gameObject);
                }
            );
        }
    }

    void MoveToDestination(GameObject player)
    {
        if (direction == Direction.Teleport)
        {
            player.transform.position = destination.position;
            return;
        }
        Vector2 newPos = player.transform.position;
        switch (direction)
        {
            case Direction.Up:
                newPos.y += moveDistance;
                break;
            case Direction.Down:
                newPos.y -= moveDistance;
                break;
            case Direction.Left:
                newPos.x = moveDistance;
                break;
            case Direction.Right:
                newPos.x += moveDistance;
                break;
        }
        player.transform.position = newPos;
    }
}

public enum PlaceType
{
    Scene,
    Area,
}
