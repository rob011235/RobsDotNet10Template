# MyApp Documentation

# Diagram
```mermaid
graph TD

    subgraph CommonLayer["Shared Models"]
        Common["MyApp.Common"]
    end

    subgraph AbstractionsLayer["Service Abstractions"]
        Abstractions["MyApp.Abstractions"]
    end

    subgraph InfrastructureLayer["Infrastructure"]
        Infra["MyApp.Infrastructure"]
        DB[("Sqlite")]
    end

    subgraph ServiceImplLayer["Service Implementations"]
        HttpLib["MyApp.Http"]
        InMemorySvc["InMemory Contact Service"]
        EfSvc["EF Contact Service"]
    end

    subgraph UILayer["UI / Hosts"]
        Maui["MyApp (MAUI)"]
        Web["MyApp.Web (Server)"]
        Wasm["MyApp.Web.Client (WASM)"]
        SharedUI["MyApp.Shared (RCL)"]
    end

    %% Dependencies
    Abstractions --> Common
    Infra --> Abstractions
    Infra --> Common
    Infra --> DB

    HttpLib --> Abstractions
    HttpLib --> Common

    InMemorySvc --> Abstractions
    EfSvc --> Abstractions
```

## 1. Project Setup Overview
Step 1 — Create the MAUI Blazor Hybrid with Web App Template

This produces:

MyApp (MAUI Hybrid App)

MyApp.Web (Blazor Server App)

MyApp.Web.Client (Blazor WebAssembly)

MyApp.Shared (Razor Class Library)

Step 2 — Add Four Class Libraries
Project Name	Purpose
MyApp.Common	Shared DTOs & data models
MyApp.Abstractions	Interfaces for Data Services
MyApp.Infrastructure	EF Core + Sqlite + Data Access Implementation
MyApp.Http	HttpClient-based DataService implementations
## 2. High-Level Layered Architecture
Presentation Layer (UI)

MyApp (MAUI Blazor Hybrid)

MyApp.Web (Blazor Server UI)

MyApp.Web.Client (Blazor WASM)

MyApp.Shared (shared Razor UI components)

Application / Service Layer

MyApp.Abstractions

Service implementations:

In-memory (initial)

EF Core implementation (later, in Infrastructure)

HttpClient implementation (later, in MyApp.Http)

Domain / Shared Models Layer

MyApp.Common

DTOs, models like ContactFormModel

Infrastructure Layer

MyApp.Infrastructure

EF Core

AppDbContext

Entities like ContactSubmission

Database

Sqlite database: myapp.db

## 3. Project-by-Project Breakdown
3.1 MyApp (MAUI Blazor Hybrid)

Type: .NET MAUI Blazor Hybrid App
Purpose:

Hosts Blazor UI inside MAUI

Uses Http-based DataServices

Runs on Windows, macOS, Android, iOS

References:

MyApp.Common

MyApp.Abstractions

MyApp.Http

MyApp.Shared

Typical Structure:

MyApp/
  App.xaml
  MainPage.xaml
  MauiProgram.cs
  Platforms/
  wwwroot/
  Pages/
  Components/

3.2 MyApp.Web (Blazor Server)

Type: ASP.NET Core Blazor Server App
Purpose:

Backend server host

Web API endpoints

Blazor Server UI

Registers EF Core DbContext

Injects DataService implementations

References:

MyApp.Common

MyApp.Abstractions

MyApp.Infrastructure

MyApp.Shared

Typical Structure:

MyApp.Web/
  Program.cs
  appsettings.json
  wwwroot/
  Pages/
  Components/
  Api/
  Services/

3.3 MyApp.Web.Client (Blazor WASM)

Type: Blazor WebAssembly
Purpose:

Web client calling MyApp.Web via HttpClient

Shares components via MyApp.Shared

References:

MyApp.Common

MyApp.Abstractions

MyApp.Http

MyApp.Shared

Folder Structure:

MyApp.Web.Client/
  Program.cs
  wwwroot/
  Pages/
  Components/

3.4 MyApp.Shared (Razor Class Library)

Type: Razor Class Library
Purpose: Shared Razor components, layouts, and UI helpers

References:

None (except optionally Abstractions for DI)

Uses only UI-related code

Folder Structure:

MyApp.Shared/
  Components/
  Pages/
  Shared/
  wwwroot/

3.5 MyApp.Common

Type: Class Library
Purpose:

DTOs

Shared models

Request/response objects

Enums

References: None

Folder Structure:

MyApp.Common/
  Models/
  Requests/
  Responses/
  Enums/

3.6 MyApp.Abstractions

Type: Class Library
Purpose:

Interfaces for DataServices

Definition of application-level contracts

References:

MyApp.Common

Folder Structure:

MyApp.Abstractions/
  DataServices/
  Repositories/
  Interfaces/

3.7 MyApp.Infrastructure

Type: Class Library
Purpose:

EF Core

Sqlite persistence

DbContext

EF entity models

Server-side DataService implementations

References:

MyApp.Common

MyApp.Abstractions

Folder Structure:

MyApp.Infrastructure/
  DbContexts/
    AppDbContext.cs
  Entities/
    ContactSubmission.cs
  DataServices/
    ContactServiceEf.cs
  Migrations/
  Sqlite/

3.8 MyApp.Http

Type: Class Library
Purpose: HttpClient-based DataServices

References:

MyApp.Common

MyApp.Abstractions

Folder Structure:

MyApp.Http/
  DataServices/
  HttpClients/
  Endpoints/

## 4. NuGet Packages by Project
Project	Packages Needed	Notes
MyApp	(None)	MAUI template includes required packages
MyApp.Web	Microsoft.EntityFrameworkCore.Design (later)	For migrations
MyApp.Web.Client	(None)	WASM template includes required packages
MyApp.Shared	(None)	Add MudBlazor/etc. only if desired
MyApp.Common	(None)	DTO library
MyApp.Abstractions	(None)	Interfaces only
MyApp.Infrastructure	Microsoft.EntityFrameworkCore
Microsoft.EntityFrameworkCore.Sqlite	EF Core persistence layer
MyApp.Http	(None)	System.Net.Http is built-in
MyApp.Tests	xunit
xunit.runner.visualstudio
Microsoft.NET.Test.Sdk
coverlet.collector	Test project
## 5. ASCII Architecture Diagrams
Layered View
+---------------------------------------------------------+
|                    Presentation Layer                   |
|  MyApp (MAUI), MyApp.Web (Server), MyApp.Web.Client     |
|  Shared UI in MyApp.Shared                              |
+---------------------------+-----------------------------+
                            |
                            v
+---------------------------------------------------------+
|              Application / Service Layer                |
|  MyApp.Abstractions + Implementations (InMemory, EF,    |
|  HttpClient)                                            |
+---------------------------+-----------------------------+
                            |
                            v
+---------------------------------------------------------+
|                Shared Models / DTO Layer                |
|                     MyApp.Common                        |
+---------------------------+-----------------------------+
                            |
                            v
+---------------------------------------------------------+
|                Infrastructure / Persistence             |
|              MyApp.Infrastructure + Sqlite DB           |
+---------------------------------------------------------+

Dependency View
MyApp.Common (no references)
        ^
        |
MyApp.Abstractions
        ^
        |
MyApp.Infrastructure
        ^
   +----+-----+-------+--------+
   |          |       |        |
 MyApp     MyApp.Web MyApp.WASM MyApp.Shared
   |          |        |         |
   +----------+--------+---------+
               Uses Common + Abstractions

## 6. Contact Form Processing Flow

User opens the Contact page in MAUI, WASM, or Server.

A shared <ContactForm /> component from MyApp.Shared renders.

Blazor binds to ContactFormModel in MyApp.Common.

Form submission triggers IContactFormService.SubmitAsync from MyApp.Abstractions.

DI resolves service:

Initially: InMemoryContactFormService (in MyApp.Web)

Later: EfContactFormService (in MyApp.Infrastructure)

EF implementation maps ContactFormModel → ContactSubmission.

AppDbContext saves the entity to the Sqlite database.

Admin pages can call GetRecentAsync() to show recent submissions.

Future enhancement: Email sending via IEmailSender abstraction.

## 7. Final Clean Dependency Graph (Ideal State)
   MyApp.Common
        ↑
   MyApp.Abstractions
        ↑
   MyApp.Infrastructure
        ↑
+-------+------+-----------+---------+
|      UI Layer: MyApp, MyApp.Web, MyApp.Web.Client, MyApp.Shared
+-------------------------------------+
