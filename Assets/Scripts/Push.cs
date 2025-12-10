using UnityEngine;
using System.Collections;

public class Push : MonoBehaviour
{
    private GameObject[] Obstacles;
    private GameObject[] Boxes;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Obstacles = GameObject.FindGameObjectsWithTag("Wall");
        Boxes = GameObject.FindGameObjectsWithTag("Box");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public float moveDuration = 0.15f;
    private bool isMoving = false;

    public bool Move(Vector2 direction)
    {
        if (isMoving) return false;

        Vector3 newPos = transform.position + (Vector3)direction;

        // Check if blocked
        if (ObjToBlocked(newPos, direction)) return false;

        StartCoroutine(MoveSmooth(newPos));
        return true;
    }

    private IEnumerator MoveSmooth(Vector3 target)
    {
        isMoving = true;

        Vector3 start = transform.position;
        float t = 0f;

        while (t < moveDuration)
        {
            t += Time.deltaTime;
            float p = t / moveDuration;
            transform.position = Vector3.Lerp(start, target, p);
            yield return null;
        }

        transform.position = target;
        isMoving = false;

        // notify goal manager if you use it
        GetComponent<Box>()?.NotifyMoved();
    }


    public bool ObjToBlocked(Vector3 position, Vector2 direction)
    {
        Vector2 newpos = position; 

        foreach (var wall in Obstacles)
        {
            if ((wall.transform.position.x == newpos.x) && (wall.transform.position.y == newpos.y))
            {
                return true;
            } 
        }
        foreach (var box in Boxes)
        {
            if ((box.transform.position.x == newpos.x) && (box.transform.position.y == newpos.y))
            {
                return true;
            } 
        }
        return false;
    }
}
