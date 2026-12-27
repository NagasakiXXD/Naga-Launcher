NAGA v1.1.6 - Windows NVIDIA

AVISO: as configuracoes vem no padrao. Esta NAO e a versao final e pode apresentar bugs.

Nenhum arquivo do jogo incluso. Voce precisa da sua propria copia do jogo.

=== PT-BR ===

COMO USAR O LAUNCHER
1. Extraia o zip inteiro numa pasta sua (fora da pasta do jogo; nao rode de dentro do WinRAR).
2. Abra o Naga Launcher.exe da pasta principal.
3. Na pagina inicial, veja Requisitos do PC. Se algo estiver em amarelo, clique em Baixar e instale.
4. Em Instalacoes, a pasta do NAGA ja vem escolhida. Escolha o game_scarlett_master.exe do seu jogo e clique
   em Aplicar configuracoes.
5. Placas de 6 a 10 GB: na pagina inicial, em Correcao de crash NVIDIA, clique em Aplicar correcao (de novo se trocar o driver; pede
   administrador). Poe o heap de shaders em 1024 MiB, contra o crash 0x887A0005.
6. Inicie o jogo em Jogar. Na primeira abertura as pipelines sao compiladas para a sua placa.
7. Para fechar, use o botao de parar do launcher (salve antes) ou feche o jogo normalmente.

O QUE MAIS TEM NO LAUNCHER
- Desempenho: configuracoes, OptiScaler, MVFG, baixar / verificar o Intel XeSS e limpar os shaders do driver.
- Instalacoes, Partidas salvas, Controles, Mods, Armazenamento, Diagnostico e Registros.
- Seis idiomas.
Sem o launcher: rode bin\configure.cmd uma vez e depois naga.cmd.

NOVO NA v1.1.6
- Naga Launcher 2.0.1, por iBraga29. Ele usa sozinho a pasta de onde foi aberto, entao a pagina Desempenho nao fica
  mais vazia depois de trocar de versao.
- Requisitos do PC na pagina inicial do launcher: verde e Baixado, amarelo tem o botao Baixar, da Microsoft.
- Opcionais na mesma pagina: ANR FG (gera quadros com rede neural, 2x em qualquer placa; baixado da pagina oficial da
  Apex Compute), Intel XeSS e OptiScaler, com botao Baixar ou Ativar.
- As configuracoes vem no padrao. A configuracao do dev fica no topo de Desempenho, em Aplicar a configuracao.
- F10: a opcao so muda com Enter. Sair com Esc, F10, outra aba ou outra janela sem confirmar volta ao que estava.
- GTX 16xx, erro 0x887A0006: o jogo nao roda mais a parte dos raios onde a placa travava.
- XeSS: o filtro de pontos brilhantes agora vale tambem para ele (luz estourada em interiores).
- Placas RTX: interiores pretos. A luz de dentro das casas agora e a mesma das outras placas.
- Luz e sombra: a iluminacao e calculada em uma etapa so, contra luz e sombra piscando.
- Jason e Lucia pretos na tela de pausa: os dois recebem luz.
- Mouse: a camera gira mesmo quando o Windows nao entrega o movimento bruto do mouse.
- Resolucao: 1152x648, 1024x576, 960x540 e 640x360 no F10 e no launcher.
- Launcher: um arquivo de configuracao corrompido nao impede mais de abrir (erro de JSON).

PLACAS DE 4 GB (GTX 1650, RTX 3050 Laptop)
O NAGA reconhece a placa e usa sozinho 30 FPS, stream_budget 1100 e dyn_lod 15,19,0.5,0.65.
Para usar os valores do options.ini: card_preset = off.
F10: resolucao 1280x720, FSR Balanced, geracao de quadros desligada, texturas baixas, detalhe de textura
2 niveis abaixo. Medido por phoenixsummers2620 numa GTX 1650 (issue 53).

VEM DE OUTRA VERSAO DO NAGA?
Instale sempre do zero:
1. Guarde a pasta saves, que fica em data\7952987A.
2. Exclua a pasta antiga do NAGA e extraia a v1.1.6.
3. Cole os saves em data\7952987A\saves.

SEM SUPORTE
RX 580 / RX 570 (nao tem mais suporte), GTX 10xx e processadores sem AVX2 (ex.: i7-3770).

Logs: logs\play.log (cada execucao fica em logs\old). Mande esse arquivo ao relatar um problema.

=== EN ===

NOTICE: the settings come at their defaults. This is NOT the final version and may have bugs.

No game files are included. You need your own copy of the game.

HOW TO USE THE LAUNCHER
1. Extract the whole zip to a folder of yours (outside the game folder; do not run it from inside WinRAR).
2. Open Naga Launcher.exe in the main folder.
3. On the home page, look at PC requirements. If something is yellow, click Download and install it.
4. In Installations the NAGA folder is already picked. Pick your game's game_scarlett_master.exe and click
   Apply settings.
5. 6 to 10 GB cards: on the home page, under NVIDIA crash fix, click Apply fix (again if you change the driver; asks for administrator).
   It sets the shader heap at 1024 MiB, against the 0x887A0005 crash.
6. Start the game from Play. The first start compiles the pipelines for your card.
7. To close it, use the launcher's stop button (save first) or close the game as usual.

WHAT ELSE IS IN THE LAUNCHER
- Performance: settings, OptiScaler, MVFG, download / verify Intel XeSS and clear the driver's shaders.
- Installations, Saves, Controls, Mods, Diagnostics and Logs.
- Six languages.
Without the launcher: run bin\configure.cmd once, then naga.cmd.

NEW IN v1.1.6
- Naga Launcher 2.0.1, by iBraga29. It uses the folder it was opened from by itself, so the Performance page is no
  longer empty after changing versions.
- PC requirements on the launcher's home page: green is Installed, yellow has a Download button, from Microsoft.
- Optional parts on the same page: ANR FG (generates frames with a neural network, 2x on any card; downloaded from Apex
  Compute's own page), Intel XeSS and OptiScaler, with a Download or Enable button.
- The settings come at their defaults. The dev's settings are at the top of Performance, under Apply these settings.
- F10: an option only changes with Enter. Leaving with Esc, F10, another tab or another window without confirming
  puts it back.
- GTX 16xx, error 0x887A0006: the game no longer runs the ray step where the card hung.
- XeSS: the bright pixel filter now covers it too (blown out light indoors).
- RTX cards: black interiors. Rooms now get the same light as on the other cards.
- Light and shadow: the lighting is computed in a single step, against flickering light and shadow.
- Jason and Lucia black on the pause page: both are lit.
- Mouse: the camera turns even when Windows does not deliver the mouse's raw movement.
- Resolution: 1152x648, 1024x576, 960x540 and 640x360 in F10 and in the launcher.
- Launcher: a broken settings file no longer keeps it from opening (JSON error).

4 GB CARDS (GTX 1650, RTX 3050 Laptop)
NAGA recognises the card and uses 30 FPS, stream_budget 1100 and dyn_lod 15,19,0.5,0.65 by itself.
To use the values in options.ini: card_preset = off.
F10: resolution 1280x720, FSR Balanced, frame generation off, low textures, texture detail 2 levels down.
Measured by phoenixsummers2620 on a GTX 1650 (issue 53).

COMING FROM ANOTHER NAGA VERSION?
Always install from scratch:
1. Keep your saves folder, which is in data\7952987A.
2. Delete the old NAGA folder and extract v1.1.6.
3. Paste the saves into data\7952987A\saves.

NOT SUPPORTED
RX 580 / RX 570 (no longer supported), GTX 10xx and CPUs without AVX2 (e.g. i7-3770).

Logs: logs\play.log (each run is kept in logs\old). Send this file when reporting a problem.

THANKS / AGRADECIMENTOS
triggered02: indirect light under Proton / luz indireta no Proton (PR 93).
iBraga29 (Fluxer): Naga Launcher.
KevinVenancio / Blinqdoo: window and indoor fix / correcao das janelas e interiores (PR 55).

GPL-3.0-or-later. Source: https://github.com/nogueiraaaabb/naga (tag v1.1.6).
Third-party licenses: engine\licenses, engine\*\LICENSE*.
Lighting without ray tracing and MVFG: based on Darner by TrustNo1 (GPL-3.0-or-later).
OptiScaler 0.9.5: GPL-3.0, https://github.com/optiscaler/OptiScaler (engine\optiscaler).
Naga Launcher: Copyright (c) 2026 iBraga29, distributed with permission, not under the GPL (COPYRIGHT.txt).
