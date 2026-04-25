# API Automation Framework C# BDD

![.NET](https://img.shields.io/badge/.NET-8-blue)
![RestSharp](https://img.shields.io/badge/API-RestSharp-green)
![Reqnroll](https://img.shields.io/badge/BDD-Reqnroll-orange)
![NUnit](https://img.shields.io/badge/TestFramework-NUnit-yellow)

A scalable API automation framework built with **C#**, **Reqnroll (BDD)**, **NUnit**, and **RestSharp**.

## Overview

This project demonstrates a maintainable API automation framework using reusable clients, centralized configuration, hooks, response validation utilities, and BDD feature files.

It is designed to showcase practical API test automation skills such as:
- GET and POST request validation
- status code verification
- response body assertions
- deserialization
- reusable response validation
- negative API coverage using real API behavior

## Tech Stack

- C#
- .NET 8
- Reqnroll
- NUnit
- RestSharp
- FluentAssertions
- Microsoft.Extensions.Configuration

## Framework Design

- `Config/` → strongly typed API settings
- `Clients/` → reusable API client
- `Models/` → request and response models
- `Hooks/` → scenario lifecycle hooks
- `Utilities/` → configuration and response validation helpers
- `StepDefinitions/` → BDD step definitions
- `Features/` → feature files

## Current Test Coverage

- Retrieve a single user successfully
- Create a new user successfully
- Retrieve a non-existent user

## Key Features

- Configuration-driven execution via `appsettings.json`
- Reusable API client design
- Reusable response validator
- BDD scenarios with Reqnroll
- Positive and negative API coverage
- JSON deserialization with typed models

## How to Run

1. Clone the repository
2. Open the solution in Visual Studio
3. Restore NuGet packages
4. Run tests using Test Explorer

## Future Improvements

- HTML reporting integration
- CI/CD pipeline integration
- Additional request types (PUT, PATCH, DELETE)
- Expanded negative test coverage
- Authentication handling for secured APIs