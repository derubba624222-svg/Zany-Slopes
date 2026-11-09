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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerControls = skier.GetComponent<Controls>();
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {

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
        }
    }
}