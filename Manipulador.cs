
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using MiraAPI;
using MiraAPI.PluginLoading;
using MiraAPI.Roles;
using MiraAPI.Buttons;
using MiraAPI.Utilities.Assets;
using Reactor;
using Reactor.Networking;
using UnityEngine;

// ==========================================
// MANIPULADOR - MOD PARA AMONG US
// ==========================================

[BepInAutoPlugin("krav.manipulador", "Manipulador")]
[BepInProcess("Among Us.exe")]
[BepInDependency(ReactorPlugin.Id)]
[BepInDependency(MiraApiPlugin.Id)]
[ReactorModFlags(ModFlags.RequireOnAllClients)]

public partial class ManipuladorPlugin : BasePlugin, IMiraPlugin
{
    public Harmony Harmony { get; } = new Harmony(Id);

    public override void Load()
    {
        Harmony.PatchAll();
        Logger<ManipuladorPlugin>.Info("Manipulador carregado!");
    }

    public ConfigFile GetConfigFile() => Config;
}

// ==========================================
// PERSONAGEM
// ==========================================

public class ManipuladorRole : ImpostorRole, ICustomRole
{
    public string RoleName => "Manipulador";

    public string RoleDescription =>
        "Engane os tripulantes usando clones e ilusões.";

    public string RoleLongDescription =>
        "Um impostor capaz de enganar investigadores, criar clones e produzir ilusões.";

    public Color RoleColor => Palette.ImpostorRed;

    public ModdedRoleTeams Team => ModdedRoleTeams.Impostor;

    public CustomRoleConfiguration Configuration =>
        new CustomRoleConfiguration(this)
        {
            MaxRoleCount = 1,
            DefaultRoleCount = 1,
            DefaultChance = 0
        };
}

// ==========================================
// ASSETS
// ==========================================

public static class ManipuladorAssets
{
    public static readonly LoadableResourceAsset Enganar =
        new("Manipulador.Resources.Enganar.png");

    public static readonly LoadableResourceAsset Clone =
        new("Manipulador.Resources.Clone.png");

    public static readonly LoadableResourceAsset Ilusao =
        new("Manipulador.Resources.Ilusao.png");
}

// ==========================================
// SISTEMA DAS HABILIDADES
// ==========================================

public static class ManipuladorSystem
{
    public static bool EnganarAtivo;
    public static bool CloneAtivo;
    public static bool IlusaoUsada;

    public static void AtivarEnganar()
    {
        EnganarAtivo = true;
    }

    public static void AtivarClone()
    {
        CloneAtivo = true;
    }

    public static void AtivarIlusao()
    {
        if (IlusaoUsada)
            return;

        IlusaoUsada = true;
    }

    public static void Reiniciar()
    {
        EnganarAtivo = false;
        CloneAtivo = false;
        IlusaoUsada = false;
    }
}

// ==========================================
// BOTÃO: ENGANAR
// ==========================================

public class EnganarButton : CustomActionButton
{
    public override string Name => "Enganar";
    public override float Cooldown => 15f;
    public override float EffectDuration => 0f;
    public override int MaxUses => 0;

    public override LoadableAsset<Sprite> Sprite =>
        ManipuladorAssets.Enganar;

    public override bool Enabled(RoleBehaviour? role)
    {
        return role is ManipuladorRole;
    }

    protected override void OnClick()
    {
        ManipuladorSystem.AtivarEnganar();
    }
}

// ==========================================
// BOTÃO: CRIAR CLONE
// ==========================================

public class CloneButton : CustomActionButton
{
    public override string Name => "Criar Clone";
    public override float Cooldown => 25f;
    public override float EffectDuration => 0f;
    public override int MaxUses => 0;

    public override LoadableAsset<Sprite> Sprite =>
        ManipuladorAssets.Clone;

    public override bool Enabled(RoleBehaviour? role)
    {
        return role is ManipuladorRole;
    }

    protected override void OnClick()
    {
        ManipuladorSystem.AtivarClone();
    }
}

// ==========================================
// BOTÃO: ILUSÃO
// ==========================================

public class IlusaoButton : CustomActionButton
{
    public override string Name => "Ilusão";
    public override float Cooldown => 0f;
    public override float EffectDuration => 0f;
    public override int MaxUses => 1;

    public override LoadableAsset<Sprite> Sprite =>
        ManipuladorAssets.Ilusao;

    public override bool Enabled(RoleBehaviour? role)
    {
        return role is ManipuladorRole &&
               !ManipuladorSystem.IlusaoUsada;
    }

    protected override void OnClick()
    {
        ManipuladorSystem.AtivarIlusao();
    }
}
