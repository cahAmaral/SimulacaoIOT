# Projeto IoT – Simulação de Pátio de Motos


RM INTEGRANTES
rm558012
rm556999
rm558301


## Descrição
Este projeto simula o controle de entrada, saída e setorização de motos em um pátio, utilizando uma abordagem IoT.  
- Simulação de sensores/atuadores de motos  
- Backend em C#/.NET com API REST  
- Dashboard em Razor Pages mostrando setores e histórico em tempo real  
- Persistência dos dados em banco relacional (Oracle/SQL Server)

## Tecnologias Utilizadas
- C# / .NET 7  
- ASP.NET Core Web API  
- Razor Pages + TagHelpers  
- Banco de dados relacional (Oracle/SQL Server)  
- Simulação de dispositivos IoT via scripts internos

## Como Rodar
1. Abra o projeto no Visual Studio ou Rider.  
2. Configure a conexão com o banco de dados (se necessário).  
3. Execute o backend (F5 ou botão Run).  
4. Abra a página do dashboard no navegador (`https://localhost:5001/Dashboard` ou similar).

## Simulação de Dispositivos
- O projeto inclui métodos que simulam a entrada e saída de **3 motos**:  
  - Moto 1 → Setor A1  
  - Moto 2 → Setor B1  
  - Moto 3 → Setor C1  
- A cada 2-4 segundos, as motos “se movem” e os dados são enviados para o backend.  
- O dashboard atualiza automaticamente os setores e registra o histórico.

## Funcionalidades
- Controle de entrada e saída das motos  
- Setorização automática baseada na capacidade e tipo de moto  
- Histórico de movimentações  
- Dashboard em tempo real com cores indicando status:
  - Verde → setor livre  
  - Vermelho → setor ocupado  
  - Amarelo → alerta / moto no setor errado

## Como Testar
- Execute a simulação e observe:
  1. Moto entrando no setor correto → status OK  
  2. Moto entrando no setor errado → alerta no dashboard  
  3. Moto saindo → histórico atualizado
