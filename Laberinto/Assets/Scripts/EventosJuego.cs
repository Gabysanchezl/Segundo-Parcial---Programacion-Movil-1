// ==========================================================
// Archivo: EventosJuego.cs
// Maneja eventos globales del juego
// Demuestra Delegados y Eventos
// ==========================================================

using System;

public static class EventosJuego
{
    public static event Action OnVictoria;

    public static void DispararVictoria()
    {
        OnVictoria?.Invoke();
    }
}
