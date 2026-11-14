# Roadmap de Nexo Escolar

Proyecto de aprendizaje estructurado por sprints, siguiendo prácticas de desarrollo profesional. No existe una duración fija: algunos sprints pueden tomar una tarde y otros varios días. Lo importante es cumplir los criterios de aceptación antes de avanzar.

**Objetivo:** construir una plataforma genérica de administración escolar utilizando .NET, arquitectura hexagonal, CQRS, Entity Framework Core y React.

**Regla de arquitectura:** no se crean todas las entidades, repositorios ni handlers de antemano. Primero se entiende el dominio, se establecen sus reglas y se definen los límites de la aplicación. Después se construyen funcionalidades completas de extremo a extremo.

---

## Flujo de Git

- Una rama por sprint: `sprint/0-preparacion`, `sprint/1-dominio`, etc.
- Trabajo sobre la rama del sprint con commits pequeños y frecuentes.
- Cuando se cumplen todos los criterios de aceptación:
  1. Merge a `main`.
  2. Tag: `sprint-N-done`.
  3. Push de `main` y del tag.
- Convención de mensajes: `feat:`, `fix:`, `docs:`, `chore:`, `test:`.
- Sin criterios cumplidos y sin merge + push, no se avanza al siguiente sprint.

```bash
git switch -c sprint/1-dominio

# Trabajo y commits

git switch main
git merge sprint/1-dominio
git tag sprint-1-done
git push origin main sprint-1-done
```

---

## Sprints

### Sprint 0 — Preparación arquitectónica

**Estado:** [x] Completado

**Objetivo:** preparar una solución consistente antes de implementar funcionalidad escolar.

- [x] Crear la solución .NET.
- [x] Configurar los proyectos de la arquitectura hexagonal.
- [x] Configurar .NET 10.
- [x] Verificar las referencias entre proyectos.
- [x] Eliminar clases generadas innecesarias.
- [x] Configurar nullable reference types.
- [x] Crear `.gitignore` para backend y frontend.
- [x] Limpiar artefactos de compilación.
- [x] Documentar las responsabilidades de cada proyecto.
- [x] Configurar Docker Compose con PostgreSQL.
- [x] Preparar la estructura inicial del repositorio.

**Nota:** los nombres vigentes de la solución y los proyectos son `School.slnx` y `School.Web`. La documentación debe mantenerse alineada con la estructura real del repositorio.

**Criterio de aceptación:** solución compilable, referencias correctas y entorno de desarrollo preparado.

### Sprint 1 — Dominio y reglas de negocio

**Estado:** [ ] Por comenzar

**Objetivo:** diseñar el dominio académico de Nexo Escolar sin depender de frameworks externos ni detalles de persistencia.

El modelo inicial contempla:

- [ ] `Student`: información y estado del alumno.
- [ ] `Teacher`: información y estado del docente.
- [ ] `SchoolYear`: administración de ciclos escolares.
- [ ] `Group`: grupos independientes por ciclo escolar.
- [ ] `Subject`: catálogo global de materias.
- [ ] `Enrollment`: inscripción de alumnos a grupos.
- [ ] `TeachingAssignment`: asignaciones temporales de docentes y materias.

**Reglas de negocio acordadas:**

- Un grupo pertenece a un único ciclo escolar.
- Un alumno puede tener solamente una inscripción activa por ciclo escolar.
- Los cambios de grupo generan una nueva inscripción; no modifican el historial anterior.
- Cada nuevo ciclo requiere una nueva inscripción.
- No se generan promociones automáticas entre ciclos.
- Un grupo y una materia tienen un solo docente responsable en cada momento.
- Las asignaciones docentes conservan su historial.
- Las materias pertenecen a un catálogo global.
- Los nombres de las materias no pueden duplicarse.
- Un ciclo escolar tiene fechas de inicio y finalización válidas.
- Las operaciones académicas deben respetar el estado administrativo del ciclo.

**Trabajo técnico:**

- [ ] Definir `Entity` y `AggregateRoot`.
- [ ] Confirmar los límites de los siete agregados.
- [ ] Implementar invariantes y comportamientos del dominio.
- [ ] Definir errores de dominio.
- [ ] Identificar validaciones que requieren consultar otros agregados.
- [ ] Escribir pruebas unitarias con NUnit.
- [ ] Revisar que el dominio no tenga dependencias de EF Core, Npgsql o ASP.NET Core.

No implementar todavía repositorios, controladores ni migraciones.

**Criterio de aceptación:** los siete agregados iniciales tienen responsabilidades definidas, las reglas de negocio implementadas están cubiertas por pruebas y el dominio compila independientemente.

### Sprint 2 — Aplicación, puertos y CQRS

**Estado:** [ ] Por comenzar

**Objetivo:** definir las operaciones que ofrece el sistema y separar explícitamente las responsabilidades de lectura y escritura.

En `School.Application`:

- [ ] Definir la estructura de Commands y Queries.
- [ ] Crear contratos de entrada y salida.
- [ ] Implementar handlers para las operaciones necesarias.
- [ ] Definir los puertos de persistencia.
- [ ] Definir DTO de lectura y escritura.
- [ ] Coordinar operaciones que involucren varios agregados.
- [ ] Definir el manejo de errores de aplicación.
- [ ] Definir validaciones de los casos de uso.

**Reglas CQRS:**

- Commands representan operaciones que modifican el estado.
- Queries representan operaciones de consulta.
- Los modelos de lectura pueden ser diferentes de las entidades del dominio.
- Las consultas no deben modificar el estado.
- Inicialmente se utilizará una única base de datos PostgreSQL.
- No se implementarán bases de datos independientes para lectura y escritura.
- No se requiere MediatR: se evaluará una implementación explícita y ligera.
- No se agregará Event Sourcing ni mensajería.

**Criterio de aceptación:** los casos de uso principales pueden probarse sin iniciar PostgreSQL ni un servidor HTTP. Commands y Queries tienen responsabilidades diferenciadas.

### Sprint 3 — Infraestructura y PostgreSQL

**Estado:** [ ] Por comenzar

**Objetivo:** implementar los adaptadores técnicos que necesita Application.

En `School.Infrastructure`:

- [ ] Configurar PostgreSQL mediante Npgsql.
- [ ] Crear `SchoolDbContext`.
- [ ] Configurar entidades mediante `IEntityTypeConfiguration<T>`.
- [ ] Implementar los puertos de persistencia.
- [ ] Configurar las relaciones y restricciones de integridad.
- [ ] Crear las migraciones de EF Core.
- [ ] Definir transacciones para operaciones que lo requieran.
- [ ] Implementar consultas especializadas para los modelos de lectura.
- [ ] Verificar restricciones de unicidad y consistencia.
- [ ] Documentar el procedimiento para aplicar migraciones.

**Reglas técnicas:**

- EF Core y `DbContext` permanecen en Infrastructure.
- Las entidades de dominio no dependen de EF Core.
- No se expone `IQueryable` hacia Application.
- No se crea un repositorio genérico automáticamente.
- No se agrega una Unit of Work adicional sin una necesidad real.
- Las migraciones se administran desde Infrastructure.
- No se ejecutan migraciones automáticamente en producción al iniciar la API.

**Criterio de aceptación:** los adaptadores implementan los puertos de Application y pueden operar sobre PostgreSQL sin trasladar detalles de persistencia al dominio.

### Sprint 4 — API y composición

**Estado:** [ ] Por comenzar

**Objetivo:** conectar los casos de uso con el mundo HTTP.

En `School.Web`:

- [ ] Configurar inyección de dependencias.
- [ ] Registrar los handlers y adaptadores.
- [ ] Configurar la composición de la aplicación.
- [ ] Exponer endpoints para Commands y Queries.
- [ ] Validar las solicitudes HTTP.
- [ ] Traducir resultados y errores a respuestas HTTP.
- [ ] Configurar OpenAPI.
- [ ] Configurar logging y manejo centralizado de excepciones.
- [ ] Probar los endpoints con un cliente HTTP.

**Criterio de aceptación:** es posible ejecutar una operación completa desde HTTP, pasando por Application e Infrastructure hasta PostgreSQL.

### Sprint 5 — Pruebas y calidad

**Estado:** [ ] Por comenzar

Se mantiene NUnit.

- [ ] Pruebas unitarias de las entidades y agregados.
- [ ] Pruebas de invariantes del dominio.
- [ ] Pruebas de handlers y casos de uso.
- [ ] Dobles de prueba para los puertos de Application.
- [ ] Pruebas de integración de EF Core y PostgreSQL.
- [ ] Pruebas de restricciones de integridad.
- [ ] Pruebas HTTP para endpoints críticos.
- [ ] Verificar concurrencia en operaciones que requieren unicidad.
- [ ] Revisar errores y casos límite.

Las pruebas unitarias no necesitan PostgreSQL. Las pruebas de integración deben utilizar una base de datos aislada.

**Criterio de aceptación:** las reglas de negocio, los casos de uso y los flujos críticos cuentan con pruebas automatizadas y detectan regresiones.

### Sprint 6 — Primer módulo escolar completo

**Estado:** [ ] Por comenzar

**Objetivo:** convertir la arquitectura en funcionalidad útil.

El primer módulo será Students.

- [ ] Registrar alumnos.
- [ ] Consultar un alumno por identificador.
- [ ] Listar alumnos con paginación.
- [ ] Buscar y filtrar alumnos.
- [ ] Actualizar información personal.
- [ ] Activar y desactivar alumnos.
- [ ] Definir los contratos de respuesta.
- [ ] Documentar los endpoints.

Se reutilizarán los conocimientos de paginación, filtros y modelos de consulta aprendidos en Warehouse API.

**Criterio de aceptación:** el módulo de alumnos funciona de extremo a extremo, está probado y documentado.

### Sprint 7 — Seguridad y auditoría

**Estado:** [ ] Por comenzar

- [ ] Implementar autenticación.
- [ ] Definir usuarios, roles y políticas de autorización.
- [ ] Proteger los endpoints.
- [ ] Registrar acciones relevantes en una bitácora.
- [ ] Proteger credenciales y contraseñas.
- [ ] Evitar exponer datos personales innecesarios.
- [ ] Definir las políticas de acceso a la información académica.

No construir todos los permisos antes de tener claros los usuarios y los módulos del sistema.

**Criterio de aceptación:** los endpoints están protegidos y las acciones relevantes quedan registradas.

### Sprint 8 — Frontend administrativo

**Estado:** [ ] Por comenzar

El frontend consume la API existente y no duplica reglas de negocio.

Stack:

- React.
- TypeScript.
- Vite.
- TanStack Query.
- React Hook Form.
- Zod.

Trabajo:

- [ ] Configurar navegación y estructura visual.
- [ ] Crear el cliente HTTP.
- [ ] Implementar las pantallas de alumnos.
- [ ] Gestionar estados de carga y errores.
- [ ] Implementar formularios y validaciones de interfaz.
- [ ] Integrar autenticación y permisos.
- [ ] Verificar las operaciones contra la API real.

**Criterio de aceptación:** es posible administrar el módulo de alumnos desde el navegador utilizando el backend real.

---

## Posibles extensiones futuras

No forman parte del MVP ni bloquean los sprints iniciales.

- Promoción automática de alumnos entre ciclos.
- Planes de estudio y programas curriculares.
- Calificaciones y evaluaciones.
- Asistencia.
- Tutores y contactos de emergencia.
- Reportes académicos avanzados.
- Notificaciones.
- Separación física de modelos de lectura y escritura si la escala lo justifica.

---

## Regla de avance

> Antes de crear una clase, debo poder explicar qué responsabilidad tiene, qué problema resuelve y por qué pertenece a esa capa.
> Antes de implementar una funcionalidad, debo poder explicar qué necesidad del negocio resuelve y qué reglas debe respetar.

La arquitectura debe ayudar a resolver problemas reales, no convertirse en una colección de patrones y abstracciones innecesarias.
