using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class HojaTarea : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private SpriteRenderer imagenHoja;

    public string nombreTarea = "Tarea física";
    public RolTarea rolRequerido = RolTarea.Programador;
    public float duracionBase = 5f;
    public bool EsTutorial = false; // para distinguir si es la tarea tutorial

    [Header("Sonidos")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip sonidoSalida;

    private XRGrabInteractable grab;
    private JugadorAsignadorTareas jugador;

    private Vector3 escalaOriginal;
    private Coroutine rutinaAparicion;
    private Coroutine rutinaDesintegracion;
    private Coroutine rutinaVolver;
    private Vector3 posicionBase;

    // Colliders de todas las hojas, para que no colisionen entre sí.
    private static List<Collider> colisionadoresHojas = new List<Collider>();

    void Awake()
    {
        // IMPORTANTE: se captura acá (Awake corre apenas se instancia),
        // no en Start, porque GeneradorTareas llama a la animación en el mismo
        // frame y Start todavía no corrió (dejaba la escala en 0 = invisible).
        escalaOriginal = transform.localScale;

        IgnorarColisionesEntreHojas();
    }

    /// <summary>
    /// Evita que las hojas colisionen entre sí (solo entre hojas); así al aparecer
    /// apiladas y mover una, no se empujan entre ellas ni traspasan el escenario.
    /// </summary>
    private void IgnorarColisionesEntreHojas()
    {
        Collider miCollider = GetComponent<Collider>();
        if (miCollider == null) return;

        foreach (var otro in colisionadoresHojas)
        {
            if (otro != null)
                Physics.IgnoreCollision(miCollider, otro, true);
        }
        colisionadoresHojas.Add(miCollider);
    }

    void Start()
    {
        grab = GetComponent<XRGrabInteractable>();
        grab.selectEntered.AddListener(OnGrab);
        grab.selectExited.AddListener(OnRelease);

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (sonidoSalida != null && audioSource != null)
            audioSource.PlayOneShot(sonidoSalida);
    }

    /// <summary>
    /// Animación de "squash": la hoja sale del fax, se hace grande, luego muy
    /// pequeña (casi desaparece) y termina asentándose en "destino" (el plano).
    /// </summary>
    public void IniciarAnimacionAparicion(Vector3 destino)
    {
        // Guardar la posición base a la que debe volver si se suelta sin asignar.
        posicionBase = destino;

        if (rutinaAparicion != null) StopCoroutine(rutinaAparicion);
        rutinaAparicion = StartCoroutine(AnimacionAparicion(destino));
    }

    /// <summary>
    /// Vuelve a la posición donde quedó después de spawnear (la base de acumulación).
    /// Se llama al soltar la hoja sin asignarla.
    /// </summary>
    public void VolverAPosicion()
    {
        if (rutinaVolver != null) StopCoroutine(rutinaVolver);
        rutinaVolver = StartCoroutine(AnimacionVolver());
    }

    private IEnumerator AnimacionVolver()
    {
        // Deshabilitar el agarre mientras vuelve.
        if (grab != null) grab.enabled = false;

        // Congelar la física para que no siga girando/volando por el "throw" del grab.
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        float duracion = 0.5f;
        float t = 0f;
        Vector3 posInicio = transform.position;
        Quaternion rotInicio = transform.rotation;
        Quaternion rotFinal = Quaternion.Euler(90f, 0f, 0f);

        while (t < 1f)
        {
            t += Time.deltaTime / duracion;
            float u = Mathf.Clamp01(t);
            transform.position = Vector3.Lerp(posInicio, posicionBase, u);
            transform.rotation = Quaternion.Slerp(rotInicio, rotFinal, u);
            yield return null;
        }

        transform.position = posicionBase;
        transform.rotation = rotFinal;
        transform.localScale = escalaOriginal;

        // Devolver la física a la normalidad.
        if (rb != null)
            rb.isKinematic = false;

        if (grab != null) grab.enabled = true;
        rutinaVolver = null;
    }

    private IEnumerator AnimacionAparicion(Vector3 destino)
    {
        Vector3 origen = transform.position;
        Quaternion rotacionInicial = transform.rotation;
        // La hoja termina "acostada" (paralela a la mesa): girada 90° en X.
        Quaternion rotacionFinal = Quaternion.Euler(90f, 0f, 0f);
        float duracion = 1.3f;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / duracion;
            float u = Mathf.Clamp01(t);

            // Movimiento: del fax al plano, con un pequeño arco al salir.
            Vector3 pos = Vector3.Lerp(origen, destino, u);
            pos.y += Mathf.Sin(u * Mathf.PI) * 0.25f;
            transform.position = pos;

            // Rotación: de la inclinación del fax a quedar acostada.
            transform.rotation = Quaternion.Slerp(rotacionInicial, rotacionFinal, u);

            // Squash: grande -> muy pequeña -> normal.
            transform.localScale = escalaOriginal * FactorSquash(u);

            yield return null;
        }

        transform.position = destino;
        transform.rotation = rotacionFinal;
        transform.localScale = escalaOriginal;
        rutinaAparicion = null;
    }

    /// <summary>
    /// Curva de squash: crece a 1.6, baja a 0.1 (casi desaparece) y vuelve a 1.
    /// </summary>
    private float FactorSquash(float u)
    {
        if (u < 0.4f)
            return Mathf.Lerp(1f, 1.6f, u / 0.4f);
        if (u < 0.75f)
            return Mathf.Lerp(1.6f, 0.1f, (u - 0.4f) / 0.35f);
        return Mathf.Lerp(0.1f, 1f, (u - 0.75f) / 0.25f);
    }

    /// <summary>
    /// En vez de desaparecer de golpe, la hoja se "desintegra" en el lugar:
    /// se encoge y se desvanece, y recién al final se destruye.
    /// </summary>
    public void Desintegrar()
    {
        if (grab != null)
            grab.enabled = false;

        if (rutinaDesintegracion != null) StopCoroutine(rutinaDesintegracion);
        rutinaDesintegracion = StartCoroutine(AnimacionDesintegracion());
    }

    private IEnumerator AnimacionDesintegracion()
    {
        float duracion = 0.6f;
        float t = 0f;
        Vector3 escalaInicial = transform.localScale;

        var sprites = GetComponentsInChildren<SpriteRenderer>();

        while (t < 1f)
        {
            t += Time.deltaTime / duracion;
            float u = Mathf.Clamp01(t);

            // Se encoge.
            transform.localScale = escalaInicial * (1f - u * 0.85f);

            // Se desvanece.
            float alpha = 1f - u;
            foreach (var s in sprites)
            {
                Color c = s.color;
                c.a = alpha;
                s.color = c;
            }

            yield return null;
        }

        Destroy(gameObject);
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        // Cortar la animación si todavía se estaba moviendo (evita forcejeos).
        if (rutinaAparicion != null)
        {
            StopCoroutine(rutinaAparicion);
            rutinaAparicion = null;
        }
        transform.localScale = escalaOriginal;

        jugador = args.interactorObject.transform.GetComponentInParent<JugadorAsignadorTareas>();
        if (jugador != null)
            jugador.AgarrarTarea(grab, args.interactorObject.transform);

        // Notificar al OleadasManager si es la tarea tutorial
        if (EsTutorial && OleadasManager.Instancia != null)
            OleadasManager.Instancia.AgarrarTareaTutorial();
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
        if (jugador != null)
            jugador.SoltarTarea();

        jugador = null;
    }

    void Update()
    {
        // Seguridad: si cae fuera de la oficina o bajo el piso, se reintegra.
        if (transform.position.y < -2f)
        {
            GeneradorTareas gen = FindObjectOfType<GeneradorTareas>();
            if (gen != null) gen.ReintentarTarea();
            Destroy(gameObject);
        }
    }
}
