# Cristais da Ordem: documentação do jogo

"Cristais da Ordem" é um protótipo de jogo educativo para o ensino da estrutura sintática do português (sujeito, verbo e objeto) a adolescentes surdos do 7º ano do Ensino Fundamental. Uma dupla de jogadores traduz mensagens da rainha, dadas em Libras, para frases em português, montadas com cartões RFID.

> **Aviso:** este é um protótipo e uma prova de conceito. Ele passou apenas por testes funcionais e **não foi testado com estudantes**.

## Enredo

Um feiticeiro mau prendeu a rainha na torre mais alta do castelo. O Gato, o Cachorro e o Coelho precisam encontrar os cristais que fortalecem os poderes da rainha. Ela aparece por meio de um anel mágico e se comunica apenas em Libras. A dupla de jogadores traduz as mensagens dela para o português, montando frases com os cartões RFID, e assim os personagens avançam pelos quatro ambientes: sala, corredor, floresta e castelo.

## Como se joga

1. O jogo é para **dois jogadores**, no mesmo computador.
2. Em cada missão, a rainha aparece e dá instruções em **Libras** (vídeo), acompanhadas do texto em português.
3. Um personagem explica a ordem da frase: **artigo 1 + sujeito + verbo + artigo 2 + objeto**.
4. Um jogador **monta** a frase passando os cartões RFID no leitor, e o outro **ajuda** a pensar. A função se alterna a cada missão.
5. Os cartões preenchem os campos da tela, na ordem. O jogador clica em **verificar a resposta**.
6. **Acerto:** os campos ficam verdes e o jogo explica quem é o sujeito, o verbo e o objeto.
7. **Erro:** os campos errados ficam vermelhos, e o jogador pode **tentar novamente**, sem limite de tentativas.
8. Se não souber uma palavra, o jogador pode consultar a tela de **Vocabulário** (cada cartão em Libras) ou usar o botão **mostrar resposta**, sem punição.
9. Ao completar as frases, a dupla ganha os **cristais** da missão e vê todas as frases juntas.
10. Com os **seis cristais**, a rainha é libertada. Não há derrota nem vencedor individual.

## Fluxo de telas

```
menu-inicial ──► introducao-inicio ──► fase-1 ──► fase-2 ──► fase-3 ──► fase-4 ──► fase-4-part2 ──► menu-inicial
     │
     ├──► como-jogar
     ├──► vocabulario
     └──► creditos
```

As telas **Como jogar** e **Vocabulário** também podem ser abertas durante as missões, e o botão de voltar leva de volta à última cena acessada.

## Cenas do projeto

| Cena | O que é |
|---|---|
| `menu-inicial` | Menu com os botões de iniciar, como jogar, vocabulário e créditos. |
| `introducao-inicio` | Introdução da história, com a rainha pedindo ajuda. |
| `como-jogar` | Explicação de como jogar e da ordem da frase. |
| `vocabulario` | Cartões com a palavra em português e o vídeo em Libras. |
| `creditos` | Créditos do protótipo. |
| `fase-1` | Missão 1 (sala). |
| `fase-2` | Missão 2 (corredor). |
| `fase-3` | Missão 3 (floresta). |
| `fase-4` | Missão 4, parte 1 (castelo). |
| `fase-4-part2` | Missão 4, parte 2 (final: libertar a rainha). |

## Missões e frases

O protótipo tem **4 missões e 12 frases**, todas na estrutura artigo + sujeito + verbo + artigo + objeto.

| Missão | Frases que a dupla monta | Cristais | Quem monta |
|---|---|---|---|
| 1 | O COELHO PEGA A CHAVE<br>A CHAVE ABRE A PORTA | 1 | Jogador 1 |
| 2 | O CACHORRO PEGA A LANTERNA<br>O CACHORRO ACENDE A LANTERNA | 1 | Jogador 2 |
| 3 | O CACHORRO LEVA O GATO<br>O GATO PEGA A CORDA<br>A CORDA AJUDA O COELHO<br>O COELHO PEGA O CRISTAL | 2 | Jogador 1 |
| 4 | O CACHORRO AJUDA O GATO<br>O GATO LEVA O COELHO<br>O COELHO LEVA O CRISTAL<br>O CRISTAL ILUMINA A RAINHA | 2 | Jogador 2 |

Os cristais do Jogador 1 são vermelhos e os do Jogador 2 são verdes. As cores indicam apenas quem montou as frases da missão. Os seis cristais, juntos, libertam a rainha.

## Cartões RFID

Cada cartão tem uma palavra (com imagem, exceto os artigos) e um ID cadastrado no código, na classe `dicionario_vocabulario`.

- **Substantivos:** coelho, gato, cachorro, rainha, chave, porta, lanterna, corda, cristal, corredor
- **Verbos:** pega, abre, acende, leva, ajuda, ilumina
- **Artigos:** o, a

O cartão "corredor" está cadastrado, mas não é usado em nenhuma das 12 frases.

## Requisitos

- **Sistema:** Windows (o protótipo foi desenvolvido e testado apenas nele).
- **Leitor RFID:** USB, 125 kHz, que se comporte como teclado (foi usado o leitor SafeSoft).
- **Cartões:** cartões RFID com os IDs cadastrados na classe `dicionario_vocabulario`.
- **Mouse:** usado para clicar nos botões.
- **Janela ativa:** como o leitor funciona como teclado, a janela do jogo precisa estar ativa para receber a leitura dos cartões.

## Como cadastrar ou trocar um cartão

1. Abra o projeto no Unity (versão 6000.6.4f1).
2. Abra o script `dicionario_vocabulario.cs`.
3. Na lista `cartoes`, acrescente ou altere uma linha com o ID do cartão e a palavra, em maiúsculas (por exemplo, `{ "0002184224", "COELHO" }`).
4. Para descobrir o ID de um cartão, passe-o no leitor com o cursor em um campo de texto: o número aparece digitado.
5. Se a palavra for usada em uma frase, confira se ela está escrita igual no campo `respostaDesafio` da missão (classe `validacao_desafio`).

## Como mudar uma frase ou criar uma missão

- A frase esperada de cada desafio fica no campo **`respostaDesafio`** do componente `validacao_desafio`, no Inspector da cena da missão, com as palavras separadas por espaço (por exemplo, `O COELHO PEGA A CHAVE`).
- As falas, com o texto em português e o vídeo em Libras, ficam na lista **`falas_jogo`** do componente `falas`.
- As classes são reaproveitadas entre as missões e não precisam de alteração de código. Veja a descrição de cada uma em [CLASSES.md](CLASSES.md).

## Estrutura técnica

- **Motor:** Unity 6 (6000.6.4f1), modo 2D, linguagem C#.
- **Interface:** `UnityEngine.UI` e TextMeshPro; vídeos com `UnityEngine.Video`; troca de cenas com `SceneManagement`.
- **Vídeos em Libras:** arquivos MP4. As palavras do vocabulário vêm do Dicionário de Libras do INES, e as falas do jogo foram traduzidas e gravadas por Aline Vendrame Cordeiro e Ingrid de Souza Ferreira.
- **Bibliotecas externas:** nenhuma.
