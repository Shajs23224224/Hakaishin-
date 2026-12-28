// Hakaishin - plugin para TShock 6.2.1 (Terraria 1.4.5.8)
// Todo corre en GameUpdate (hilo principal): no hay temporizadores ni hilos que puedan duplicarse.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Newtonsoft.Json;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using TerrariaApi.Server;
using TShockAPI;
using TShockAPI.Hooks;

namespace Hakaishin
{
    public class Config
    {
        // Distancias en píxeles (16 px = 1 bloque). Tiempos en ticks (60 = 1 s).
        public int IntervaloHakaiTicks = 10;
        public float RadioHakai = 160f;              // 10 bloques: alcance base
        public float RadioHakaiAmpliado = 240f;      // 15 bloques: alcance ampliado
        public float ProbabilidadAlcanceAmpliado = 50f;
        public int CooldownHakaiTicks = 30;
        public float CosteHakai = 17.5f;
        public bool ProtegerJefes = false;
        public float PorcentajeVidaJefe = 100f; // 100 = el Hakai destruye al jefe de un golpe
        public bool BorrarSinBotin = false;     // no se aplica a jefes
        public bool PvPHabilitado = true;
        public int DanoPvP = 150;
        public int DanoExplosionPvP = 100;
        public bool BloquearEnCualquierRegion = false;
        public List<string> RegionesProtegidas = new List<string>();
        public List<int> NpcProtegidos = new List<int>();
        public List<string> JugadoresInmunes = new List<string>();

        public bool DestruirBloques = true;
        public int RadioBloques = 2;
        public bool BloquesSueltanObjetos = false;
        public int RadioSpawnProtegido = 20;
        // Ladrillos de mazmorra, ladrillo Lihzahrd y minerales de hardmode.
        public List<int> BloquesProtegidos = new List<int> { 41, 43, 44, 107, 108, 111, 211, 221, 222, 223, 226 };

        public float EnergiaMaxima = 100f;
        public float EnergiaInicial = 50f;
        public float EnergiaPorSegundo = 4f;
        public float EnergiaPorHabilidad = 5f;
        public float EnergiaPorBaja = 8f;

        public int CooldownEsferasTicks = 36;
        public float CosteEsferas = 10f;
        public int ProyectilEsfera = 634; // Nebula Blaze (rosa/morado)
        public int DanoEsfera = 80;
        public float VelocidadEsfera = 12f;
        public float RadioEsferas = 640f;
        public bool EsferasSinObjetivo = false;

        public int IntervaloAuraTicks = 60;
        public bool AuraConLuz = true;
        public bool AuraAniquilacionHabilitada = true;
        public bool AuraPvPHabilitada = true;
        public float RadioAuraAniquilacion = 96f;
        public int DanoAuraPvE = 15;
        public int DanoAuraPvP = 5;
        public float CosteAuraPorPulso = 2f;
        public int DuracionDebilitamientoTicks = 120;
        public int AuraTiempoDebilitamientoTicks = 60;
        public int AuraTiempoDebilitamientoMedioTicks = 180;
        public int AuraTiempoDestruccionTicks = 300;
        public int DanoAuraExtraPvE = 5;
        public int DanoAuraExtraPvP = 2;

        public int CooldownDefensaTicks = 180;
        public float CosteDefensa = 20f;
        public int DuracionShadowDodgeTicks = 600;
        public float RadioAmenaza = 128f;

        public bool ConservarModoAlMorir = false;

        // Límites duros: ningún JSON puede convertir el plugin en una ametralladora.
        public void Normalizar()
        {
            IntervaloHakaiTicks = Math.Clamp(IntervaloHakaiTicks, 5, 10);
            CooldownHakaiTicks = Math.Clamp(CooldownHakaiTicks, 30, 150);
            RadioHakai = Math.Clamp(RadioHakai, 16f, 160f);
            RadioHakaiAmpliado = Math.Clamp(RadioHakaiAmpliado, RadioHakai, 240f);
            ProbabilidadAlcanceAmpliado = Math.Clamp(ProbabilidadAlcanceAmpliado, 0f, 100f);
            CosteHakai = Math.Max(CosteHakai, 5f);
            CooldownEsferasTicks = Math.Max(CooldownEsferasTicks, 30);
            CosteEsferas = Math.Max(CosteEsferas, 3f);
            IntervaloAuraTicks = Math.Clamp(IntervaloAuraTicks, 30, 300);
            RadioAuraAniquilacion = Math.Clamp(RadioAuraAniquilacion, 16f, 320f);
            DanoAuraPvE = Math.Clamp(DanoAuraPvE, 0, 30000);
            DanoAuraPvP = Math.Clamp(DanoAuraPvP, 0, 30000);
            CosteAuraPorPulso = Math.Max(CosteAuraPorPulso, 0f);
            DuracionDebilitamientoTicks = Math.Clamp(DuracionDebilitamientoTicks, 60, 600);
            AuraTiempoDebilitamientoTicks = Math.Max(AuraTiempoDebilitamientoTicks, IntervaloAuraTicks);
            AuraTiempoDebilitamientoMedioTicks = Math.Max(AuraTiempoDebilitamientoMedioTicks, AuraTiempoDebilitamientoTicks + IntervaloAuraTicks);
            AuraTiempoDestruccionTicks = Math.Max(AuraTiempoDestruccionTicks, AuraTiempoDebilitamientoMedioTicks + IntervaloAuraTicks);
            DanoAuraExtraPvE = Math.Clamp(DanoAuraExtraPvE, 0, 30000);
            DanoAuraExtraPvP = Math.Clamp(DanoAuraExtraPvP, 0, 30000);
            CooldownDefensaTicks = Math.Max(CooldownDefensaTicks, 180);
            CosteDefensa = Math.Max(CosteDefensa, 3f);
            DuracionShadowDodgeTicks = Math.Clamp(DuracionShadowDodgeTicks, 60, 1800);
            EnergiaMaxima = Math.Max(EnergiaMaxima, 1f);
            EnergiaInicial = Math.Clamp(EnergiaInicial, 0f, EnergiaMaxima);
            EnergiaPorSegundo = Math.Max(EnergiaPorSegundo, 0f);
            EnergiaPorHabilidad = Math.Max(EnergiaPorHabilidad, 0f);
            EnergiaPorBaja = Math.Max(EnergiaPorBaja, 0f);
            DanoEsfera = Math.Clamp(DanoEsfera, 1, 1000);
            DanoPvP = Math.Clamp(DanoPvP, 1, 30000);
            if (ProyectilEsfera <= 0 || ProyectilEsfera >= ProjectileID.Count) ProyectilEsfera = 634;
            RegionesProtegidas ??= new List<string>();
            NpcProtegidos ??= new List<int>();
            JugadoresInmunes ??= new List<string>();
            BloquesProtegidos ??= new List<int>();
            PorcentajeVidaJefe = Math.Clamp(PorcentajeVidaJefe, 1f, 100f);
            DanoExplosionPvP = Math.Clamp(DanoExplosionPvP, 0, 30000);
            RadioBloques = Math.Clamp(RadioBloques, 1, 2);
            RadioSpawnProtegido = Math.Max(RadioSpawnProtegido, 0);
        }
    }

    internal class Estado
    {
        public string Identidad;
        public bool Activo = true;
        public bool Pausado;
        // El permiso se valida al ejecutar /hakaishin on. Esto permite que /sudo
        // funcione aunque TShock retire su grupo temporal al terminar el comando.
        public bool AutorizadoAlActivar;
        public float Energia;
        public long HakaiListo, EsferasListas, AuraLista, DefensaLista;
    }

    internal class ExposicionAura
    {
        public int Ticks;
        public int TipoNpc = -1;
        public int VidaMaximaNpc = -1;
    }

    internal class ModoPersistente
    {
        public string Identidad;
        public bool Pausado;
        public bool AutorizadoAlActivar;
    }

    [ApiVersion(2, 1)]
    public class HakaishinPlugin : TerrariaPlugin
    {
        private const string Permiso = "hakaishin.use";

        public override string Name => "Hakaishin";
        public override Version Version => new Version(1, 2, 0);
        public override string Author => "Yamasha";
        public override string Description => "Modo Hakaishin con habilidades automáticas";

        private static string RutaConfig => Path.Combine(TShock.SavePath, "Hakaishin.json");
        private static string RutaEstados => Path.Combine(TShock.SavePath, "HakaishinPlayers.json");

        private readonly Dictionary<string, Estado> _estados = new Dictionary<string, Estado>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, ExposicionAura> _exposicionesAura = new Dictionary<string, ExposicionAura>(StringComparer.OrdinalIgnoreCase);
        private Config _cfg = new Config();
        private Command _comando;
        private long _tick;

        // Jefes y partes de jefe que no siempre llevan la marca npc.boss.
        private static readonly HashSet<int> PartesDeJefe = new HashSet<int>
        {
            13, 14, 15, 36, 68, 113, 114, 115, 116, 128, 129, 130, 131, 246, 247, 248, 249,
            263, 264, 267, 325, 327, 328, 344, 345, 346, 392, 393, 394, 395, 396, 397, 398,
            400, 422, 440, 454, 455, 456, 457, 458, 459, 491, 492, 493, 507, 517, 548, 549,
            551, 564, 565, 576, 577, 618
        };

        public HakaishinPlugin(Main game) : base(game) { }

        public override void Initialize()
        {
            CargarConfig();
            CargarEstadosPersistentes();
            ServerApi.Hooks.GameUpdate.Register(this, AlActualizar);
            ServerApi.Hooks.ServerLeave.Register(this, AlSalir);
            ServerApi.Hooks.NpcKilled.Register(this, AlMorirNpc);
            GetDataHandlers.PlayerDamage.Register(AlRecibirDano);
            GeneralHooks.ReloadEvent += AlRecargar;

            _comando = new Command(Permiso, Comando, "hakaishin")
            {
                AllowServer = false,
                HelpText = "/hakaishin [on|off|pause|resume] <nombre de personaje>"
            };
            Commands.ChatCommands.Add(_comando);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ServerApi.Hooks.GameUpdate.Deregister(this, AlActualizar);
                ServerApi.Hooks.ServerLeave.Deregister(this, AlSalir);
                ServerApi.Hooks.NpcKilled.Deregister(this, AlMorirNpc);
                GetDataHandlers.PlayerDamage.UnRegister(AlRecibirDano);
                GeneralHooks.ReloadEvent -= AlRecargar;
                Commands.ChatCommands.Remove(_comando);
                GuardarEstadosPersistentes();
                _estados.Clear();
                _exposicionesAura.Clear();
            }
            base.Dispose(disposing);
        }

        // ---------- Configuración ----------

        private bool CargarConfig()
        {
            try
            {
                if (!File.Exists(RutaConfig))
                    File.WriteAllText(RutaConfig, JsonConvert.SerializeObject(new Config(), Formatting.Indented));

                var ajustes = new JsonSerializerSettings { ObjectCreationHandling = ObjectCreationHandling.Replace };
                var nueva = JsonConvert.DeserializeObject<Config>(File.ReadAllText(RutaConfig), ajustes) ?? new Config();
                nueva.Normalizar();
                _cfg = nueva;
                return true;
            }
            catch (Exception ex)
            {
                TShock.Log.ConsoleError($"[Hakaishin] Config no válida, se mantiene la anterior: {ex.Message}");
                return false;
            }
        }

        private void CargarEstadosPersistentes()
        {
            try
            {
                if (!File.Exists(RutaEstados)) return;

                var guardados = JsonConvert.DeserializeObject<List<ModoPersistente>>(File.ReadAllText(RutaEstados));
                if (guardados == null) return;

                foreach (ModoPersistente guardado in guardados)
                {
                    if (guardado == null || string.IsNullOrWhiteSpace(guardado.Identidad)) continue;

                    _estados[guardado.Identidad] = new Estado
                    {
                        Identidad = guardado.Identidad,
                        Activo = true,
                        Pausado = guardado.Pausado,
                        AutorizadoAlActivar = guardado.AutorizadoAlActivar,
                        Energia = _cfg.EnergiaInicial,
                        AuraLista = _tick
                    };
                }

                TShock.Log.ConsoleInfo($"[Hakaishin] Se restauraron {_estados.Count} modos persistentes.");
            }
            catch (Exception ex)
            {
                TShock.Log.ConsoleError($"[Hakaishin] No se pudieron restaurar los modos persistentes: {ex.Message}");
            }
        }

        private void GuardarEstadosPersistentes()
        {
            try
            {
                Directory.CreateDirectory(TShock.SavePath);
                var guardados = _estados.Values
                    .Where(e => e.Activo)
                    .Select(e => new ModoPersistente
                    {
                        Identidad = e.Identidad,
                        Pausado = e.Pausado,
                        AutorizadoAlActivar = e.AutorizadoAlActivar
                    })
                    .OrderBy(e => e.Identidad, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                string temporal = RutaEstados + ".tmp";
                File.WriteAllText(temporal, JsonConvert.SerializeObject(guardados, Formatting.Indented));
                File.Move(temporal, RutaEstados, true);
            }
            catch (Exception ex)
            {
                TShock.Log.ConsoleError($"[Hakaishin] No se pudieron guardar los modos persistentes: {ex.Message}");
            }
        }

        private void AlRecargar(ReloadEventArgs e)
        {
            if (CargarConfig()) e.Player?.SendSuccessMessage("[Hakaishin] Configuración recargada.");
            else e.Player?.SendErrorMessage("[Hakaishin] Error en Hakaishin.json (ver consola).");
        }

        // ---------- Comando ----------

        private void Comando(CommandArgs args)
        {
            TSPlayer ejecutor = args.Player;
            string accion = args.Parameters.Count > 0 ? args.Parameters[0].ToLowerInvariant() : "";

            if (accion == "")
            {
                string propia = Identidad(ejecutor);
                if (!_estados.TryGetValue(propia, out Estado propio) || !propio.Activo)
                {
                    ejecutor.SendInfoMessage("Tu modo Hakaishin está apagado.");
                    return;
                }
                string modoPropio = propio.Pausado ? "pausado" : "activo";
                ejecutor.SendInfoMessage($"Tu modo Hakaishin está {modoPropio} | Energía: {(int)propio.Energia}/{(int)_cfg.EnergiaMaxima}");
                ejecutor.SendInfoMessage($"Hakai: {Falta(propio.HakaiListo)} | Esferas: {Falta(propio.EsferasListas)} | Aura: {Falta(propio.AuraLista)} | Defensa: {Falta(propio.DefensaLista)}");
                return;
            }

            if (args.Parameters.Count < 2)
            {
                ejecutor.SendErrorMessage("Indica el personaje objetivo. Uso: /hakaishin [on|off|pause|resume] <nombre>");
                return;
            }

            string nombre = string.Join(" ", args.Parameters.Skip(1));
            TSPlayer objetivo = TShock.Players.FirstOrDefault(x =>
                x != null && x.Active && x.ConnectionAlive && x.TPlayer != null &&
                string.Equals(x.Name, nombre, StringComparison.OrdinalIgnoreCase));

            if (objetivo == null)
            {
                ejecutor.SendErrorMessage($"No se encontró un jugador conectado llamado '{nombre}'.");
                return;
            }

            string identidad = Identidad(objetivo);
            _estados.TryGetValue(identidad, out Estado e);

            switch (accion)
            {
                case "on":
                    if (e == null)
                    {
                        e = new Estado
                        {
                            Identidad = identidad,
                            Energia = _cfg.EnergiaInicial,
                            AuraLista = _tick + objetivo.Index
                        };
                        _estados[identidad] = e;
                    }
                    // La autorización pertenece al operador que concede el modo.
                    // Se conserva aunque el objetivo no tenga el permiso o el operador use /sudo.
                    e.Activo = true;
                    e.Pausado = false;
                    e.AutorizadoAlActivar = ejecutor.HasPermission(Permiso);
                    GuardarEstadosPersistentes();
                    ejecutor.SendSuccessMessage($"Modo Hakaishin concedido a {objetivo.Name}.");
                    objetivo.SendSuccessMessage("Has recibido el modo Hakaishin.");
                    break;

                case "off":
                    if (e != null) e.Activo = false;
                    GuardarEstadosPersistentes();
                    ejecutor.SendInfoMessage($"Modo Hakaishin desactivado para {objetivo.Name}.");
                    objetivo.SendInfoMessage("Tu modo Hakaishin ha sido desactivado por un administrador.");
                    break;

                case "pause":
                case "resume":
                    if (e == null || !e.Activo) { ejecutor.SendErrorMessage($"'{objetivo.Name}' no tiene el modo Hakaishin activo."); return; }
                    e.Pausado = accion == "pause";
                    GuardarEstadosPersistentes();
                    ejecutor.SendInfoMessage(e.Pausado ? $"Hakaishin pausado para {objetivo.Name}." : $"Hakaishin reanudado para {objetivo.Name}.");
                    objetivo.SendInfoMessage(e.Pausado ? "Tus habilidades Hakaishin están pausadas." : "Tus habilidades Hakaishin se han reanudado.");
                    break;

                default:
                    ejecutor.SendErrorMessage("Uso: /hakaishin [on|off|pause|resume] <nombre de personaje>");
                    break;
            }
        }

        private string Falta(long listo) => listo <= _tick ? "listo" : $"{(listo - _tick) / 60f:0.0}s";

        // ---------- Ciclo principal ----------

        private void AlActualizar(EventArgs args)
        {
            _tick++;
            if (_estados.Count == 0) return;

            foreach (var par in _estados.ToArray())
            {
                Estado e = par.Value;
                // Se busca por identidad, no por índice de conexión: el estado sobrevive
                // a la muerte, desconexión y reconexión del mismo personaje.
                TSPlayer p = TShock.Players.FirstOrDefault(x =>
                    x != null && x.Active && x.ConnectionAlive && x.TPlayer != null &&
                    string.Equals(Identidad(x), par.Key, StringComparison.OrdinalIgnoreCase));

                if (p == null)
                {
                    LimpiarExposicionAura(par.Key);
                    continue;
                }
                if (p.Dead || p.TPlayer.dead || !e.Activo || e.Pausado || !e.AutorizadoAlActivar)
                {
                    LimpiarExposicionAura(par.Key);
                    continue;
                }

                e.Energia = Math.Min(_cfg.EnergiaMaxima, e.Energia + _cfg.EnergiaPorSegundo / 60f);

                try
                {
                    // El índice desfasa a los jugadores para no hacer todo en el mismo tick.
                    long fase = _tick + p.Index;
                    if (fase % 10 == 0)
                    {
                        IntentarDefensa(p, e);
                        IntentarEsferas(p, e);
                    }
                    if (fase % _cfg.IntervaloHakaiTicks == 0)
                        IntentarHakai(p, e);
                    if (_tick >= e.AuraLista)
                        Aura(p, e);
                }
                catch (Exception ex)
                {
                    e.Pausado = true;
                    TShock.Log.ConsoleError($"[Hakaishin] Error con {p.Name}, automatización pausada: {ex}");
                }
            }
        }

        // ---------- Hakai: un solo objetivo ----------

        private void IntentarHakai(TSPlayer p, Estado e)
        {
            if (_tick < e.HakaiListo) return;
            Vector2 origen = p.TPlayer.Center;
            if (ZonaProtegida(origen)) return;

            // El radio de NPC/jugadores conserva la selección de 10 o 15 bloques.
            // La intercepción de proyectiles utiliza una tirada independiente de 1, 2 o 3 bloques.
            bool alcanceAmpliado = Random.Shared.NextDouble() * 100.0 < _cfg.ProbabilidadAlcanceAmpliado;
            float radioObjetivos = alcanceAmpliado ? _cfg.RadioHakaiAmpliado : _cfg.RadioHakai;
            float radioProyectiles = SeleccionarRadioIntercepcionProyectiles();

            NPC npc = NpcMasCercano(origen, radioObjetivos, out float distNpc);
            TSPlayer rival = RivalMasCercano(p, origen, radioObjetivos, out float distRival);
            // Se captura una instantánea de TODOS los proyectiles peligrosos dentro
            // del radio de esta activación. No se selecciona uno como objetivo único.
            List<Projectile> proyectiles = ProyectilesInterceptablesEnRadio(origen, radioProyectiles, p);
            if (npc == null && rival == null && proyectiles.Count == 0) return;

            // El coste base ya está reducido al 50 %. Cada lanzamiento tiene además
            // un 50 % de probabilidad de recibir otro descuento del 50 %.
            bool descuentoExtra = Random.Shared.Next(0, 2) == 0;
            float coste = descuentoExtra ? _cfg.CosteHakai * 0.5f : _cfg.CosteHakai;
            if (e.Energia < coste) return;

            // Cobrar antes de actuar.
            Gastar(e, coste);
            e.HakaiListo = _tick + _cfg.CooldownHakaiTicks;

            bool contraJugador = rival != null && distRival < distNpc;
            Vector2 pos = contraJugador
                ? rival.TPlayer.Center
                : npc != null ? npc.Center : proyectiles[0].Center;
            string nombre = contraJugador
                ? rival.Name
                : npc != null ? npc.FullName : $"{proyectiles.Count} proyectiles";
            float distancia = contraJugador
                ? distRival
                : npc != null ? distNpc : Vector2.Distance(origen, proyectiles[0].Center);

            if (contraJugador) rival.DamagePlayer(_cfg.DanoPvP);
            else if (npc != null) Destruir(npc, p, e);

            // Intercepta solo amenazas reales: proyectiles hostiles o PvP cuya trayectoria
            // actual/proyectada puede cruzar la hitbox del jugador.
            // Una sola activación elimina en lote todos los proyectiles capturados,
            // incluso si el Hakai también alcanzó a un NPC o a un rival.
            int proyectilesDestruidos = DestruirProyectiles(proyectiles);

            // Si el Hakai solo interceptó proyectiles, evita que su efecto secundario
            // de explosión altere bloques o dañe jugadores en el punto de intercepción.
            if (contraJugador || npc != null) Explosion(p, pos, contraJugador ? rival : null);
            else Particulas(ParticleOrchestraType.BlackLightningHit, pos);

            TextoFlotante("HAKAI", new Color(190, 60, 255), pos);
            TShock.Log.Info($"[Hakaishin] Hakai: {p.Name} -> {nombre}, {distancia / 16f:0.0} bloques, alcance objetivo {(radioObjetivos / 16f):0.0}, radio de proyectiles {(radioProyectiles / 16f):0.0}, proyectiles eliminados {proyectilesDestruidos}, coste {coste:0.##}{(descuentoExtra ? " (50% adicional)" : "")}, energía {(int)e.Energia}");
        }

        // Un jefe con varias partes cuenta como un solo enemigo.
        private static List<NPC> Partes(NPC npc)
        {
            if (npc.type >= 13 && npc.type <= 15) return Activos(13, 14, 15); // Devorador de mundos
            if (npc.type == 266 || npc.type == 267)                           // Cerebro: primero los esbirros
                return Activos(267).Concat(Activos(266)).ToList();
            int raiz = npc.realLife;                                          // partes con vida compartida
            return new List<NPC> { raiz >= 0 && raiz < Main.maxNPCs ? Main.npc[raiz] : npc };
        }

        private static List<NPC> Activos(params int[] tipos) =>
            Main.npc.Take(Main.maxNPCs).Where(n => n.active && tipos.Contains(n.type)).ToList();

        private void Destruir(NPC objetivo, TSPlayer p, Estado e)
        {
            bool jefe = EsJefe(objetivo);
            foreach (NPC npc in Partes(objetivo))
            {
                if (!npc.active) continue;
                npc.playerInteraction[p.Index] = true; // botín y bolsa de tesoro
                npc.lastInteraction = p.Index;

                if (_cfg.BorrarSinBotin && !jefe)
                {
                    npc.active = false;
                    npc.type = 0;
                    NetMessage.SendData(23, -1, -1, NetworkText.Empty, npc.whoAmI); // 23 = NpcUpdate
                    e.Energia = Math.Min(_cfg.EnergiaMaxima, e.Energia + _cfg.EnergiaPorBaja);
                    continue;
                }

                int pendiente = jefe && _cfg.PorcentajeVidaJefe < 100f
                    ? (int)(npc.lifeMax * _cfg.PorcentajeVidaJefe / 100f)
                    : int.MaxValue;

                // Varios golpes: un jefe puede tener más vida de la que cabe en uno.
                for (int i = 0; i < 200 && pendiente > 0 && npc.active && npc.life > 0; i++)
                {
                    int golpe = Math.Min(pendiente, 30000);
                    TSPlayer.Server.StrikeNPC(npc.whoAmI, Math.Min(golpe + npc.defense, 30000), 0f, 0);
                    if (pendiente != int.MaxValue) pendiente -= golpe;
                    if (npc.dontTakeDamage) break; // cambio de fase (p. ej. Moon Lord)
                }
            }
        }

        // ---------- Explosión del Hakai ----------

        private void Explosion(TSPlayer p, Vector2 pos, TSPlayer yaGolpeado)
        {
            Particulas(ParticleOrchestraType.BlackLightningHit, pos);
            for (int i = 0; i < 8; i++)
            {
                double a = i * Math.PI / 4;
                var borde = new Vector2((float)Math.Cos(a), (float)Math.Sin(a)) * (_cfg.RadioBloques * 12f);
                Particulas(ParticleOrchestraType.BlackLightningHit, pos + borde);
            }

            if (_cfg.DestruirBloques) RomperBloques(p, pos);

            // RivalValido excluye al dueño: la explosión nunca le hace daño.
            if (_cfg.DanoExplosionPvP == 0) return;
            float radio = _cfg.RadioBloques * 8f;
            foreach (TSPlayer otro in TShock.Players)
                if (RivalValido(p, otro) && otro != yaGolpeado && Vector2.Distance(pos, otro.TPlayer.Center) <= radio)
                    otro.DamagePlayer(_cfg.DanoExplosionPvP);
        }

        // Dinamita cuyo dueño es el servidor: se ve y se oye, pero ningún cliente calcula daño ni rompe bloques.
        private static void EfectoTNT(Vector2 pos)
        {
            int id = Projectile.NewProjectile(Projectile.GetNoneSource(), pos.X, pos.Y, 0f, 0f,
                                              ProjectileID.Dynamite, 0, 0f, Main.myPlayer);
            if (id < 0 || id >= Main.maxProjectiles) return;
            Projectile pr = Main.projectile[id];
            NetMessage.SendData(27, -1, -1, NetworkText.Empty, id);                    // crear
            pr.active = false;                                                         // el servidor no la simula
            NetMessage.SendData(29, -1, -1, NetworkText.Empty, pr.key, pr.owner); // detonar en los clientes
        }

        private void RomperBloques(TSPlayer p, Vector2 pos)
        {
            int cx = (int)(pos.X / 16f), cy = (int)(pos.Y / 16f), r = _cfg.RadioBloques;
            int px = (int)(p.TPlayer.Center.X / 16f);
            int pies = (int)((p.TPlayer.position.Y + p.TPlayer.height) / 16f);
            bool cambio = false;

            for (int x = cx - r; x <= cx + r; x++)
            for (int y = cy - r; y <= cy + r; y++)
            {
                if ((x - cx) * (x - cx) + (y - cy) * (y - cy) > r * r || !WorldGen.InWorld(x, y, 15)) continue;
                var tile = Main.tile[x, y];
                if (tile == null || !tile.active()) continue;
                // Se conserva el suelo bajo tus pies para que no caigas.
                if (Math.Abs(x - px) <= 2 && y >= pies && y <= pies + 2) continue;
                if (!SePuedeRomper(p, x, y, tile.type)) continue;
                WorldGen.KillTile(x, y, false, false, !_cfg.BloquesSueltanObjetos);
                cambio = true;
            }

            if (cambio) NetMessage.SendTileSquare(-1, cx - r - 2, cy - r - 2, 2 * r + 5, 2 * r + 5);
        }

        private bool SePuedeRomper(TSPlayer p, int x, int y, int tipo)
        {
            if (_cfg.BloquesProtegidos.Contains(tipo)) return false;
            // Fuera muebles, cofres y altares; antorchas (4), árboles (5) y plataformas (19) sí.
            if (Main.tileFrameImportant[tipo] && tipo != 4 && tipo != 5 && tipo != 19) return false;
            int s = _cfg.RadioSpawnProtegido;
            if (Math.Abs(x - Main.spawnTileX) <= s && Math.Abs(y - Main.spawnTileY) <= s) return false;
            if (TShock.Regions.InAreaRegion(x, y).Any() || !p.HasBuildPermission(x, y, false)) return false;
            return WorldGen.CanKillTile(x, y);
        }

        // ---------- Esferas de destrucción ----------

        private void IntentarEsferas(TSPlayer p, Estado e)
        {
            if (_tick < e.EsferasListas || e.Energia < _cfg.CosteEsferas) return;
            Vector2 origen = p.TPlayer.Center;
            if (ZonaProtegida(origen)) return;

            NPC npc = NpcMasCercano(origen, _cfg.RadioEsferas, out float distNpc);
            TSPlayer rival = RivalMasCercano(p, origen, _cfg.RadioEsferas, out float distRival);
            if (npc == null && rival == null && !_cfg.EsferasSinObjetivo) return;

            Vector2 dir = new Vector2(p.TPlayer.direction, 0);
            string nombre = "frente";
            if (rival != null && distRival < distNpc) { dir = rival.TPlayer.Center - origen; nombre = rival.Name; }
            else if (npc != null) { dir = npc.Center - origen; nombre = npc.FullName; }
            if (dir == Vector2.Zero) dir = new Vector2(1, 0);
            dir.Normalize();
            dir *= _cfg.VelocidadEsfera;

            int id = Projectile.NewProjectile(Projectile.GetNoneSource(), origen.X, origen.Y, dir.X, dir.Y,
                                              _cfg.ProyectilEsfera, _cfg.DanoEsfera, 4f, p.Index);
            if (id < 0 || id >= Main.maxProjectiles) return;
            NetMessage.SendData(27, -1, -1, NetworkText.Empty, id); // 27 = ProjectileNew

            Gastar(e, _cfg.CosteEsferas);
            e.EsferasListas = _tick + _cfg.CooldownEsferasTicks;
            TShock.Log.Info($"[Hakaishin] Esfera: {p.Name} -> {nombre}, energía {(int)e.Energia}");
        }

        // ---------- Aura de Aniquilación ----------

        private void Aura(TSPlayer p, Estado e)
        {
            e.AuraLista = _tick + _cfg.IntervaloAuraTicks;
            Vector2 origen = p.TPlayer.Center;

            for (int dx = -24; dx <= 24; dx += 24)
                Particulas(ParticleOrchestraType.BlackLightningSmall, origen + new Vector2(dx, 0));
            // El servidor no puede emitir luz: se usa el buff Shine.
            if (_cfg.AuraConLuz) p.SetBuff(BuffID.Shine, _cfg.IntervaloAuraTicks + 120);

            string identidad = Identidad(p);
            if (!_cfg.AuraAniquilacionHabilitada || ZonaProtegida(origen))
            {
                LimpiarExposicionAura(identidad);
                return;
            }

            string prefijo = identidad + "|";
            var vistos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var npcObjetivos = new List<NPC>();
            var jugadoresObjetivo = new List<TSPlayer>();
            float radioCuadrado = _cfg.RadioAuraAniquilacion * _cfg.RadioAuraAniquilacion;

            // PvE: todos los NPC hostiles válidos dentro del campo, no solo el más cercano.
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!EsEnemigoValido(npc) || ZonaProtegida(npc.Center)) continue;
                if (Vector2.DistanceSquared(origen, npc.Center) > radioCuadrado) continue;

                string clave = prefijo + "NPC:" + npc.whoAmI;
                vistos.Add(clave);
                npcObjetivos.Add(npc);
            }

            // PvP: solo rivales hostiles, nunca el propietario, aliados del mismo equipo
            // ni jugadores inmunes. RivalValido también respeta las regiones protegidas.
            if (_cfg.AuraPvPHabilitada && _cfg.PvPHabilitado && p.TPlayer.hostile)
            {
                foreach (TSPlayer otro in TShock.Players)
                {
                    if (!RivalValido(p, otro)) continue;
                    if (Vector2.DistanceSquared(origen, otro.TPlayer.Center) > radioCuadrado) continue;

                    string clave = prefijo + "PLAYER:" + Identidad(otro);
                    vistos.Add(clave);
                    jugadoresObjetivo.Add(otro);
                }
            }

            // Salir del radio reinicia inmediatamente la exposición progresiva.
            LimpiarExposicionesNoVistas(prefijo, vistos);
            if (npcObjetivos.Count == 0 && jugadoresObjetivo.Count == 0) return;

            // El coste se cobra una vez por pulso, no por cada objetivo.
            // Se compensa el reembolso general de habilidad para que el coste neto
            // coincida exactamente con CosteAuraPorPulso.
            if (e.Energia < _cfg.CosteAuraPorPulso) return;
            if (_cfg.CosteAuraPorPulso > 0f)
                Gastar(e, _cfg.CosteAuraPorPulso + _cfg.EnergiaPorHabilidad);

            foreach (NPC npc in npcObjetivos)
            {
                string clave = prefijo + "NPC:" + npc.whoAmI;
                ExposicionAura exposicion = ObtenerExposicionNpc(clave, npc);
                AvanzarExposicion(exposicion);

                int etapa = EtapaAura(exposicion.Ticks);
                AplicarDebilitamientosNpc(npc, etapa);

                int dano = _cfg.DanoAuraPvE + (etapa >= 3 ? _cfg.DanoAuraExtraPvE : 0);
                if (dano <= 0 || !npc.active || npc.life <= 0) continue;

                npc.playerInteraction[p.Index] = true;
                npc.lastInteraction = p.Index;
                TSPlayer.Server.StrikeNPC(npc.whoAmI, Math.Min(dano + npc.defense, 30000), 0f, 0);
            }

            foreach (TSPlayer otro in jugadoresObjetivo)
            {
                string clave = prefijo + "PLAYER:" + Identidad(otro);
                ExposicionAura exposicion = ObtenerExposicionJugador(clave);
                AvanzarExposicion(exposicion);

                int etapa = EtapaAura(exposicion.Ticks);
                AplicarDebilitamientosJugador(otro, etapa);

                int dano = _cfg.DanoAuraPvP + (etapa >= 3 ? _cfg.DanoAuraExtraPvP : 0);
                if (dano > 0 && otro.Active && !otro.Dead)
                    otro.DamagePlayer(dano);
            }

            TShock.Log.Info($"[Hakaishin] Aura de Aniquilación: {p.Name}, NPC afectados {npcObjetivos.Count}, jugadores afectados {jugadoresObjetivo.Count}, coste {_cfg.CosteAuraPorPulso:0.##}, energía {(int)e.Energia}");
        }

        private ExposicionAura ObtenerExposicionNpc(string clave, NPC npc)
        {
            if (!_exposicionesAura.TryGetValue(clave, out ExposicionAura exposicion) ||
                exposicion.TipoNpc != npc.type || exposicion.VidaMaximaNpc != npc.lifeMax)
            {
                exposicion = new ExposicionAura { TipoNpc = npc.type, VidaMaximaNpc = npc.lifeMax };
                _exposicionesAura[clave] = exposicion;
            }
            return exposicion;
        }

        private ExposicionAura ObtenerExposicionJugador(string clave)
        {
            if (!_exposicionesAura.TryGetValue(clave, out ExposicionAura exposicion))
            {
                exposicion = new ExposicionAura();
                _exposicionesAura[clave] = exposicion;
            }
            return exposicion;
        }

        private void AvanzarExposicion(ExposicionAura exposicion)
        {
            exposicion.Ticks = Math.Min(_cfg.AuraTiempoDestruccionTicks,
                exposicion.Ticks + _cfg.IntervaloAuraTicks);
        }

        private int EtapaAura(int ticks)
        {
            if (ticks >= _cfg.AuraTiempoDestruccionTicks) return 3;
            if (ticks >= _cfg.AuraTiempoDebilitamientoMedioTicks) return 2;
            if (ticks >= _cfg.AuraTiempoDebilitamientoTicks) return 1;
            return 0;
        }

        private void AplicarDebilitamientosNpc(NPC npc, int etapa)
        {
            if (etapa >= 1) npc.AddBuff(BuffID.Slow, _cfg.DuracionDebilitamientoTicks);
            if (etapa >= 2) npc.AddBuff(BuffID.Weak, _cfg.DuracionDebilitamientoTicks);
            if (etapa >= 3) npc.AddBuff(BuffID.ShadowFlame, _cfg.DuracionDebilitamientoTicks);
            if (etapa > 0) NetMessage.SendData(54, -1, -1, NetworkText.Empty, npc.whoAmI);
        }

        private void AplicarDebilitamientosJugador(TSPlayer objetivo, int etapa)
        {
            if (etapa >= 1) AplicarBuffJugador(objetivo, BuffID.Slow);
            if (etapa >= 2) AplicarBuffJugador(objetivo, BuffID.Weak);
            if (etapa >= 3) AplicarBuffJugador(objetivo, BuffID.ShadowFlame);
        }

        private void AplicarBuffJugador(TSPlayer objetivo, int buff)
        {
            objetivo.TPlayer.AddBuff(buff, _cfg.DuracionDebilitamientoTicks);
            objetivo.SetBuff(buff, _cfg.DuracionDebilitamientoTicks, true);
        }

        private void LimpiarExposicionAura(string identidad)
        {
            string prefijo = identidad + "|";
            foreach (string clave in _exposicionesAura.Keys
                .Where(k => k.StartsWith(prefijo, StringComparison.OrdinalIgnoreCase)).ToList())
                _exposicionesAura.Remove(clave);
        }

        private void LimpiarExposicionesNoVistas(string prefijo, HashSet<string> vistos)
        {
            foreach (string clave in _exposicionesAura.Keys
                .Where(k => k.StartsWith(prefijo, StringComparison.OrdinalIgnoreCase) && !vistos.Contains(k)).ToList())
                _exposicionesAura.Remove(clave);
        }

        // ---------- Defensa ----------

        private bool DefensaDisponible(Estado e) =>
            e.Activo && !e.Pausado && _tick >= e.DefensaLista && e.Energia >= _cfg.CosteDefensa;

        // PvE: el daño lo calcula el cliente, así que Shadow Dodge se da ANTES del golpe.
        private void IntentarDefensa(TSPlayer p, Estado e)
        {
            if (!DefensaDisponible(e) || p.TPlayer.buffType.Contains(BuffID.ShadowDodge)) return;
            Vector2 origen = p.TPlayer.Center;
            if (!HayAmenaza(origen, out NPC cercano) && RivalMasCercano(p, origen, _cfg.RadioAmenaza, out _) == null) return;

            Gastar(e, _cfg.CosteDefensa);
            e.DefensaLista = _tick + _cfg.CooldownDefensaTicks;
            p.TPlayer.AddBuff(BuffID.ShadowDodge, _cfg.DuracionShadowDodgeTicks);
            // Mantiene el buff en el estado del servidor y lo envía al cliente.
            // bypass=true evita que TShock descarte SetBuff tras una amenaza reciente.
            p.SetBuff(BuffID.ShadowDodge, _cfg.DuracionShadowDodgeTicks, true);

            if (cercano != null && EsEnemigoValido(cercano) && !ZonaProtegida(cercano.Center))
            {
                cercano.AddBuff(BuffID.ShadowFlame, 180);
                NetMessage.SendData(54, -1, -1, NetworkText.Empty, cercano.whoAmI); // 54 = NpcUpdateBuff
            }
            TShock.Log.Info($"[Hakaishin] Defensa: {p.Name}, energía {(int)e.Energia}");
        }

        private bool HayAmenaza(Vector2 origen, out NPC cercano)
        {
            cercano = null;
            float mejor = _cfg.RadioAmenaza;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!npc.active || npc.friendly || npc.damage <= 0 || npc.life <= 0) continue;
                float d = Vector2.Distance(origen, npc.Center);
                if (d <= mejor) { mejor = d; cercano = npc; }
            }
            if (cercano != null) return true;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile pr = Main.projectile[i];
                if (pr.active && pr.hostile && pr.damage > 0 && Vector2.Distance(origen, pr.Center) <= _cfg.RadioAmenaza)
                    return true;
            }
            return false;
        }

        // PvP: aquí el servidor sí puede bloquear el golpe antes de que llegue a la víctima.
        private void AlRecibirDano(object sender, GetDataHandlers.PlayerDamageEventArgs args)
        {
            if (args.Handled || !args.PVP) return;
            TSPlayer victima = TShock.Players[args.ID];
            if (victima == null || !_estados.TryGetValue(Identidad(victima), out Estado e)) return;

            TSPlayer atacante = args.Player;
            if (victima == null || atacante == null || atacante.Index == victima.Index) return;
            if (Identidad(victima) != e.Identidad || !e.AutorizadoAlActivar) return;
            if (!victima.TPlayer.hostile || !atacante.TPlayer.hostile || !DefensaDisponible(e)) return;

            Gastar(e, _cfg.CosteDefensa);
            e.DefensaLista = _tick + _cfg.CooldownDefensaTicks;
            args.Handled = true;
            atacante.SetBuff(BuffID.Confused, 180);
            TextoFlotante("Evadido", Color.MediumPurple, victima.TPlayer.Center);
            TShock.Log.Info($"[Hakaishin] Evasión PvP: {victima.Name} contra {atacante.Name}, energía {(int)e.Energia}");
        }

        // ---------- Eventos ----------

        private void AlSalir(LeaveEventArgs args) { GuardarEstadosPersistentes(); /* El modo persiste hasta /hakaishin off <nombre>. */ }

        private void AlMorirNpc(NpcKilledEventArgs args)
        {
            NPC npc = args.npc;
            if (npc == null || npc.friendly || npc.CountsAsACritter) return;
            if (npc.lastInteraction < 0 || npc.lastInteraction >= TShock.Players.Length) return;
            TSPlayer jugador = TShock.Players[npc.lastInteraction];
            if (jugador != null && _estados.TryGetValue(Identidad(jugador), out Estado e) && e.Activo)
                e.Energia = Math.Min(_cfg.EnergiaMaxima, e.Energia + _cfg.EnergiaPorBaja);
        }

        // ---------- Utilidades ----------

        private static string Identidad(TSPlayer p) => $"{p.Name}|{p.Account?.ID ?? -1}";

        // Usar una habilidad devuelve algo de energía, pero el gasto neto nunca es menor que 1.
        private void Gastar(Estado e, float coste)
        {
            float neto = coste - Math.Min(_cfg.EnergiaPorHabilidad, coste - 1f);
            e.Energia = Math.Max(0f, e.Energia - neto);
        }

        private bool EsEnemigoValido(NPC npc)
        {
            if (npc == null || !npc.active || npc.life <= 0) return false;
            if (npc.friendly || npc.townNPC || npc.CountsAsACritter) return false;
            if (npc.immortal || npc.dontTakeDamage) return false;
            if (_cfg.NpcProtegidos.Contains(npc.type)) return false;
            return !_cfg.ProtegerJefes || !EsJefe(npc);
        }

        private static bool EsJefe(NPC npc)
        {
            if (npc.boss || NPCID.Sets.ShouldBeCountedAsBossForBestiary[npc.type] || PartesDeJefe.Contains(npc.type)) return true;
            int raiz = npc.realLife;
            return raiz >= 0 && raiz < Main.maxNPCs && Main.npc[raiz].boss;
        }

        // Distribución exclusiva por lanzamiento: 25 % a 2 bloques, 50 % a 3 bloques
        // y 25 % a 4 bloques. Un bloque equivale a 16 píxeles en Terraria.
        private static float SeleccionarRadioIntercepcionProyectiles()
        {
            int tirada = Random.Shared.Next(0, 100);
            if (tirada < 25) return 32f; // 25 %: 2 bloques
            if (tirada < 75) return 48f; // 50 %: 3 bloques
            return 64f;                  // 25 %: 4 bloques
        }

        // Clasificación funcional: no basta con estar cerca del jugador.
        // aiStyle 1 corresponde al comportamiento balístico estándar de las flechas.
        private enum CategoriaProyectil
        {
            Ninguno,
            Hostil,
            FlechaHostil,
            PvP,
            FlechaPvP
        }

        private CategoriaProyectil ClasificarProyectil(Projectile pr, TSPlayer protegido)
        {
            if (!pr.active || pr.owner == protegido.Index) return CategoriaProyectil.Ninguno;

            bool esFlecha = pr.aiStyle == 1;
            if (pr.hostile)
                return esFlecha ? CategoriaProyectil.FlechaHostil : CategoriaProyectil.Hostil;

            // Un proyectil friendly solo cuenta como amenaza si procede de un jugador
            // PvP hostil y no pertenece al mismo equipo.
            if (!pr.friendly || !_cfg.PvPHabilitado ||
                pr.owner < 0 || pr.owner >= TShock.Players.Length)
                return CategoriaProyectil.Ninguno;

            TSPlayer atacante = TShock.Players[pr.owner];
            if (atacante == null || !atacante.Active || atacante.TPlayer == null ||
                atacante.Index == protegido.Index)
                return CategoriaProyectil.Ninguno;

            if (!atacante.TPlayer.hostile || !protegido.TPlayer.hostile)
                return CategoriaProyectil.Ninguno;

            if (atacante.TPlayer.team != 0 &&
                atacante.TPlayer.team == protegido.TPlayer.team)
                return CategoriaProyectil.Ninguno;

            return esFlecha ? CategoriaProyectil.FlechaPvP : CategoriaProyectil.PvP;
        }

        private static bool EsFlecha(CategoriaProyectil categoria) =>
            categoria == CategoriaProyectil.FlechaHostil ||
            categoria == CategoriaProyectil.FlechaPvP;

        // Predice el movimiento durante 45 ticks y comprueba intersección geométrica
        // real con la hitbox del jugador. Las flechas incorporan gravedad aproximada;
        // una flecha que pasa por encima de la cabeza no se elimina si no cruza el cuerpo.
        private static bool TrayectoriaPuedeImpactar(Projectile pr, Player jugador, bool esFlecha)
        {
            Rectangle hitboxJugador = jugador.Hitbox;
            int ancho = Math.Max(pr.width, 1);
            int alto = Math.Max(pr.height, 1);

            Vector2 posicion = pr.position;
            Rectangle hitboxActual = new Rectangle((int)posicion.X, (int)posicion.Y, ancho, alto);
            if (hitboxActual.Intersects(hitboxJugador)) return true;

            Vector2 velocidad = pr.velocity;
            if (velocidad.LengthSquared() < 0.01f) return false;

            const int horizontePrediccion = 45;
            for (int tick = 0; tick < horizontePrediccion; tick++)
            {
                // El AI estándar de flechas aplica gravedad vertical progresiva.
                if (esFlecha && velocidad.Y < 16f)
                    velocidad.Y += 0.1f;

                posicion += velocidad;
                Rectangle hitboxFutura = new Rectangle((int)posicion.X, (int)posicion.Y, ancho, alto);
                if (hitboxFutura.Intersects(hitboxJugador)) return true;
            }

            return false;
        }

        // Usa el mismo filtro en búsqueda y destrucción para que el Hakai no active
        // ni consuma energía por proyectiles inofensivos que solo atraviesan el radio.
        private bool DebeInterceptarProyectil(Projectile pr, TSPlayer protegido, Vector2 origen, float radio)
        {
            if (!pr.active || pr.owner == protegido.Index) return false;
            if (Vector2.DistanceSquared(origen, pr.Center) > radio * radio) return false;

            CategoriaProyectil categoria = ClasificarProyectil(pr, protegido);
            if (categoria == CategoriaProyectil.Ninguno) return false;

            // Todo proyectil hostil o PvP enemigo no-arco se intercepta al entrar
            // en el radio. Las flechas mantienen predicción de trayectoria para
            // conservar las que pasan por encima sin cruzar la hitbox del jugador.
            if (!EsFlecha(categoria)) return true;

            return TrayectoriaPuedeImpactar(pr, protegido.TPlayer, true);
        }

        // Devuelve una instantánea completa de las amenazas interceptables en el radio.
        // La selección por lote evita que el resultado dependa de un único proyectil cercano.
        private List<Projectile> ProyectilesInterceptablesEnRadio(Vector2 origen, float radio, TSPlayer p)
        {
            var candidatos = new List<Projectile>();
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile pr = Main.projectile[i];
                if (DebeInterceptarProyectil(pr, p, origen, radio))
                    candidatos.Add(pr);
            }
            return candidatos;
        }

        // Destruye todos los proyectiles de la instantánea con un solo coste y cooldown de Hakai.
        private int DestruirProyectiles(List<Projectile> proyectiles)
        {
            int destruidos = 0;
            foreach (Projectile pr in proyectiles)
            {
                if (pr == null || !pr.active) continue;

                int clave = pr.key;
                int propietario = pr.owner;
                pr.active = false;
                NetMessage.SendData(29, -1, -1, NetworkText.Empty, clave, propietario); // KillProjectile
                destruidos++;
            }
            return destruidos;
        }

        private NPC NpcMasCercano(Vector2 origen, float radio, out float distancia)
        {
            NPC mejor = null;
            distancia = float.MaxValue;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!EsEnemigoValido(npc)) continue;
                float d = Vector2.Distance(origen, npc.Center);
                if (d > radio || d >= distancia || ZonaProtegida(npc.Center)) continue;
                mejor = npc;
                distancia = d;
            }
            return mejor;
        }

        private bool RivalValido(TSPlayer yo, TSPlayer otro)
        {
            if (!_cfg.PvPHabilitado || otro == null || otro.Index == yo.Index) return false;
            if (!otro.Active || otro.TPlayer == null || otro.Dead || otro.TPlayer.dead) return false;
            if (!yo.TPlayer.hostile || !otro.TPlayer.hostile) return false;
            if (yo.TPlayer.team != 0 && yo.TPlayer.team == otro.TPlayer.team) return false;
            if (_cfg.JugadoresInmunes.Contains(otro.Name, StringComparer.OrdinalIgnoreCase)) return false;
            return !ZonaProtegida(otro.TPlayer.Center);
        }

        private TSPlayer RivalMasCercano(TSPlayer yo, Vector2 origen, float radio, out float distancia)
        {
            TSPlayer mejor = null;
            distancia = float.MaxValue;
            foreach (TSPlayer otro in TShock.Players)
            {
                if (!RivalValido(yo, otro)) continue;
                float d = Vector2.Distance(origen, otro.TPlayer.Center);
                if (d > radio || d >= distancia) continue;
                mejor = otro;
                distancia = d;
            }
            return mejor;
        }

        private bool ZonaProtegida(Vector2 pos)
        {
            var regiones = TShock.Regions.InAreaRegion((int)(pos.X / 16f), (int)(pos.Y / 16f));
            if (_cfg.BloquearEnCualquierRegion) return regiones.Any();
            return regiones.Any(r => _cfg.RegionesProtegidas.Contains(r.Name, StringComparer.OrdinalIgnoreCase));
        }

        // El polvo (Dust) creado en el servidor no se ve: se usan partículas sincronizadas.
        private static void Particulas(ParticleOrchestraType tipo, Vector2 pos)
        {
            ParticleOrchestrator.BroadcastOrRequestParticleSpawn(tipo,
                new ParticleOrchestraSettings { PositionInWorld = pos });
        }

        private static void TextoFlotante(string texto, Color color, Vector2 pos)
        {
            TSPlayer.All.SendData(PacketTypes.CreateCombatTextExtended, texto, (int)color.PackedValue, pos.X, pos.Y);
        }
    }
}