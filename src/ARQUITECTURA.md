# Arquitectura de GECO (GeConnect)

**Referencia técnica central de la solución.** Describe qué ejecutables existen, qué bibliotecas usan, cómo viaja una operación y qué conviene reutilizar en otra aplicación. Para saber dónde implementar un cambio, empezá por el mapa y seguí los enlaces al código. No es una bitácora, un catálogo exhaustivo de endpoints ni un manual operativo.

**Base verificada:** 11 de diciembre de 2026, árbol de [GeConnect.sln](GeConnect.sln), revisión `8772e4a5`. Se contrastaron la solución, los proyectos versionados, las entradas de los hosts y un recorrido funcional. Los **31** proyectos C# inventariados declaran `net8.0`; **19** pertenecen a la solución principal y **12** están fuera de ella. «Dentro de la solución» no significa «desplegado». El repositorio prueba la composición del software, no qué instancia corre en cada servidor.

## 1. Mapa de ejecución

| Entrada / consumidor | A quién llama o qué ejecuta | Límite importante |
|---|---|---|
| Operador en el navegador | Sitio MVC o Pocket → servicios cliente → API de negocio | El área/controlador MVC presenta la operación; la autorización y el acceso a datos no deben depender de que un botón esté visible. |
| Puesto de venta | Iniciador Windows → Chrome → Caja MVC → clientes de Caja → servicios del backend | El iniciador identifica y abre el puesto; no reemplaza la API ni se conecta a SQL para registrar ventas. |
| Autorizaciones remotas | Caja solicita; el frontend remoto consulta/resuelve vía API; el backend aloja SignalR y workers de expiración y publicación de eventos | La interfaz remota y los procesos de fondo tienen ciclos de vida diferentes. Ver [host API](gc.api/Program.cs) y [host remoto](gc.auth.remoto/Program.cs). |
| Consulta / impresión interna | El sitio dirige la consulta a la API de negocio y la generación documental a la API de reportes según el módulo | El PDF del gestor y el Excel directo no son necesariamente la misma ruta. |
| Destinatario externo | Portal público MVC → cliente HTTP → API interna de reportes → PDF | No exige publicar el sitio completo ni habilitar acceso SQL al portal. Ver [cliente del portal](gc.reportes.publico/Services/ReportePublicoService.cs). |
| Persistencia del backend | Servicio de aplicación → contrato de datos → implementación de infraestructura → SQL Server | Conviven EF Core, repositorio/unidad de trabajo y SP especializados. La misma infraestructura puede ser compuesta por más de un host. |

Las flechas anteriores son **llamadas o pasos en ejecución**. Las tablas siguientes expresan otra cosa: una referencia de compilación (`ProjectReference`). Por ejemplo, el portal documental no referencia otros proyectos, pero sí necesita la API de reportes en ejecución. A la inversa, que Sitio y Pocket referencien `gc.api.infra` no demuestra que cada pantalla acceda directamente a la base.

## 2. Composición real, proyecto por proyecto

### En GeConnect.sln (19)

| Proyecto | Responsabilidad | Referencias directas a otros proyectos |
|---|---|---|
| [gc.infraestructura](gc.infraestructura/gc.infraestructura.csproj) | Contratos compartidos: DTO, opciones, enumeraciones, respuestas, grillas y utilidades comunes. No es la capa de persistencia. | Ninguna |
| [gc.api.core](gc.api.core/gc.api.core.csproj) | Servicios de negocio, entidades, contratos de datos y servicios, y generadores de reportes. | `gc.infraestructura` |
| [gc.api.infra](gc.api.infra/gc.api.infra.csproj) | Adaptadores SQL/EF, repositorios, unidad de trabajo, filtros, mapeos y registro de dependencias del backend. | `gc.api.core` |
| [gc.api](gc.api/gc.api.csproj) | API principal de operaciones y seguridad; aloja también el hub y los procesos de autorización remota. | `gc.api.core`, `gc.api.infra`, `gc.infraestructura` |
| [gc.api.gen](gc.api.gen/gc.api.gen.csproj) | API de invocación genérica. GenController delega en IGenServicio; no es el host principal ni el de informes. | `gc.api.core`, `gc.api.infra`, `gc.infraestructura` |
| [gc.api.report](gc.api.report/gc.api.report.csproj) | API interna especializada en generación de reportes, exportaciones y enlaces documentales. | `gc.api.core`, `gc.api.infra`, `gc.infraestructura` |
| [gc.sitio](gc.sitio/gc.sitio.csproj) | Backoffice ASP.NET Core MVC: menús, filtros, consultas, ABM y vistas Razor por área. | `gc.api.infra`, `gc.infraestructura`, `gc.sitio.core` |
| [gc.sitio.core](gc.sitio.core/gc.sitio.core.csproj) | Clientes de servicios y lógica compartida del lado del sitio, configuración documental y registro de servicios. | `gc.infraestructura` |
| [gc.pocket.site](gc.pocket.site/gc.pocket.site.csproj) | Frontend MVC de Pocket para operaciones como inventario, depósito y cuentas; comparte servicios del sitio. | `gc.api.infra`, `gc.infraestructura`, `gc.sitio.core` |
| [gc.caja](gc.caja/gc.caja.csproj) | Frontend MVC del punto de venta y administración de Caja. Mantiene contexto de estación y consume servicios de caja, pagos y autorizaciones. | `gc.caja.core`, `gc.infraestructura` |
| [gc.caja.core](gc.caja.core/gc.caja.core.csproj) | Contratos e implementaciones de servicios del puesto de caja, incluidos clientes de integraciones de pago. | `gc.infraestructura` |
| [gc.caja.iniciador](gc.caja.iniciador/gc.caja.iniciador.csproj) | Ejecutable del puesto Windows: lee la configuración local e inicia Caja en Chrome. No aloja la aplicación web. | Ninguna |
| [gc.auth.remoto](gc.auth.remoto/gc.auth.remoto.csproj) | Frontend de autenticación y tratamiento de solicitudes de autorización remota; consume clientes HTTP de identidad y autorizaciones. | `gc.infraestructura` |
| [gc.notificacion.api](gc.notificacion.api/gc.notificacion.api.csproj) | Host de recepción de notificaciones: NotifyController consulta y comunica el estado de órdenes de pago. | `gc.infraestructura` |
| [gc.reportes.publico](gc.reportes.publico/gc.reportes.publico.csproj) | MVC aislado para consultar documentos por código y entregar el PDF. Consume la API de reportes por HTTP. | Ninguna |
| [SplashGeco](SplashGeco/SplashGeco.csproj) | Aplicación web de presentación/inicio con HomeController; es un host separado del login del sitio. | Ninguna |
| [gc.calculaHmac](gc.calculaHmac/gc.calculaHmac.csproj) | Utilidad de cálculo HMAC; herramienta auxiliar, no servicio web. | Ninguna |
| [GeneradorClaves](GeneradorClaves/GeneradorClaves.csproj) | Utilidad de generación y prueba de claves RSA; no se distribuye como dependencia del sitio. | Ninguna |
| [gc.reportes.publico.tests](gc.reportes.publico.tests/gc.reportes.publico.tests.csproj) | Pruebas del portal documental público. Es un proyecto de prueba dentro de la solución principal. | `gc.reportes.publico` |

### Versionados, fuera de GeConnect.sln (12)

| Proyecto | Responsabilidad | Referencias directas a otros proyectos |
|---|---|---|
| [SendFile](SendFileModal/SendFile/SendFile.csproj) | Aplicación auxiliar de envío de archivos y enlaces de correo/WhatsApp; tiene solución propia en SendFileModal. | Ninguna |
| [gc.notificacion](gc.notificacion/gc.notificacion.csproj) | Host MVC adicional de notificaciones. Es distinto de gc.notificacion.api; su presencia no acredita despliegue. | `gc.infraestructura` |
| [gc.sitio.infra](gc.sitio.infra/gc.sitio.infra.csproj) | Biblioteca con el modelo de grilla de ViewModels. No es el proyecto que registran los hosts MVC como gc.sitio.core. | Ninguna |
| [gc.certificados.percepcion.tests](gc.certificados.percepcion.tests/gc.certificados.percepcion.tests.csproj) | Pruebas específicas de certificados · percepcion. | `gc.api.infra`, `gc.sitio.core` |
| [gc.certificados.retencion.tests](gc.certificados.retencion.tests/gc.certificados.retencion.tests.csproj) | Pruebas específicas de certificados · retencion. | `gc.api.infra`, `gc.sitio.core` |
| [gc.certificados.sufridos.tests](gc.certificados.sufridos.tests/gc.certificados.sufridos.tests.csproj) | Pruebas específicas de certificados · sufridos. | `gc.api.infra`, `gc.sitio.core` |
| [gc.iva.cierre.tests](gc.iva.cierre.tests/gc.iva.cierre.tests.csproj) | Pruebas específicas de iva · cierre. | `gc.api.infra`, `gc.sitio.core` |
| [gc.iva.compras.cierre.tests](gc.iva.compras.cierre.tests/gc.iva.compras.cierre.tests.csproj) | Pruebas específicas de iva · compras · cierre. | `gc.api`, `gc.sitio` |
| [gc.iva.compras.resumen.tests](gc.iva.compras.resumen.tests/gc.iva.compras.resumen.tests.csproj) | Pruebas específicas de iva · compras · resumen. | `gc.api.infra`, `gc.sitio` |
| [gc.iva.compras.tests](gc.iva.compras.tests/gc.iva.compras.tests.csproj) | Pruebas específicas de iva · compras. | `gc.api.infra`, `gc.sitio.core` |
| [gc.iva.resumen.tests](gc.iva.resumen.tests/gc.iva.resumen.tests.csproj) | Pruebas específicas de iva · resumen. | `gc.api.infra`, `gc.sitio.core` |
| [gc.iva.tests](gc.iva.tests/gc.iva.tests.csproj) | Pruebas específicas de iva. | `gc.api.infra`, `gc.sitio.core` |

«Ninguna» significa **ninguna referencia a otro proyecto**, no ausencia de NuGet, archivos de configuración o servicios externos. Además de los proyectos de prueba, hay verificaciones específicas en las carpetas `Tests` de Sitio, Pocket y Caja. Compilar la solución no ejecuta esas verificaciones ni incluye los proyectos de prueba externos.

## 3. Cómo encontrar un módulo y seguir sus datos

El sitio usa [áreas MVC](gc.sitio/Areas): **ABMs, Asientos, Cajas, Compras, Configuracion, Consultas, ControlComun, Distribuidora, Financieros, Libros, Mstk, Productos, Seguridad, Usuarios y Ventas**. [Pocket](gc.pocket.site/Areas) tiene áreas propias (ABMs, ControlComun, Gestion, PocketPpal y Seguridad); [Caja](gc.caja/Areas) incorpora Facturacion y Seguridad y también [controladores fuera de áreas](gc.caja/Controllers). No hay una relación uno a uno entre área MVC, controlador HTTP, SP y proyecto. Para un ítem de menú, verificá clave, área/controlador/acción y asignación al perfil: que exista el controlador no concede el permiso.

**Ejemplo trazable: Libro IVA Ventas Resumen.** Este recorrido permite ubicar responsabilidades sin estudiar todo el árbol:

1. El [controlador MVC](gc.sitio/Areas/Libros/Controllers/IvaVentasResumenController.cs) y la [vista](gc.sitio/Areas/Libros/Views/IvaVentasResumen/Index.cshtml) gestionan la interacción. El [cliente del sitio](gc.sitio.core/Servicios/Implementacion/Libros/IvaVentasResumenCliente.cs) distingue consulta y Excel, propaga el token y envía el contexto de perfil/menú.
2. El [controlador de la API](gc.api/Controllers/Libros/IvaVentasResumenController.cs) expone el caso de uso. El [servicio de Core](gc.api.core/Servicios/Libros/IvaVentasResumenServicio.cs) comprueba acceso y procesa la consulta mediante un [contrato de datos](gc.api.core/Contratos/Servicios/Libros/IIvaVentasResumenDatos.cs).
3. El [adaptador de datos](gc.api.infra/Datos/Implementacion/IvaVentasResumenDatos.cs) construye los parámetros y materializa las filas. Para otros módulos que usan entidades o varias operaciones coordinadas, revisá el [contexto EF](gc.api.infra/Datos/Implementacion/Seguridad/GeConnectContext.cs) y la [unidad de trabajo](gc.api.infra/Datos/Implementacion/Seguridad/UnitOfWork.cs); no son una etapa obligatoria adicional de toda consulta.
4. Para Excel, el cliente llama al [endpoint del host de reportes](gc.api.report/Controllers/IvaVentasResumenController.cs); para el PDF del gestor se configura [el reporte 104](gc.sitio.core/Servicios/Implementacion/Libros/IvaVentasResumenDocumentos.cs). El [generador](gc.api.core/Servicios/Reportes/IvaVentasResumenReporte.cs) es código reutilizable, no un proceso desplegable.

## 4. Contratos y operación

- **Composición.** [API](gc.api/Program.cs), [API de reportes](gc.api.report/Program.cs) y [API genérica](gc.api.gen/Program.cs) registran servicios y contexto SQL; los enlaces no implican que compartan instancia de proceso o configuración. Para ampliar el backend, inspeccioná [sus registros de DI](gc.api.infra/Extensions/ServicioExtensions.cs); para ampliar clientes de sitio, [los registros del frontend](gc.sitio.core/Extensions/ServicioExtensions.cs).
- **Identidad.** Sitio, Pocket, Caja y el frontend remoto configuran cookies para el navegador. En los hosts API de negocio, genérico y de reportes se configura JWT Bearer. En el ejemplo de Libros, el servicio contrasta el permiso con el usuario autenticado; no alcanza con recibir una clave de menú. El [portal público](gc.reportes.publico/Program.cs) tiene rutas explícitas y limitación de frecuencia: su modelo de acceso no es el login del backoffice.
- **Contratos HTTP.** Existe [ApiResponse](gc.infraestructura/Responses/ApiResponse.cs) y un [filtro de excepciones](gc.api.infra/Filtros/GlobalExceptionFilter.cs). No todos los endpoints devuelven el envoltorio: hay listas y archivos binarios. Conservá nombres JSON, tipos decimales, estados HTTP y tipo de contenido del contrato real. La API principal registra Newtonsoft.Json; no infieras el serializador de todo el sistema a partir de un host.
- **Datos.** La estructura de un SP es un contrato: nombres, tipos, precisión, valores nulos, cantidad de resultados y señalización de errores. Si el dominio requiere exportación completa, separá el alcance del archivo del tamaño de página de la grilla. Un Excel completo no se construye leyendo sólo las filas visibles.
- **Configuración y despliegue.** Cada ejecutable tiene su propia entrada y configuración. Para el sitio distinguí la URL base de negocio de la de reportes; para el iniciador, la configuración **local del puesto** de la configuración **del servidor** ([guía del iniciador](gc.caja.iniciador/README.md)). Conservá el prefijo de aplicación al construir rutas en directorios virtuales. Los hosts que usan Log4Net definen el destino por configuración; ninguna ruta local de logs es parte del contrato.
- **Frontera de publicación.** Este documento no contiene cadenas de conexión, claves, tokens, nombres internos de servidores ni datos operativos. El inventario no autoriza exponer nuevos endpoints, ejecutar migraciones ni desplegar hosts. La topología real de IIS, los certificados instalados, la versión efectiva de cada SP y los servicios activos se verifican por ambiente; no se deducen de una referencia de proyecto.

## 5. Qué reutilizar al crear otra aplicación

| Decisión | Punto de partida reutilizable | Qué no copiar automáticamente |
|---|---|---|
| API con persistencia | Separar host HTTP, servicios/contratos de Core, adaptadores de datos y contratos de intercambio. Registrar las implementaciones en el host. | Nombres de SP, claves de menú, dependencias históricas entre proyectos o todo el dominio de GECO. |
| Nueva pantalla | Elegir cliente y área, implementar un recorrido vertical: permiso → consulta → presentación → prueba del caso normal y del rechazo. | Otro frontend, otra biblioteca o el gestor de impresión si la pantalla no los necesita. |
| Datos y seguridad | Validar entrada y permisos en servidor; probar el mapeo real, la precisión, los resultados vacíos y los errores. | Credenciales, certificados, cuentas, permisos de GECO o la suposición de que dos sistemas pueden aceptar el mismo token. |
| Documentos y canales públicos | Aislar el generador del transporte y exponer sólo el caso público necesario; verificar los archivos generados. | La API interna completa. El acceso público no debe ser un alias de la aplicación administrativa. |
| Pruebas y operación | Identificar qué se compila, qué necesita SQL, qué necesita un servicio externo y qué se valida por puesto. | Una versión de runtime o paquete, infraestructura de Caja o procesos de fondo sin una necesidad propia. |

Para reglas particulares, remitirse a su fuente responsable: [reglas de Caja](gc.caja/Docs/BitacoraUnicaReglasCaja.md), [autorización remota](gc.api/Sql/AutorizacionRemota/README.md) y [guía de contribución](CONTRIBUTING.md). Una referencia no reemplaza esas reglas ni convierte las bitácoras privadas en documentación compartida.

## 6. Cómo mantener esta referencia

Actualizar **este archivo**, en el mismo cambio que agregue, retire o separe un proyecto, cambie un contrato entre hosts, introduzca un nuevo almacén de datos o mueva una frontera de seguridad. Enlazarlo desde otros documentos en vez de duplicarlo. Registrar la revisión tomada como base y distinguir siempre evidencia de código, recomendación y estado operativo.

Desde la carpeta de la solución, estas comprobaciones son de sólo lectura:

```powershell
dotnet sln GeConnect.sln list                # Miembros de la solución principal
git ls-files -- '*.csproj'                  # También muestra proyectos externos a la solución
rg -n 'ProjectReference|TargetFramework' -g '*.csproj'
```

Si hay diferencias, empezar por la solución, los proyectos y los `Program.cs` afectados. No incorporar archivos de publicación, bitácoras privadas ni valores de configuración para «completar» el inventario.
