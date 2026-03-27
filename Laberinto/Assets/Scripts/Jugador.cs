// ==========================================================
// Archivo: Jugador.cs
// Hereda de Entidad
// Sobrescribe el metodo Mover() -> POLIMORFISMO
// ==========================================================

using UnityEngine;

public class Jugador : Entidad
{
    void Update()
    {
        Vector2 movimiento = Vector2.zero;

        if (Input.GetKey(KeyCode.W))
            movimiento = Vector2.up;

        if (Input.GetKey(KeyCode.S))
            movimiento = Vector2.down;

        if (Input.GetKey(KeyCode.A))
            movimiento = Vector2.left;

        if (Input.GetKey(KeyCode.D))
            movimiento = Vector2.right;

        Mover(movimiento);
    }

    // POLIMORFISMO
    public override void Mover(Vector2 direccion)
    {
        base.Mover(direccion);
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Salida"))
        {
            EventosJuego.DispararVictoria();
        }
    }
}
