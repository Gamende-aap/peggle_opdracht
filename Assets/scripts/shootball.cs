using UnityEngine;
using UnityEngine.InputSystem; // ← nieuw

public class shootball : MonoBehaviour
{
public float ShootForce = 500f;

// In welke richting de bal duwt krijgt (0,1,0 = omhoog)
public Vector3 Direction = new Vector3(0f,1f,0f);

private Rigidbody2D rb;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
         if(Input.GetKeyDown(KeyCode.A))
    {
        // Geeft een kracht in de opgegeven richting * sterkte
        rb.AddForce(Direction * ShootForce);
    }
    }
}