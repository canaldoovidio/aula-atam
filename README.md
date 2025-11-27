# Workshop ATAM: Trade-offs Arquiteturais na Prática

## Objetivo
Analisar e experimentar 3 trade-offs arquiteturais comuns através de código executável.

## Pré-requisitos
- .NET 8 SDK instalado
- Visual Studio, VS Code ou Rider

## Estrutura dos Exercícios

| Exercício | Trade-off | Atributos em Conflito |
|-----------|-----------|----------------------|
| 1 | Cache de Dados | **Desempenho** vs **Consistência** |
| 2 | Autenticação | **Segurança** vs **Desempenho** |
| 3 | Comunicação entre Serviços | **Simplicidade** vs **Resiliência** |

## Como Executar

Cada exercício está em uma pasta separada. Para rodar:

```bash
cd Exercicio1_Cache
dotnet run
```

## Dinâmica da Aula

1. **Rode o código** e observe os resultados
2. **Analise** os números (latência, falhas, etc.)
3. **Preencha** a ficha de análise
4. **Discuta** com seu grupo: qual cenário escolheria e por quê?

---

## Ficha de Análise (preencher para cada exercício)

### Exercício: _______________

| Cenário | Vantagem observada | Desvantagem observada |
|---------|-------------------|----------------------|
| A | | |
| B | | |

**Contexto hipotético:** Se você estivesse construindo um sistema de _____________, qual cenário escolheria? Por quê?

**Trade-off identificado:** Para melhorar __________, sacrificamos __________.
