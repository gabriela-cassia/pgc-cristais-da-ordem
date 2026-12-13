using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class validacao_desafio : MonoBehaviour
{


    public TextMeshProUGUI[] campos;   
    public Image[] caixas;             
    public Sprite spriteCerto;         
    public Sprite spriteErrado;        
    private Sprite[] spritesOriginais;
    public bool mudarDeTela;
    public GameObject proximaDesafio;
    public GameObject proximaTelaRespostaErrada;
    public GameObject telaEncerramentoFase;
    
    public GameObject telaAtual;
    public bool concluiMissao;

    public string respostaDesafio; 

    public GameObject botaoValidar;
    public GameObject botaoTentarNovamente;
    public TMP_InputField inputResposta;
    
    void Start() {
        spritesOriginais = new Sprite[caixas.Length];
        for (int i = 0; i < caixas.Length; i++)
            spritesOriginais[i] = caixas[i].sprite;   
    }

    public void validar() {
        string[] esperado = respostaDesafio.Split(' ');
        bool acertouTudo=true;
        for (int i = 0; i < campos.Length; i++) {
            bool acertou = campos[i].text == esperado[i];
            acertouTudo = acertouTudo && acertou;
            caixas[i].sprite = acertou ? spriteCerto : spriteErrado;
        }
        if (acertouTudo) {
            if (botaoValidar != null) botaoValidar.SetActive(false);
            if (botaoTentarNovamente != null) botaoTentarNovamente.SetActive(false);
            if (inputResposta != null) inputResposta.interactable = false;

            if (concluiMissao) {
               estado_jogo.concluirMissao();
               telaEncerramentoFase.SetActive(true);
               telaAtual.SetActive(false);
            }
            if (mudarDeTela) {
                proximaDesafio.SetActive(true);
        }
        } else {            
            if (inputResposta != null) inputResposta.interactable = false;
            if (botaoValidar != null) botaoValidar.SetActive(false);
            proximaTelaRespostaErrada.SetActive(true);
        }

    }

    public void limparRespostas() {
        for (int i = 0; i < campos.Length; i++) {
            campos[i].text = "";
            caixas[i].sprite = spritesOriginais[i];  
        }
        if (botaoValidar != null) botaoValidar.SetActive(true);
        if (botaoTentarNovamente != null) botaoTentarNovamente.SetActive(true);
        if (inputResposta != null) inputResposta.interactable = true;
        if(proximaTelaRespostaErrada!=null) proximaTelaRespostaErrada.SetActive(false);
    }
   
}
