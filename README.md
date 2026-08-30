
# SMS Management API

Eine Backend-Anwendung für die Verwaltung von SMS-Management.
Die APIs von diesem Service können von anderen Anwendungen und Services genutzt werden. Je nach Konfiguration und Anfrage können SMS-Nachrichten an einzelne Empfänger oder an Gruppen gesendet werden.
Das System unterstützt den Versand von SMS-Nachrichten über externe SMS-Provider-Webservices oder über einen GSM-Server.
Das Projekt wurde mit ASP.NET Core 5 entwickelt und folgt einer mehrschichtigen Architektur, um die verschiedenen Aufgaben der Anwendung zu trennen.

## Funktionen
- RESTful API-Endpunkte
- Verwaltung von SMS-Empfängern und -Gruppen
- Versand von SMS-Nachrichten an Einzelpersonen oder Gruppen
- Integration mit externen SMS-Provider-Webservices
- Unterstützung für SMS-Versand über einen GSM-Server
- Protokollierung des Zustellstatus von Nachrichten
- Datenspeicherung in SQL Server mit Entity Framework Core
- Asynchrone Operationen mit Async/Await
- Zentrale Middleware für die Fehlerbehandlung
- Dependency Injection
- Datenbank-Migrationen mit Entity Framework Core


## Technologie-Stack:
- C#
- .NET 5
- ASP.NET Core
- Entity Framework Core
- SQL Server
- LINQ

##Projektarchitektur:
Die Lösung ist in mehrere Projekte aufgeteilt, um die verschiedenen Aufgaben der Anwendung zu trennen.

```text
SMSManagementAPI
│
├── Common
│   └── Gemeinsame Hilfsfunktionen und Komponenten
│
├── Entities
│   └── Anwendungsentitäten und Modelle
│
├── DAL
│   ├── Entity Framework Core DbContext
│   ├── Repositories
│   └── Datenbank-Migrationen
│
├── Services
│   └── SMS-bezogene Services
│
├── WebFramework
│   ├── API-Infrastruktur
│   ├── Middleware
│   └── Startup-Erweiterungen
│
└── HumanResource
    └── ASP.NET Core-Anwendung und API-Endpunkte
```


Diese Architektur trennt Datenzugriff, Anwendungsservices, Domänenmodelle und Web-Infrastruktur. Dadurch ist die Anwendung leichter zu pflegen und zu erweitern.

## Datenzugriff
Entity Framework Core wird als ORM verwendet, SQL Server als relationale Datenbank.

Die Datenzugriffsschicht enthält:
- AppDbContext
- Entitätskonfigurationen
- Repository-Implementierungen
- LINQ-Abfragen
- Asynchrone CRUD-Operationen
- Datenbank-Migrationen mit Entity Framework Core
- Die Repository-Schicht trennt datenbankbezogene Operationen von den Controllern und anderen Teilen der Anwendung.

## Voraussetzungen
Um die aktuelle Version des Projekts auszuführen, benötigst du:
- Visual Studio
- .NET SDK
- SQL Server
- Entity Framework Core Tools

## Datenbank konfigurieren
Konfiguriere die SQL Server-Verbindungszeichenfolge in der Anwendungskonfiguration oder mit .NET User Secrets.
Sensible Informationen wie Datenbank-Zugangsdaten sollten nicht in die Versionskontrolle hochgeladen werden.

## Gezeigte Konzepte
Dieses Projekt zeigt praktische Erfahrung mit mehreren Konzepten der Backend-Entwicklung:
- Mehrschichtige Anwendungsarchitektur
- Objektorientierte Programmierung
- Dependency Injection
- Repository Pattern
- Entwicklung von RESTful APIs
- Modellierung relationaler Datenbanken
- Entity Framework Core
- LINQ
- Async/Await
- Middleware
- Integration mit externen SMS-Services

## Projektzweck
Dieses Repository ist ein Portfolio-Projekt für die Backend-Entwicklung. 
Es zeigt praktische Erfahrung mit ASP.NET Core, C#, SQL Server, REST APIs, Entity Framework Core, Datenzugriff, der Integration externer Services und Softwarearchitektur.

