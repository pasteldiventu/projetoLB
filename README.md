# Projeto LB - Cadastro e Consultas Médicas

Aplicação desktop em C# (WinForms) com MySQL para cadastro de médicos, pacientes, ambulatórios, funcionários, consultas e relatórios.

## Requisitos

- .NET 8 SDK (ou superior)
- MySQL 8.x
- Windows (para execução do WinForms)

## Configuração do banco de dados

1. Crie o banco e as tabelas executando o script:

```bash
mysql -u root -p < database/schema.sql
```

Ou abra `database/schema.sql` no MySQL Workbench e execute.

2. Ajuste a connection string em `ProjetoLB/App.config` (Server, User Id, Password, Database) conforme seu ambiente.

## Compilação e execução

```bash
cd ProjetoLB
dotnet restore
dotnet build
dotnet run
```

Ou abra `ProjetoLB.sln` no Visual Studio e execute (F5).

## Funcionalidades

- **Cadastros:** Médicos, Pacientes, Ambulatórios, Departamentos, Funcionários, Consultas (agendamento entre médico e paciente).
- **Consultas individuais:** Listagem de médicos, pacientes, ambulatórios, funcionários e consultas.
- **Remarcação:** Alterar data, horário ou ambulatório de uma consulta.
- **Remoção:** Excluir uma consulta, todas as consultas de um médico ou todas em um determinado horário.
- **Relatórios:** (a) Todas as consultas; (b) Ambulatório maior capacidade sem médico; (c) Funcionários com salário superior ao departamento; (d) Salários (todos ou por departamento); (e) Médicos com consulta em uma data; (f) Médicos com consulta com um paciente; (g) Idades e total de médicos por idade; (h) Andares e média de capacidade; (i) Pacientes com consulta antes de todos os horários da data.

Todas as inserções, atualizações e remoções utilizam transações MySQL (commit/rollback).
