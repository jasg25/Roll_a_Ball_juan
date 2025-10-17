using UnityEngine;

public class Script_movimiento : MonoBehaviour 
{
    public float velocidad = 10;

    private Rigidbody rb;   

    private void Start()
    {
         rb = GetComponent<Rigidbody>();    
    }
    private void FixedUpdate()
    {
        float movimientoHorizontal = Input.GetAxis("Horizontal");
        float movimientoVertical = Input.GetAxis("Vertical");

        Vector3 movimiento = new Vector3(movimientoHorizontal, 0, movimientoVertical);

        rb.AddForce(movimiento * velocidad);
    }








}