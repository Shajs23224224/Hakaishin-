# Hakaishin 1.1 — TShock 6.2.1 / Terraria 1.4.5.8

Este proyecto genera el plugin `Hakaishin.dll` para un servidor TShock compatible. El proyecto está configurado para `.NET 9` (`net9.0`) y obtiene TShock desde NuGet.

## Opción A: compilar automáticamente con GitHub Actions

El repositorio incluye el workflow **Build Hakaishin (.NET 9)**. Cada push ejecuta el proceso de compilación:

1. GitHub descarga el código fuente.
2. Instala el SDK de .NET 9 en el runner de compilación.
3. Restaura las dependencias NuGet.
4. Compila el proyecto en configuración `Release`.
5. Comprueba que se haya generado `Hakaishin.dll`.
6. Publica el archivo como artefacto descargable llamado `Hakaishin-dll`.

Para descargarlo:
1. Abre la pestaña **Actions** del repositorio.
2. Entra en la ejecución más reciente de **Build Hakaishin (.NET 9)**.
3. Comprueba que el resultado sea **Success**.
4. En la sección **Artifacts**, descarga `Hakaishin-dll`.
5. Extrae el ZIP: dentro estará `Hakaishin.dll`.

El artefacto solo se publica cuando la compilación y la comprobación del archivo terminan correctamente. GitHub conserva el artefacto durante 30 días.

## Opción B: instalar .NET 9 y compilar en Windows

### 1. Descargar e instalar el SDK

Descarga el **SDK de .NET 9**, no solamente el Runtime:

https://dotnet.microsoft.com/download/dotnet/9.0

Selecciona el instalador correspondiente a tu Windows (normalmente x64) y completa la instalación. El SDK incluye las herramientas necesarias para restaurar paquetes y compilar.

Cierra y vuelve a abrir PowerShell o CMD. Comprueba la instalación:

```powershell
dotnet --list-sdks
```

Debe aparecer una versión `9.0.xxx`. También puedes consultar el entorno con:

```powershell
dotnet --info
```

### 2. Descargar el código fuente

En GitHub, abre el repositorio y selecciona **Code → Download ZIP**. Extrae el ZIP en una carpeta local.

La estructura debe conservar la carpeta `Hakaishin` y el archivo `Hakaishin.csproj`.

### 3. Restaurar y compilar

Abre PowerShell o CMD en la carpeta que contiene `Hakaishin.csproj`:

```powershell
cd ruta\a\Hakaishin
dotnet restore Hakaishin.csproj
dotnet build Hakaishin.csproj --configuration Release --no-restore
```

Si la compilación termina con `Build succeeded`, el plugin estará en:

```text
bin/Release/net9.0/Hakaishin.dll
```

No necesitas ejecutar `dotnet publish`: para este plugin, el resultado requerido es la biblioteca DLL generada por `dotnet build`.

## 4. Instalar el plugin en el servidor

1. Haz una copia de seguridad de la carpeta del servidor.
2. Copia `Hakaishin.dll` a `ServerPlugins/`.
3. Copia `Hakaishin.json` a la carpeta `tshock/` del servidor. Conserva una copia de la configuración anterior antes de reemplazarla.
4. Reinicia el servidor para cargar la DLL. `/reload` recarga la configuración, pero no sustituye la carga del ensamblado.

## Permiso y comandos

Permiso de uso para el grupo default:

```text
/group addperm default hakaishin.use
```

Comandos:

```text
/hakaishin on <nombre de personaje>
/hakaishin off <nombre de personaje>
/hakaishin pause <nombre de personaje>
/hakaishin resume <nombre de personaje>
/hakaishin
```

Un operador con el permiso `hakaishin.use` concede o retira el modo a un personaje conectado. El estado se conserva tras muerte, desconexión y reconexión durante la sesión del servidor; solo `/hakaishin off <nombre>` lo desactiva. El estado en memoria se reinicia al reiniciar el servidor.

## Funcionamiento descrito por el plugin

- El Hakai tiene un intervalo de comprobación de 10 ticks y un cooldown de 30 ticks. Su alcance base es un círculo de 10 bloques (160 px); cada lanzamiento tiene un 50 % de probabilidad de ampliarse a 15 bloques (240 px). La detección cubre los 360° alrededor del jugador, no solo la dirección frontal. Selecciona el NPC/jugador más cercano dentro del radio y aplica el efecto en el punto de impacto.
- La intercepción de proyectiles usa un radio circular independiente del alcance de NPC/jugadores: 25 % de probabilidad de 2 bloques (32 px), 50 % de 3 bloques (48 px) y 25 % de 4 bloques (64 px), elegido por lanzamiento. El barrido cubre los 360°. El sistema clasifica proyectiles hostiles y proyectiles PvP de jugadores activos hostiles de equipos rivales; ignora proyectiles friendly que no representen una amenaza PvP y conserva siempre los del propio jugador. Distingue las flechas por su AI balística estándar (`aiStyle == 1`) y predice su trayectoria durante 45 ticks incorporando gravedad aproximada. Solo elimina un proyectil si su hitbox actual o la trayectoria predicha intersecta la hitbox del jugador: las flechas que pasan por encima de la cabeza sin posibilidad de impacto se conservan. Cada activación captura y elimina en lote todos los proyectiles peligrosos que superen los filtros y estén dentro del radio sorteado; el lote completo consume un solo coste y un solo cooldown, incluso si simultáneamente se afecta a un NPC o rival. Se conservan los proyectiles propios; todos los proyectiles hostiles/PvP enemigos que no sean flechas se eliminan al entrar en el radio. Las flechas mantienen la predicción de trayectoria para no eliminar las que pasan por encima sin amenazar al jugador. Si no hay NPC/jugadores dentro del alcance de objetivos pero sí proyectiles peligrosos dentro del radio sorteado, el Hakai puede activarse únicamente para interceptarlos; esta intercepción no ejecuta la explosión que rompe bloques.
- Los cooldowns de esferas y defensa quedan en 36 y 180 ticks, respectivamente (80% menos que 180 y 900 ticks). La duración del buff de Shadow Dodge permanece en 600 ticks (10 segundos).
- Si no encuentra un objetivo, no ejecuta el Hakai ni rompe bloques.
- La explosión tiene un radio reducido a 2 bloques y rompe bloques dentro de `RadioBloques`, respetando las protecciones implementadas para muebles, cofres, altares, regiones, spawn, ladrillos protegidos, minerales de hardmode y el suelo bajo el jugador.
- La explosión no daña al usuario que la ejecuta. El daño a otros jugadores está sujeto a las reglas PvP y de equipo del plugin.
- `PorcentajeVidaJefe` controla el porcentaje de vida que se aplica a los jefes; algunos jefes con fases tienen mecánicas especiales.
- `JugadoresInmunes` contiene los nombres de los jugadores que no deben ser atacados.

## Pruebas recomendadas después de instalar

Haz una copia del mundo antes de probar la destrucción de bloques.

1. Prueba con un slime aislado y comprueba el efecto desde otro cliente.
2. Prueba con un jefe y verifica muerte, botín y registro de derrota.
3. Con dos jugadores, prueba PvP y confirma que el ejecutor no recibe daño.
4. Comprueba que cofres, regiones y spawn permanezcan protegidos.
5. Prueba `/reload`, desconexión y muerte para verificar que no quede actividad residual.

## Diagnóstico de errores de compilación

- `dotnet: command not found` o “dotnet no se reconoce”: instala el SDK de .NET 9 y abre una terminal nueva.
- Error de restauración NuGet: comprueba la conexión a Internet y vuelve a ejecutar `dotnet restore`.
- Error `CS####`: es un error del compilador en el código o en una API utilizada; consulta la salida completa de la ejecución de GitHub Actions o de `dotnet build`. No instales DLL aleatorias para intentar ocultarlo.

**Estado de validación:** el workflow automatiza la compilación, pero el código no debe considerarse compilado ni probado hasta que una ejecución de GitHub Actions termine correctamente.


## Aura de Aniquilación (PvE y PvP)

La habilidad Aura se ejecuta automáticamente mientras el modo Hakaishin está activo y no pausado. El pulso de combate se realiza cada 60 ticks (1 segundo), con un radio circular de 96 píxeles (6 bloques) y afecta simultáneamente a todos los objetivos válidos.

- **PvE:** todos los NPC hostiles dentro del radio reciben 15 puntos de daño por pulso. Se respetan NPC protegidos, jefes cuando `ProtegerJefes` está activado y regiones protegidas.
- **PvP:** puede afectar a varios rivales simultáneamente si el atacante y cada objetivo tienen PvP activado. No afecta al propietario, compañeros del mismo equipo ni nombres incluidos en `JugadoresInmunes`. Requiere `PvPHabilitado` y `AuraPvPHabilitada`.
- **Exposición progresiva:** tras 1 segundo aplica Slow; tras 3 segundos añade Weak; tras 5 segundos añade Shadowflame y daño adicional por pulso. Si el objetivo sale del radio, su exposición se reinicia.
- **Energía:** consume 2 puntos netos por pulso cuando existe al menos un objetivo válido, sin multiplicar el coste por cantidad de objetivos.
- **Protección:** la habilidad no afecta objetivos dentro de regiones protegidas y no se ejecuta si el propietario está en una región bloqueada según la configuración existente.

### Parámetros de Hakaishin.json

```json
{
  "IntervaloAuraTicks": 60,
  "AuraAniquilacionHabilitada": true,
  "AuraPvPHabilitada": true,
  "RadioAuraAniquilacion": 96,
  "DanoAuraPvE": 15,
  "DanoAuraPvP": 5,
  "CosteAuraPorPulso": 2,
  "DuracionDebilitamientoTicks": 120,
  "AuraTiempoDebilitamientoTicks": 60,
  "AuraTiempoDebilitamientoMedioTicks": 180,
  "AuraTiempoDestruccionTicks": 300,
  "DanoAuraExtraPvE": 5,
  "DanoAuraExtraPvP": 2
}
```

Las duraciones y umbrales se expresan en ticks (60 ticks = 1 segundo); las distancias, en píxeles (16 píxeles = 1 bloque). Los valores son configurables y se normalizan al cargar el archivo.
