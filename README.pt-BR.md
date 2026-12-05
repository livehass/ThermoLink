# ThermoLink

<p align="center">
  <a href="README.md">English</a> · <b>Português (Brasil)</b>
</p>

<p align="center">
  <img src="ThermoLink/assets/thermolink-logo.svg" alt="Logo do ThermoLink" width="420" />
</p>

<p align="center">
  <b>Monitoramento de hardware de código aberto e controle de display USB HID para coolers de CPU com display digital.</b>
</p>

<p align="center">
  <a href="https://github.com/livehass/ThermoLink/actions/workflows/build.yml">
  <img src="https://github.com/livehass/ThermoLink/actions/workflows/build.yml/badge.svg?branch=main" alt="Build and Test" />
</a>
  <img src="https://img.shields.io/badge/tests-45%20passed%20locally-brightgreen?style=flat-square" alt="45 testes aprovados localmente" />
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4?style=flat-square&logo=dotnet&logoColor=white" alt=".NET 10" />
  <img src="https://img.shields.io/badge/C%23-language-239120?style=flat-square" alt="C sharp" />
  <img src="https://img.shields.io/badge/platform-Windows-0078D4?style=flat-square" alt="Windows" />
  <a href="LICENSE.txt"><img src="https://img.shields.io/badge/license-Apache%202.0-blue?style=flat-square" alt="Licença Apache 2.0" /></a>
  <img src="https://img.shields.io/badge/development-v0.1.2-orange?style=flat-square" alt="Versão de desenvolvimento 0.1.2" />
</p>


<p align="center">
  <a href="https://github.com/livehass/ThermoLink/releases">
    <img src="https://img.shields.io/badge/Download-ThermoLink-0078D4?style=for-the-badge&logo=windows&logoColor=white" alt="Baixar o ThermoLink" />
  </a>
</p>


## Visão geral

O **ThermoLink** é um aplicativo para Windows escrito em C# e .NET 10 que lê a temperatura real da CPU e a envia para displays de coolers digitais compatíveis via USB HID.

Desenvolvido originalmente para o **Husky Glacier**, o ThermoLink quer ser uma alternativa leve e de código aberto aos utilitários dos fabricantes, como o `SendTemp`, com uma arquitetura extensível para outros controladores de display.

O projeto está em desenvolvimento ativo. A versão de desenvolvimento atual é a **0.1.2**.

## Recursos

- Detecção automática dos controladores USB HID suportados.
- Monitoramento da temperatura da CPU em tempo real com o LibreHardwareMonitor.
- Escolha do sensor de temperatura por prioridade, para os nomes de sensores da AMD e da Intel.
- Arquitetura modular de drivers de display.
- Leitura dos descritores USB e escolha do perfil do cooler comercial.
- Reconexão automática após as falhas de comunicação USB suportadas.
- Configuração persistente em JSON e intervalos de monitoramento configuráveis.
- Logs estruturados com Serilog e arquivos de log rotativos.
- Encerramento seguro com `Ctrl+C`.
- Testes automatizados com xUnit.

## Compatibilidade de hardware

O ThermoLink é voltado para displays de coolers de CPU digitais baseados em controladores USB HID compatíveis. Só o Husky Glacier foi validado fisicamente com o ThermoLink. Os outros modelos abaixo são candidatos para testes da comunidade, não dispositivos com compatibilidade garantida.

| Imagem | Cooler | USB VID:PID | Status |
| :---: | --- | --- | --- |
| <a href="https://www.magazineluiza.com.br/water-cooler-husky-glacier-iluminacao-argb-240mm-amd-e-intel-preto-hwt600pt/p/kd3989bk2c/in/waco/?seller_id=kabum"><img src="https://images3.kabum.com.br/produtos/fotos/593863/water-cooler-husky-glacier-iluminacao-argb-240mm-amd-e-intel-preto-hwt600pt_1778609645_gg.jpg" width="64" alt="Husky Glacier" /></a> | **Husky Glacier** | `AA88:8666` | 🟢 **Testado e funcionando** |
| <img src="https://images.tcdn.com.br/img/img_prod/313499/water_cooler_rise_mode_aura_ice_argb_240mm_branco_rm_wai_02_argb_19644_3_88e49dfa8add0e8fe5d287861fd45cda.jpg" width="64" alt="Rise Mode Aura Ice White" /> | [Rise Mode Aura Ice White (240/360 mm)](https://www.risemode.com/water-cooler) | `AA88:8666` candidato | 🟡 Ainda não testado |
| <img src="https://images1.kabum.com.br/produtos/fotos/495961/water-cooler-rise-mode-aura-ice-black-argb-360mm-amd-intel-preto-rm-waib-06-argb_1713870860_gg.jpg" width="64" alt="Rise Mode Aura Ice Black" /> | [Rise Mode Aura Ice Black (240/360 mm)](https://www.risemode.com/water-cooler) | A verificar | 🟡 Ainda não testado |
| <img src="https://media.pichau.com.br/media/catalog/product/cache/2f958555330323e505eba7ce930bdf27/m/c/mcr-mtc120-bk015.jpg" width="64" alt="Mancer Mystic G1 120 Black" /> | [Mancer Mystic G1 120 mm preto](https://www.pichau.com.br/water-cooler-mancer-mystic-g1-argb-120mm-preto-mcr-mtc120-bk01) | A verificar | 🟡 Ainda não testado |
| <img src="https://media.pichau.com.br/media/catalog/product/cache/2f958555330323e505eba7ce930bdf27/m/c/mcr-mtc120-wh01.jpg" width="64" alt="Mancer Mystic G1 120 White" /> | [Mancer Mystic G1 120 mm branco](https://www.pichau.com.br/water-cooler-mancer-mystic-g1-argb-120mm-branco-mcr-mtc120-wh01) | A verificar | 🟡 Ainda não testado |
| <img src="https://static.doocacommerce.com.br/chipbyte/product/water-cooler-mancer-mystic-g1-preto-240mm-display-lcd-argb-mcr-mtc240-bk01-1763989792178_1000x1000%2Bfill_ffffff.jpg" width="64" alt="Mancer Mystic G1 240 Black" /> | [Mancer Mystic G1 240 mm preto](https://www.pichau.com.br/water-cooler-mancer-mystic-g1-argb-240mm-preto-mcr-mtc240-bk01) | A verificar | 🟡 Ainda não testado |
| <img src="https://media.pichau.com.br/media/catalog/product/cache/2f958555330323e505eba7ce930bdf27/m/c/mcr-mtc240-wh0115.jpg" width="64" alt="Mancer Mystic G1 240 White" /> | [Mancer Mystic G1 240 mm branco](https://www.pichau.com.br/water-cooler-mancer-mystic-g1-argb-240mm-branco-mcr-mtc240-wh01) | A verificar | 🟡 Ainda não testado |
| <img src="https://media.pichau.com.br/media/catalog/product/cache/2f958555330323e505eba7ce930bdf27/m/c/mcr-mtc360-bk012.jpg" width="64" alt="Mancer Mystic G1 360 Black" /> | [Mancer Mystic G1 360 mm preto](https://www.pichau.com.br/water-cooler-mancer-mystic-g1-argb-360mm-preto-mcr-mtc360-bk01) | A verificar | 🟡 Ainda não testado |
| <img src="https://media.pichau.com.br/media/catalog/product/cache/2f958555330323e505eba7ce930bdf27/m/c/mcr-mtc360-wh01.jpg" width="64" alt="Mancer Mystic G1 360 White" /> | [Mancer Mystic G1 360 mm branco](https://www.pichau.com.br/water-cooler-mancer-mystic-g1-argb-360mm-branco-mcr-mtc360-wh01) | A verificar | 🟡 Ainda não testado |
| — | SuperFrame Digital OEM (modelo a confirmar) | A verificar | 🟡 Ainda não testado |
| — | Alseye Digital OEM (modelo a confirmar) | A verificar | 🟡 Ainda não testado |

### Controladores USB suportados

| USB VID:PID | Status |
| --- | --- |
| `AA88:8666` | 🟢 Validado no Husky Glacier |
| `AA88:8667` | 🟠 Experimental — só se você ativar |
| `AA88:8668` | 🟠 Experimental — só se você ativar |

O Husky Glacier foi testado num AMD Ryzen 5 7600 usando o sensor `Core (Tctl/Tdie)`. A escolha de sensor da Intel está implementada, mas ainda não foi validada em hardware Intel de verdade.

> **Importante:** Um display com aparência parecida não garante compatibilidade de protocolo. Modelos comerciais podem compartilhar identificadores USB, e revisões diferentes do mesmo modelo podem usar controladores diferentes. As fotos dos produtos são ilustrativas. Um modelo listado aqui não está necessariamente disponível como perfil selecionável no aplicativo.

### Protocolo USB verificado

| Propriedade | Valor |
| --- | --- |
| Descritor do fabricante do controlador | `铭研科技` (Mingyan Technology) |
| Descritor do produto USB | `温度显示HID设备` (Temperature Display HID Device) |
| Transporte | USB HID |
| Vendor ID | `0xAA88` |
| Product ID | `0x8666` |
| Revisão USB | `1.0` |
| Tamanho do output report | 11 bytes |

O output report validado usa o byte 0 como report ID (`0x00`), o byte 1 como a temperatura da CPU arredondada (limitada a 0–99) e zeros nos bytes restantes. Esse report foi validado fisicamente só no Husky Glacier.

### Ajude a ampliar a compatibilidade

Se você tem um dos coolers digitais da lista ou um parecido, [abra uma issue de compatibilidade de hardware](https://github.com/livehass/ThermoLink/issues/new) com o modelo comercial exato, o VID/PID USB, os descritores USB, o tamanho do output report e o comportamento que você viu no display. Não informe como funcionando um modelo que não foi testado.

Pesquisas de protocolo relacionadas: [Vizzor](https://github.com/thegodKoDDa/vizzor), [cpu-cooler-rs](https://github.com/martiniano/cpu-cooler-rs) e [cpu-cooler](https://github.com/martiniano/cpu-cooler). As imagens dos produtos levam às lojas ou vêm delas; elas não comprovam compatibilidade USB.


## Primeiros passos

### Requisitos

- Windows e o SDK do .NET 10 (para compilar a partir do código-fonte).
- Privilégios de administrador para o monitoramento de hardware.
- PawnIO instalado e disponível, quando o LibreHardwareMonitor exigir.
- Um display de cooler USB HID compatível.
- Feche programas concorrentes dos fabricantes, como o `SendTemp`, antes de rodar o ThermoLink.

### Compilar e rodar

Abra o PowerShell como administrador:

```powershell
git clone https://github.com/livehass/ThermoLink.git
cd ThermoLink
dotnet restore .\ThermoLink.slnx
dotnet build .\ThermoLink.slnx
dotnet run --project .\ThermoLink\ThermoLink.csproj
```

### Escolha o seu cooler

```powershell
dotnet run --project .\ThermoLink\ThermoLink.csproj -- --model=husky-glacier
```

O perfil escolhido é salvo e reutilizado nas próximas vezes. Para voltar à identificação automática, use `--model=auto`.

| Argumento da linha de comando | Descrição |
| --- | --- |
| `--model=husky-glacier` | Escolhe e salva o perfil do Husky Glacier. |
| `--model=rise-mode-aura-ice` | Escolhe o perfil do Rise Mode, ainda não verificado. |
| `--model=auto` | Apaga a escolha manual. |
| `--experimental` | Ativa os IDs de controladores experimentais nesta execução. |
| `--reset-settings` | Restaura a configuração padrão e começa o monitoramento. |

Aperte `Ctrl+C` para parar o monitoramento.

## Configuração e logs

As configurações do usuário ficam em `%LOCALAPPDATA%\ThermoLink\appsettings.json`:

```json
{
  "selectedModel": "husky-glacier",
  "updateIntervalMs": 1000,
  "reconnectIntervalMs": 3000
}
```

- Intervalo de atualização: 500–1.000 ms.
- Intervalo de reconexão: 1.000–60.000 ms.
- Logs: `%LOCALAPPDATA%\ThermoLink\logs`.
- Rotação dos logs: diária ou ao atingir 5 MiB, guardando até sete arquivos.

Mudanças na configuração só valem depois de reiniciar o aplicativo. O exemplo acima usa o perfil do Husky Glacier; o perfil padrão é `null` (identificação automática).

## Arquitetura

```mermaid
flowchart TD
    A[Program] --> B[MonitorService]
    A --> C[SettingsService]
    A --> D[LoggingService]
    B --> E[TemperatureService]
    E --> F[CpuTemperatureSelector]
    B --> G[DeviceManager]
    G --> H[ICoolerDisplay]
    H --> I[MingyanDisplay]
    B --> J[DeviceIdentifier]
    J --> K[DeviceRegistry]
    I --> L[USB HID Display]
    E --> M[LibreHardwareMonitor]
```

A arquitetura separa o acesso ao hardware, a escolha do sensor, a identificação do dispositivo comercial, as configurações do aplicativo e o monitoramento. Novos drivers de display podem implementar `ICoolerDisplay` sem reescrever o loop de monitoramento.

## Estrutura do projeto

```text
ThermoLink/
├── ThermoLink/
│   ├── Devices/
│   ├── Interfaces/
│   ├── Models/
│   ├── Services/
│   ├── assets/
│   ├── Program.cs
│   └── ThermoLink.csproj
├── ThermoLink.Tests/
│   ├── Services/
│   └── ThermoLink.Tests.csproj
├── ThermoLink.slnx
├── LICENSE.txt
└── README.md
```

## Testes automatizados

A suíte de testes atual tem 45 casos de teste. Todos os 45 passaram na validação local da v0.1.1.

| Área testada | Casos |
| --- | ---: |
| Prioridades dos sensores da CPU | 16 |
| Identificação de dispositivos | 8 |
| Registro de dispositivos | 6 |
| Validação e persistência das configurações | 15 |
| **Total** | **45** |

```powershell
dotnet test .\ThermoLink.slnx
```

Para coletar a cobertura de código:

```powershell
dotnet test .\ThermoLink.slnx --collect:"XPlat Code Coverage"
```

Esses testes não precisam do cooler físico. A taxa de aprovação local não é uma medida de cobertura de código; a comunicação USB real e a recuperação de falhas ainda precisam de validação própria. A integração contínua usa GitHub Actions, com builds, testes e relatórios de cobertura de código automáticos.

## Tecnologias

| Componente | Tecnologia |
| --- | --- |
| Linguagem e runtime | C# / .NET 10 |
| Comunicação USB | HidSharp |
| Monitoramento de hardware | LibreHardwareMonitorLib / PawnIO |
| Logs | Serilog / Serilog.Sinks.File |
| Configuração | System.Text.Json |
| Testes | xUnit / Coverlet |
| Controle de versão | Git / GitHub |

## Limitações atuais

- Aplicativo só para Windows, que exige privilégios de administrador.
- Só o Husky Glacier foi validado em hardware de cooler físico.
- Uma conexão de cooler ativa por vez.
- A identificação do modelo comercial depende de os descritores USB estarem disponíveis.
- A reconexão automática está implementada; a recuperação de falhas USB reais ainda precisa de mais validação.
- Ainda não há interface gráfica nem instalador.
- O controle de velocidade das ventoinhas e da bomba está fora do escopo atual.

## Roadmap

- [x] Comunicação com o display de temperatura via USB HID.
- [x] Arquitetura modular de drivers e detecção de controladores.
- [x] Escolha do sensor da CPU por prioridade.
- [x] Implementação da reconexão automática.
- [x] Metadados USB e perfis de coolers comerciais.
- [x] Configuração persistente e logs estruturados.
- [x] Testes automatizados dos serviços principais com xUnit.
- [x] Integração contínua com GitHub Actions e relatórios de cobertura de código.
- [ ] Testes automatizados de falha e reconexão USB.
- [ ] Interface gráfica em WPF com MVVM.
- [ ] Integração com a bandeja do sistema e opções de inicialização.
- [ ] Benchmarks de desempenho e suporte a mais dispositivos.
- [ ] Versão estável pública e instalador.

## Como contribuir

Issues, relatos de compatibilidade de hardware e pull requests são bem-vindos. Ao relatar um cooler novo, inclua o modelo comercial, o VID/PID, o tamanho do output report e o comportamento observado. Não afirme compatibilidade de hardware sem validação.

Use branches focadas em uma mudança, rode os testes automatizados e descreva no pull request as mudanças e os passos de validação.

## Agradecimentos

Obrigado aos projetos de código aberto [HidSharp](https://github.com/IntergatedCircuits/HidSharp), [LibreHardwareMonitor](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor), [Serilog](https://github.com/serilog/serilog) e [xUnit](https://github.com/xunit/xunit). As pesquisas de protocolo relacionadas incluem [cpu-cooler-rs](https://github.com/martiniano/cpu-cooler-rs), [cpu-cooler](https://github.com/martiniano/cpu-cooler) e [Vizzor](https://github.com/thegodKoDDa/vizzor).

## Licença

O ThermoLink é licenciado sob a [Apache License 2.0](LICENSE.txt).

Este projeto é independente e não tem vínculo com os fabricantes de coolers citados acima.

### Participe

- [Good First Issues](https://github.com/livehass/ThermoLink/issues?q=is%3Aissue+is%3Aopen+label%3A%22good+first+issue%22)
- [Help Wanted](https://github.com/livehass/ThermoLink/issues?q=is%3Aissue+is%3Aopen+label%3A%22help+wanted%22)
- [Todas as issues abertas](https://github.com/livehass/ThermoLink/issues)

Novos contribuidores são bem-vindos!
