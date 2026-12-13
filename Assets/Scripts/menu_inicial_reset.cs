using UnityEngine;

public class menu_inicial_reset : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
     void Awake()
    {
        estado_jogo.reiniciar();
    }
}
