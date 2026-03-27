// ==========================================================
// Archivo: Enemigo.cs
// Otra clase que hereda de Entidad
// Demuestra reutilización de código
// ==========================================================

using UnityEngine;

public class Enemigo : Entidad
{
    Vector2 direccion = Vector2.left;

    void Update()
    {
        Mover(direccion);
    }

    public override void Mover(Vector2 dir)
    {
        base.Mover(dir);
    }
}
