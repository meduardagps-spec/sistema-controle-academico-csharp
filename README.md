# Sistema de Controle Acadêmico (SCA)

Sistema de Controle Acadêmico desenvolvido individualmente como projeto acadêmico, utilizando C#, .NET e Entity Framework Core.

O projeto tem como objetivo implementar funcionalidades relacionadas ao gerenciamento acadêmico, incluindo alunos, professores, disciplinas, turmas, matrículas, notas e frequência.

## Tecnologias utilizadas

- C#
- .NET 10
- Entity Framework Core
- SQL Server
- LINQ

## Funcionalidades

- Gerenciamento de alunos.
- Gerenciamento de professores.
- Gerenciamento de disciplinas.
- Criação e gerenciamento de turmas.
- Matrícula de alunos.
- Associação de professores e disciplinas às turmas.
- Registro de notas.
- Controle de frequência.
- Verificação de pré-requisitos.
- Controle de limite de créditos.

## Estrutura do projeto

O projeto está organizado em camadas, promovendo a separação de responsabilidades.

| Diretório | Descrição |
|---|---|
| Data | Contexto e configurações do banco de dados |
| Migrations | Migrações do Entity Framework Core |
| Models | Modelos e entidades do sistema |
| Repository | Operações de acesso aos dados |
| Service | Regras de negócio |
| UI | Camada de interação com o usuário |

## Conceitos aplicados

- Programação Orientada a Objetos (POO).
- Arquitetura em camadas.
- Padrão Repository.
- Injeção de dependências.
- Mapeamento objeto-relacional (ORM).
- Persistência de dados.
- Separação de responsabilidades.

## Banco de dados

O sistema utiliza SQL Server LocalDB para persistência dos dados, com Entity Framework Core.

## Como executar

### Pré-requisitos

- .NET SDK 10.
- SQL Server LocalDB.
- Ambiente de desenvolvimento compatível com .NET.

### Execução

Clone o repositório:

```bash
git clone https://github.com/meduardagps-spec/sistema-controle-academico-csharp
```

Acesse a pasta do projeto:

```bash
cd sistema-controle-academico-csharp
```

Restaure as dependências:

```bash
dotnet restore
```

Execute a aplicação:

```bash
dotnet run
```

A configuração do banco de dados deve estar adequada ao ambiente local.

## Contexto acadêmico

Projeto desenvolvido individualmente como atividade acadêmica, com foco na aplicação prática de conceitos de Engenharia de Software e desenvolvimento de sistemas.

## Autoria

Desenvolvido por Maria Eduarda.
