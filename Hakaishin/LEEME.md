# Hakaishin 1.1 (TShock 6.2.1, Terraria 1.4.5.8)

Estado: código fuente sin compilar ni probar. El zip no incluye la DLL.

## Instalar
1. Instala el SDK de .NET 9.
2. En esta carpeta: `dotnet build -c Release`
3. Copia `bin/Release/net9.0/Hakaishin.dll` a `ServerPlugins/`.
4. Copia `Hakaishin.json` a `tshock/`, reemplazando el anterior si existe.
5. Reinicia el servidor. `/reload` recarga el JSON, no la DLL.

## Permiso y uso
    /group addperm default hakaishin.use
    /hakaishin on | off | pause | resume

## Cómo funciona
- El Hakai elige un solo enemigo, el más cercano (NPC, jefe o rival), y explota donde impacta.
- Sin enemigo no hay Hakai ni bloques rotos.
- La explosión rompe bloques en un radio de `RadioBloques`. No rompe muebles, cofres, altares,
  regiones, la zona del spawn, ladrillos de mazmorra/Lihzahrd, minerales de hardmode ni el suelo bajo tus pies.
- La explosión nunca te daña. Daña a rivales con PvP activado y de otro equipo.
- Jefes: con `PorcentajeVidaJefe: 100` caen de un golpe; con 10, pierden un 10% por Hakai.
  Algunos (Golem, Moon Lord) van por fases.
- `JugadoresInmunes`: nombres a los que no ataca.

## Plan de pruebas (haz copia del mundo antes)
1. Slime suelto: explosión visible desde otro cliente y cráter, sin perder vida.
2. Jefe (Ojo de Cthulhu y Devorador de mundos): muere, suelta botín y cuenta como derrotado.
3. Dos jugadores con `/pvp` activado: el rival recibe daño y tú no.
4. Cofre, región y spawn cerca del impacto: siguen intactos.
5. `/reload`, desconexión y muerte: no queda actividad.
