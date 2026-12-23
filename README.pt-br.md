# 🎓 Sistema de Controle Acadêmico (`SCA_TP4`) — Arquitetura em Camadas em C#

*Leia em outros idiomas: [English](README.md) | [Português](README.pt-br.md)*

## 📖 Sobre o Projeto

Este repositório contém uma aplicação console em **C# / .NET** que simula um **Sistema de Controle Acadêmico (SCA)** simplificado, desenvolvido como trabalho acadêmico no **Instituto Infnet**.

O projeto modela a associação entre **Alunos (`Aluno`)** e **Turmas (`Turma`)** seguindo uma **arquitetura em camadas** (`Models`, `Repository`, `Service`, `UI`) com **Injeção de Dependência manual** configurada em `Program.cs`[cite: 52].

---

## 🛠️ Tecnologias Utilizadas

- **C# / .NET**
- **Aplicação Console**
- **Arquitetura em Camadas e Injeção de Dependência**

---

## 🧱 Arquitetura e Estrutura

```text
SCA_TP4/
├── assets/
│   └── diagrama-classes.png  # Imagem do Diagrama de Classes usado como referência para o desenvolvimento do SCA
├── Models/
│   ├── Aluno.cs              # Entidade Aluno (idAluno, nome)
│   └── Turma.cs              # Entidade Turma (idTurma, nome, alunos, aberta) e regras de domínio
├── Repository/
│   ├── AlunoRepository.cs    # CRUD em memória para alunos
│   └── TurmaRepository.cs    # CRUD em memória e consultas por aluno
├── Service/
│   ├── AlunoService.cs       # Validações e regras de negócio para alunos
│   └── TurmaService.cs       # Validações e regras de negócio para turmas
├── UI/
│   ├── AlunoUI.cs            # Entrada/saída no console e tratamento de exceções (Aluno)
│   ├── TurmaUI.cs            # Entrada/saída no console e tratamento de exceções (Turma)
│   └── Util.cs               # Helper para leitura segura de inteiros
├── Program.cs                # Injeção de dependências e fluxo principal
├── .gitignore
├── LICENSE
├── README.md
└── README.pt-br.md
```

---

## 📐 Diagrama de Classes

![Diagrama de Classes](assets/diagrama-classes.png)

---

## ⚙️ Regras de Negócio Implementadas

- **Alunos (`Aluno`):** `idAluno` deve ser maior que `0` e único; `nome` deve ter mais de `2` caracteres[cite: 47].
- **Turmas (`Turma`):** `idTurma` deve ser maior que `0` e único; `nome` deve ter mais de `2` caracteres[cite: 48].
- **Matrícula (`Matricular`):** máximo de **5 alunos** por turma, impedindo matrículas duplicadas[cite: 44].
- **Abertura de Turma (`Abrir`):** inicia fechada (`aberta = false`) e exige no mínimo **2 alunos** para ser aberta[cite: 44].
- **Exclusão (`Excluir`):** apenas turmas **não abertas** podem ser excluídas[cite: 48].
- **Separação de Responsabilidades:** `Models`, `Repository` e `Service` não realizam operações de console; as exceções são lançadas pelas camadas inferiores e tratadas apenas na `UI`[cite: 44, 45, 46, 47, 48, 49, 51].

---

## 🚀 Como Executar

1. Abra o projeto no **Visual Studio** (ou VS Code com a extensão de C#).
2. Execute a aplicação (`F5` ou pelo terminal):
   ```bash
   dotnet run
   ```

---

## 👨‍💻 Autor

Desenvolvido por **Luan Marques** ([@LuanIago](https://github.com/LuanIago)) — Estudante de Engenharia de Software no Instituto Infnet.