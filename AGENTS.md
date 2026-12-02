# GFC.EXE

## Projeto

- Jogo em primeira pessoa feito em Unity 6.3 LTS (`6000.3.11f1`) e C#. As cenas da Parte 1 são `Assets/Scenes/Parte 1/Praia.unity` e `Assets/Scenes/Parte 1/Aréa de Carga.unity`.
- Os scripts do jogo ficam em `Assets/Scripts`, as ferramentas do Editor em `Assets/Editor`, os modelos em `Assets/Models` e as definições de itens em `Assets/Data/Itens`.
- Consulte `docs/README.md` para navegar na documentação. Para a elétrica, comece por `docs/PuzzleEletrica_AtivacaoConsole.md` e confira o comportamento nos scripts e as referências na cena salva.

## Sistemas de jogo

- `InteracaoPlayer` detecta objetos pela mira e usa `E` para interagir. Use `InteragivelCenario` para novos objetos interativos. Preserve o fluxo de coleta com `ItemPickup`, `ItemDefinition` e `SistemaInventario`.
- `GameplayState` coordena o bloqueio de controles por interfaces e transições. `EstadoMundo` guarda o progresso entre cenas durante a partida. Reutilize esses pontos ao acrescentar interações.
- Na elétrica da Área de Carga, `PuzzleEletrica`, `CircuitoEletrico`, `CentralEnergia` e `CaixaEnergia` controlam a alimentação e os reparos. `ManualEletrica` e `PainelReparoEletrico` cuidam da leitura e dos desafios. O cobre é consumido após o reparo bem-sucedido. O alicate e a chave de fenda são reutilizáveis.
- Os modelos de ferramentas, bancada, manual e alavanca ficam em `Assets/Models/itens/FerramentasEletrica`. O polimento geral do cenário é uma etapa posterior ao trabalho localizado do puzzle.

## Alterações e validação

- Preserve IDs de itens e armários, chaves de progresso, GUIDs e referências serializadas. Ao importar um asset, mantenha seu `.meta`. Preserve alterações pendentes no Editor e mudanças já presentes no checkout.
- Ao trocar a malha de um coletável, preserve o vínculo com `ItemPickup` e confira collider, altura e alcance do raycast. Confira referências de cenas e prefabs depois da edição.
- Trabalhe nos fontes em `Assets`, `Packages`, `ProjectSettings` e `docs`. `Library`, `Temp` e `Logs` são saídas locais da Unity.
- Registre o que passou em compilação, o que foi conferido nos assets e o que foi observado em Play Mode. Para a elétrica, teste a leitura do manual, o acionamento da central, a coleta das ferramentas e os três reparos. Combine os testes interativos com o usuário quando ele pedir para acompanhar.
- As skills deste repositório ficam em `.agents/skills` e `.claude/skills`, com um `SKILL.md` por workflow. Este arquivo concentra o contexto compartilhado.
