# EnergyMonitor - Monitoramento de Eficiência Energética (ESG)

Este projeto é uma API desenvolvida em .NET 10 voltada para o pilar **Environmental (E)** do ESG. O objetivo é monitorar o consumo elétrico de sensores e garantir o compliance ambiental através de alertas de consumo elevado.

## 🚀 Tecnologias Utilizadas
* .NET 10 (ASP.NET Core)
* Entity Framework Core (In-Memory para Testes)
* XUnit e Gherkin (BDD)
* Docker & Docker Compose
* GitHub Actions (CI)

## 🧪 Estrutura de Testes Automatizados

A aplicação conta com testes de API e de comportamento (BDD) que validam:
1. **Caminho Feliz:** Cadastro de sensores e listagem de compliance.
2. **Caminhos de Falha:** Tentativa de cadastro duplicado (Conflict 409).
3. **Validação de Contrato:** Uso de JSON Schema para garantir que a API não quebre para os consumidores.

### Cenários BDD (Gherkin)
Localizados em: `EnergyMonitor.Tests/Features/EnergyMonitoring.feature`
* **Cenário 1:** Cadastro de novo sensor com sucesso.
* **Cenário 2:** Impedir duplicidade de `DeviceCode`.
* **Cenário 3:** Listagem de sensores em conformidade (consumo < 50kW).

## 🛠️ Como Executar os Testes

### Localmente
Para rodar os testes na sua máquina, navegue até a raiz do projeto e use:
```bash
dotnet test