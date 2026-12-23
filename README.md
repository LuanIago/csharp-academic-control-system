# 🎓 Academic Control System (`SCA_TP4`) — C# Layered Architecture

*Read this in other languages: [English](README.md) | [Português](README.pt-br.md)*

## 📖 About the Project

This repository contains a **C# / .NET** console application simulating a simplified **Academic Control System (SCA)** developed as a coursework assignment at **Instituto Infnet**.

The project models the relationship between **Students (`Aluno`)** and **Classes (`Turma`)** using a **layered architecture** (`Models`, `Repository`, `Service`, `UI`) with **manual Dependency Injection** configured in `Program.cs`.

---

## 🛠️ Technologies Used

- **C# / .NET**
- **Console Application**
- **Layered Architecture & Dependency Injection**

---

## 🧱 Architecture & Structure

```text
SCA_TP4/
├── assets/
│   └── diagrama-classes.png  # Image of the Class Diagram used as reference for SCA development
├── Models/
│   ├── Aluno.cs              # Student entity (idAluno, nome)
│   └── Turma.cs              # Class entity (idTurma, nome, alunos, aberta) & domain rules
├── Repository/
│   ├── AlunoRepository.cs    # In-memory CRUD for students
│   └── TurmaRepository.cs    # In-memory CRUD & student-class queries
├── Service/
│   ├── AlunoService.cs       # Validation & business rules for students
│   └── TurmaService.cs       # Validation & business rules for classes
├── UI/
│   ├── AlunoUI.cs            # Console I/O and exception handling for students
│   ├── TurmaUI.cs            # Console I/O and exception handling for classes
│   └── Util.cs               # Safe integer input helper
├── Program.cs                # Dependency injection & execution flow
├── .gitignore
├── LICENSE
├── README.md
└── README.pt-br.md
```

---

## 📐 Class Diagram

![Class Diagram](assets/diagrama-classes.png)

---

## ⚙️ Implemented Business Rules

- **Students (`Aluno`):** `idAluno` must be greater than `0` and unique; `nome` must have more than `2` characters[cite: 47].
- **Classes (`Turma`):** `idTurma` must be greater than `0` and unique; `nome` must have more than `2` characters[cite: 48].
- **Enrollment (`Matricular`):** maximum of **5 students** per class and no duplicate enrollments[cite: 44].
- **Opening a Class (`Abrir`):** starts as closed (`aberta = false`) and requires at least **2 students** to be opened[cite: 44].
- **Deletion (`Excluir`):** only **closed** classes can be deleted[cite: 48].
- **Separation of Concerns:** `Models`, `Repository`, and `Service` perform no console I/O; exceptions are thrown by domain/service layers and caught exclusively in `UI`[cite: 44, 45, 46, 47, 48, 49, 51].

---

## 🚀 How to Run

1. Open the solution/folder in **Visual Studio** (or VS Code with the C# extension).
2. Run the project (`F5` or via terminal):
   ```bash
   dotnet run
   ```

---

## 👨‍💻 Author

Developed by **Luan Marques** ([@LuanIago](https://github.com/LuanIago)) — Software Engineering student at Instituto Infnet.
