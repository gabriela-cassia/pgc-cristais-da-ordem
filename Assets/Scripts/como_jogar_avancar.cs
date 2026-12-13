using System.Collections;
using UnityEngine;

public class como_jogar_avancar : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject telaAtual;
    public GameObject proximaTela;
    public float tempoDeEspera = 5.0f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void IniciarEspera()
    {
        StartCoroutine(AguardarETrocar());
    }

    IEnumerator AguardarETrocar()
    {
        yield return new WaitForSeconds(tempoDeEspera);

        if (telaAtual != null) telaAtual.SetActive(false);
        if (proximaTela != null) proximaTela.SetActive(true);
    }
}
