# Plano de Aula: ATAM na Prática com C#

**Duração:** 1h20 (80 minutos)  
**Formato:** Workshop hands-on com código executável  
**Pré-requisitos:** .NET 8 SDK, VS Code ou Visual Studio

---

## Estrutura da Aula

### 1. Abertura (5 min)

**Pergunta provocativa** (sem falar de software ainda):

> "Você precisa escolher um carro com orçamento de R$ 80 mil. Dá pra ter o mais seguro, mais econômico, mais rápido E mais confortável ao mesmo tempo?"

Colete 2-3 respostas rápidas. Conclua:

> "Arquitetura de software é exatamente isso — toda decisão tem um custo."

---

### 2. Conceitos Essenciais (10 min)

Apresente de forma conversacional (evite slides densos):

**O que o ATAM avalia:** atributos de qualidade em conflito

**Três conceitos-chave:**
- **Ponto de sensibilidade:** decisão que afeta UM atributo
- **Trade-off:** decisão que afeta MÚLTIPLOS atributos em direções opostas
- **Risco:** decisão que pode gerar problemas futuros

**Exemplos rápidos de trade-offs:**
- Desempenho ↔ Segurança
- Simplicidade ↔ Escalabilidade  
- Consistência ↔ Disponibilidade

---

### 3. Exercícios Práticos (55 min)

#### Preparação (2 min)
- Alunos baixam/clonam o projeto
- Abrem no VS Code ou Visual Studio

#### Exercício 1: Cache — Desempenho vs Consistência (15 min)

```bash
cd Exercicio1_Cache
dotnet run
```

**O que observar:**
- Diferença de tempo entre consultas com e sem cache
- Comportamento do "stale data" quando o preço muda
- Tempo de janela de inconsistência

**Discussão rápida (3 min):**
- E se fosse um sistema de estoque mostrando "disponível" quando já esgotou?
- Qual TTL usar para e-commerce vs portal de notícias?

---

#### Exercício 2: Autenticação — Segurança vs Desempenho (18 min)

```bash
cd Exercicio2_Autenticacao
dotnet run
```

**O que observar:**
- Diferença de latência entre estratégias
- Comportamento após revogação do token
- "Janela de vulnerabilidade" do cache

**Discussão rápida (3 min):**
- Qual estratégia para um banco? E para o Spotify?
- Quanto tempo de vulnerabilidade é aceitável?

---

#### Exercício 3: Comunicação — Simplicidade vs Resiliência (17 min)

```bash
cd Exercicio3_Comunicacao
dotnet run
```

**O que observar:**
- Comportamento quando serviço de Notificação cai
- Comportamento quando serviço de Pagamento cai (mais crítico!)
- Como a fila "segura" as mensagens

**Discussão rápida (3 min):**
- Se o pagamento falha após reservar estoque, como desfazer?
- Para 3 devs em uma startup, qual modelo?

---

### 4. Síntese e Fechamento (10 min)

#### Preenchimento da tabela resumo (3 min)

Projete e peça que completem:

| Trade-off | Se priorizo... | Sacrifico... |
|-----------|----------------|--------------|
| Cache | Desempenho | ? |
| Autenticação | Segurança | ? |
| Comunicação | Resiliência | ? |

#### Reflexão final (5 min)

**Perguntas para a turma:**

1. "Existiu alguma decisão 'certa' nos exercícios?"

2. "O que mudaria se a equipe tivesse 50 devs em vez de 5?"

3. "Como vocês documentariam essas decisões para um novo membro do time?"

#### Mensagem de fechamento (2 min)

> "O valor do ATAM não é encontrar a arquitetura perfeita — é **tornar explícitos os trade-offs** para que a decisão seja consciente e comunicável."

---

## Materiais Necessários

### Para o Professor
- [ ] Projetor para demonstrações
- [ ] Repositório do workshop disponível
- [ ] Fichas de atividade impressas (opcional)

### Para os Alunos
- [ ] Notebook com .NET 8 SDK
- [ ] VS Code ou Visual Studio
- [ ] Código do workshop baixado
- [ ] Ficha de atividade (impressa ou digital)

---

## Estrutura de Arquivos

```
atam-workshop/
├── README.md
├── FichaAtividade.md
├── Exercicio1_Cache/
│   ├── Exercicio1_Cache.csproj
│   └── Program.cs
├── Exercicio2_Autenticacao/
│   ├── Exercicio2_Autenticacao.csproj
│   └── Program.cs
└── Exercicio3_Comunicacao/
    ├── Exercicio3_Comunicacao.csproj
    └── Program.cs
```

---

## Dicas para o Professor

### Timing
- Se o tempo estiver curto, priorize Exercício 1 e 3 (cache e comunicação)
- As discussões podem ser encurtadas se necessário

### Problemas Comuns
- ".NET não instalado" → Ter um aluno com ambiente funcionando para pair programming
- "Projeto não compila" → Verificar versão do .NET (`dotnet --version`)

### Extensões (se sobrar tempo)
- Pedir para alunos modificarem os parâmetros (TTL do cache, timeout)
- Desafio: implementar Circuit Breaker no Exercício 3

---

## Avaliação Sugerida

### Participação (durante a aula)
- Executou os 3 exercícios?
- Participou das discussões?

### Ficha de Atividade (entrega)
- Preencheu observações dos experimentos?
- Justificativas coerentes para escolhas arquiteturais?
- Síntese final demonstra compreensão do conceito de trade-off?
