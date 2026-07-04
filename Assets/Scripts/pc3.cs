using UnityEngine;

public class MoverObjeto : MonoBehaviour
{
    public float velocidadMovimiento = 5f;
    public float velocidadRotacion = 100f;

    void Update()
    {
        // Movimiento
        float movimientoX = 0f;
        float movimientoY = 0f;

        if (Input.GetKey(KeyCode.LeftArrow))
            movimientoX = -1f;

        if (Input.GetKey(KeyCode.RightArrow))
            movimientoX = 1f;

        if (Input.GetKey(KeyCode.UpArrow))
            movimientoY = 1f;

        if (Input.GetKey(KeyCode.DownArrow))
            movimientoY = -1f;

        Vector3 movimiento = new Vector3(movimientoX, movimientoY, 0f).normalized;
        transform.Translate(movimiento * velocidadMovimiento * Time.deltaTime, Space.World);

        // Rotación
        if (Input.GetKey(KeyCode.Q))
            transform.Rotate(0f, 0f, velocidadRotacion * Time.deltaTime);

        if (Input.GetKey(KeyCode.E))
            transform.Rotate(0f, 0f, -velocidadRotacion * Time.deltaTime);
    }
}