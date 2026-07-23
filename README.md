# C# Práticas - POO e Fundamentos

Repositório pessoal de estudos em **C#**, focado nos pilares da Programação Orientada a Objetos e boas práticas com .NET.

## Estrutura do Repositório

O repositório está organizado em projetos separados por pilar da POO:

| Projeto | Descrição |
|---------|-----------|
| `Abstracao/` | Exercícios sobre abstração, classes abstratas e polimorfismo |
| `Encapsulamento/` | Exercícios sobre encapsulamento, propriedades e validações |
| `Heranca/` | Exercícios sobre herança, classes base e derivadas |
| `POO/` | Projeto integrador combinando os pilares com interfaces |

## Branches

### `main`
Branch principal e **estável** contendo minha evolução pessoal e implementações feitas manualmente durante os estudos. É a referência do meu progresso individual.

### `Agent`
Branch dedicada a experimentos e refatorações assistidas por ferramentas de inteligência artificial / CLI de código. Aqui eu registro sugestões e alterações propostas por agentes para comparação posterior.

> **Importante**: A branch `Agent` é usada apenas para fins de estudo e comparação. Ela não representa meu código final de produção.

## Objetivos do Estudo

- Compreender e aplicar os **4 pilares da POO**:
  - Abstração
  - Encapsulamento
  - Herança
  - Polimorfismo
- Praticar **interfaces** e **contratos** em C#
- Aprender **validações**, **propriedades** e **construtores**
- Aplicar boas práticas de **nomenclatura** e **organização de código**
- Utilizar **Nullable Reference Types** e **Implicit Usings**
- Trabalhar com **decimal** para valores monetários

## Comparativo: Entregas Manuais vs. Assistidas

Abaixo um comparativo das principais diferenças entre a implementação feita por mim (`main`) e a refatorada com assistência (`Agent`):

### Encapsulamento

| Aspecto | `main` | `Agent` |
|---------|--------|---------|
| `Sacar()` | Acoplado ao `Console`, retorno `void` | Retorna `bool`, sem dependência de console |
| Validação de saldo inicial | Não existia | Valida valores negativos no construtor |
| Exibição de saldo | Método `ExibirSaldo()` na classe | Propriedade/método `ObterSaldo()` sem `Console` |
| Nomenclatura | `ExibirSaldo` | `ObterSaldo` |

### Herança

| Aspecto | `main` | `Agent` |
|---------|--------|---------|
| `ContaCorrente` | Classe vazia (não compilava) | Implementa `Creditar()` e `Debitar()` |
| `Aluno` | `override` sem comportamento novo | Exibe nota na apresentação |
| `Professor` | Não sobrescreve `Apresentar()` | Exibe salário formatado |

### Projeto POO (Integrador)

| Aspecto | `main` | `Agent` |
|---------|--------|---------|
| `GerarRecibo()` | Duplicado em `Gerente` e `Vendedor` | Centralizado em `Funcionario` |
| `Produto.Preco` | Propriedade com validação no set | Backing field com validação e mensagem de erro |
| `VenderUnidade()` | Retorno `void`, falha silenciosa | Retorna `bool` indicando sucesso |
| `Carrinho` | Soma apenas preços, sem quantidade | Suporta quantidades, agrupa itens |
| `Program.cs` | Estilo tradicional | Top-level statements, variáveis camelCase |

### Configuração Geral

| Aspecto | `main` | `Agent` |
|---------|--------|---------|
| Target Framework | `net10.0` | `net8.0` (LTS) |
| Nullable | Inconsistente (`disable` em alguns) | `enable` em todos |
| Usings | Muitos não utilizados | Limpos e organizados |

## Roadmap e Anotações

### Conceitos Estudados

- [x] **Classes e Objetos**: definição, construtores, instanciação
- [x] **Propriedades**: auto-properties, getters/setters, `init`, backing fields
- [x] **Validações**: `ArgumentException`, `ArgumentOutOfRangeException`, `InvalidOperationException`
- [x] **Enumerações e Coleções**: `List<T>`, LINQ (`Sum`, `FirstOrDefault`)
- [x] **Interfaces**: contratos, polimorfismo via interface (`IPagavel`)
- [x] **Classes Abstratas**: métodos abstratos vs virtuais, `protected` construtor
- [x] **Modificadores de Acesso**: `private`, `protected`, `public`, `internal`
- [x] **Herança**: `base`, `override`, `virtual`
- [x] **Nullable Reference Types**: `string?`, `null` checks

### Próximos Passos

- [ ] **SOLID Principles**: aplicar SRP, OCP, LSP, ISP, DIP nos projetos existentes
- [ ] **Injeção de Dependência**: refatorar `Loja` para receber repositórios/serviços
- [ ] **Unit Tests**: adicionar testes com xUnit ou NUnit
- [ ] **Records**: converter `Produto` para `record` quando imutabilidade for desejada
- [ ] **Pattern Matching**: substituir `if/else` por switch expressions em validações
- [ ] **Async/Await**: introduzir operações assíncronas (simulando I/O)
- [ ] **Arquitetura**: separar camadas (Domain, Application, Infrastructure)
- [ ] **Entity Framework Core**: persistência em banco de dados
- [ ] **Minimal APIs**: migrar console apps para Web API com .NET 8

### Notas Pessoais

- Prefiro `decimal` para valores monetários (precisão decimal)
- Estou priorizando código legível com nomes explícitos
- Pratico separação de responsabilidades: lógica de domínio não deve depender de `Console`
- Quando possível, uso expressões de corpo (`=>`) para métodos pequenos
- Mantenho `ImplicitUsings` habilitado para reduzir boilerplate

## Tecnologias

- [.NET 8](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- [C# 12](https://learn.microsoft.com/en-us/dotnet/csharp/)
- Visual Studio / VS Code
