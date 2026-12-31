<div align="center">

# Programming Advices Roadmap

**Software Engineering Foundations & Practical Implementations**

[![C++](https://img.shields.io/badge/C%2B%2B-00599C?style=flat-square&logo=cplusplus&logoColor=white)](#curriculum-index)
[![C#](https://img.shields.io/badge/C%23-512BD4?style=flat-square)](#curriculum-index)
[![.NET](https://img.shields.io/badge/.NET-512BD4?style=flat-square&logo=dotnet&logoColor=white)](#curriculum-index)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=flat-square)](#curriculum-index)

[Overview](#overview) · [Curriculum](#curriculum-index) · [Standalone Projects](#standalone-projects) · [Running the Examples](#running-the-examples)

</div>

## Overview

This repository documents my practical implementations and problem-solving exercises from the Programming Advices roadmap. It follows my learning progression from procedural C++ to object-oriented programming, data structures, C# desktop applications, relational databases, and multi-tier application development.

The repository contains coursework from **12 course modules**, organized by the original roadmap course numbers.

## Curriculum Index

| Course | Module | Focus |
| ---: | --- | --- |
| 04 | [Algorithms & Problem Solving – Level 1](04-algorithms-and-problem-solving-level-1-solutions/) | Control flow, functions, input validation, and basic algorithms |
| 05 | [Algorithms & Problem Solving – Level 2](05-algorithms-and-problem-solving-level-2/) | Arrays, numerical algorithms, randomization, and console games |
| 07 | [Algorithms & Problem Solving – Level 3](07-algorithms-and-problem-solving-level-3/) | Matrices, strings, recursion, and file handling |
| 08 | [Algorithms & Problem Solving – Level 4](08-algorithms-and-problem-solving-level-4/) | Date and calendar algorithms, validation, and ATM application |
| 10 | [OOP as It Should Be – Concepts](10-oop-as-it-should-be-concepts/) | Encapsulation, inheritance, polymorphism, and reusable classes |
| 11 | [OOP as It Should Be – Applications](11-oop-as-it-should-be-applications/) | Utility and input-validation libraries |
| 12 | [Data Structures – Level 1](12-data-structures-level-1/) | Singly and doubly linked lists |
| 13 | [Algorithms & Problem Solving – Level 5](13-algorithms-and-problem-solving-level-5/) | Linked lists, stacks, queues, dynamic arrays, and undo/redo |
| 14 | [C# – Level 1](14-csharp-level-1/) | Windows Forms controls and event-driven applications |
| 16 | [OOP as It Should Be in C#](16-oop-as-it-should-be-in-csharp/) | Object-oriented calculator implementation |
| 17 | [Database – SQL Projects & Practice](17-database-sql-projects-and-practice/) | Relational database design, ERDs, SQL joins, subqueries, and aggregations |
| 18 | [C# & Database Connectivity](18-csharp-and-database-connectivity/) | ADO.NET, three-tier architecture, and contacts management |

## Standalone Projects

Larger applications developed along the roadmap are maintained separately.

| Project | Technology | Status |
| --- | --- | --- |
| [Bank System](https://github.com/Mostafa-1-Abdo/bank-system) | C++, OOP, file handling | Completed |
| [DVLD System](https://github.com/Mostafa-1-Abdo/dvld-system) | C#, Windows Forms, SQL Server, ADO.NET | In progress |

## Running the Examples

- **C++ exercises:** compile individual source files separately, or open the included Visual Studio projects for multi-file applications.
- **C# applications:** open the relevant Visual Studio solution on Windows, with the .NET desktop development workload installed.
- **SQL exercises:** run the scripts against the corresponding practice database in SQL Server. The source repository does not include every database used in the lessons.
- **Contacts project:** use the ConsoleApp or WinForms solution in course 18. The data layer defaults to a local SQL Server `Contacts` database with Windows authentication; set the `CONTACTS_CONNECTION_STRING` environment variable for a different local configuration. Use an existing compatible practice database and do not commit credentials.

The modules are independent learning exercises and projects, not a single deployable application.
