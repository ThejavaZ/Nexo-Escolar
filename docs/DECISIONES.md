# Decisiones del proyecto

Documento de decisiones técnicas y de negocio de Nexo Escolar. Se actualiza cuando se adopta, modifica o descarta una decisión importante. No es un diario de cambios.

## Contexto

Nexo Escolar es un proyecto de aprendizaje y portafolio orientado a la administración académica de instituciones educativas genéricas.

El objetivo es profundizar en:

- ASP.NET Core y .NET 10.
- Arquitectura hexagonal.
- Diseño de dominio y DDD táctico.
- CQRS.
- Entity Framework Core y PostgreSQL.
- React y TypeScript.
- Pruebas automatizadas y buenas prácticas de desarrollo.

El proyecto busca mantener una arquitectura comprensible, modular y evolutiva, sin introducir complejidad que el negocio todavía no necesita.

## Decisiones de negocio

### Alcance del sistema

| Decisión                | Elección                                                    | Motivo                                                             |
| ----------------------- | ----------------------------------------------------------- | ------------------------------------------------------------------ |
| Tipo de institución     | Genérica                                                    | Evitar acoplar el dominio a un nivel educativo específico.         |
| Objetivo principal      | Aprendizaje + portafolio                                    | Practicar tecnologías y demostrar conocimientos de arquitectura.   |
| Alcance inicial         | Alumnos, docentes, ciclos, grupos, materias e inscripciones | Construir una base académica funcional.                            |
| Planes de estudio       | Fuera del alcance inicial                                   | No se administran contenidos curriculares ni programas académicos. |
| Pagos                   | Fuera del MVP                                               | No forman parte de la administración académica inicial.            |
| Promociones automáticas | Futuras                                                     | El negocio requiere inscripciones manuales en cada ciclo.          |

### Decisiones del dominio

#### 1. Institución educativa genérica

El sistema no estará limitado a instituciones públicas, privadas, universidades o niveles educativos específicos.

El dominio inicial será deliberadamente ligero y se concentrará en la administración académica básica.

#### 2. Grupos independientes por ciclo escolar

Cada grupo pertenece a un único ciclo escolar.

Dos grupos con el mismo nombre en ciclos distintos son registros independientes.

Ejemplo:

- 3-A, ciclo 2026-2027.
- 3-A, ciclo 2027-2028.

Esto permite conservar el historial de los grupos y sus integrantes.

#### 3. Una inscripción activa por alumno y ciclo

Un alumno solamente puede pertenecer a un grupo mediante una inscripción activa durante un ciclo escolar.

Puede pertenecer a otro grupo en un ciclo diferente.

La integridad de esta regla debe protegerse tanto en Application como en PostgreSQL.

#### 4. Cambios de grupo mediante nuevas inscripciones

Un cambio de grupo no modifica la inscripción anterior.

La inscripción original se cancela y se crea una nueva para el grupo de destino.

Esto conserva el historial de movimientos académicos.

#### 5. Inscripción manual en cada ciclo

Al terminar un ciclo escolar, no se crean inscripciones automáticamente para el siguiente.

Cada alumno debe registrarse nuevamente en el ciclo correspondiente.

La promoción automática podrá evaluarse como una funcionalidad futura.

#### 6. Asignaciones docentes

Una asignación relaciona:

- Un docente.
- Una materia.
- Un grupo.

Un docente puede impartir materias en distintos grupos. Un grupo puede tener diferentes docentes para sus materias.

#### 7. Un docente por materia y grupo

Una combinación de grupo y materia tiene un único docente responsable en cada momento.

Los cambios de docente deben conservar el historial de asignaciones anteriores.

#### 8. Catálogo global de materias

Las materias existen independientemente de los ciclos escolares.

No se crean catálogos nuevos por ciclo ni se administran planes de estudio.

Ejemplos:

- Matemáticas.
- Matemáticas I.
- Matemáticas II.
- Historia.
- Inglés.

Los nombres duplicados no están permitidos. La comparación deberá considerar normalización de espacios y diferencias de mayúsculas y minúsculas.

#### 9. Información de los grupos

La entidad Group contiene inicialmente:

| Propiedad    | Tipo   | Descripción                        |
| ------------ | ------ | ---------------------------------- |
| Id           | Guid   | Identificador único.               |
| Name         | string | Nombre del grupo, por ejemplo 3-A. |
| Grade        | string | Grado o nivel académico.           |
| SchoolYearId | Guid   | Ciclo escolar al que pertenece.    |

El nombre del grupo debe ser único dentro de su ciclo escolar.

Grade se mantiene como texto para permitir valores numéricos y denominaciones como Preescolar o Inicial.

#### 10. Información de los ciclos escolares

La entidad SchoolYear contiene:

| Propiedad | Tipo     | Descripción                              |
| --------- | -------- | ---------------------------------------- |
| Id        | Guid     | Identificador único.                     |
| Name      | string   | Nombre del ciclo, por ejemplo 2026-2027. |
| StartDate | DateOnly | Fecha de inicio.                         |
| EndDate   | DateOnly | Fecha de finalización.                   |
| IsActive  | bool     | Estado administrativo.                   |

Reglas:

- StartDate no puede ser posterior a EndDate.
- IsActive representa el estado administrativo, no el resultado de comparar las fechas con la fecha actual.
- Un ciclo inactivo no admite nuevas operaciones académicas que requieran un ciclo abierto.
- Desactivar un ciclo no elimina sus registros históricos.

#### 11. Información de los alumnos

La entidad Student contiene:

| Propiedad   | Tipo     | Descripción                  |
| ----------- | -------- | ---------------------------- |
| Id          | Guid     | Identificador único.         |
| FirstName   | string   | Nombre.                      |
| LastName    | string   | Apellidos.                   |
| Email       | string?  | Correo electrónico opcional. |
| DateOfBirth | DateOnly | Fecha de nacimiento.         |
| IsActive    | bool     | Estado del alumno.           |

Reglas:

- Nombre y apellidos son obligatorios.
- El correo electrónico es opcional.
- La fecha de nacimiento no puede ser futura.
- Desactivar un alumno no elimina su historial académico.

La unicidad del correo electrónico queda pendiente de una necesidad explícita del negocio.

#### 12. Información de los docentes

La entidad Teacher contiene:

| Propiedad | Tipo    | Descripción                  |
| --------- | ------- | ---------------------------- |
| Id        | Guid    | Identificador único.         |
| FirstName | string  | Nombre.                      |
| LastName  | string  | Apellidos.                   |
| Email     | string? | Correo electrónico opcional. |
| IsActive  | bool    | Estado del docente.          |

No se agregan especialidades, títulos profesionales ni departamentos porque no son necesarios para el alcance actual.

Los docentes inactivos conservan sus asignaciones históricas.

#### 13. Catálogo de materias

La entidad Subject contiene:

| Propiedad   | Tipo    | Descripción           |
| ----------- | ------- | --------------------- |
| Id          | Guid    | Identificador único.  |
| Name        | string  | Nombre de la materia. |
| Description | string? | Descripción opcional. |
| IsActive    | bool    | Estado de la materia. |

Reglas:

- El nombre es obligatorio.
- No se permiten nombres duplicados.
- La comparación debe ser consistente con la normalización definida para el catálogo.
- Las materias inactivas conservan su historial de asignaciones.

La unicidad se validará en Application y se protegerá mediante una restricción de persistencia.

#### 14. Inscripciones

La entidad Enrollment contiene:

| Propiedad      | Tipo             | Descripción               |
| -------------- | ---------------- | ------------------------- |
| Id             | Guid             | Identificador único.      |
| StudentId      | Guid             | Alumno.                   |
| GroupId        | Guid             | Grupo.                    |
| SchoolYearId   | Guid             | Ciclo escolar.            |
| EnrollmentDate | DateOnly         | Fecha de inscripción.     |
| Status         | EnrollmentStatus | Estado de la inscripción. |

Estados iniciales:

- Active.
- Cancelled.
- Completed.

Reglas:

- Un alumno no puede tener dos inscripciones activas en el mismo ciclo.
- El ciclo de la inscripción debe coincidir con el ciclo del grupo.
- El ciclo debe estar activo al registrar una nueva inscripción.
- Una inscripción cancelada no se reactiva directamente.
- Las inscripciones completadas y canceladas conservan su historial.

Aunque el ciclo pueda obtenerse a través del grupo, SchoolYearId se mantiene explícitamente en Enrollment para representar el contexto de la inscripción. La consistencia entre ambos identificadores deberá garantizarse en el modelo y la persistencia.

#### 15. Asignaciones docentes

La entidad TeachingAssignment contiene:

| Propiedad | Tipo      | Descripción              |
| --------- | --------- | ------------------------ |
| Id        | Guid      | Identificador único.     |
| TeacherId | Guid      | Docente asignado.        |
| SubjectId | Guid      | Materia impartida.       |
| GroupId   | Guid      | Grupo correspondiente.   |
| StartDate | DateOnly  | Inicio de la asignación. |
| EndDate   | DateOnly? | Fin de la asignación.    |

Reglas:

- Una combinación de grupo y materia tiene una sola asignación vigente.
- EndDate null representa una asignación vigente.
- Los cambios de docente conservan las asignaciones anteriores.
- EndDate no puede ser anterior a StartDate.
- No deben existir periodos superpuestos para una misma combinación de grupo y materia.
- El docente debe estar activo al realizar una nueva asignación.

La vigencia y la prevención de superposiciones deberán garantizarse también en la persistencia cuando sea posible.

---

## Stack tecnológico

| Área                 | Tecnología                        |
| -------------------- | --------------------------------- |
| Lenguaje backend     | C#                                |
| Framework            | ASP.NET Core sobre .NET 10 LTS    |
| Arquitectura         | Hexagonal (puertos y adaptadores) |
| Diseño de dominio    | DDD táctico                       |
| Patrón de aplicación | CQRS                              |
| ORM                  | Entity Framework Core             |
| Proveedor PostgreSQL | Npgsql                            |
| Base de datos        | PostgreSQL 17                     |
| Frontend             | React + TypeScript + Vite         |
| Datos remotos        | TanStack Query                    |
| Formularios          | React Hook Form + Zod             |
| Pruebas backend      | NUnit                             |
| Entorno local        | Docker Compose                    |
| CI                   | GitHub Actions (futuro)           |
| Licencia             | MIT                               |

## Arquitectura hexagonal

La regla central es que las dependencias de código apuntan hacia adentro.

El dominio es independiente de los detalles técnicos. Application define los casos de uso y los puertos que necesita. Infrastructure implementa los adaptadores. Web conecta el mundo HTTP con la aplicación.

```text
School.Domain
      ↑
School.Application
      ↑
      ├── School.Infrastructure
      └── School.Web
```

### Responsabilidades por proyecto

**School.Domain**

- Entidades y agregados.
- Objetos de valor cuando sean necesarios.
- Invariantes.
- Comportamientos de negocio.
- Errores de dominio.

No depende de EF Core, Npgsql, ASP.NET Core ni Laranet.

**School.Application**

- Commands y Queries.
- Handlers.
- Contratos de entrada y salida.
- DTO de aplicación.
- Puertos para operaciones externas.
- Coordinación de casos de uso.
- Validaciones de aplicación.

No conoce los detalles de implementación de PostgreSQL ni HTTP.

**School.Infrastructure**

- SchoolDbContext.
- Configuraciones de EF Core.
- Migraciones.
- Implementaciones de repositorios y puertos.
- Configuración de Npgsql.
- Consultas de lectura especializadas.
- Adaptadores técnicos.

**School.Web**

- Endpoints HTTP.
- Composición de dependencias.
- Autorización y autenticación.
- OpenAPI.
- Manejo de excepciones HTTP.
- Logging y configuración del servidor.

### Reglas prácticas de arquitectura

1. El dominio no depende de infraestructura ni frameworks externos.
2. Los puertos se definen en Application y se implementan en Infrastructure.
3. Los tipos de EF Core y Npgsql no cruzan hacia Domain o Application.
4. No se expone IQueryable fuera de Infrastructure.
5. No se crea un repositorio genérico para ocultar todas las consultas.
6. No se agrega una Unit of Work adicional automáticamente: DbContext ya proporciona el mecanismo de unidad de trabajo.
7. No se agregan abstracciones por anticipación.
8. Las validaciones HTTP se distinguen de las reglas de negocio.
9. Las restricciones críticas también deben protegerse en PostgreSQL.
10. No se ejecutan migraciones automáticamente en producción al iniciar la API.

## CQRS

Nexo Escolar utilizará CQRS para separar las operaciones que modifican información de las que consultan información.

### Commands

Representan intenciones de escritura.

Ejemplos:

- CreateStudent.
- UpdateStudent.
- DeactivateStudent.
- EnrollStudent.
- CancelEnrollment.
- AssignTeacher.

### Queries

Representan operaciones de lectura.

Ejemplos:

- GetStudentById.
- GetStudents.
- GetGroups.
- GetSchoolYears.
- GetStudentHistory.

### Reglas CQRS

- Los Commands modifican el estado mediante casos de uso.
- Las Queries no modifican el estado.
- Los modelos de lectura pueden ser distintos de las entidades del dominio.
- Inicialmente se utiliza una única base de datos PostgreSQL.
- EF Core será el mecanismo inicial de persistencia tanto para escrituras como para lecturas.
- No se requiere MediatR.
- No se requiere separación física de bases de datos.
- No se implementa Event Sourcing.
- No se incorporan colas ni mensajería sin una necesidad real.

La implementación inicial será explícita y sencilla. Se evaluará una abstracción propia para handlers o dispatching solamente cuando aporte valor.

## Agregados iniciales

Se adoptan siete agregados como punto de partida:

| Aggregate Root     | Responsabilidad                             |
| ------------------ | ------------------------------------------- |
| Student            | Identidad e información del alumno.         |
| Teacher            | Identidad e información del docente.        |
| SchoolYear         | Ciclo escolar y estado administrativo.      |
| Group              | Grupo y ciclo escolar al que pertenece.     |
| Subject            | Catálogo global de materias.                |
| Enrollment         | Inscripción y su historial.                 |
| TeachingAssignment | Asignación temporal de docentes y materias. |

Los agregados se relacionan mediante identificadores. No se cargan automáticamente objetos completos de otros agregados.

Las reglas que requieren consultar varios agregados se coordinan mediante casos de uso en Application y se protegen con restricciones de persistencia cuando corresponda.

Esta separación es un punto de partida y podrá revisarse cuando el dominio lo justifique.

## Laranet

Laranet es el toolkit personal de productividad para proyectos backend .NET.

Podrá utilizarse en Nexo Escolar para simplificar tareas repetitivas, pero no debe convertirse en una dependencia del dominio.

Posibles funcionalidades futuras:

- Generación de Commands y Queries.
- Generación de handlers.
- Estructuras de carpetas para CQRS.
- Configuración y logging.
- Manejo estandarizado de excepciones.
- Plantillas de configuración y scaffolding.

Las funcionalidades se implementarán en Laranet después de haber experimentado y validado su utilidad en proyectos reales.

## Versiones y soporte

- .NET 10 LTS, fijado en `backend/global.json`.
- PostgreSQL 17 para desarrollo local.
- EF Core y Npgsql deben utilizar versiones compatibles entre sí.
- Las dependencias nuevas deben revisarse antes de incorporarse.
- Se prefieren versiones estables con soporte vigente.

## Regla personal

> Antes de crear una clase, debo poder explicar qué responsabilidad tiene, qué problema resuelve y por qué pertenece a esa capa.

> Antes de agregar una abstracción, debo poder explicar qué complejidad elimina y qué costo introduce.

La arquitectura debe facilitar el mantenimiento y la evolución del proyecto, no convertirse en un objetivo por sí misma.

## Licencia

Nexo Escolar se distribuye bajo la licencia MIT.

Se mantiene la licencia MIT existente en el repositorio.
