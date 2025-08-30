# Sistema de Agendamento de Tarefas com Entity Framework

Este projeto é uma aplicação de console simples para gerenciar tarefas, utilizando o **Entity Framework Core** para a persistência de dados. Ele demonstra as operações básicas de **CRUD** (Create, Read, Update, Delete) em um banco de dados relacional.

## 🚀 Tecnologias Utilizadas

* **C#** e **.NET**
* **Entity Framework Core**: Framework de mapeamento objeto-relacional (ORM)
* **SQLite**: Banco de dados leve e sem servidor, ideal para demonstrações e pequenos projetos.

## 📋 Funcionalidades

O sistema de agendamento de tarefas permite:

* **Adicionar** uma nova tarefa (com título, descrição, prazo, status e prioridade).
* **Visualizar** todas as tarefas existentes.
* **Atualizar** o status de uma tarefa (ex: de `Pending` para `Completed`).
* **Deletar** uma tarefa do banco de dados.

## 🛠️ Configuração e Execução

Siga os passos abaixo para configurar e rodar o projeto em sua máquina.

### Pré-requisitos

* [.NET SDK](https://dotnet.microsoft.com/download) (versão 6.0 ou superior)
* Uma IDE como [Visual Studio](https://visualstudio.microsoft.com/) ou [Visual Studio Code](https://code.visualstudio.com/) com a extensão C#.

### 1. Clonar o Repositório

```bash
git clone <URL_DO_SEU_REPOSITORIO>
cd TaskSchedulerApp
``` 

2. Instalar as Ferramentas e Dependências
Instale a ferramenta de linha de comando do Entity Framework e os pacotes NuGet necessários.

```bash
# Instala a ferramenta EF globalmente (necessário apenas uma vez)
dotnet tool install --global dotnet-ef

# Instala os pacotes NuGet do projeto
dotnet restore
```

3. Criar e Atualizar o Banco de Dados
Use as migrações do Entity Framework para criar o banco de dados (tasks.db) e a tabela Tasks com base nas classes de modelo.

```bash
# Cria uma nova migração (chamada "InitialCreate")
dotnet ef migrations add InitialCreate

# Aplica a migração, criando o banco de dados
dotnet ef database update
```

4. Executar o Programa
Com o banco de dados configurado, você pode rodar a aplicação para ver as operações de CRUD em ação.

```bash
dotnet run
```

A saída no terminal demonstrará a criação, leitura, atualização e exclusão de uma tarefa.

📁 Estrutura do Projeto

- Program.cs: O ponto de entrada da aplicação, onde as operações de CRUD são executadas.

- Models/Task.cs: A classe de modelo que representa uma tarefa.

- Data/TaskSchedulerContext.cs: A classe DbContext que gerencia a comunicação com o banco de dados.

- Migrations/: Pasta gerada pelo Entity Framework que contém o histórico das alterações do banco de dados.