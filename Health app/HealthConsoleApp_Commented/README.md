# Rastreador de Atividades de Saúde (Comentado)

Projeto de **console C#** que registra atividades de saúde (exercício, água e sono).  
O código está **completo e comentado**, explicando como funcionam os arrays, validações e o menu.

## Como executar
1. Instale o **.NET SDK 6+**: https://dotnet.microsoft.com/download  
2. No terminal, acesse a pasta do projeto e execute:
   ```bash
   dotnet run
   ```

## Funcionalidades
- Adicionar registro (tipo, data, valor)
- Listar registros
- Exibir estatísticas (soma, média, quantidade)
- Validação de entradas e expansão automática do array

## Estrutura
- `HealthRecord`: classe que armazena os dados
- `Program`: lógica principal e menu interativo
