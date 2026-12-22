using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class TruchanButton : MonoBehaviour
{
    [SerializeField] public KeyCode keyboardButton;
    [HideInInspector] public float duration;
    float durationTimer;
    public Animator anim;
    public ParticleSystem pressParticle;
    public UnityEvent<TruchanButton> OnButtonDestroyed;
    [SerializeField] public AudioClip buttonDestroyedSound;
    public SpriteRenderer spriteRenderer;
    bool isPressed = false;
    [SerializeField] TextMeshProUGUI letter;

    protected virtual void Awake()
    {
        durationTimer = duration;
        if (anim == null)
            anim = GetComponent<Animator>();
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }

    protected virtual void Update()
    {
        durationTimer += Time.deltaTime;
        spriteRenderer.color = Color.Lerp(Color.white, Color.darkRed, Mathf.InverseLerp(0, duration, durationTimer));
    }

    public void RandomLetter(KeyCode code)
    {
        keyboardButton = code;
        letter.text = keyboardButton.ToString().ToUpper();
    }
    public virtual void OnPressed()
    {
        if (isPressed)
            return;
        isPressed = true;
        anim.SetTrigger("pressDissapear");
        pressParticle.transform.SetParent(null);
        pressParticle.Play();
        Destroy(pressParticle.gameObject, 2.5f);
        Destroy(gameObject, .5f);
        OnButtonDestroyed.Invoke(this);
    }
}
