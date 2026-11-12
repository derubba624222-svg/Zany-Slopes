using UnityEngine;

public class YetiCollider : MonoBehaviour
{
    // Variables and Classes
    public Animator animator;
    public float speed = 8f;

    public GameObject skier;
    public Transform skierCamera;
    private Controls playerControls;

    public AudioClip roar;
    private AudioSource audioSource;

    public float aggressiveDistance = 6f;
    private Vector2 direction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerControls = skier.GetComponent<Controls>();
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (skier.transform.position.y < this.transform.position.y + aggressiveDistance)
        {
            direction = new Vector2(1, 0);

            direction.Normalize();

            transform.Translate(direction * speed * Time.deltaTime);

            animator.SetFloat("peed", speed);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject == skier)
        {

            skierCamera.parent = null;

            skier.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);

            skier.transform.position = new Vector2(this.transform.position.x, this.transform.position.y + 1);

            playerControls.inputEnabled = false;

            if (audioSource.isPlaying == false)
            {
                audioSource.PlayOneShot(roar);
            }
            speed = 0;
        }
    }
}