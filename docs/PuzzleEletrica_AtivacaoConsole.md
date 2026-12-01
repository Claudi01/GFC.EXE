# Elétrica — console, ferramentas e reparos

Guia do puzzle da elétrica com ativação, sorteio, continuidade, manual de
manutenção, desafios de reparo e configuração da cena.

> Para encontrar os documentos em ordem e distinguir o estado atual dos registros
> antigos, comece por [`docs/README.md`](README.md). Este guia reflete a cena
> salva atualmente em disco, inclusive a reorganização local ainda não commitada.

## Funcionamento aplicado

1. Inicie uma nova partida na cena **Aréa de Carga** (ou chegue nela pela Praia).
2. No **CONTROL_CONSOLE_STRAIGHT**, dentro de **Modelos eletrica**, mire no **Manual de manutenção** sobre o console e pressione **E** para consultar as ilustrações. Feche com **Esc** e pressione **E** mirando no console para ativar a energia.
3. Ao acionar a central, as luminárias da sala acendem e o circuito é energizado. A cena sorteia **um armário por tipo**: fio rompido, alavanca desalinhada e ligação indevida. Cada armário recebe no máximo um defeito.
4. Os indicadores dos armários intactos que recebem alimentação ficam verdes. O primeiro defeito recebe a cor correspondente. Os indicadores posteriores ficam apagados, inclusive quando o armário possui defeito próprio.
5. Procure as três ferramentas perdidas pelo térreo e pela passarela e colete-as com **E**. A coleta está disponível antes ou depois de acionar a central.
6. Na primeira caixa com defeito e alimentação, **E** abre a inspeção ilustrada. Escolha a ferramenta com **A/D** e confirme com **E**. O reparo começa quando o item escolhido é o correto e está na maleta.
7. Para o fio, segure **E** e solte na faixa marcada. Para a alavanca, use **A/D** para alinhar e **E** para confirmar. Para o cabo indevido, use **A/D** para selecionar o par **K–R** indicado no manual e **E** para cortar. **Esc** encerra a tentativa. Erros e cancelamentos podem ser repetidos livremente. O fio consome uma unidade de cobre após o acerto e as ferramentas são reutilizáveis.
8. Ao reparar, a passagem avança e o próximo defeito recebe sua cor. Ao concluir todos os reparos, os armários ficam verdes e o console informa **Energia restabelecida**, sem exigir um segundo acionamento final.
9. Interagir novamente com o console não muda o sorteio. Repetir E em caixa reparada não consome mais itens.
10. O estado e os itens coletados são mantidos ao sair e voltar à cena na mesma partida. O reinício da execução continua usando o reset de partida já existente.

Antes de ligar a central, as luminárias, os indicadores e a capa gráfica do manual ficam apagados. A lanterna do jogador funciona de forma independente e o manual continua disponível para leitura. A coloração dos indicadores usa propriedades por renderer para preservar o metal dos armários.

| Cor | Estado |
|---|---|
| Verde | Intacto ou reparado, recebendo alimentação. |
| Marrom | Fio rompido, recebendo alimentação. |
| Vermelho | Alavanca desalinhada, recebendo alimentação. |
| Roxo | Ligação indevida, recebendo alimentação. |
| Preto | Sem alimentação devido à interrupção anterior; tem prioridade sobre qualquer defeito próprio. |

O preto ter prioridade foi confirmado pelo usuário. Assim, somente o primeiro defeito ainda não resolvido aparece com sua cor de defeito; os demais continuam registrados, mas ficam ocultos pela falta de alimentação.

## Configuração na cena

- `PuzzleEletrica` está no objeto **Modelos Eletrica (posicionados)**.
- `CentralEnergia` está no console **Modelos eletrica/CONTROL_CONSOLE_STRAIGHT**, confirmado pelo usuário. A cópia chamada `CONTROL_CONSOLE_STRAIGHT (1)` não foi configurada.
- O manual e a alavanca ficam em `Console_SlantedTop (2)`, no trecho da central que está na passarela. Na aba Scene, selecione o manual na Hierarchy e pressione **F** para focar a capa.
- Os 16 armários do grupo **Armarios** têm `CaixaEnergia`, IDs exclusivos e indicadores de estado na parte superior. O aço dos armários mantém seu material durante o reparo.
- O grupo `Salas/Eletrica/Acabamento da eletrica` contém as oito luminárias âmbar, três ralos de convés e os conjuntos de tubulação e caixotes de serviço. Cada luminária tem um vidro apagado e um vidro aceso. `PuzzleEletrica` troca os dois estados ao carregar a partida e ao ligar a central. O grupo `Salas/Eletrica/Ferramentas perdidas` contém os três coletáveis soltos pelo piso.
- A janela de observação sobre a central tem vidro fumê e moldura de aço. A luminária da central fica no teto. O painel principal e seus fechamentos laterais usam um esmalte azul acinzentado com juntas, lascas de tinta e parafusos. As superfícies da elétrica recebem as luzes locais e a lanterna, com a contribuição do ambiente externo suprimida.
- A ordem elétrica é a ordem do array **Caixas** no gerenciador. Ela não deve ser
  deduzida só pelo nome do modelo nem pela ordenação alfabética da Hierarchy.
- Foram acrescentados 11 MeshColliders onde faltavam: cinco nos corpos dos armários antigos e seis nas partes do console.
- A reorganização recente renomeou os armários, remapeou seus IDs e alterou
  geometria ProBuilder das paredes. Para posições e aparência atuais, consulte a
  cena; as regras do puzzle não dependem dos nomes das paredes.

### Ordem configurada

| Posição no array `Caixas` | `idCaixa` | Nome atual na Hierarchy |
|---|---|---|
| 1 | C06 | `LARGE_ELECTRICAL_CABINET_C06` |
| 2 | C05 | `LARGE_ELECTRICAL_CABINET_C05` |
| 3 | C07 | `LARGE_ELECTRICAL_CABINET_C07` |
| 4 | C08 | `LARGE_ELECTRICAL_CABINET_C08` |
| 5 | C09 | `LARGE_ELECTRICAL_CABINET_C09` |
| 6 | C10 | `LARGE_ELECTRICAL_CABINET_C010` |
| 7 | C11 | `LARGE_ELECTRICAL_CABINET_C011` |
| 8 | C12 | `LARGE_ELECTRICAL_CABINET_C012` |
| 9 | C13 | `LARGE_ELECTRICAL_CABINET_C013` |
| 10 | C14 | `LARGE_ELECTRICAL_CABINET_C014` |
| 11 | C15 | `LARGE_ELECTRICAL_CABINET_C015` |
| 12 | C0 | `LARGE_ELECTRICAL_CABINET_C0` |
| 13 | C01 | `LARGE_ELECTRICAL_CABINET_C01` |
| 14 | C03 | `LARGE_ELECTRICAL_CABINET_C03` |
| 15 | C04 | `LARGE_ELECTRICAL_CABINET_C04` |
| 16 | C02 | `LARGE_ELECTRICAL_CABINET_C02` |

A sequência acima foi lida do array **Caixas** da cena, não ordenada pelo texto
do ID. Os 16 IDs atuais são preenchidos e únicos. `C0` é o ID literal do armário
na posição 12; o código aceita esse valor, mas a interação também exibirá `C0`.
Nomes como `C010` são apenas nomes de GameObject: a lógica usa `idCaixa` e a
referência serializada no array. Alterar IDs ou a ordem exige iniciar uma nova
partida, pois o sorteio salvo verifica a sequência.

As alterações recentes nas paredes são geometria ProBuilder da cena, separada
do estado do circuito. Depois de editar dimensões ou colisores, valide o acesso
físico e o raycast de interação em Play Mode.

As posições são sorteadas entre os 16 armários. No Inspector, **Maximo Defeitos Por Tipo** define o teto do sorteio de cada categoria. A cena usa **1** para testar os três reparos em uma partida. Com teto **3**, cada categoria volta a sortear sua quantidade entre 1 e 3, o que exige pelo menos nove armários no array.

O sorteio continua sendo preservado durante a partida. Uma distribuição já ativada permanece igual; inicie uma nova partida para obter um sorteio com a regra atualizada.

## Código desta etapa

| Arquivo | Responsabilidade |
|---|---|
| `Assets/Scripts/CircuitoEletrico.cs` | Sorteio dos tipos/posições e avaliação da continuidade, sem dependência da Unity. |
| `Assets/Scripts/PuzzleEletrica.cs` | Ativação, persistência da distribuição e cálculo dos estados dos armários. |
| `Assets/Scripts/CentralEnergia.cs` | Interação do console e indicação da quantidade de defeitos. |
| `Assets/Scripts/CaixaEnergia.cs` | Inspeção e aplicação/restauração das cores. |
| `Assets/Scripts/ManualEletrica.cs` e `PainelReparoEletrico.cs` | Manual sobre o console, escolha de ferramenta e interação dos três reparos. |
| `Assets/Scripts/ReparoEletrico.cs` | Escolha do item correto e regra de consumo: cobre é gasto, ferramentas são preservadas. |
| `Assets/Scripts/ItemPickup.cs` e `SistemaInventario.cs` | Sistemas existentes utilizados para coletar os placeholders, guardar os itens e consumir cobre. |
| `Assets/Scripts/EstadoMundo.cs` | Leitura/gravação de texto registrado para o reset da partida limpar o sorteio. |

O acionamento inicial do circuito está separado de **CircuitoCompleto**, que só será verdadeiro quando não restarem defeitos.

## Ferramentas e uso dos itens

| Modelo | Ponto de guarda | Item e quantidade | Uso |
|---|---|---|---|
| `RoloFioDeCobre` | Solto no corredor oeste do térreo | Fio de cobre ×3 (`fio_cobre`) | Uma unidade por fio rompido. |
| `ChaveDeFenda` | Solta no piso da passarela norte | Chave de fenda ×1 (`chave_fenda`) | Ajusta alavancas desalinhadas. |
| `AlicateDeCorte` | Solto no piso junto à popa | Alicate de corte ×1 (`alicate`) | Resolve ligações indevidas. |

Os pickups usam os modelos de `Assets/Models/itens/FerramentasEletrica`. As chaves de coleta e as definições de itens são as mesmas da etapa anterior.

Os três fios de cobre atendem ao máximo de três defeitos dessa categoria. A coleta persiste ao retornar à cena. Se a maleta estiver cheia, o item continua no cenário.

Os itens disponíveis aparecem na tela de inspeção. A seleção nessa tela usa os itens da maleta. TAB/I abre o inventário durante a exploração.

O gerenciador está com **Permitir Reparos habilitado** e com as referências para fio, chave de fenda e alicate. O campo anterior `permitirReparoComCobre` foi migrado com `FormerlySerializedAs`; agora a autorização abrange as três categorias.

## O que ficou para depois

Os ajustes definidos após o teste estão na [próxima etapa da sala elétrica](Eletrica_AreaDeCarga.md#próxima-etapa).

- Pé de cabra preso na alavanca, remoção do inventário e consequência posterior.
- Áudio, animações e ações de porta.

O fluxo normal dos três defeitos está associado à cena. O easter egg do pé de cabra continua separado: ele não substitui automaticamente a chave de fenda nesta versão.

As listas de objetos com e sem energia controlam as luminárias nesta cena. Os campos opcionais de som e evento continuam reservados.

## Verificação realizada e limites

- O sorteio atualizado passou em **7.011 verificações temporárias**, incluindo 1.000 sementes e todas as 27 combinações de quantidades (1 a 3 por categoria), sem sobreposição e com total de 3 a 9. Também foram conferidas a prioridade do preto, a aparência desligada e a continuidade após reparo simulado.
- Os reparos passaram em **25.098 verificações temporárias**, executadas com o Mono da instalação da Unity e o `InventarioGrade` real. Foram concluídos 1.000 circuitos sorteados com estoque de três fios e as duas ferramentas, conferindo ferramentas incorretas/ausentes, consumo de uma unidade, remoção da pilha vazia, reutilização e conclusão de todos os armários.
- Todos os scripts de runtime em Assets foram compilados com o compilador e as referências reais desta instalação da Unity, **sem erros**. O compilador emitiu nove avisos em scripts existentes de exemplos/shaders e em ItemDeixadoNoCenario.
- Na etapa inicial, a associação da cena foi conferida por referências locais e pela preservação de 616 blocos existentes de transforms, malhas, renderizadores e prefabs. Na etapa dos cubos, foram preservados 1.199 blocos da cena salva pelo usuário, incluindo todos os transforms e colliders; as mudanças ficaram nos três pickups, em seus materiais e na configuração do gerenciador.
- Uma revisão independente verificou o código. Foram ajustados o salvamento da distribuição em um registro único e a preservação de overrides visuais gerais.
- **A interação em Play Mode e a aparência dentro da cena ainda precisam de validação.** A tentativa anterior de integração em uma cópia temporária da Unity foi impedida pela inicialização da licença. Os testes atuais executam as regras e o inventário real no Mono, sem simular uma sessão de Play Mode.
- Os arquivos de teste, resultados, binários de verificação e a cópia temporária não fazem parte do projeto versionado.

## Outros documentos

- [`PuzzleEletrica.md`](PuzzleEletrica.md): histórico da primeira versão, com
  defeitos fixos e reparo exclusivamente com cobre.
- [`PuzzleEletrica_EstadoEPlanejamento.md`](PuzzleEletrica_EstadoEPlanejamento.md):
  decisões e propostas anteriores à implementação atual.
- [`MontagemEletrica.md`](MontagemEletrica.md): ferramenta de Editor usada na
  montagem física original dos armários e da tubulação.
