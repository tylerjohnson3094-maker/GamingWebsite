using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GamingWebsite.Migrations
{
    /// <inheritdoc />
    public partial class ExpandHeroes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SubRole",
                table: "Heroes",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "SubRole" },
                values: new object[] { "Long-range healer who also hurts enemies with her rifle. Sleep Dart and Biotic Grenade swing fights.", "Tactician" });

            migrationBuilder.UpdateData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "SubRole" },
                values: new object[] { "Melee support with a flail, a shield and Repair Packs. Rally gives the whole team armor.", "Survivor" });

            migrationBuilder.UpdateData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "Difficulty", "Name", "SubRole" },
                values: new object[] { "Burst-fire support who can lob a healing projectile. Regenerative Burst heals him and nearby allies.", 3, "Baptiste", "Tactician" });

            migrationBuilder.UpdateData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Description", "Name", "SubRole" },
                values: new object[] { "Newest support, added in Season 5. Heals and damages with the same mid-range weapon and uses drones to boost an ally.", "Doctrine", "Survivor" });

            migrationBuilder.UpdateData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Description", "Difficulty", "Name", "SubRole" },
                values: new object[] { "Solar-powered support with a long-range rifle, a healing beam and a placeable Healing Pylon.", 3, "Illari", "Survivor" });

            migrationBuilder.UpdateData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Description", "Difficulty", "Name", "Role", "SubRole" },
                values: new object[] { "Flying support whose healing projectiles also damage enemies. Lifeline lets the cat tow an ally.", 3, "Jetpack Cat", "Support", "Tactician" });

            migrationBuilder.UpdateData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Description", "Name", "Role", "SubRole" },
                values: new object[] { "Burst-fire support with homing Pulsar Torpedoes that heal allies over time.", "Juno", "Support", "Survivor" });

            migrationBuilder.UpdateData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Description", "Name", "Role", "SubRole" },
                values: new object[] { "Ninja healer with seeking talismans, Swift Step teleport and Protection Suzu to cleanse and protect allies.", "Kiriko", "Support", "Medic" });

            migrationBuilder.UpdateData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Description", "Difficulty", "Name", "Role", "SubRole" },
                values: new object[] { "Healer with a chargeable healing blossom, a thorn volley and a Petal Platform that launches allies upward.", 3, "Lifeweaver", "Support", "Medic" });

            migrationBuilder.UpdateData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Description", "Difficulty", "Name", "Role", "SubRole" },
                values: new object[] { "Wall-riding support whose music either heals or speeds up nearby allies. Soundwave knocks enemies away.", 3, "Lúcio", "Support", "Tactician" });

            migrationBuilder.InsertData(
                table: "Heroes",
                columns: new[] { "Id", "Description", "Difficulty", "IsMyMain", "Name", "Role", "SubRole" },
                values: new object[,]
                {
                    { 11, "Flying healer whose staff heals or boosts damage. Guardian Angel moves her to a teammate and Resurrect revives allies.", 2, false, "Mercy", "Support", "Medic" },
                    { 12, "Bounces a healing hat between allies and uses Binding Chain to hinder an enemy.", 3, false, "Mizuki", "Support", "Survivor" },
                    { 13, "Heals allies with Biotic Grasp, drains enemies with a long-range beam and escapes with Fade.", 2, false, "Moira", "Support", "Medic" },
                    { 14, "Hacker support with a machine pistol, a healing Hotfix and a teleport beacon.", 4, false, "Sombra", "Support", "Tactician" },
                    { 15, "Fires a damaging water orb, places a healing stream on an ally and rides water with Rushing Torrent.", 3, false, "Wuyang", "Support", "Survivor" },
                    { 16, "Floating support with three orbs: one damages, one weakens enemies and one heals. Transcendence makes him invulnerable.", 4, false, "Zenyatta", "Support", "Tactician" },
                    { 17, "Tank with a plasma saber and a heavy machine gun. The frontal barrier lets D.Mon strike forward and push enemies back.", 3, false, "D.Mon", "Tank", "Stalwart" },
                    { 18, "Mech pilot who flies with boosters and eats projectiles with Defense Matrix. Can eject from the mech.", 3, false, "D.Va", "Tank", "Initiator" },
                    { 19, "Tank with a medium-range beam and a segmented barrier. Her sonic push stuns enemies who hit a wall.", 3, false, "Domina", "Tank", "Stalwart" },
                    { 20, "Short-range brawler who charges Rocket Punch for big knockback and leaps in with Seismic Slam.", 4, false, "Doomfist", "Tank", "Initiator" },
                    { 21, "Guards against frontal damage while firing homing spikes. His spiked wall damages and knocks back nearby enemies.", 3, false, "Hazard", "Tank", "Initiator" },
                    { 22, "Close-range tank with a shotgun and an axe that causes bleeding. Her shout gives the team health and speed.", 3, false, "Junker Queen", "Tank", "Stalwart" },
                    { 23, "Charges forward to stomp and launch enemies. Cardiac Overdrive cuts damage taken and heals nearby allies.", 2, false, "Mauga", "Tank", "Bruiser" },
                    { 24, "Heat-based automatic weapon and a stunning javelin. Fortify makes her tougher and unstoppable.", 2, false, "Orisa", "Tank", "Bruiser" },
                    { 25, "Two-form tank. Fires projectiles and sets barriers as an omnic, then punches out energy waves in Nemesis Form.", 3, false, "Ramattra", "Tank", "Stalwart" },
                    { 26, "Armored knight with a rocket hammer, a frontal barrier and a charge that pins enemies to walls.", 2, false, "Reinhardt", "Tank", "Stalwart" },
                    { 27, "Shotgun tank who drags enemies in with Chain Hook and heals with Take a Breather.", 2, false, "Roadhog", "Tank", "Bruiser" },
                    { 28, "Gravity tank who absorbs projectiles into extra health and throws debris to knock enemies down.", 3, false, "Sigma", "Tank", "Stalwart" },
                    { 29, "Leaping tank with an electric cone weapon and a protective energy dome.", 2, false, "Winston", "Tank", "Initiator" },
                    { 30, "Rolling tank who swings around the map on a grappling claw, damaging enemies on impact.", 5, false, "Wrecking Ball", "Tank", "Initiator" },
                    { 31, "Beam tank with two barriers. The damage her barriers soak up powers up her weapon.", 3, false, "Zarya", "Tank", "Bruiser" },
                    { 32, "Flanker with fire fans that shoot fiery projectiles. Dancing Blaze dodges damage and heals her.", 3, false, "Anran", "Damage", "Flanker" },
                    { 33, "Rifle sharpshooter who can zoom in, knock enemies back with the coach gun and blow things up with dynamite.", 3, false, "Ashe", "Damage", "Sharpshooter" },
                    { 34, "Switches between a slow, powerful assault form and a mobile recon form. Grenades bounce off walls.", 2, false, "Bastion", "Damage", "Specialist" },
                    { 35, "Revolver sharpshooter whose combat roll reloads his gun. Deadeye locks on to enemies.", 3, false, "Cassidy", "Damage", "Sharpshooter" },
                    { 36, "Flying recon hero with triple shots and sticky bombs. Her focusing beam punishes low-health targets.", 4, false, "Echo", "Damage", "Recon" },
                    { 37, "Burst rifle that tightens its aim when zoomed in, plus a grenade that goes off after it bounces.", 3, false, "Emre", "Damage", "Specialist" },
                    { 38, "Wraps enemies in an explosive bola. Quick Dash refreshes her high-speed explosive bolt.", 3, false, "Freja", "Damage", "Recon" },
                    { 39, "Cyborg ninja who throws shuriken, deflects projectiles and dashes through enemies with Swift Strike.", 5, false, "Genji", "Damage", "Flanker" },
                    { 40, "Bow sharpshooter with charged arrows, a revealing Sonic Arrow and the ability to climb walls.", 4, false, "Hanzo", "Damage", "Sharpshooter" },
                    { 41, "Explosives specialist with a bouncing launcher, a knockback mine and an immobilizing trap.", 2, false, "Junkrat", "Damage", "Specialist" },
                    { 42, "Slows enemies with her blaster, fires long-range icicles and survives with Cryo-Freeze.", 3, false, "Mei", "Damage", "Specialist" },
                    { 43, "Flying recon hero with a long-range rocket launcher, Concussive Blast and Hover Jets.", 3, false, "Pharah", "Damage", "Recon" },
                    { 44, "Close-range flanker with two shotguns. Teleports, turns invulnerable in Wraith Form and heals by dealing damage.", 2, false, "Reaper", "Damage", "Flanker" },
                    { 45, "Flanker with rapid-fire pistols and a motorbike she can launch forward. Evade dashes and grants overhealth.", 3, false, "Shion", "Damage", "Flanker" },
                    { 46, "Assault rifle shoots in a spiral and tracks marked enemies. Can grapple to her Anchor Drone.", 3, false, "Sierra", "Damage", "Recon" },
                    { 47, "Rapid-fire railgun that builds energy for a piercing charged shot. Power Slide cancels into a high jump.", 4, false, "Sojourn", "Damage", "Sharpshooter" },
                    { 48, "Assault rifle, sprint, Helix Rockets and a Biotic Field that heals. A great all-rounder.", 2, false, "Soldier: 76", "Damage", "Specialist" },
                    { 49, "Short-range beam that grows stronger over time, plus a sentry turret, teleporters and a huge barrier.", 3, false, "Symmetra", "Damage", "Specialist" },
                    { 50, "Engineer who deploys a self-building turret and repairs it with his hammer.", 3, false, "Torbjörn", "Damage", "Specialist" },
                    { 51, "Blinks short distances and uses Recall to rewind her position and health. Pulse Bomb finishes fights.", 4, false, "Tracer", "Damage", "Flanker" },
                    { 52, "Hard-light greatsword combos into a heavy overhead slash. Warding Stance blocks frontal damage.", 4, false, "Vendetta", "Damage", "Flanker" },
                    { 53, "Burrows underground to become invulnerable, then bursts out to damage enemies.", 4, false, "Venture", "Damage", "Flanker" },
                    { 54, "Long-range sniper with a grappling hook for ledges and a venom mine that poisons enemies.", 5, false, "Widowmaker", "Damage", "Sharpshooter" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DropColumn(
                name: "SubRole",
                table: "Heroes");

            migrationBuilder.UpdateData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "Long-range healer with a biotic rifle, sleep dart and Biotic Grenade.");

            migrationBuilder.UpdateData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "Frontline support with a flail, shield, Repair Packs and team-wide armor.");

            migrationBuilder.UpdateData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "Difficulty", "Name" },
                values: new object[] { "Flying healer who heals or boosts damage with her Caduceus Staff.", 2, "Mercy" });

            migrationBuilder.UpdateData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Speedy wall-riding support who heals and speed-boosts with music.", "Lucio" });

            migrationBuilder.UpdateData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Description", "Difficulty", "Name" },
                values: new object[] { "Ninja healer with Protection Suzu that cleanses and makes allies invulnerable.", 4, "Kiriko" });

            migrationBuilder.UpdateData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Description", "Difficulty", "Name", "Role" },
                values: new object[] { "Armored knight with a huge barrier shield and a hammer.", 2, "Reinhardt", "Tank" });

            migrationBuilder.UpdateData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Description", "Name", "Role" },
                values: new object[] { "Mech pilot who can eat projectiles with her Defense Matrix.", "D.Va", "Tank" });

            migrationBuilder.UpdateData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Description", "Name", "Role" },
                values: new object[] { "Fast flanker who blinks and rewinds time.", "Tracer", "Damage" });

            migrationBuilder.UpdateData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Description", "Difficulty", "Name", "Role" },
                values: new object[] { "Reliable rifle-wielding soldier with sprint and a healing field.", 2, "Soldier: 76", "Damage" });

            migrationBuilder.UpdateData(
                table: "Heroes",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Description", "Difficulty", "Name", "Role" },
                values: new object[] { "Cyborg ninja who deflects projectiles and dashes through enemies.", 5, "Genji", "Damage" });
        }
    }
}
