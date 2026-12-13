# Documentação das classes

Este documento descreve os scripts C# do protótipo "Cristais da Ordem" (Unity 6, 2D). Os scripts são componentes ligados a objetos das cenas. Os campos públicos aparecem no Inspector do Unity e são preenchidos em cada cena, o que permite reaproveitar o mesmo código em todas as missões sem alterá-lo.

## Visão geral

| Classe | Função | Onde é usada |
|---|---|---|
| `dicionario_vocabulario` | Traduz o ID lido pelo cartão RFID para a palavra em português e preenche os campos da frase. | Nas cenas das missões (`fase-1` a `fase-4-part2`), na tela em que o jogador monta a frase. |
| `validacao_desafio` | Confere a frase montada, mostra os campos em verde ou vermelho e controla o avanço. | Nas cenas das missões, após o clique em "verificar a resposta". |
| `falas` | Exibe as falas em português nos balões e o vídeo em Libras correspondente, com botões de avançar e voltar. | Nas cenas `introducao-inicio`, `como-jogar` e nas missões. |
| `estado_jogo` | Guarda a missão atual e os cristais de cada jogador (estado estático, mantido entre as cenas). | Não fica em objeto de cena: é chamada pelo `validacao_desafio` e pelo `placar_cristais`. |
| `placar_cristais` | Mostra no placar os cristais conquistados por cada jogador. | Na tela de encerramento de cada missão (`fase-1` a `fase-4-part2`). |
| `alternartelas` | Troca de cena em botões de menu e permite voltar à última cena acessada. | Nos botões de navegação do menu, da introdução, de "Como jogar", de "Vocabulário", dos créditos e das missões. |
| `menu_inicial_reset` | Reinicia o estado do jogo ao abrir o menu inicial. | Na cena `menu-inicial`. |
| `como_jogar_avancar` | Espera alguns segundos e troca a tela atual pela próxima. | Não está ligada a nenhuma cena do projeto atual. |

Além das classes acima, o arquivo `falas.cs` define a estrutura de dados `Fala`, que guarda o texto em português e o vídeo em Libras de cada fala.

---

## `dicionario_vocabulario`

**Função.** Recebe o texto digitado pelo leitor RFID (que se comporta como teclado) e o converte em uma palavra, colocando-a no próximo campo vazio da frase.

**Campos públicos (Inspector).**

| Campo | Tipo | Descrição |
|---|---|---|
| `texto` | `TMP_InputField` | Campo de texto oculto que recebe o ID do cartão. Se não for preenchido, o script busca o componente no próprio objeto. |
| `artigo_1`, `sujeito`, `verbo`, `artigo_2`, `objeto` | `TextMeshProUGUI` | Campos da tela que recebem as palavras, nesta ordem. |

**Como funciona.**
- Um dicionário interno associa o ID de cada cartão a uma palavra (por exemplo, `"0002184224"` vira `COELHO`).
- `Awake()` localiza o campo de texto. Se ele não existir, registra um erro no console e desativa o script.
- `Update()` mantém o campo de texto sempre ativo (`ActivateInputField`), para que o que o leitor digita chegue a ele. Por isso a janela do jogo precisa estar ativa no Windows.
- `traduzirRFID(string valorDigitado)` remove espaços, procura o ID no dicionário (comparando o final do texto) e preenche o primeiro campo vazio, na ordem `artigo_1`, `sujeito`, `verbo`, `artigo_2`, `objeto`. Se todos os campos já estão preenchidos, o ID lido é ignorado.

**Para cadastrar ou trocar um cartão.** Leia o ID do novo cartão (ele aparece como texto no campo) e acrescente uma linha ao dicionário `cartoes` com o ID e a palavra, em maiúsculas.

**Observações.**
- A palavra do dicionário deve ter a mesma grafia usada em `respostaDesafio`, na classe `validacao_desafio`.
- O mesmo cartão lido duas vezes ocupa dois campos, pois não há verificação de repetição.

---

## `validacao_desafio`

**Função.** Compara a frase montada com a resposta esperada e controla o que aparece depois da verificação.

**Campos públicos (Inspector).**

| Campo | Tipo | Descrição |
|---|---|---|
| `campos` | `TextMeshProUGUI[]` | Textos dos campos da frase, na ordem em que aparecem. |
| `caixas` | `Image[]` | Imagens de fundo de cada campo, na mesma ordem de `campos`. |
| `spriteCerto`, `spriteErrado` | `Sprite` | Sprites usados para marcar campo certo (verde) e errado (vermelho). |
| `respostaDesafio` | `string` | Frase esperada, com as palavras separadas por espaço e na mesma grafia do dicionário (por exemplo, `O COELHO PEGA A CHAVE`). |
| `botaoValidar`, `botaoTentarNovamente` | `GameObject` | Botões da tela, escondidos ou reativados conforme o resultado. |
| `inputResposta` | `TMP_InputField` | Campo que recebe os cartões, bloqueado após a verificação. |
| `proximaTelaRespostaErrada` | `GameObject` | Tela exibida quando há erro. |
| `mudarDeTela`, `proximaDesafio` | `bool`, `GameObject` | Se verdadeiro, ativa a tela do próximo desafio após o acerto. |
| `concluiMissao`, `telaEncerramentoFase`, `telaAtual` | `bool`, `GameObject`, `GameObject` | Se verdadeiro, o acerto conclui a missão, mostra a tela de encerramento e esconde a tela atual. |

**Métodos.**
- `Start()` guarda os sprites originais das caixas para poder restaurá-los.
- `validar()` divide `respostaDesafio` em palavras e compara cada campo com a palavra esperada na mesma posição, trocando o sprite da caixa para certo ou errado.
  - Se tudo estiver certo: esconde os botões, bloqueia o campo de entrada e, conforme a configuração, conclui a missão (`estado_jogo.concluirMissao()`) ou ativa a próxima tela do desafio.
  - Se houver erro: bloqueia o campo, esconde o botão de verificar e ativa a tela de resposta errada, que mostra os campos errados em vermelho.
- `limparRespostas()` apaga os textos, restaura os sprites originais, reativa os botões e o campo de entrada e esconde a tela de resposta errada.

**Observações.**
- A comparação é exata (diferencia maiúsculas e minúsculas).
- A quantidade de palavras em `respostaDesafio` deve ser igual à de `campos`; caso contrário, ocorre erro de índice.
- O feedback de erro indica apenas quais campos estão incorretos, sem explicar o motivo.

---

## `falas`

**Função.** Mostra, uma por vez, as falas dos personagens em português e toca o vídeo em Libras de cada uma, com navegação por avançar e voltar.

**Estrutura `Fala`.**

| Campo | Tipo | Descrição |
|---|---|---|
| `portugues` | `string` | Texto em português da fala. |
| `libras` | `VideoClip` | Vídeo em Libras da fala. Se for vazio, a caixa de Libras é escondida. |

**Campos públicos (Inspector).**

| Campo | Tipo | Descrição |
|---|---|---|
| `textoUI` | `TextMeshProUGUI` | Texto do balão ou pergaminho. |
| `falas_jogo` | `Fala[]` | Lista de falas da cena. |
| `videoPlayer`, `caixaLibras` | `VideoPlayer`, `GameObject` | Reprodutor do vídeo em Libras e a caixa que o contém. |
| `mudarTelaAposUltimaFala`, `nomeDaProximaTela` | `bool`, `string` | Se verdadeiro, carrega a cena indicada ao fim das falas. |
| `ativarElementoAposUltimaFala`, `elementoParaAtivar` | `bool`, `GameObject` | Ativa um objeto ao fim das falas. |
| `desativarElementoAposUltimaFala`, `elementoParaDesativar` | `bool`, `GameObject` | Desativa um objeto ao fim das falas. |
| `telaAnterior` | `GameObject` | Tela reativada ao voltar a partir da primeira fala. |
| `esconderProximoNoFim`, `botaoProximo` | `bool`, `GameObject` | Esconde o botão de próximo na última fala. |
| `esconderVoltarNoInicio`, `botaoVoltar` | `bool`, `GameObject` | Esconde o botão de voltar na primeira fala. |

**Métodos.**
- `OnEnable()` configura o vídeo (sem repetição e sem tocar sozinho) e mostra a fala atual.
- `MostrarFala(int i)` escreve o texto e toca o vídeo correspondente; se a fala não tiver vídeo, esconde a caixa de Libras.
- `avancar()` e `voltar()` mudam a fala. Na última, `avancar()` chama `Terminar()`. Na primeira, `voltar()` reativa `telaAnterior` e desativa `elementoParaDesativar`.
- `RepetirVideo()` reinicia o vídeo da fala atual.
- `Recomecar()` volta para a primeira fala.
- `Terminar()` para o vídeo e executa as ações finais configuradas (ativar ou desativar objetos, trocar de cena).

---

## `estado_jogo`

**Função.** Guarda o progresso do jogo em variáveis estáticas, mantidas ao trocar de cena.

**Variáveis estáticas.** `missaoAtual`, `pontosTotais`, `pontosJogador1`, `pontosJogador2`.

**Métodos.**
- `reiniciar()` volta ao início: missão 1 e todos os pontos em zero.
- `ResetarAoIniciar()` chama `reiniciar()` ao iniciar o jogo, para que os valores da execução anterior não permaneçam.
- `concluirMissao()` soma os cristais da missão concluída: 1 cristal nas missões 1 e 2 e 2 cristais nas missões 3 e 4. Missões ímpares contam para o Jogador 1 e pares para o Jogador 2. Em seguida, avança `missaoAtual`.

**Resultado.** Ao final das quatro missões, cada jogador tem 3 cristais, e o total é de 6.

---

## `placar_cristais`

**Função.** Exibe no placar os cristais conquistados.

**Campos públicos (Inspector).**

| Campo | Tipo | Descrição |
|---|---|---|
| `cristais` | `Image[]` | Seis imagens: as três primeiras para o Jogador 1 e as três últimas para o Jogador 2. |
| `cristalVermelho`, `cristalVerde` | `Sprite` | Sprites dos cristais de cada jogador. |

**Métodos.** `OnEnable()` chama `atualizar()` sempre que o placar é ativado. `atualizar()` define o sprite de cada imagem (vermelho para o Jogador 1, verde para o Jogador 2) e mostra apenas a quantidade conquistada, lida de `estado_jogo.pontosJogador1` e `estado_jogo.pontosJogador2`.

---

## `alternartelas`

**Função.** Faz um botão trocar de cena e permite voltar à cena de onde o jogador veio.

**Campos públicos (Inspector).**

| Campo | Tipo | Descrição |
|---|---|---|
| `eBotaoVoltar` | `bool` | Se verdadeiro, o botão volta para a última cena acessada. |
| `nomeDaProximaTela` | `string` | Nome da cena a carregar quando não é botão de voltar. |

**Como funciona.**
- Exige um componente `Button` no mesmo objeto. Em `Start()`, associa ao clique a ação de ir ou de voltar.
- `IrParaNovaTela()` guarda o nome da cena atual em `ultimaTelaAcessada` (variável estática) e carrega a cena de `nomeDaProximaTela`.
- `VoltarParaAnterior()` carrega `ultimaTelaAcessada`. Se estiver vazia, volta para `menu-inicial`.

**Observações.** As cenas precisam estar na lista de cenas da build (Build Profiles). A classe lembra apenas a última cena, não um histórico.

---

## `menu_inicial_reset`

**Função.** Reinicia o estado do jogo quando o menu inicial é carregado.

**Como funciona.** Em `Awake()`, chama `estado_jogo.reiniciar()`, de modo que voltar ao menu começa uma nova partida com missão 1 e sem cristais.

---

## `como_jogar_avancar`

**Função.** Troca uma tela pela seguinte depois de alguns segundos.

**Campos públicos (Inspector).**

| Campo | Tipo | Descrição |
|---|---|---|
| `telaAtual` | `GameObject` | Tela que será desativada. |
| `proximaTela` | `GameObject` | Tela que será ativada. |
| `tempoDeEspera` | `float` | Tempo de espera em segundos (padrão: 5). |

**Situação atual.** Nenhuma das cenas do projeto usa este script. Ele pode ser removido ou reaproveitado para telas que avancem sozinhas.

**Métodos.** `IniciarEspera() inicia uma rotina que aguarda `tempoDeEspera` segundos, desativa `telaAtual` e ativa `proximaTela`. Deve ser chamada por um evento configurado no Inspector, como o clique de um botão.

---

## Convenções do código

- Os nomes das classes, dos métodos e das variáveis estão em português, em minúsculas, com `_` separando palavras na maioria dos casos.
- As cenas usam `SetActive` para alternar entre telas dentro da mesma cena e `SceneManager.LoadScene` para trocar de cena.
- Os scripts usam apenas recursos nativos do Unity e do .NET, sem bibliotecas externas.
