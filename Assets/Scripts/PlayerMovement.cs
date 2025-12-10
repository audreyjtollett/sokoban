using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

// I am following this tutorial for the bare bones game
// https://www.youtube.com/watch?v=fArhFraU1vQ
public class PlayerMovement : MonoBehaviour
{
    private GameObject[] Obstacles;
    private GameObject[] Boxes;
    private bool ReadyToMove;
    public float moveDuration = 0.15f;  // speed of tile movement
    private bool isMoving = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Obstacles = GameObject.FindGameObjectsWithTag("Wall");
        Boxes = GameObject.FindGameObjectsWithTag("Box");
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 moveInput = Vector2.zero;
        // Used ChatGPT to adjust inputs to avoid moving too fast when holding a key down
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            moveInput = Vector2.up;

        if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
            moveInput = Vector2.down;

        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
            moveInput = Vector2.left;

        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            moveInput = Vector2.right;

        if (moveInput != Vector2.zero)
            Move(moveInput);

        //restart level button
        if (Input.GetKeyDown(KeyCode.R))
        {
            RestartLevel();
        }
    }

    public bool Move(Vector2 direction)
    {
        if (isMoving) return false;

        // snap to cardinal directions
        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
            direction = new Vector2(Mathf.Sign(direction.x), 0);
        else
            direction = new Vector2(0, Mathf.Sign(direction.y));

        if (Blocked(transform.position, direction)) return false;

        StartCoroutine(MoveSmooth(direction));
        return true;
    }

    private IEnumerator MoveSmooth(Vector2 direction)
    {
        isMoving = true;

        Vector3 start = transform.position;
        Vector3 end = start + (Vector3)direction;

        float t = 0f;
        while (t < moveDuration)
        {
            t += Time.deltaTime;
            float p = t / moveDuration;
            transform.position = Vector3.Lerp(start, end, p);
            yield return null;
        }

        transform.position = end; // snap to grid
        isMoving = false;
    }


    public bool Blocked(Vector3 position, Vector2 direction)
    {
        Vector2 newpos = new Vector2(position.x, position.y) + direction;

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
                Push boxPush = box.GetComponent<Push>();
                if (boxPush && boxPush.Move(direction))
                {
                    return false;
                }
                else
                {
                    return true;
                }
            } 
        }
        return false;
    }
    
    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
}
