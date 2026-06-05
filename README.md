# Velocity Dash

Jogo 3D desenvolvido em Unity no qual o jogador controla uma bola que deve desviar de obstáculos, coletar itens especiais e chegar ao coletável dourado no menor tempo possível.

![Velocity Dash](Captura%20de%20Tela%202026-06-04%20às%2021.52.10.png)

## Como jogar

| Tecla | Ação |
|-------|------|
| W / ↑ | Mover para frente |
| S / ↓ | Mover para trás |
| A / ← | Mover para a esquerda |
| D / → | Mover para a direita |

- **Coletáveis ciano** — reduzem **3 segundos** do tempo total cada um.
- **Coletável dourado** — finaliza a fase e exibe o resultado.
- **Obstáculos vermelhos** — colidir leva à tela de Game Over.

## Mecânicas principais

- O mapa é dividido em quatro zonas de dificuldade crescente: **fácil → médio → difícil → muito difícil**, com obstáculos mais numerosos e espaçados mais próximos conforme o jogador avança.
- O **cronômetro** começa assim que a cena principal carrega e para ao pegar o coletável dourado.
- Os coletáveis flutuam e giram para ficarem visíveis entre os obstáculos.
- O coletável dourado aparece em posição aleatória na zona mais avançada do mapa.

## Cenas

| Cena | Descrição |
|------|-----------|
| `Menu` | Tela inicial com botões Jogar e Instruções |
| `Instrucoes` | Tela de instruções do jogo |
| `SampleScene` | Fase principal |
| `GameOver` | Exibida ao colidir com obstáculo |
| `Victoria` | Exibida ao coletar o item dourado, mostra tempo e bônus |

## Scripts

| Script | Responsabilidade |
|--------|-----------------|
| `PlayerMovement.cs` | Movimentação da bola via Rigidbody |
| `CameraFollow.cs` | Câmera em terceira pessoa que acompanha o jogador |
| `PlayerCollision.cs` | Detecta colisão com obstáculos e carrega GameOver |
| `Collectible.cs` | Comportamento dos coletáveis normais (giro + flutuar + bônus de tempo) |
| `GoldenCollectible.cs` | Coletável dourado com luz pulsante; aciona vitória |
| `GameManager.cs` | Singleton que controla o cronômetro e o contador de coletáveis |
| `ObstacleSpawning.cs` | Gera obstáculos, coletáveis e o coletável dourado proceduralmente |
| `MenuScript.cs` | Navegação entre cenas a partir do menu |
| `VictoriaScript.cs` | Exibe o resultado final (tempo e bônus) |
| `GameOverScript.cs` | Permite reiniciar a partir da tela de Game Over |

## Tecnologias

- **Unity** (Universal Render Pipeline — URP)
- **C#**
- **TextMesh Pro** (UI de resultado)
- **Input System** do Unity

## Como abrir o projeto

1. Instale o **Unity Hub** e uma versão compatível do Unity (URP).
2. Clique em **Add** no Unity Hub e selecione a pasta `Projeto3D`.
3. Abra a cena `Assets/Menu.unity` e pressione **Play**.
