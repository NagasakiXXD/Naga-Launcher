<div align="center">

# 🌴 NAGA LAUNCHER `v1.3.0` — GTA VI Edition

**Launcher completo de alta performance para GTA VI no PC — visual GTA VI Vice City, Mapa & Menus sem lag com XeFG, Overlay HUD exclusivo do jogo com FPS real + VRAM + CPU °C, Limitador de VRAM, Auto-Limpeza de RAM, Perfis de GPU em 1 clique, Gerenciador de Mods, Backup de Saves, Discord RPC e Auto-Updater.**

![Version](https://img.shields.io/badge/Versão-v1.3.0-FF2E93?style=for-the-badge)
![Platform](https://img.shields.io/badge/Windows-10%20%2F%2011%20x64-7B2CBF?style=for-the-badge)
![OptiScaler](https://img.shields.io/badge/OptiScaler-DLSS%20%7C%20FSR%204.1.1%20%7C%20XeFG-FF7A3D?style=for-the-badge)
![Discord RPC](https://img.shields.io/badge/Discord%20RPC-Automático-00E5FF?style=for-the-badge)

</div>

---

## 📦 Download

| Arquivo | Tamanho | Conteúdo |
| :--- | :---: | :--- |
| **[`Naga-Launcher-v1.3.0-GTA-VI.zip`](https://github.com/NagasakiXXD/Naga-Launcher/releases/download/1.3.0/Naga-Launcher-v1.3.0-GTA-VI.zip)** | ~549 MB | **Pacote completo** — `NAGA Launcher.exe`, motor `engine\naga.exe`, OptiScaler 10 + `MFGUnlocker`, FSR 4.1.1 HLX, DLSS, XeSS/XeFG, VISE 0.5.2 e Discord RPC |


## ✨ Novidades e Correções da `v1.3.0`

### 🗺️ Mapa e Menus de Pausa Sem Travamentos (Fix Definitivo)
- **Frame Generation migrado para `FGOutput = XeFG`** conectado diretamente ao `MFGUnlocker` (2x / 3x / 4x MFG), eliminando o erro `eWarnOutOfVRAM` do NVIDIA Streamline que derrubava o FPS para ~17 FPS toda vez que o Mapa ou Menu de Pausa era aberto.
- **Swapchain preservado na transição de menus:** `AllowedFrameAhead = 3`, `PreserveSwapChain = true`, `SkipResizeBuffers = true`, `SkipReset = true` e `DisableHUDFix = true` para evitar quedas de FPS e recriação de shaders ao abrir/fechar o Mapa.
- **Log assíncrono (`async_log = on` + `LogToFile = false`):** elimina travadinhas causadas por gravação de log em disco durante a gameplay.

### 📊 Overlay HUD Inteligente (Tecla `/`)
- **Exclusivo do jogo (`naga.exe`):** inicia automaticamente ao abrir o jogo, **some sozinho no Alt+Tab** (nunca aparece fora do jogo) e volta ao retornar para a janela do GTA VI.
- **FPS real pós-Frame Gen:** leitura direta ao vivo do OptiScaler / XeFG (`flip_queue_stats`), sem cair para o FPS base.
- **Novas métricas em tempo real:**
  - **VRAM usada (`ex.: 5.1/6.0 GB`)** via NVML (NVIDIA).
  - **Temperatura da CPU (°C)** com suporte automático a **MSI Afterburner** (`MAHMSharedMemory`) e **LibreHardwareMonitor**.
  - **FPS**, **Frametime (`ms`)**, **GPU % / °C**, **CPU % / °C** e **RAM (`GB`)**.
- Visual minimalista translúcido (20% de opacidade) colado no topo da tela, 100% click-through e configurável em **Ferramentas**.

### 🛡️ Aba **Desempenho** Renovada
- **Barra de Status Ativo no topo:** mostra na hora qual **Perfil**, **Limite de VRAM** e **Upscaler / Frame Gen** estão aplicados.
- **Limitador de VRAM (`80%` / `90%` / `95%` / Livre):** ajusta automaticamente `stream_budget`, `copy_budget`, `slab_reuse` e cache de mips proporcional à sua GPU (com `unmap_evict = off` para evitar crashes `0xC0000005` no driver NVIDIA).
- **Auto-Limpeza de Memória RAM:**
  - Limpa automaticamente ao atingir **80%** ou **90%** de uso de RAM e/ou de tempos em tempos (**30 min** / **1 hora**), além do botão **Limpar Agora**.
  - Limpa apenas processos em segundo plano e a Standby List do Windows — **nunca mexe no `naga.exe` nem no OBS**, evitando travadas.
- **4 Perfis de GPU em 1 Clique:**
  - **🚀 4 GB — Ultra Fluido:** `30 FPS` • `Stream 1100 MB` • `FSR Balanced` • `Draw 60%` • `FG Off`
  - **🛡️ 6 GB — Zero Crash / OBS (Recomendado):** `60 FPS` • `Stream 1100 MB` • `DLSS Quality` • `Draw 65%` • `FG 2X`
  - **⚡ 6 GB — Máximo FPS 4X (MFG):** `60 FPS` • `Stream 1100 MB` • `DLSS Quality` • `Draw 60%` • `FG 4X`
  - **👑 8 GB+ — Qualidade Alta:** `60 FPS` • `Stream 2048 MB` • `DLSS Quality` • `Draw 85%` • `FG 2X`
- **Seletor Rápido de Upscaler & Frame Gen:** troque entre **FSR 4.1.1 HLX / DLSS / XeSS** e **OFF / 2x / 3x / 4x (MFG)** com 1 clique.
- **★ Meu Perfil Personalizado (1 Slot):** salve todas as suas configurações atuais (`options.ini` + `settings.ini` + `OptiScaler.ini`) com resumo detalhado e botões para **Aplicar**, **Trocar** ou **Apagar**.

### 🧩 Mods, Saves, Controles, Shaders & Conflitos
- **Gerenciador de Mods (`mods\`):** liste, ative/desative (`.disabled`), importe e remova mods `.asi` / `.dll` direto pelo launcher.
- **Backup & Restauração de Saves em 1 clique:** cria backups com data/hora em `data\backups\` para nunca perder seu progresso.
- **Editor Visual de Controles (`bindings.ini`):** sliders de sensibilidade de câmera e mira + remapeamento rápido (**Nitro/Buzina no `Ctrl`**, **Farol no `H`**, **Avião: `S` sobe, `W` desce, `Mouse1` acelera, `Mouse2` freia**).
- **⚡ Compilar Shaders Offline:** pré-compila shaders e pipelines com o jogo fechado (`fast`, `balanced` ou `full`) com barra de progresso e ETA.
- **Detector Automático de Conflitos:** verifica antes de abrir o jogo se o **RivaTuner (RTSS)** está injetando no `naga.exe` (ignora automaticamente se estiver em `None`), se o **HAGS** está ativado ou se a **memória virtual** está abaixo de 32 GB.
- **Auto-Updater Real (GitLab):** detecta novas versões, baixa e aplica a atualização mantendo seu `game-dir.txt`, `saves\`, `backups\` e `cache-naga\` intactos.

### 💬 Discord Rich Presence
- Exibe automaticamente no seu perfil do Discord: **`N A G A Launcher • Versão v1.3.0`** com o ícone oficial **NAGA** e tempo de jogo ao vivo (pode ser ligado/desligado no launcher).

---

## ⌨️ Atalhos no Jogo

| Tecla | Função |
| :---: | :--- |
| **`/`** | Mostrar / ocultar o **Overlay HUD** *(somente dentro do jogo)* |
| **`F10`** | Menu de gráficos e configurações do motor |
| **`Insert`** | Menu do **OptiScaler** |
| **`Ctrl`** | Nitro / Buzina em veículos |
| **`H`** | Faróis do veículo |
| **`F8`** | Auto-centralização da câmera no carro |
| **`[` / `]`** | Ajustar sensibilidade de mira ao vivo |

---

## 📥 Como Instalar / Atualizar

1. Baixe **`Naga-Launcher-v1.3.0-GTA-VI.zip`** e extraia fora da pasta do jogo *(ou extraia por cima da sua pasta atual do NAGA Launcher — seus saves e `game-dir.txt` não serão apagados)*.
2. Abra **`NAGA Launcher.exe`**.
3. Em **Configurações**, selecione a pasta do jogo (`game_scarlett_master.exe`) se for a primeira vez.
4. *(Placas NVIDIA 6–10 GB)* Em **Ferramentas**, clique uma vez em **Aplicar Correção NVIDIA (Admin)**.
5. Escolha seu perfil na aba **Desempenho** e clique em **▶ JOGAR GTA VI**!

---

## 💜 Apoie o Projeto

**Criado e desenvolvido por N A G A**

Se o NAGA Launcher te ajudou a rodar o GTA VI mais liso e sem crashes, apoie o projeto via **PIX**:

> 🔑 **Chave PIX:** `contato.luisbatista@gmail.com`

---

> ⚠️ **Aviso:** Nenhum arquivo do jogo está incluso neste pacote. Você precisa possuir sua própria cópia do jogo.

## 📜 Licenças & Créditos
- **Motor base e scripts:** distribuídos sob [GPL-3.0-or-later](LICENSE.txt).
- **Iluminação sem Ray Tracing:** baseada em *Darner* por TrustNo1 (GPL-3.0-or-later).
- **NAGA Launcher:** interface, overlay, otimizações e ferramentas criadas para este projeto (`src/NagaLauncher.cs`).
