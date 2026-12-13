using UnityEngine;
using UnityEngine.UI;

public class placar_cristais : MonoBehaviour
{
    public Image[] cristais;        
    public Sprite cristalVermelho;
    public Sprite cristalVerde;

    void OnEnable() {
        atualizar();
    }

      public void atualizar() {
        for (int i = 0; i < 3; i++) {
            cristais[i].sprite = cristalVermelho;
            cristais[i].gameObject.SetActive(i < estado_jogo.pontosJogador1);

            cristais[i + 3].sprite = cristalVerde;
            cristais[i + 3].gameObject.SetActive(i < estado_jogo.pontosJogador2);
        }
    }
}