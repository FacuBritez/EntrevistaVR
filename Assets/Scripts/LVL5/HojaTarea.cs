using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class HojaTarea : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private SpriteRenderer imagenHoja;

    public string nombreTarea = "Tarea física";
    public RolTarea rolRequerido = RolTarea.Programador;
    public float duracionBase = 5f;

    [SerializeField] private float alturaMaxima = 0.9f;

    [Header("Sonidos")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip sonidoSalida;

    private float velocidadSubida;
    private bool salio = false;
    private XRGrabInteractable grab;
    private JugadorAsignadorTareas jugador;

    void Start()
    {
        grab = GetComponent<XRGrabInteractable>();
        grab.selectEntered.AddListener(OnGrab);
        grab.selectExited.AddListener(OnRelease);

        if (sonidoSalida != null)
        {
            velocidadSubida = alturaMaxima / sonidoSalida.length;
            audioSource.PlayOneShot(sonidoSalida);
        }
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        jugador = args.interactorObject.transform.GetComponentInParent<JugadorAsignadorTareas>();
        if (jugador != null) jugador.AgarrarTarea(grab, args.interactorObject.transform);
    }

    public void ActualizarImagen(Sprite sprite)
    {
        if (imagenHoja != null && sprite != null)
            imagenHoja.sprite = sprite;
        else if (sprite == null)
            Debug.LogWarning($"[HojaTarea] No se encontró el sprite para la tarea: {nombreTarea}");
    }

    void OnRelease(SelectExitEventArgs args)
    {
        if (jugador != null) jugador.SoltarTarea();
        jugador = null;
    }

    void Update()
    {
        if (!salio)
        {
            transform.position += Vector3.up * Time.deltaTime * velocidadSubida;
            if (transform.position.y >= alturaMaxima)
            {
                salio = true;
            }
        }
    }
}
