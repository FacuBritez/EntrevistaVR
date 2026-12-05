using UnityEngine;
using TMPro;

[System.Serializable]
public class TareaDisponible
{
    public string nombre;
    public RolTarea rol;
    public string nombreArchivo; // nombre del PNG en Resources/Tareas/ (sin extensión)
}

public class GeneradorTareas : MonoBehaviour
{
    [Header("Prefab y Spawn")]
    [SerializeField] private GameObject prefabHojaTarea;
    [SerializeField] private Transform puntoSpawn;
    [SerializeField] private TMP_Text textoTareasRestantes;

    [Header("Plano de acumulación")]
    [Tooltip("Plano 'AcaAparecenTareas' donde se van apilando las tareas que nadie agarró.")]
    [SerializeField] private Transform planoAparicion;

    [Header("Temporización")]
    [Tooltip("Segundos entre cada tarea que sale automáticamente del fax.")]
    [SerializeField] private float intervaloSpawn = 1f;

    [Header("Configuración de tareas")]
    [SerializeField]
    private TareaDisponible[] tareasDisponibles =
    {
        // =========================
        // PROGRAMADOR
        // =========================
        new TareaDisponible { nombre = "Corregir errores",   rol = RolTarea.Programador, nombreArchivo = "P_Corregir errores" },
        new TareaDisponible { nombre = "Crear script",       rol = RolTarea.Programador, nombreArchivo = "P_Crear script" },
        new TareaDisponible { nombre = "Escribir shaders",   rol = RolTarea.Programador, nombreArchivo = "P_Escribir shaders" },
        new TareaDisponible { nombre = "Instalar funcion",   rol = RolTarea.Programador, nombreArchivo = "P_Instalar funcion" },
        new TareaDisponible { nombre = "Integrar sistema",   rol = RolTarea.Programador, nombreArchivo = "P_Integrar sistema" },
        new TareaDisponible { nombre = "Optimizar codigo",   rol = RolTarea.Programador, nombreArchivo = "P_Optimizar codigo" },
        new TareaDisponible { nombre = "Reportar bug",       rol = RolTarea.Programador, nombreArchivo = "P_Reportar bug" },
        new TareaDisponible { nombre = "Resolver crash",     rol = RolTarea.Programador, nombreArchivo = "P_Resolver crash" },

        // =========================
        // DISEÑO / ARTISTA
        // =========================
        new TareaDisponible { nombre = "Ajustar colores",    rol = RolTarea.Artista, nombreArchivo = "D_Ajustar colores" },
        new TareaDisponible { nombre = "Crear bocetos",      rol = RolTarea.Artista, nombreArchivo = "D_Crear bocetos" },
        new TareaDisponible { nombre = "Crear icono",        rol = RolTarea.Artista, nombreArchivo = "D_Crear icono" },
        new TareaDisponible { nombre = "Disenar menu",       rol = RolTarea.Artista, nombreArchivo = "D_Disenar menu" },
        new TareaDisponible { nombre = "Editar fotos",       rol = RolTarea.Artista, nombreArchivo = "D_Editar fotos" },
        new TareaDisponible { nombre = "Elegir fuentes",     rol = RolTarea.Artista, nombreArchivo = "D_Elegir fuentes" },
        new TareaDisponible { nombre = "Hacer mockup",       rol = RolTarea.Artista, nombreArchivo = "D_Hacer mockup" },
        new TareaDisponible { nombre = "Mejorar interfaz",   rol = RolTarea.Artista, nombreArchivo = "D_Mejorar interfaz" },

        // =========================
        // MUSICO
        // =========================
        new TareaDisponible { nombre = "Afinar voces",           rol = RolTarea.Musico, nombreArchivo = "M_Afinar voces" },
        new TareaDisponible { nombre = "Ajustar volumen",        rol = RolTarea.Musico, nombreArchivo = "M_Ajustar volumen" },
        new TareaDisponible { nombre = "Componer musica",        rol = RolTarea.Musico, nombreArchivo = "M_Componer musica" },
        new TareaDisponible { nombre = "Crear efectos de sonido",rol = RolTarea.Musico, nombreArchivo = "M_Crear efectos de sonido" },
        new TareaDisponible { nombre = "Crear melodias",         rol = RolTarea.Musico, nombreArchivo = "M_Crear melodias" },
        new TareaDisponible { nombre = "Crear pistas",           rol = RolTarea.Musico, nombreArchivo = "M_Crear pistas" },
        new TareaDisponible { nombre = "Editar audio",           rol = RolTarea.Musico, nombreArchivo = "M_Editar audio" },
        new TareaDisponible { nombre = "Grabar sonido",          rol = RolTarea.Musico, nombreArchivo = "M_Grabar sonido" },

        // =========================
        // MARKETING
        // =========================
        new TareaDisponible { nombre = "Analizar metricas",  rol = RolTarea.Marketing, nombreArchivo = "MK_Analizar metricas" },
        new TareaDisponible { nombre = "Analizar redes",     rol = RolTarea.Marketing, nombreArchivo = "MK_Analizar redes" },
        new TareaDisponible { nombre = "Crear campana",      rol = RolTarea.Marketing, nombreArchivo = "MK_Crear campana" },
        new TareaDisponible { nombre = "Crear contenido",    rol = RolTarea.Marketing, nombreArchivo = "MK_Crear contenido" },
        new TareaDisponible { nombre = "Disenar anuncio",    rol = RolTarea.Marketing, nombreArchivo = "MK_Disenar anuncio" },
        new TareaDisponible { nombre = "Estudiar marcas",    rol = RolTarea.Marketing, nombreArchivo = "MK_Estudiar marcas" },
        new TareaDisponible { nombre = "Planear evento",     rol = RolTarea.Marketing, nombreArchivo = "MK_Planear evento" },
        new TareaDisponible { nombre = "Publicar post",      rol = RolTarea.Marketing, nombreArchivo = "MK_Publicar post" },

        // =========================
        // CONTABLE
        // =========================
        new TareaDisponible { nombre = "Calcular costos",    rol = RolTarea.Contable, nombreArchivo = "C_Calcular costos" },
        new TareaDisponible { nombre = "Calcular impuestos", rol = RolTarea.Contable, nombreArchivo = "C_Calcular impuestos" },
        new TareaDisponible { nombre = "Hacer una factura",  rol = RolTarea.Contable, nombreArchivo = "C_Hacer una factura" },
        new TareaDisponible { nombre = "Organizar facturas", rol = RolTarea.Contable, nombreArchivo = "C_Organizar facturas" },
        new TareaDisponible { nombre = "Preparar informes",  rol = RolTarea.Contable, nombreArchivo = "C_Preparar informes" },
        new TareaDisponible { nombre = "Registrar pagos",    rol = RolTarea.Contable, nombreArchivo = "C_Registrar pagos" },
        new TareaDisponible { nombre = "Revisar cuentas",    rol = RolTarea.Contable, nombreArchivo = "C_Revisar cuentas" },
        new TareaDisponible { nombre = "Revisar gastos",     rol = RolTarea.Contable, nombreArchivo = "C_Revisar gastos" },
    };

    [SerializeField] private float duracionMin = 4f;
    [SerializeField] private float duracionMax = 10f;

    private int tareasRestantesPorGenerar;
    private bool oleadaActiva;

    private float temporizadorSpawn;
    private int contadorPlano; // cuántas tareas hay apiladas en el plano (para escalonarlas)

    public void IniciarOleada(int cantidadTareas)
    {
        tareasRestantesPorGenerar = cantidadTareas;
        oleadaActiva = true;

        temporizadorSpawn = 0f; // la primera sale en seguida
        contadorPlano = 0;

        // Mostrar el plano donde se apilan las tareas (está oculto en la escena).
        if (planoAparicion != null)
            planoAparicion.gameObject.SetActive(true);

        ActualizarTextoRestantes();
    }

    private void Update()
    {
        if (!oleadaActiva)
            return;

        if (tareasRestantesPorGenerar <= 0)
            return;

        // Las tareas salen solas cada "intervaloSpawn" segundos,
        // SIN esperar a que el jugador agarre la anterior.
        temporizadorSpawn -= Time.deltaTime;
        if (temporizadorSpawn <= 0f)
        {
            temporizadorSpawn = intervaloSpawn;
            GenerarTarea();
        }
    }

    private void GenerarTarea()
    {
        if (prefabHojaTarea == null || puntoSpawn == null)
            return;

        if (tareasDisponibles == null || tareasDisponibles.Length == 0)
            return;

        GameObject hojaGO = Instantiate(
            prefabHojaTarea,
            puntoSpawn.position,
            puntoSpawn.rotation
        );

        HojaTarea hoja = hojaGO.GetComponent<HojaTarea>();

        if (hoja == null)
        {
            Debug.LogWarning("El prefab no tiene componente HojaTarea.");
            Destroy(hojaGO);
            return;
        }

        TareaDisponible tarea = tareasDisponibles[Random.Range(0, tareasDisponibles.Length)];

        hoja.nombreTarea  = tarea.nombre;
        hoja.rolRequerido = tarea.rol;
        hoja.duracionBase = Random.Range(duracionMin, duracionMax);

        // Cargar sprite desde Resources/Tareas/{nombreArchivo}
        Sprite sprite = Resources.Load<Sprite>($"Tareas/{tarea.nombreArchivo}");
        hoja.ActualizarImagen(sprite);

        // Animación "squash" desde el fax hasta el plano, donde se acumulan.
        hoja.IniciarAnimacionAparicion(CalcularDestinoAcumulacion());

        tareasRestantesPorGenerar--;

        ActualizarTextoRestantes();

        Debug.Log(
            $"🆕 Nueva tarea: {hoja.nombreTarea} | " +
            $"Rol requerido: {hoja.rolRequerido} | " +
            $"Duración: {hoja.duracionBase:F1}s"
        );
    }

    /// <summary>
    /// Calcula la posición de aterrizaje de una nueva tarea sobre el plano,
    /// apilándola (un poquito más arriba) y con una pequeña dispersión lateral.
    /// </summary>
    private Vector3 CalcularDestinoAcumulacion()
    {
        if (planoAparicion == null)
            return puntoSpawn.position;

        Vector3 destino = planoAparicion.position;
        destino.x += Random.Range(-0.12f, 0.12f);
        destino.z += Random.Range(-0.12f, 0.12f);
        destino.y += contadorPlano * 0.002f; // escalón de pila (hojas finas)

        contadorPlano++;
        return destino;
    }

    private void ActualizarTextoRestantes()
    {
        if (textoTareasRestantes != null)
        {
            textoTareasRestantes.text =
                $"Tareas Restantes: {tareasRestantesPorGenerar}";
        }
    }

    /// <summary>
    /// Llamado cuando una tarea se cae o se descarta sin asignar, permitiendo que la máquina vuelva a imprimirla sin perder el cupo.
    /// </summary>
    public void ReintentarTarea()
    {
        tareasRestantesPorGenerar++;
        ActualizarTextoRestantes();
        Debug.Log("🔄 Tarea reintegrada a la cola de la entrega.");
    }
}
