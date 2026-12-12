# CINELQuiZZ 🎯
### The Wisdom Quiz Game

CINELQuiZZ is an interactive quiz application developed in **C# using Windows Forms**, as part of the course **Desenvolver Programas Complexos em Linguagem Estruturada** at CINEL.

The project was developed based on the requirements defined by the instructor, with additional features and improvements introduced independently.

## 📋 Project Requirements

According to the assignment specification, the application had to meet the following requirements:

- Development using Windows Forms.
- Storage of questions and highscores using XML or text files.
- Selection of a quiz category before starting the game.
- Between 2 and 4 possible answers for each question, with only one correct answer.
- Five randomly selected questions per level.
- Three progressive difficulty levels.
- At least four correct answers out of five to advance to the next level.
- A minimum question bank of 90 questions, distributed across three categories and three difficulty levels.
- A Highscore system ranking players by the highest number of correct answers and the shortest completion time.

## 🎮 Quiz Categories

The original assignment specified four game modes:

- **Sports (Desporto):** Questions about sports and sporting events.
- **History (História):** Questions about historical events and personalities.
- **Cinema:** Questions about films, actors and the movie industry.
- **Mixed Mode:** A combination of questions from the available categories.

### ⭐ Additional Feature – Literature

Beyond the original assignment requirements, I independently introduced an additional category:

- **Literature:** Questions about authors, books, literary movements and literature.

This extension expanded the original quiz concept, adding another knowledge area and increasing the variety of questions available to players.

## 🏆 Difficulty Levels and Progression

The game features three difficulty levels:

| Level | Difficulty |
|---|---|
| Level 1 | Beginner |
| Level 2 | Intermediate |
| Level 3 | Advanced |

Each level contains five randomly selected questions.

To advance to the next level, the player must answer at least four questions correctly.

A complete game can contain up to 15 questions.

## ❓ Question Management

Questions are stored in an XML file (`perguntas.xml`), organized according to their respective categories and difficulty levels.

The application selects questions randomly, taking into account the category chosen by the player and the current difficulty level.

## 📊 Highscore System

The project specification includes a Highscore system that ranks players based on:

1. The highest number of correct answers.
2. The shortest time taken to complete the game.

## 🛠️ Technologies

- C#
- Windows Forms
- .NET
- XML
- Visual Studio

## 📂 Project Structure

- `Program.cs` – Application entry point.
- `Form1.cs` – Main application interface and game logic.
- `Form1.Designer.cs` – Windows Forms interface components.
- `Dados.cs` – Data management.
- `Pergunta.cs` – Question structure.
- `perguntas.xml` – Question database.
- `Quizz2.csproj` – Project configuration.

## 🚀 How to Run

1. Clone or download this repository.
2. Open `Quizz2.slnx` in Visual Studio.
3. Build the solution.
4. Run the application.

## 🎓 Academic Project

Developed at CINEL – Lisbon, Portugal.

**Author:** Gabriela Alves
