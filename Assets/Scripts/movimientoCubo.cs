using UnityEngine;

public class movimientoCubo : MonoBehaviour
{
    public float velocidad = 10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float direccionHorizontal = Input.GetAxisRaw("Horizontal");
        float direccionVertical = Input.GetAxisRaw("Vertical");
        Vector3 direccio = new Vector3(direccionHorizontal, direccionVertical, 0).normalized;

        Vector3 nuevoMovimiento = new Vector3(direccio.x, direccio.y, direccio.z) * velocidad * Time.deltaTime;

        transform.position += nuevoMovimiento;

        
        
    }
}