using UnityEngine;

public class estado_jogo : MonoBehaviour
{
    public static int missaoAtual = 1;
    public static int pontosTotais = 0;
    public static int pontosJogador1 = 0;
    public static int pontosJogador2 = 0;
    public static void reiniciar() {
    missaoAtual = 1;
    pontosTotais = 0;
    pontosJogador1 = 0;
    pontosJogador2 = 0;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetarAoIniciar() {
        reiniciar();
    }
    public static void concluirMissao() {
        int pontos = (missaoAtual >= 3) ? 2 : 1;

        if (missaoAtual % 2 == 1) {
            pontosJogador1 += pontos;  
        } else {
            pontosJogador2 += pontos;   
        }

        pontosTotais += pontos;
        missaoAtual++;
    }
}