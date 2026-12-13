using System;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using TMPro;

[Serializable]
public class Fala
{
    [TextArea(2, 5)] public string portugues;
    public VideoClip libras;   
}

public class falas : MonoBehaviour
{
    public TextMeshProUGUI textoUI;
    public Fala[] falas_jogo;

    [Header("Vídeo em Libras")]
    public VideoPlayer videoPlayer;
    public GameObject caixaLibras;    

    public bool mudarTelaAposUltimaFala = false;
    public string nomeDaProximaTela;
    public bool ativarElementoAposUltimaFala = false;
    public GameObject elementoParaAtivar;
    public bool desativarElementoAposUltimaFala = false;
    public GameObject elementoParaDesativar;
    public GameObject telaAnterior;
    public bool esconderProximoNoFim = false;
    public GameObject botaoProximo;
    public bool esconderVoltarNoInicio = false;
    public GameObject botaoVoltar;

    private int indice = 0;

    void OnEnable()
    {
        if (videoPlayer != null)
        {
            videoPlayer.playOnAwake = false;
            videoPlayer.isLooping = false;
        }

        if (falas_jogo != null && falas_jogo.Length > 0)
            MostrarFala(indice);

        AtualizarBotoes();
    }

    public void Recomecar()
    {
        indice = 0;
        OnEnable();
    }

        void MostrarFala(int i)
        {
            if (textoUI != null) textoUI.text = falas_jogo[i].portugues;

            if (videoPlayer == null) return;

            videoPlayer.Stop();
            VideoClip clip = falas_jogo[i].libras;

            if (clip != null)
            {
                if (caixaLibras != null) caixaLibras.SetActive(true);
                videoPlayer.clip = clip;
                videoPlayer.Play();
            }
            else if (caixaLibras != null)
            {
                caixaLibras.SetActive(false);
            }
        }
    public void RepetirVideo()
    {
        if (videoPlayer != null && videoPlayer.clip != null)
        {
            videoPlayer.Stop();
            videoPlayer.Play();
        }
    }

    public void voltar()
    {
        if (indice > 0)
        {
            indice--;
            MostrarFala(indice);
            AtualizarBotoes();
        }
        else if (telaAnterior != null)
        {
            telaAnterior.SetActive(true);
            if (elementoParaDesativar != null) elementoParaDesativar.SetActive(false);
        }
    }

    public void avancar()
    {
        if (indice < falas_jogo.Length - 1)
        {
            indice++;
            MostrarFala(indice);
            AtualizarBotoes();
        }
        else
        {
            Terminar();
        }
    }

    void AtualizarBotoes()
    {
        if (esconderProximoNoFim && botaoProximo != null)
            botaoProximo.SetActive(indice < falas_jogo.Length - 1);

        if (esconderVoltarNoInicio && botaoVoltar != null)
            botaoVoltar.SetActive(indice > 0);
    }

    void Terminar()
    {
        if (videoPlayer != null) videoPlayer.Stop();
        if (ativarElementoAposUltimaFala && elementoParaAtivar != null) elementoParaAtivar.SetActive(true);
        if (desativarElementoAposUltimaFala && elementoParaDesativar != null) elementoParaDesativar.SetActive(false);
        if (mudarTelaAposUltimaFala) SceneManager.LoadScene(nomeDaProximaTela);
    }
}