# Login Security Monitoring System

## Project Overview
The Login Security Monitoring System is a C# console-based application.

The application identifies suspicious login activity by analysing login records against a set of security policies. The system allows the user to search, sort, load and save login records. It also allows the user to generate a security report and record analysis results into a file.

## Features
- Loading and saving login records as JSON files.
- Detection of three or more failed login attempts per user.
- Detection of successful logins following three or more consecutive failed attempts.
- Detection of more than ten login attempts from a single IP address.
- Searching login records by IP address or username.
- Sorting records by username, date or failed attempts.
- Generating a security report.
- Audit logging via a text file.
- Data validation and exception handling.

## Software
- Visual Studio 2026
- .NET 10
- C#

## How to Run
- Clone or download the GitHub repository.
- Open the solution in Visual Studio 2026.
- Set LoginSecurityMonitor as the startup project.
- Build and run the application (Ctrl + F5).
- Select option one to load the JSON data.
- Select option two to analyse login records.
- The remaining options are for the other features specified above.

## Design Choices

### Object-Oriented Programming
The system was separated into multiple classes and interfaces to improve organisation and maintainability, allowing specific things to be modified independently without having to change multiple things.

### Strategy Pattern
The Strategy Pattern was implemented to separate individual security policies into individual classes, allowing policies to be added without modifying the existing analysis logic.

### Repository Pattern
The Repository Pattern was implemented to separate data storage and file handling from the main application and its functions, reducing the dependencies between the components of the program.

### File Storage
JSON was used for storing login records due to its structured format. Text files were used for the audit logs due to their simplicity and accessibility.

### Searching and Sorting
Linear search and insertion sort were used because they are simple and easy to use, especially for small datasets like those used in this program.

### Exception Handling
Exception handling, as well as data validation, was used to handle invalid inputs, missing files and malformed JSON without causing issues that may result in the unexpected termination of the application during use.
