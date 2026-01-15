using Unity.VisualScripting;
using UnityEngine;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D myRigidBody;
    public float flapstrength;
    public logicscript logic;
    public bool birdisalive = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("logic").GetComponent<logicscript>();
        logic.Gamestart();
    }
    
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) == true)
        {
            logic.GamestartScene.SetActive(false);
        }

        if (myRigidBody.position.y< -15)
        {
            logic.Gameover();
            birdisalive |= false;
        }
        if (Input.GetKeyDown(KeyCode.Space) == true && birdisalive)
        {
            myRigidBody.linearVelocity = Vector2.up * flapstrength;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        logic.Gameover();
        birdisalive = false;
    }
    
}
