public enum EstadoFinalPartida
{
    Ninguno,
    Victoria,
    Derrota
}

public static class ResultadoPartida
{
    public static EstadoFinalPartida estadoFinal = EstadoFinalPartida.Ninguno;
    public static int puntajeFinal = 0;

    public static void GuardarResultado(EstadoFinalPartida estado, int puntaje)
    {
        estadoFinal = estado;
        puntajeFinal = puntaje;
    }

    public static void LimpiarTodo()
    {
        estadoFinal = EstadoFinalPartida.Ninguno;
        puntajeFinal = 0;
    }
}