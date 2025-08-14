# CarCheck System

A comprehensive vehicle inspection and management system built with ASP.NET Framework 4.7.2. The system consists of a web application and a REST API for vehicle information management and searches.

## Features

- Vehicle search and inspection by license plate number
- User management system with admin and regular user roles
- Search history logging and management
- User profile management with avatar support
- Administrative dashboard for system management
- REST API for vehicle data integration

## Project Structure

The solution consists of two main projects:

1. CarCheck (Web Application)
   - User interface and administrative panels
   - User authentication and authorization
   - Vehicle search and management interface
   - Profile management

2. CarCheckApi
   - REST API endpoints for vehicle data
   - Search functionality
   - Integration with external vehicle data sources

## Technical Stack

- .NET Framework 4.7.2
- ASP.NET Web Forms
- ASP.NET Web API
- MS SQL Server (Database)
- jQuery for client-side functionality

## Security Features

- TLS 1.2 protocol enforcement
- Secure session management
- Role-based access control
- Secure avatar handling

## API Endpoints

The system provides the following API endpoints:

- GET `/api/searches` - Retrieve all search logs
- GET `/api/searches/{id}` - Get specific search log
- GET `/api/searches?userId={id}` - Get user-specific search logs
- POST `/api/searches` - Perform new vehicle search
- DELETE `/api/searches/{id}` - Delete search log

## System Requirements

- .NET Framework 4.7.2
- MS SQL Server
- IIS 7.0 or later



