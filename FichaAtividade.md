# Ficha de Análise de Trade-offs - ATAM Workshop

**Nome:** _________________________________ **Data:** _______________

---

## Exercício 1: Cache (Desempenho vs Consistência)

### Resultados Observados

| Estratégia | Tempo Total | Média/chamada |
|------------|-------------|---------------|
| SEM Cache  |             |               |
| COM Cache  |             |               |

**Speedup observado:** Cache foi ____x mais rápido

### Análise do Stale Data

Quando o preço foi alterado no banco:
- Preço exibido SEM cache: R$ ____________
- Preço exibido COM cache: R$ ____________

**Pergunta:** Quanto tempo o cliente viu o preço errado? ____________

### Reflexão

**Para um e-commerce de eletrônicos, qual TTL de cache você usaria?**

[ ] 0 segundos (sem cache)  
[ ] 5 segundos  
[ ] 30 segundos  
[ ] 5 minutos  
[ ] 1 hora  

**Justificativa:** _______________________________________________

________________________________________________________________

**E para um portal de notícias?** ________________________________

________________________________________________________________

---

## Exercício 2: Autenticação (Segurança vs Desempenho)

### Resultados Observados

| Estratégia | Tempo Total | Média/request |
|------------|-------------|---------------|
| Validação Completa |     |               |
| Com Cache          |     |               |
| Apenas JWT Local   |     |               |

### Teste de Revogação

Após o token ser revogado, o atacante conseguiu acesso?

| Estratégia | Acesso Bloqueado? |
|------------|-------------------|
| Validação Completa | [ ] Sim  [ ] Não |
| Com Cache          | [ ] Sim  [ ] Não |
| Apenas JWT Local   | [ ] Sim  [ ] Não |

### Reflexão

**Para cada sistema abaixo, qual estratégia você escolheria?**

| Sistema | Estratégia | Justificativa |
|---------|------------|---------------|
| App de Banco |        |               |
| Spotify |             |               |
| Rede Social |         |               |
| Sistema Interno RH |  |               |

**Janela de vulnerabilidade aceitável:**
- Banco: _______ segundos
- Spotify: _______ segundos
- Rede Social: _______ segundos

---

## Exercício 3: Comunicação (Simplicidade vs Resiliência)

### Comportamento com Serviço Offline

**Quando o serviço de NOTIFICAÇÃO caiu:**

| Modelo | O pedido foi processado? | O que aconteceu? |
|--------|-------------------------|------------------|
| Síncrono   | [ ] Sim  [ ] Não |                  |
| Assíncrono | [ ] Sim  [ ] Não |                  |

**Quando o serviço de PAGAMENTO caiu:**

| Modelo | O pedido foi processado? | O que aconteceu? |
|--------|-------------------------|------------------|
| Síncrono   | [ ] Sim  [ ] Não |                  |
| Assíncrono | [ ] Sim  [ ] Não |                  |

### Reflexão

**Problema identificado no modelo síncrono:**

Se o PAGAMENTO falhar depois que o ESTOQUE já foi reservado, o que acontece?

________________________________________________________________

________________________________________________________________

**Como resolver isso?** (Pesquise: Saga Pattern, Compensating Transaction)

________________________________________________________________

________________________________________________________________

**Para uma startup com 3 devs, qual modelo faz mais sentido? Por quê?**

________________________________________________________________

________________________________________________________________

---

## Síntese Final

### Preencha a tabela resumo:

| Trade-off | Se priorizo A... | Sacrifico B... |
|-----------|------------------|----------------|
| Cache | Desempenho | |
| Autenticação | Segurança | |
| Comunicação | Resiliência | |

### Aprendizado Principal

**Complete a frase:**

"O valor do ATAM não é encontrar a arquitetura perfeita, mas sim..."

________________________________________________________________

________________________________________________________________

---

## Autoavaliação

**Após este workshop, eu me sinto capaz de:**

[ ] Identificar trade-offs em decisões arquiteturais  
[ ] Explicar o impacto de cache na consistência de dados  
[ ] Avaliar estratégias de autenticação para diferentes contextos  
[ ] Comparar comunicação síncrona vs assíncrona  
[ ] Justificar decisões arquiteturais com base em atributos de qualidade  

**Dúvidas que ainda tenho:**

________________________________________________________________

________________________________________________________________
