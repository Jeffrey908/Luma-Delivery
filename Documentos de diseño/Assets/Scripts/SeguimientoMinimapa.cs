
using UnityEngine;

public class SeguimientoMinimapa : MonoBehaviour
{
    [Header("OBJETIVO")]
    public Transform objetivo;

    [Header("ALTURA DE LA CAMARA")]
    public float altura = 40f;

    private void LateUpdate()
    {
        if (objetivo == null)
            return;

        // Seguir a Luma únicamente en los ejes X y Z.
        transform.position = new Vector3(
            objetivo.position.x,
            altura,
            objetivo.position.z
        );

        // Mantener la cámara mirando verticalmente hacia abajo.
        transform.rotation = Quaternion.Euler(90f, 0f, 0f);
    }
}
