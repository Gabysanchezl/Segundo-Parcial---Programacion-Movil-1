// ==========================================================
// Archivo: Entidad.cs
// Clase base para todos los objetos del juego
// Demuestra HERENCIA y POLIMORFISMO
// ==========================================================

using UnityEngine;

public class Entidad : MonoBehaviour
{
    public float velocidad = 5f;

    // Metodo virtual que puede ser sobrescrito
    public virtual void Mover(Vector2 direccion)
    {
        transform.Translate(direccion * velocidad * Time.deltaTime);
    }
}
