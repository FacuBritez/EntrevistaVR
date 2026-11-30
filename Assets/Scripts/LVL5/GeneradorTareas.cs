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

    private GameObject hojaActual;
    private int tareasRestantesPorGenerar;
    private bool oleadaActiva;

    public void IniciarOleada(int cantidadTareas)
    {
        tareasRestantesPorGenerar = cantidadTareas;
        oleadaActiva = true;
        hojaActual = null;
        ActualizarTextoRestantes();
    }

    private void Update()
    {
        if (!oleadaActiva) return;
        if (tareasRestantesPorGenerar <= 0) return;
        if (hojaActual != null) return;
        GenerarTarea();
    }

    private void GenerarTarea()
    {
        if (prefabHojaTarea == null || puntoSpawn == null) return;
        if (tareasDisponibles == null || tareasDisponibles.Length == 0) return;

        hojaActual = Instantiate(prefabHojaTarea, puntoSpawn.position, puntoSpawn.rotation);

        HojaTarea hoja = hojaActual.GetComponent<HojaTarea>();
        if (hoja == null)
        {
            Debug.LogWarning("El prefab no tiene componente HojaTarea.");
            Destroy(hojaActual);
            hojaActual = null;
            return;
        }

        TareaDisponible tarea = tareasDisponibles[Random.Range(0, tareasDisponibles.Length)];

        hoja.nombreTarea  = tarea.nombre;
        hoja.rolRequerido = tarea.rol;
        hoja.duracionBase = Random.Range(duracionMin, duracionMax);

        // Cargar sprite desde Resources/Tareas/{nombreArchivo}
        Sprite sprite = Resources.Load<Sprite>($"Tareas/{tarea.nombreArchivo}");
        hoja.ActualizarImagen(sprite);

        tareasRestantesPorGenerar--;
        ActualizarTextoRestantes();

        Debug.Log($"🆕 Nueva tarea: {hoja.nombreTarea} | Rol: {hoja.rolRequerido} | Duración: {hoja.duracionBase:F1}s");
    }

    private void ActualizarTextoRestantes()
    {
        if (textoTareasRestantes != null)
            textoTareasRestantes.text = $"Tareas Restantes: {tareasRestantesPorGenerar}";
    }
}
