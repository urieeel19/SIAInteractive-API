# 🧱 API - Clean Architecture (CQRS + MediatR + FluentValidation)

Este proyecto implementa una **API REST** desarrollada en **.NET 8.0**, siguiendo los principios de **Arquitectura Limpia**, con separación clara de capas y responsabilidades.  
Incluye el patrón **CQRS (Command and Query Responsibility Segregation)**, junto con **MediatR** para el manejo de comandos y consultas, y **FluentValidation** para las validaciones de negocio.  

Además, cuenta con **tests unitarios** que cubren los flujos principales de la aplicación.

## 🏗️ Arquitectura del Proyecto

El proyecto aplica **Clean Architecture**, organizando la solución en capas bien definidas (API, Application, Domain, Infrastructure y Tests).  
Dentro de la capa `Application`, se adopta el **patrón Feature Folder** —también conocido como **Vertical Slice Architecture**— que agrupa todo lo relacionado con una misma funcionalidad en una única carpeta (comandos, queries, handlers y validadores).

La API implementa el patrón Result, que permite estandarizar las respuestas y centralizar el manejo de errores en toda la aplicación.
Cada operación devuelve un objeto Result<T> que indica explícitamente si la ejecución fue exitosa (IsSuccess = true) o si ocurrió un error, junto con el mensaje y los datos correspondientes.
