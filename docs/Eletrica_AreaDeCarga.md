# Sala elétrica da Área de Carga

## Intenção da área

A elétrica fica no interior do cargueiro. A circulação estreita entre anteparas, armários e equipamentos deve passar a sensação de um espaço industrial fechado, úmido e pouco usado. O jogador chega com a energia desligada e usa a lanterna para se orientar. A central acende as luminárias âmbar e dá início ao diagnóstico do circuito.

## O que está na cena

| Elemento | Estado atual |
| --- | --- |
| Circulação | O térreo concentra a maior parte dos armários. A escada liga o térreo à passarela, onde ficam a central, o manual e a janela. |
| Anteparas e convés | As paredes da elétrica têm chapas de aço, soldas e marcas verticais de umidade. O piso tem juntas, áreas antiderrapantes, poças e três ralos de grade. |
| Equipamentos | Os armários verde-oliva têm indicadores de estado. A central e seus fechamentos laterais usam esmalte azul-acinzentado. A janela de observação tem vidro fumê e moldura de aço, com a chapa do casco atrás. |
| Ambientação | Tubos com curvas e flanges, uma válvula vermelha e caixotes metálicos fechados ocupam as laterais. A mesa de manutenção e as antigas listras amarelas foram retiradas. |
| Brincadeira temporária | A foto com a legenda **“Little fofo esteve aqui”** está colada à antepara no fim do corredor ao lado dos geradores. É um detalhe 2D sem interação que recebe a luz da sala e da lanterna. |
| Iluminação | As oito luminárias e os indicadores começam apagados. A central acende as luzes da sala antes dos reparos. A lanterna continua disponível durante o apagão. A aba Scene tem uma iluminação de prévia própria. |
| Ferramentas | O cobre, a chave de fenda e o alicate estão soltos em pontos distintos do térreo e da passarela. O jogador os recolhe com **E**. |

## Puzzle

O acesso à elétrica é pela porta emperrada, aberta com o pé de cabra. Na passarela, o manual junto à alavanca explica os três reparos. Ao ligar a central, o jogo sorteia um armário para cada defeito do circuito. O primeiro armário defeituoso que recebe energia indica o reparo da vez. A alimentação avança após cada acerto. O cobre é consumido quando o reparo correspondente termina com sucesso. O alicate e a chave de fenda são reutilizáveis.

O [guia do puzzle](PuzzleEletrica_AtivacaoConsole.md) reúne os controles, os IDs dos armários e as referências serializadas.

## Onde editar

- Cena `Assets/Scenes/Parte 1/Aréa de Carga.unity`.
- Ambientação em `Salas/Eletrica/Acabamento da eletrica`.
- Coletáveis em `Salas/Eletrica/Ferramentas perdidas`.
- Central em `Modelos eletrica/CONTROL_CONSOLE_STRAIGHT` e armários em `Modelos Eletrica (posicionados)/Armarios`.
- Modelos e materiais em `Assets/Models/itens/AcabamentoEletrica` e `Assets/Models/itens/FerramentasEletrica`.

## Roteiro para o próximo teste

1. Abra a Área de Carga em Play Mode e entre na elétrica. Confira o apagão e se a lanterna permite ler a circulação.
2. Suba à passarela, abra o manual com **E** e acione a central. Confira o alcance da luz e se painel, janela e rota de volta ficam legíveis. No corredor ao lado dos geradores, confira a foto e a legenda na parede do fundo.
3. Procure e colete as três ferramentas. Observe se as posições parecem naturais e se a interação é fácil quando o item é encontrado.
4. Resolva os três reparos na ordem indicada pelos armários. Confirme que cada conserto libera o próximo trecho do circuito.

## Próxima etapa

1. **Ligar a energia após o último reparo.** A alavanca inicia o diagnóstico. O jogador identifica o defeito da vez e faz os reparos com a sala ainda apagada e a lanterna disponível. As luminárias acendem automaticamente quando todos os armários defeituosos estiverem consertados.
2. **Sortear de quatro a seis armários quebrados por partida.** Cada armário recebe no máximo um defeito. Conferir se o estoque de cobre permite concluir qualquer sorteio e se o manual e a interface acompanham o total de reparos.
3. **Abrir o vão da janela.** Recortar a chapa do casco na área do vidro, acertar a moldura e a colisão e definir a vista do outro lado.
4. **Modelar e instalar os geradores.** Substituir o volume provisório `Motor Eletrica` por modelos low-poly com espaço para circulação e pontos de ligação para a tubulação.
5. **Dar destino a todos os tubos.** Ligar ramais e tubulações a equipamentos, coletores ou passagens pelas anteparas. Onde a linha terminar, modelar o fechamento correspondente.
6. **Refinar e povoar a área.** Acrescentar detalhes industriais nas laterais, conferir a leitura dos percursos e ajustar luminárias e esconderijos em primeira pessoa.

Na validação da próxima etapa, executar partidas com quatro, cinco e seis defeitos. Conferir que a sala continua apagada após os reparos parciais, acende no último conserto e conserva o estado ao sair e voltar à cena. Percorrer os dois níveis para conferir a janela, os geradores e o destino dos tubos.
