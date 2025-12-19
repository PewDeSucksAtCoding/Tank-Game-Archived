using UnityEngine;

public class Movement : MonoBehaviour
{
    public float movementSpeed;
    public float turningSpeed;
    public float turretTurningSpeed;

    public float reloadTime;
    private float cooldownTime;

    public Transform turret;
    public Transform muzzle;
    public GameObject projectile;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (cooldownTime <= 0)
        {
           if(Input.GetButtonDown("Fire1"))
           {
                Debug.Log("Toimiiko? :D");
                cooldownTime = reloadTime;
                //Luodaan ammus
                GameObject bullet = Instantiate(projectile, muzzle.position, muzzle.rotation);
                bullet.GetComponent<Projectile>().shooterTag = tag;
            }
        }
        else
        {
            cooldownTime -= Time.deltaTime;
        }
    }
        
        
        
    void FixedUpdate()
    {
        //Eteenp‰in liike
        float inputVertical = Input.GetAxis("Vertical");

        if (inputVertical != 0f) {
            Vector3 movement = movementSpeed * inputVertical * transform.forward;
            GetComponent<Rigidbody>().linearVelocity = movement;
        }

        //K‰‰ntyminen
        float inputHorizontal = Input.GetAxis("Horizontal");

        if (inputHorizontal != 0f)
        {
            Vector3 turning = turningSpeed * inputHorizontal * Vector3.up;
            GetComponent<Rigidbody>().angularVelocity = turning;
        }

        //Tornin k‰‰ntyminen
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 100))
        {
            Vector3 targetDirection = hit.point - turret.position;
            targetDirection.y = 0f;
            Vector3 turningDirection = Vector3.RotateTowards(turret.forward, targetDirection, 
                turretTurningSpeed * Time.deltaTime, 0f);
            turret.rotation = Quaternion.LookRotation(turningDirection);
        }




    }
}
