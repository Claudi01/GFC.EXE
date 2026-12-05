# Sala elétrica da Área de Carga

## Intenção da área

A elétrica fica no interior do cargueiro. A circulação estreita entre anteparas, armários e equipamentos deve passar a sensação de um espaço industrial fechado, úmido e pouco usado. O jogador chega com a energia desligada. A luz de proximidade revela os objetos mais próximos e a lanterna ilumina mais longe. A alavanca inicia o diagnóstico e a energia retorna automaticamente no último reparo.

## O que está na cena

| Elemento | Estado atual |
| --- | --- |
| Circulação | O térreo concentra a maior parte dos armários. A escada em dois lances liga o térreo à passarela, onde ficam a central, o manual e a janela. Os degraus e o patamar têm chapa de aço xadrez grafite, com desgaste nas quinas dos degraus. Um guarda-corpo tubular protege as bordas abertas dos lances, o retorno do patamar e o vão da escada na passarela. |
| Anteparas e convés | As anteparas e o teto da passarela têm chapas azul-acinzentadas com desgaste leve. No térreo, as anteparas externas e as divisórias usam mapas distintos de ferrugem, tinta lascada, escorridos e sujeira. O teto tem pontos de condensação, e o piso concentra sujeira junto às paredes e aos equipamentos. A passarela tem piso de borracha grafite com relevo circular. O térreo tem aço pintado antiderrapante, duas tampas de inspeção embutidas e uma chapa xadrez ao pé da escada. A elétrica mantém três ralos de grade. |
| Equipamentos | Os armários verde-oliva têm indicadores de estado. A central acompanha a largura do vão da janela de observação, com carcaça de aço esmaltado cinza-claro, placas grafite com instrumentos e tampas laterais de inspeção. Um painel auxiliar de distribuição fica na parede leste, ligado visualmente à bandeja de cabos. Ao lado da janela, o alto-falante naval tem caixa de aço grafite, grade com sete fendas e conduíte superior. |
| Ambientação | No térreo, uma travessia suspensa liga as linhas de serviço oeste e leste. Os ramais terminam em flanges ou junto aos armários, e o teto reúne um duto retangular de ventilação e uma bandeja de cabos. A entrada tem um extintor de parede e o corredor oeste tem um painel de manutenção sobre os caixotes. Na passarela, uma linha suspensa liga a lateral leste à popa e uma bandeja de cabos recebe o ramal do armário superior. A prateleira de peças fica junto à grade de ventilação. |
| Brincadeira temporária | A foto com a legenda **“Little fofo esteve aqui”** está colada à antepara no fim do corredor ao lado dos geradores. É um detalhe 2D sem interação que recebe a luz da sala e da lanterna. |
| Iluminação | Oito plafons navais fixados diretamente ao teto iluminam o térreo, a escada e a passarela. Os difusores e as luzes voltadas para baixo acendem no último reparo. Durante o diagnóstico, o indicador do defeito atual ajuda a localizar o próximo armário e a lanterna continua disponível. A aba Scene tem uma iluminação de prévia própria. |
| Ferramentas | O cobre, a chave de fenda e o alicate estão soltos em pontos distintos do térreo e da passarela. O jogador os recolhe com **E**. |

## Puzzle

O acesso à elétrica é pela porta emperrada, aberta com o pé de cabra. Na passarela, o manual junto à alavanca explica os três tipos de reparo. Ao iniciar o diagnóstico de uma nova partida, o jogo sorteia de quatro a seis armários com defeito, com pelo menos um de cada tipo. O primeiro defeito na ordem do circuito indica o reparo da vez. O diagnóstico passa para o próximo defeito após cada acerto. O cobre é consumido quando o reparo correspondente termina com sucesso. O alicate e a chave de fenda são reutilizáveis.

O [guia do puzzle](PuzzleEletrica_AtivacaoConsole.md) reúne os controles, os IDs dos armários e as referências serializadas.

## Onde editar

- Cena `Assets/Scenes/Parte 1/Aréa de Carga.unity`.
- Ambientação em `Salas/Eletrica/Acabamento da eletrica`.
- Guarda-corpo em `Salas/Eletrica/Acabamento da eletrica/Guarda-corpo da escada`. Cada trecho tem seu próprio colisor.
- Instalações suspensas e equipamentos de parede em `Salas/Eletrica/Acabamento da eletrica/Infraestrutura do terreo`. A rede de serviço complementa a tubulação dos armários em `Modelos Eletrica (posicionados)/Tubulacao`.
- Rede de serviço e bandeja superior em `Salas/Eletrica/Acabamento da eletrica/Infraestrutura da passarela`.
- Iluminação em `Salas/Eletrica/Acabamento da eletrica/Plafons navais de teto`.
- Coletáveis em `Salas/Eletrica/Ferramentas perdidas`.
- Central em `Modelos eletrica/CONTROL_CONSOLE_STRAIGHT` e armários em `Modelos Eletrica (posicionados)/Armarios`.
- Modelos e materiais em `Assets/Models/itens/AcabamentoEletrica` e `Assets/Models/itens/FerramentasEletrica`.

## Roteiro para o próximo teste

1. Abra a Área de Carga em Play Mode e entre na elétrica. Com a lanterna descarregada, confira se a luz de proximidade acompanha o jogador e permite distinguir o chão e os objetos ao alcance. Ligue a lanterna e percorra os corredores até as frentes dos armários.
2. Suba pela escada e confira se o guarda-corpo bloqueia a passagem lateral nos dois lances e se a curva no patamar e a saída para a passarela continuam livres. Abra o manual com **E** e inicie o diagnóstico. Confira se o indicador do primeiro defeito é visível enquanto as luminárias da sala continuam apagadas.
3. Procure e colete as três ferramentas. Observe se as posições parecem naturais e se a interação é fácil quando o item é encontrado.
4. Confira o total de quatro a seis defeitos no console e resolva todos na ordem indicada pelos armários. Confira se o defeito seguinte aparece após cada reparo parcial e se a sala acende automaticamente após o último. Ao retornar à cena na mesma partida, confira se o progresso foi preservado. Para observar outro sorteio, inicie uma nova partida.

## Próxima etapa

1. **Ligar a energia após o último reparo — implementado.** A alavanca inicia o diagnóstico, os reparos ocorrem no escuro e as luminárias acendem automaticamente quando todos os armários defeituosos estiverem consertados.
2. **Sortear de quatro a seis armários quebrados por partida — implementado.** Cada armário recebe no máximo um defeito. O teto de três ocorrências por tipo faz com que três unidades de cobre cubram qualquer sorteio. O console mostra o número de reparados e o total.
3. **Janela e passarela.** O vidro e a moldura ocupam o vão da antepara norte. A central, o manual e a alavanca foram para baixo da janela. A tubulação superior, a prateleira de peças e a grade de ventilação ocupam a lateral leste. As dimensões do encaixe e as referências da cena foram conferidas nos arquivos, com a revisão em primeira pessoa ainda pendente.
4. **Remapear e refinar a elétrica.** O térreo ganhou uma travessia de serviço, duto de ventilação, bandeja de cabos, extintor e painel de manutenção. Os plafons de teto atendem os dois níveis e o vão da escada. A aparência, a distribuição da luz e os percursos em primeira pessoa ainda precisam de revisão em Play Mode.
5. **Dar destino aos tubos.** As linhas do térreo e da passarela foram ligadas ou receberam flanges nos pontos de passagem pelo piso, pelo teto e pelas anteparas. Os encaixes dos futuros geradores serão definidos junto com os modelos.
6. **Modelar e instalar os geradores.** Substituir o volume provisório `Motor Eletrica` por modelos low-poly com espaço para circulação e pontos de ligação para a tubulação.

Na validação da próxima etapa, executar partidas com quatro, cinco e seis defeitos. Conferir que a sala continua apagada após os reparos parciais, acende no último conserto e conserva o estado ao sair e voltar à cena. Percorrer os dois níveis para conferir a janela, os geradores e o destino dos tubos.

### Referência visual da Praia

A cena `Praia.unity` combina neblina preta, iluminação geral azul-acinzentada fraca e faróis âmbar concentrados. O mar tem textura de baixa resolução, e pinheiros, destroços e o cargueiro marcam o percurso pela silhueta.

Na elétrica, os estudos usam chapas de aço úmidas, armários oliva e cantos escuros. Antes do último reparo, o feixe da lanterna revela a rota e a janela. Depois do reparo, luminárias âmbar no teto destacam o console e o corredor em pontos localizados.
