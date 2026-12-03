using GamingWebsite.Models;

namespace GamingWebsite.Data
{
    public static class HeroSeedData
    {
        public static List<Hero> GetHeroes()
        {
            return new List<Hero>
            {
                // ---------- SUPPORT (16) ----------
                Make(1,  "Ana",         "Support", "Tactician", 4, "Long-range healer who also hurts enemies with her rifle. Sleep Dart and Biotic Grenade swing fights.", true),
                Make(2,  "Brigitte",    "Support", "Survivor",  3, "Melee support with a flail, a shield and Repair Packs. Rally gives the whole team armor.", true),
                Make(3,  "Baptiste",    "Support", "Tactician", 3, "Burst-fire support who can lob a healing projectile. Regenerative Burst heals him and nearby allies."),
                Make(4,  "Doctrine",    "Support", "Survivor",  3, "Newest support, added in Season 5. Heals and damages with the same mid-range weapon and uses drones to boost an ally."),
                Make(5,  "Illari",      "Support", "Survivor",  3, "Solar-powered support with a long-range rifle, a healing beam and a placeable Healing Pylon."),
                Make(6,  "Jetpack Cat", "Support", "Tactician", 3, "Flying support whose healing projectiles also damage enemies. Lifeline lets the cat tow an ally.",true),
                Make(7,  "Juno",        "Support", "Survivor",  3, "Burst-fire support with homing Pulsar Torpedoes that heal allies over time."),
                Make(8,  "Kiriko",      "Support", "Medic",     4, "Ninja healer with seeking talismans, Swift Step teleport and Protection Suzu to cleanse and protect allies.", true),
                Make(9,  "Lifeweaver",  "Support", "Medic",     3, "Healer with a chargeable healing blossom, a thorn volley and a Petal Platform that launches allies upward."),
                Make(10, "Lúcio",       "Support", "Tactician", 3, "Wall-riding support whose music either heals or speeds up nearby allies. Soundwave knocks enemies away."),
                Make(11, "Mercy",       "Support", "Medic",     2, "Flying healer whose staff heals or boosts damage. Guardian Angel moves her to a teammate and Resurrect revives allies."),
                Make(12, "Mizuki",      "Support", "Survivor",  3, "Bounces a healing hat between allies and uses Binding Chain to hinder an enemy."),
                Make(13, "Moira",       "Support", "Medic",     2, "Heals allies with Biotic Grasp, drains enemies with a long-range beam and escapes with Fade."),
                Make(14, "Sombra",      "Support", "Tactician", 4, "Hacker support with a machine pistol, a healing Hotfix and a teleport beacon."),
                Make(15, "Wuyang",      "Support", "Survivor",  3, "Fires a damaging water orb, places a healing stream on an ally and rides water with Rushing Torrent."),
                Make(16, "Zenyatta",    "Support", "Tactician", 4, "Floating support with three orbs: one damages, one weakens enemies and one heals. Transcendence makes him invulnerable."),

                // ---------- TANK (15) ----------
                Make(17, "D.Mon",          "Tank", "Stalwart",  3, "Tank with a plasma saber and a heavy machine gun. The frontal barrier lets D.Mon strike forward and push enemies back."),
                Make(18, "D.Va",           "Tank", "Initiator", 3, "Mech pilot who flies with boosters and eats projectiles with Defense Matrix. Can eject from the mech."),
                Make(19, "Domina",         "Tank", "Stalwart",  3, "Tank with a medium-range beam and a segmented barrier. Her sonic push stuns enemies who hit a wall."),
                Make(20, "Doomfist",       "Tank", "Initiator", 4, "Short-range brawler who charges Rocket Punch for big knockback and leaps in with Seismic Slam."),
                Make(21, "Hazard",         "Tank", "Initiator", 3, "Guards against frontal damage while firing homing spikes. His spiked wall damages and knocks back nearby enemies."),
                Make(22, "Junker Queen",   "Tank", "Stalwart",  3, "Close-range tank with a shotgun and an axe that causes bleeding. Her shout gives the team health and speed.", true),
                Make(23, "Mauga",          "Tank", "Bruiser",   2, "Charges forward to stomp and launch enemies. Cardiac Overdrive cuts damage taken and heals nearby allies."),
                Make(24, "Orisa",          "Tank", "Bruiser",   2, "Heat-based automatic weapon and a stunning javelin. Fortify makes her tougher and unstoppable.", true),
                Make(25, "Ramattra",       "Tank", "Stalwart",  3, "Two-form tank. Fires projectiles and sets barriers as an omnic, then punches out energy waves in Nemesis Form.",true),
                Make(26, "Reinhardt",      "Tank", "Stalwart",  2, "Armored knight with a rocket hammer, a frontal barrier and a charge that pins enemies to walls."),
                Make(27, "Roadhog",        "Tank", "Bruiser",   2, "Shotgun tank who drags enemies in with Chain Hook and heals with Take a Breather."),
                Make(28, "Sigma",          "Tank", "Stalwart",  3, "Gravity tank who absorbs projectiles into extra health and throws debris to knock enemies down.", true),
                Make(29, "Winston",        "Tank", "Initiator", 2, "Leaping tank with an electric cone weapon and a protective energy dome."),
                Make(30, "Wrecking Ball",  "Tank", "Initiator", 5, "Rolling tank who swings around the map on a grappling claw, damaging enemies on impact."),
                Make(31, "Zarya",          "Tank", "Bruiser",   3, "Beam tank with two barriers. The damage her barriers soak up powers up her weapon."),

                // ---------- DAMAGE (23) ----------
                Make(32, "Anran",        "Damage", "Flanker",      3, "Flanker with fire fans that shoot fiery projectiles. Dancing Blaze dodges damage and heals her."),
                Make(33, "Ashe",         "Damage", "Sharpshooter", 3, "Rifle sharpshooter who can zoom in, knock enemies back with the coach gun and blow things up with dynamite."),
                Make(34, "Bastion",      "Damage", "Specialist",   2, "Switches between a slow, powerful assault form and a mobile recon form. Grenades bounce off walls."),
                Make(35, "Cassidy",      "Damage", "Sharpshooter", 3, "Revolver sharpshooter whose combat roll reloads his gun. Deadeye locks on to enemies.", true),
                Make(36, "Echo",         "Damage", "Recon",        4, "Flying recon hero with triple shots and sticky bombs. Her focusing beam punishes low-health targets."),
                Make(37, "Emre",         "Damage", "Specialist",   3, "Burst rifle that tightens its aim when zoomed in, plus a grenade that goes off after it bounces."),
                Make(38, "Freja",        "Damage", "Recon",        3, "Wraps enemies in an explosive bola. Quick Dash refreshes her high-speed explosive bolt."),
                Make(39, "Genji",        "Damage", "Flanker",      5, "Cyborg ninja who throws shuriken, deflects projectiles and dashes through enemies with Swift Strike."),
                Make(40, "Hanzo",        "Damage", "Sharpshooter", 4, "Bow sharpshooter with charged arrows, a revealing Sonic Arrow and the ability to climb walls.", true),
                Make(41, "Junkrat",      "Damage", "Specialist",   2, "Explosives specialist with a bouncing launcher, a knockback mine and an immobilizing trap.", true),
                Make(42, "Mei",          "Damage", "Specialist",   3, "Slows enemies with her blaster, fires long-range icicles and survives with Cryo-Freeze.", true),
                Make(43, "Pharah",       "Damage", "Recon",        3, "Flying recon hero with a long-range rocket launcher, Concussive Blast and Hover Jets."),
                Make(44, "Reaper",       "Damage", "Flanker",      2, "Close-range flanker with two shotguns. Teleports, turns invulnerable in Wraith Form and heals by dealing damage."),
                Make(45, "Shion",        "Damage", "Flanker",      3, "Flanker with rapid-fire pistols and a motorbike she can launch forward. Evade dashes and grants overhealth."),
                Make(46, "Sierra",       "Damage", "Recon",        3, "Assault rifle shoots in a spiral and tracks marked enemies. Can grapple to her Anchor Drone."),
                Make(47, "Sojourn",      "Damage", "Sharpshooter", 4, "Rapid-fire railgun that builds energy for a piercing charged shot. Power Slide cancels into a high jump."),
                Make(48, "Soldier: 76",  "Damage", "Specialist",   2, "Assault rifle, sprint, Helix Rockets and a Biotic Field that heals. A great all-rounder.", true),
                Make(49, "Symmetra",     "Damage", "Specialist",   3, "Short-range beam that grows stronger over time, plus a sentry turret, teleporters and a huge barrier."),
                Make(50, "Torbjörn",     "Damage", "Specialist",   3, "Engineer who deploys a self-building turret and repairs it with his hammer."),
                Make(51, "Tracer",       "Damage", "Flanker",      4, "Blinks short distances and uses Recall to rewind her position and health. Pulse Bomb finishes fights."),
                Make(52, "Vendetta",     "Damage", "Flanker",      4, "Hard-light greatsword combos into a heavy overhead slash. Warding Stance blocks frontal damage."),
                Make(53, "Venture",      "Damage", "Flanker",      4, "Burrows underground to become invulnerable, then bursts out to damage enemies."),
                Make(54, "Widowmaker",   "Damage", "Sharpshooter", 5, "Long-range sniper with a grappling hook for ledges and a venom mine that poisons enemies.")
            };
        }

        private static Hero Make(int id, string name, string role, string subRole,
                                 int difficulty, string description, bool isMyMain = false)
        {
            return new Hero
            {
                Id = id,
                Name = name,
                Role = role,
                SubRole = subRole,
                Difficulty = difficulty,
                Description = description,
                IsMyMain = isMyMain
            };
        }
    }
}