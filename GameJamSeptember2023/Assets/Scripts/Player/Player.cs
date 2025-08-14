using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    private Rigidbody rb = null;
    public float speed = 0;
    public int hp = 0;
    private int maxHP;
    public Vector3 Angles;
    public float sensitivityX;
    public float sensitivityY;
    [SerializeField] private GameObject bulletPrefab = null;
    public Transform shootSpot;
    private bool canInteract = true;
    [SerializeField] private ChangeScene changeScene = null;
    [SerializeField] public PlayerCamera playerCamera;
    public bool ifInDreamWorld = true;
    [SerializeField] AlarmClock alarmClock;
    [SerializeField] Transform targetPoint;

    [SerializeField] private AudioSource realShootSound = null;
    [SerializeField] private AudioSource dreamShootSound = null;

    // Start is called before the first frame update
    void Start()
    {
        rb = this.gameObject.GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        maxHP = hp;

    }

    // Update is called once per frame
    void Update()
    {
        if(this.transform.position.y < -10)
        {
            updateHP(-maxHP);
        }
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");
        Vector3 movement = new Vector3(moveHorizontal, 0.0f, moveVertical);
        //rb.AddForce(movement * speed);
        transform.Translate(movement * Time.deltaTime * speed);
        //Mouse camera for 1st person
        //Vector3 Angles;
        float rotationY = Input.GetAxis("Mouse Y") * sensitivityX;
        float rotationX = Input.GetAxis("Mouse X") * sensitivityY;
        
        if (rotationY > 0)
        {
            Angles = new Vector3(Mathf.MoveTowards(Angles.x, -80, rotationY), Angles.y + rotationX, 0);
        }
        else
        {
            Angles = new Vector3(Mathf.MoveTowards(Angles.x, 80, -rotationY), Angles.y + rotationX, 0);
            transform.localEulerAngles = Angles;
        }
        if (Input.GetMouseButtonDown(0))
        {
            ShootBullet();
         }
    }
    public void updateSpeed(float modifier)
    {
        speed = speed + modifier;
    }
    public void updateHP(int modifier)
    {
        hp = hp + modifier;
        if (hp <= 0)
        {
            if (ifInDreamWorld == false)
            {
                playerCamera.unlockMouse();
                changeScene.SwitchScene("GameOver");
            }
            else
            {
                hp = maxHP;
                ifInDreamWorld = false;
                alarmClock.ChengeWorld();
            }
        }
    }
    private void ShootBullet()
    {
        if (ifInDreamWorld)
        {
            dreamShootSound.Play();
        }
        else
        {
            realShootSound.Play();
        }
        GameObject instance = Instantiate(bulletPrefab, shootSpot);
        instance.transform.parent.DetachChildren();
    }
    public void setCanInteract(bool yesOrNo)
    {
        canInteract = yesOrNo;
    }
    public bool getCanInteract()
    {
        return canInteract;
    }
    public float dyingNumber()
    {
        float fhp = hp;
        float fMaxHP = maxHP;
        float result = (fhp / fMaxHP);
        return result;
    }
    public void updateDmg(int modifier) 
    {
        bulletPrefab.GetComponent<Bullet>().increaseDamage(modifier);
    }
    public void setIfInDreamWorld(bool yesOrNo)
    {
        ifInDreamWorld = yesOrNo;
    }
    public Transform getTargetPoint()
    {
        return targetPoint;
    }

    public void BurgerPlayerHealth(int amount)
    {
        maxHP += amount;
        hp += amount;
    }
}
