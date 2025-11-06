Project Overview In this project, I developed a comprehensive quiz game application using C# Windows Forms for the graphical user interface and SQLite with Entity Framework Core for database management. The application provides an interactive and user-friendly platform for testing knowledge across multiple academic categories.

Technical Stack Programming Language: C# (.NET 8) GUI Framework: Windows Forms (WinForms) Database: SQLite ORM: Entity Framework Core Architecture: Dependency Injection with Service Layer Pattern IDE: Visual Studio 2022

Dataset Structure The dataset comprises 4 main academic categories: Geography - World geography, countries, and locations History - Historical events, figures, and dates Mathematics - Mathematical problems and calculations Science - Scientific concepts, discoveries, and principles

Each category contains 15 carefully curated questions with varying difficulty levels (Easy, Medium, Hard), totaling 60 questions in the database.

Quiz Format Each quiz session consists of 10 randomly selected questions from the chosen category Every question presents 4 multiple-choice options (A, B, C, D) Only one correct answer per question Questions are randomized for each quiz session to ensure variety
