using System.Collections.Generic;
using TMPro;
using UnityEngine;
public class dicionario_vocabulario : MonoBehaviour
{
    public TMP_InputField texto;
    public TextMeshProUGUI sujeito;    
    public TextMeshProUGUI verbo;
    public TextMeshProUGUI objeto;
    public TextMeshProUGUI artigo_1;
    public TextMeshProUGUI artigo_2;

    public string respostaCompleta;
    private readonly Dictionary<string, string> cartoes = new Dictionary<string, string>
    {
        { "0002184224", "COELHO" },
        { "0002210279", "PEGA" },
        { "0002299900", "CHAVE" },
        { "0002275025", "O" },
        { "0002243486", "A" },
        { "0002200642", "ABRE" },
        { "0002300728", "PORTA" },
        { "0002211091", "LANTERNA" },
        { "0002290500", "CORREDOR" },
        { "0002160025", "ACENDE" },
        { "0002285403", "CACHORRO" },
        { "0002276463", "LEVA" },
        { "0002168915", "GATO" },
        { "0002173749", "CORDA" },
        { "0002310073", "AJUDA" },
        { "0013064825", "CRISTAL" },
        { "0002263352", "ILUMINA" },
        { "0002239358", "RAINHA" }
    };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    void Awake()
    {
        if (texto == null) texto = GetComponent<TMP_InputField>();
        if (texto == null)
        {
            Debug.LogError("Sem TMP_InputField em " + name, this);
            enabled = false;  
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (!texto.isFocused) texto.ActivateInputField();
    }

    public void traduzirRFID(string valorDigitado){
        valorDigitado = valorDigitado.Trim();
         foreach (var par in cartoes)
        {
            if (valorDigitado.EndsWith(par.Key))
            {   if(string.IsNullOrEmpty(artigo_1.text)){
                    artigo_1.text= par.Value;
                }else if(string.IsNullOrEmpty(sujeito.text)){
                    sujeito.text= par.Value;
                }else if(string.IsNullOrEmpty(verbo.text)){
                    verbo.text= par.Value;
                }else if(string.IsNullOrEmpty(artigo_2.text)){
                    artigo_2.text= par.Value;
                }
                else if(string.IsNullOrEmpty(objeto.text)){
                    objeto.text= par.Value;
                }   
            }
            }
        }
    }




