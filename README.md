# C# Repository Pattern & Dependency Injection Showcase

## 📌 Project Overview
This project is a **C# Console Application** designed to demonstrate clean architecture principles using the **Repository Design Pattern** and **Factory Pattern**.

It serves as a practical implementation of decoupling data access logic from business logic, ensuring the application is maintainable, testable, and scalable.

## ⚙️ Tech Stack
* **Language:** C# (.NET Framework/Core)
* **Architecture:** Repository Pattern, Factory Pattern
* **Testing:** Dependency Injection (DI) Tests

## 📂 Project Structure
The solution is organized to strictly separate concerns:

* **📂 Models:** (`Players.cs`, `Teams.cs`, `BaseEntry.cs`)
  * Contains the domain entities and data structures.
* **📂 Repositories:** (`GenericRepo.cs`, `IRepo.cs`)
  * **Generic Repository:** Implements CRUD operations generic enough to handle any model type, reducing code duplication.
  * **Interfaces:** Defines contracts to ensure loose coupling.
* **📂 Factories:** (`RepoFactory.cs`, `IRepoFactory.cs`)
  * Centralizes object creation logic, abstracting the instantiation process from the client.
* **📂 DI_Test:** (`TestClass.cs`)
  * Demonstrates Dependency Injection (DI) to inject repository instances into services for testing purposes.

## 🚀 Key Features
* **Generic Implementation:** The `GenericRepo<T>` class allows CRUD operations for both `Players` and `Teams` without rewriting code.
* **Abstraction:** The main program interacts only with interfaces (`IRepo`, `IRepoFactory`), not concrete classes.
* **Code Reusability:** Inherits common properties from `BaseEntry`.

## 🛠️ How to Run
1.  Clone the repository.
2.  Open the `.sln` file in Visual Studio.
3.  Set `1291263_Repository_C#_Project` as the Startup Project.
4.  Press **F5** to run the console application.