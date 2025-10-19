# Sistema de Concessão de Badges por Missão - ClassHero

> Implementação de um sistema de gamificação acadêmica usando **TDD** (Test-Driven Development) em C# / .NET 9

[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![Tests](https://img.shields.io/badge/tests-20%20passing-success)](tests/)
[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

## 📋 Sobre o Projeto

Este projeto implementa a regra de domínio para concessão de badges (insígnias) no contexto acadêmico gamificado ClassHero. O sistema permite que estudantes recebam badges ao completar missões, com cálculo de XP bônus baseado em janelas temporais.

### Principais Características

- ✅ **TDD Completo**: Implementação guiada por testes (Red → Green → Refactor)
- 🎯 **Domain-Driven Design**: Modelagem rica do domínio com entidades, value objects e serviços
- 🔒 **Garantias de Invariantes**: Unicidade, idempotência, atomicidade e auditoria
- 🏗️ **Arquitetura Hexagonal**: Uso de Ports & Adapters para isolamento do domínio
- 📊 **Janelas de Bônus**: Sistema de recompensas progressivas baseadas em tempo
- 🔍 **Navegabilidade Mínima**: API intencional e propriedades imutáveis

## 🏛️ Arquitetura

```
gamification-badges-tdd/
├── src/
│   └── Gamification.Domain/          # Camada de domínio puro
│       ├── AwardBadgeService.cs      # Serviço de domínio principal
│       ├── Policies/
│       │   └── BonusPolicy.cs        # Política de cálculo de bônus
│       ├── Ports/                    # Interfaces (abstrações)
│       │   ├── IAwardsReadStore.cs
│       │   ├── IAwardsWriteStore.cs
│       │   └── IAwardsUnitOfWork.cs
│       ├── Badge.cs                  # Entidade Badge
│       ├── RewardBadge.cs            # Concessão de badge
│       ├── RewardXp.cs               # Concessão de XP
│       ├── RewardLog.cs              # Log de auditoria
│       ├── XpAmount.cs               # Value Object para XP
│       ├── BadgeSlug.cs              # Value Object para identificador
│       └── DomainException.cs        # Exceções de domínio
└── tests/
    └── Gamification.Domain.Tests/     # Testes unitários (xUnit)
        ├── AwardBadgeServiceTests.cs  # 12 testes do serviço
        ├── BonusPolicyTests.cs        # 8 testes da política
        └── Fakes/                     # Implementações fake para testes
            ├── FakeAwardsReadStore.cs
            └── FakeAwardsWriteStore.cs
```

## 🎮 Regras de Negócio

### 1. **Unicidade**
A mesma badge não pode ser concedida mais de uma vez para o mesmo estudante na mesma missão (chave natural: `studentId + themeId + missionId + badgeSlug`).

### 2. **Elegibilidade**
Apenas estudantes que concluíram a missão podem receber a badge correspondente.

### 3. **Janelas de Bônus**
O XP bônus é calculado baseado em três janelas temporais:
- **Bônus Integral**: Até `bonusFullWeightEndDate` → concede XP integral
- **Bônus Reduzido**: Entre `bonusFullWeightEndDate` e `bonusFinalDate` → concede XP reduzido
- **Sem Bônus**: Após `bonusFinalDate` → a badge é concedida, mas sem XP bônus

### 4. **Idempotência**
Requisições repetidas (via `requestId` ou chave natural) não geram duplicações.

### 5. **Atomicidade**
Badge, XP e log de auditoria são persistidos juntos ou nada é gravado (transação atômica).

### 6. **Auditoria**
Todas as concessões são registradas com: quem, o quê, quando, por quê (`source`, `action`, `details`, `timestamp`).

## 🚀 Como Executar

### Pré-requisitos
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Git

### Clonar o Repositório
```bash
git clone https://github.com/SEU_USUARIO/gamification-badges-tdd.git
cd gamification-badges-tdd
```

### Compilar o Projeto
```bash
dotnet build
```

### Executar os Testes
```bash
dotnet test
```

### Executar os Testes com Cobertura
```bash
dotnet test --collect:"XPlat Code Coverage"
```

## 📊 Cobertura de Testes

O projeto possui **20 testes** cobrindo todos os cenários obrigatórios:

### Concessão Básica (2 testes)
- ✅ Concessão única quando missão concluída
- ✅ Idempotência em requisições repetidas

### Elegibilidade (2 testes)
- ✅ Falha quando missão não concluída
- ✅ Falha para tema inexistente

### Janelas de Bônus (3 testes)
- ✅ Bônus integral até `bonusFullWeightEndDate`
- ✅ Bônus reduzido entre `fullWeight` e `finalDate`
- ✅ Sem bônus após `bonusFinalDate`, mas badge concedida

### Atomicidade e Auditoria (2 testes)
- ✅ Falha na gravação não gera efeitos parciais
- ✅ Registro de auditoria com contexto completo

### Idempotência (2 testes)
- ✅ RequestId duplicado não gera nova concessão
- ✅ Chave natural previne duplicações

### Design e Navegabilidade (1 teste)
- ✅ API não expõe setters perigosos (propriedades init-only)

### BonusPolicy (8 testes)
- ✅ Cálculo correto em cada janela temporal
- ✅ Validação de datas inconsistentes
- ✅ Comportamento em casos limite

## 🛠️ Decisões de Design

### Padrão Ports & Adapters
O domínio é isolado de detalhes de infraestrutura através de interfaces (`Ports`):
- `IAwardsReadStore`: Consultas (missão concluída, badge já concedida, etc.)
- `IAwardsWriteStore`: Gravação atômica
- `IAwardsUnitOfWork`: Controle de transações

### Value Objects Imutáveis
`XpAmount` e `BadgeSlug` são imutáveis e validam invariantes na construção:
```csharp
var xp = new XpAmount(100);  // Não permite valores negativos
var slug = new BadgeSlug("tdd-master");  // Sempre lowercase e trimmed
```

### Exceções de Domínio
Exceções específicas com mensagens claras:
- `NotEligibleException`: Estudante não elegível
- `BadgeAlreadyAwardedException`: Badge já concedida
- `InvalidConfigurationException`: Configuração inválida de datas

### Política Pura de Bônus
`BonusPolicy` é uma classe estática pura (sem estado) que calcula bônus baseado apenas em parâmetros:
```csharp
var resultado = BonusPolicy.CalcularBonus(
    now, bonusStartDate, bonusFullWeightEndDate, bonusFinalDate,
    xpFullWeight, xpReducedWeight);
```

## 📦 Entidades do Domínio

### RewardBadge
Representa a concessão de uma badge a um estudante.
```csharp
public class RewardBadge
{
    public Guid Id { get; init; }
    public string StudentId { get; init; }
    public string ThemeId { get; init; }
    public string MissionId { get; init; }
    public BadgeSlug BadgeSlug { get; init; }
    public DateTimeOffset AwardedAt { get; init; }
    public string? RequestId { get; init; }
}
```

### RewardXp
Representa a concessão de XP bônus.
```csharp
public class RewardXp
{
    public Guid Id { get; init; }
    public string StudentId { get; init; }
    public XpAmount Amount { get; init; }
    public string Reason { get; init; }
}
```

### RewardLog
Log de auditoria de concessões.
```csharp
public class RewardLog
{
    public string Source { get; init; }  // "mission_completion"
    public string Action { get; init; }  // "award_badge"
    public string Details { get; init; }
    public DateTimeOffset Timestamp { get; init; }
}
```

## 🧪 Abordagem TDD

O projeto foi desenvolvido seguindo rigorosamente o ciclo TDD:

1. **🔴 Red**: Escrever teste que falha
2. **🟢 Green**: Implementar código mínimo para passar
3. **♻️ Refactor**: Melhorar código mantendo testes verdes

Exemplo de um ciclo TDD:
```csharp
// 1. RED: Escrever teste
[Fact]
public void ConcederBadge_quando_missao_concluida_concede_uma_unica_vez()
{
    // Arrange
    _readStore.ConfigurarMissaoConcluida(studentId, missionId);
    
    // Act
    var resultado = _service.ConcederBadge(...);
    
    // Assert
    Assert.Single(_writeStore.BadgesConcedidas);
}

// 2. GREEN: Implementar
public AwardResult ConcederBadge(...)
{
    if (!_readStore.MissaoConcluida(studentId, missionId))
        throw new NotEligibleException(...);
    // ...
}

// 3. REFACTOR: Melhorar sem quebrar testes
```

## 🎯 Casos de Uso

### Conceder Badge com Bônus Integral
```csharp
var service = new AwardBadgeService(readStore, writeStore);

var resultado = service.ConcederBadge(
    studentId: "student-001",
    themeId: "theme-poo",
    missionId: "mission-tdd",
    badgeSlug: new BadgeSlug("tdd-master"),
    now: DateTimeOffset.UtcNow,
    requestId: "req-12345"
);

// resultado.IsSuccess == true
// resultado.Xp.Amount == 100 (bônus integral)
// resultado.Message == "Janela de bônus integral"
```

## 📈 Próximos Passos

- [ ] Implementar adaptadores reais (Entity Framework, PostgreSQL)
- [ ] Adicionar métricas e telemetria
- [ ] Implementar eventos de domínio
- [ ] Criar API REST/gRPC
- [ ] Dashboard de visualização de badges

## 📝 Limitações

- ⚠️ **Sem persistência real**: Usa apenas interfaces/ports (fakes nos testes)
- ⚠️ **Sem concorrência**: Não trata cenários de múltiplas requisições simultâneas
- ⚠️ **Sem eventos**: Não emite eventos de domínio para integração

## 🤝 Contribuindo

Contribuições são bem-vindas! Por favor:
1. Fork o projeto
2. Crie uma branch (`git checkout -b feature/nova-funcionalidade`)
3. Commit suas mudanças (`git commit -m 'feat: adiciona nova funcionalidade'`)
4. Push para a branch (`git push origin feature/nova-funcionalidade`)
5. Abra um Pull Request

## 📄 Licença

Este projeto está sob a licença MIT. Veja o arquivo [LICENSE](LICENSE) para mais detalhes.

## 👤 Autor

**Bruno**  
Disciplina: POO - 2025/2  
Exercício Avaliado: TDD para Concessão de Badges

---

⭐ Se este projeto foi útil para você, considere dar uma estrela!

