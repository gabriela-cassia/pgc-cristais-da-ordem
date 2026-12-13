
using UnityEngine;
using UnityEngine.UI; 
using UnityEngine.SceneManagement;

public class alternartelas : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static string ultimaTelaAcessada; 
    public bool eBotaoVoltar = false; 
    public string nomeDaProximaTela;

    void Start()
    {
        if (eBotaoVoltar)
        {
            GetComponent<Button>().onClick.AddListener(VoltarParaAnterior);
        }
        else
        {
            GetComponent<Button>().onClick.AddListener(IrParaNovaTela);
        }
    }

    // Update is called once per frame
    void Update()
    {
    }
    void IrParaNovaTela()
    {
        ultimaTelaAcessada = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(nomeDaProximaTela);
    }
    void VoltarParaAnterior()
    {
        if (string.IsNullOrEmpty(ultimaTelaAcessada))
        {
            ultimaTelaAcessada = "menu-inicial";
        }
        
        SceneManager.LoadScene(ultimaTelaAcessada);
    }
}

