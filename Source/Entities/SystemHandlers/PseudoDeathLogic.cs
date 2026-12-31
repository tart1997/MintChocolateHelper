using MCSession = Celeste.Mod.MintChocolateHelper.Module.MintChocolateHelperModuleSession;
using Celeste.Mod.MintChocolateHelper.Triggers;

namespace Celeste.Mod.MintChocolateHelper.Entities;

[ConditionalObject(nameof(JesusRefill), nameof(CancelDeathTrigger))]
public static class PseudoDeathLogic
{
    private static JesusRefill.JesusDash? GetJesusDash() => MSearch.GetPlayer()?.Get<JesusRefill.JesusDash>();

    private static CancelDeathTrigger[] ValidCancelDeathTriggers => [
        .. MSearch.GetEntities<CancelDeathTrigger>().Where(t => t.Flag.EvaluateAsFlagOrExpression(true))
    ];

    internal static bool PseudoDeadDisableQuickRespawn
        => (MCSession.JesusRefillStack.TryPeek(out JesusRefill? result) && result.DisableQuickRespawn)
           || ValidCancelDeathTriggers.Any(t => t.DisableQuickRespawn);

    private static bool PseudoDeadSkipEverestEventOnDie
        => (MCSession.JesusRefillStack.TryPeek(out JesusRefill? result) && result.SkipEverestEventOnDie)
           || ValidCancelDeathTriggers.Any(t => t.SkipEverestEventOnDie);

    private static bool PseudoDeadAffectRetries
        => (MCSession.JesusRefillStack.TryPeek(out JesusRefill? result) && result.AffectRetries)
           || ValidCancelDeathTriggers.Any(t => t.AffectRetries);

    private static bool PseudoDeadDontRegisterDeathInStats
        => (MCSession.JesusRefillStack.TryPeek(out JesusRefill? result) && result.DontRegisterDeathInStats)
           || ValidCancelDeathTriggers.Any(t => t.DontRegisterDeathInStats);

    private static bool PseudoDeadKeepFollowers
        => (MCSession.JesusRefillStack.TryPeek(out JesusRefill? result) && result.KeepFollowers)
           || ValidCancelDeathTriggers.Any(t => t.KeepFollowers);

    internal static bool PlayerCanPseudoDie
        => GetJesusDash()?.ReadyCount > 0 || ValidCancelDeathTriggers.Length != 0;


    private static ILHook? FakeDeathHook_origDie;
    private static ILHook? ModifyDashSpeed_DashCoroutine;

    [ConditionalOnLoad]
    internal static void Load()
    {
        IL.Celeste.Player.Die += SilenceEverestEventDie;
        FakeDeathHook_origDie ??=
            new ILHook(typeof(Player).GetMethod(nameof(Player.orig_Die), BindingFlags.Public | BindingFlags.Instance)!, PseudoDie);
        On.Celeste.Player.Update += Resurrection;
        IL.Celeste.Level.Update += EvenOnRetry;
        On.Celeste.Level.Reload += PanicReset;
        ModifyDashSpeed_DashCoroutine ??=
            new ILHook(typeof(Player)
                .GetMethod(nameof(Player.DashCoroutine), BindingFlags.NonPublic | BindingFlags.Instance)!
                .GetStateMachineTarget()!, ModifyDashSpeed);
    }

    [OnUnload]
    internal static void Unload()
    {
        IL.Celeste.Player.Die -= SilenceEverestEventDie;
        FakeDeathHook_origDie?.Dispose();
        FakeDeathHook_origDie = null;
        On.Celeste.Player.Update -= Resurrection;
        IL.Celeste.Level.Update -= EvenOnRetry;
        On.Celeste.Level.Reload -= PanicReset;
        ModifyDashSpeed_DashCoroutine?.Dispose();
        ModifyDashSpeed_DashCoroutine = null;
    }

    private static void SilenceEverestEventDie(ILContext il)
    {
        ILCursor cursor = new(il);


        /*
        IL_0016: ldloc.1
        IL_0017: brfalse.s IL_0082
        */

        ILLabel? Skip = null;

        cursor.TryGotoNextBestFit(MoveTypes.BeforeMatchAfterLabel,
            static instr => instr.MatchLdloc1(),
            instr => instr.MatchBrfalse(out Skip)
        ).ThrowOnFailure(il);

        cursor.EmitCall(
            typeof(PseudoDeathLogic).GetProperty(nameof(PseudoDeadSkipEverestEventOnDie), BindingFlags.NonPublic | BindingFlags.Static)!
                .GetGetMethod(true)!);
        cursor.EmitBrtrue(Skip!);
    }

    private static void PseudoDie(ILContext il)
    {
        ILCursor cursor = new(il);


        /*
        IL_0069: ldarg.3
        IL_006a: brfalse.s IL_00b6
        */

        ILLabel? Skip = null;

        cursor.TryGotoNextBestFit(MoveTypes.BeforeMatchAfterLabel,
            static instr => instr.MatchLdarg3(),
            instr => instr.MatchBrfalse(out Skip)
        ).ThrowOnFailure(il);

        cursor.EmitCall(
            typeof(PseudoDeathLogic).GetProperty(nameof(PseudoDeadDontRegisterDeathInStats), BindingFlags.NonPublic | BindingFlags.Static)!
                .GetGetMethod(true)!);
        cursor.EmitBrtrue(Skip!);


        /*
        IL_0140: ldarg.0
        IL_0141: ldfld class Celeste.Leader Celeste.Player::Leader
        IL_0146: callvirt instance void Celeste.Leader::LoseFollowers()
        */

        cursor.TryGotoNextBestFit(MoveTypes.BeforeMatchAfterLabel,
            static instr => instr.MatchLdarg0(),
            static instr => instr.MatchLdfld<Player>("Leader"),
            static instr => instr.MatchCallvirt<Leader>("LoseFollowers")
        ).ThrowOnFailure(il);

        ILLabel dontRemoveFollwers = cursor.DefineLabel();

        cursor.EmitCall(
            typeof(PseudoDeathLogic).GetProperty(nameof(PseudoDeadKeepFollowers), BindingFlags.NonPublic | BindingFlags.Static)!
                .GetGetMethod(true)!);
        cursor.EmitBrtrue(dontRemoveFollwers);

        cursor.TryGotoNextBestFit(MoveTypes.AfterMatch,
            static instr => instr.MatchLdarg0(),
            static instr => instr.MatchLdfld<Player>("Leader"),
            static instr => instr.MatchCallvirt<Leader>("LoseFollowers")
        ).ThrowOnFailure(il);

        cursor.MarkLabel(dontRemoveFollwers);


        /*
        IL_0156: ldarg.0
        IL_0157: call valuetype [FNA]Microsoft.Xna.Framework.Vector2 [FNA]Microsoft.Xna.Framework.Vector2::get_Zero()
        IL_015c: stfld valuetype [FNA]Microsoft.Xna.Framework.Vector2 Celeste.Player::Speed
        */

        cursor.TryGotoNextBestFit(MoveTypes.BeforeMatchAfterLabel,
            static instr => instr.MatchLdarg0(),
            static instr => instr.MatchCall<Vector2>("get_Zero"),
            static instr => instr.MatchStfld<Player>("Speed")
        ).ThrowOnFailure(il);

        cursor.EmitDelegate(StoreSpeed);

        cursor.TryGotoNextBestFit(MoveTypes.AfterMatch,
            static instr => instr.MatchLdarg0(),
            static instr => instr.MatchCall<Vector2>("get_Zero"),
            static instr => instr.MatchStfld<Player>("Speed")
        ).ThrowOnFailure(il);

        cursor.EmitDelegate(SetState);


        /*
        IL_016d: ldarg.0
        IL_016e: ldc.i4.0
        IL_016f: stfld bool Monocle.Entity::Collidable
        */

        cursor.TryGotoNextBestFit(MoveTypes.AfterMatch,
            static instr => instr.MatchLdarg0(),
            static instr => instr.MatchLdcI4(0),
            static instr => instr.MatchStfld<Entity>("Collidable")
        ).ThrowOnFailure(il);

        cursor.EmitDelegate(SetVisible);


        /*
        IL_01e5: ldarg.0
        IL_01e6: call instance class Monocle.Scene Monocle.Entity::get_Scene()
        IL_01eb: ldarg.0
        IL_01ec: callvirt instance void Monocle.Scene::Remove(class Monocle.Entity)
        */

        cursor.TryGotoNextBestFit(MoveTypes.BeforeMatchAfterLabel,
            static instr => instr.MatchLdarg0(),
            static instr => instr.MatchCall<Entity>("get_Scene"),
            static instr => instr.MatchLdarg0(),
            static instr => instr.MatchCallvirt<Scene>("Remove")
        ).ThrowOnFailure(il);

        ILLabel dontRemovePlayer = cursor.DefineLabel();

        cursor.EmitCall(
            typeof(PseudoDeathLogic).GetProperty(nameof(PlayerCanPseudoDie), BindingFlags.NonPublic | BindingFlags.Static)!
                .GetGetMethod(true)!);
        cursor.EmitBrtrue(dontRemovePlayer);

        cursor.TryGotoNextBestFit(MoveTypes.AfterMatch,
            static instr => instr.MatchLdarg0(),
            static instr => instr.MatchCall<Entity>("get_Scene"),
            static instr => instr.MatchLdarg0(),
            static instr => instr.MatchCallvirt<Scene>("Remove")
        ).ThrowOnFailure(il);

        cursor.MarkLabel(dontRemovePlayer);
        cursor.EmitDelegate(SetPseudoDie);
    }

    private static void StoreSpeed()
    {
        if (MCSession.JesusRefillStack.TryPeek(out JesusRefill? refill)) refill.StoredSpeed = MSearch.GetPlayer()?.Speed ?? Vector2.Zero;
    }

    private static void SetState() => MSearch.GetPlayer()?.StateMachine.State = 17;
    private static void SetVisible() => MSearch.GetPlayer()?.Visible = false;

    private static void SetPseudoDie()
    {
        if (PlayerCanPseudoDie) MCSession.PlayerIsPseudoDead = true;
    }


    private static void Resurrection(On.Celeste.Player.orig_Update orig, Player self)
    {
        if (MCSession.CancelDeathTriggerTeleportingPlayer
            || (MCSession.PlayerIsPseudoDead && GetJesusDash()?.ReadyCount > 0 && (Input.DashPressed || Input.CrouchDashPressed)))
        {
            Level level = self.SceneAs<Level>();
            PlayerDeadBody? playerDeadBody = level.GetEntity<PlayerDeadBody>(true);
            JesusRefill lastJesusRefill = MCSession.JesusRefillStack.Peek();
            level.Wipe?.Cancel();

            if (MCSession.CancelDeathTriggerTeleportingPlayer)
            {
                if (level.Session.RespawnPoint is { }) self.Position = level.Session.RespawnPoint.Value;
            }
            else
            {
                if (lastJesusRefill is { TeleportToRefill: true })
                {
                    self.Position = lastJesusRefill.Center + new Vector2(0, (int)(self.Height / 2));
                }
                else
                {
                    Vector2 fallback = level.Session.RespawnPoint ?? Vector2.Zero;
                    self.Position = playerDeadBody?.Position.Round() ?? fallback;
                }
            }

            playerDeadBody?.hair.Entity = self;
            playerDeadBody?.sprite.Entity = self;
            playerDeadBody?.light.Entity = self;
            playerDeadBody?.RemoveSelf();
            if (PseudoDeadAffectRetries) level.RetryPlayerCorpse = null;

            self.Dead = false;
            self.Depth = 0;
            self.Speed = lastJesusRefill.StoredSpeed;
            self.dashCooldownTimer = 0;
            self.StateMachine.Locked = false;
            self.StateMachine.State = 0;
            self.Collidable = true;
            self.Visible = true;
            self.Scene = Engine.Scene;
            self.UseRefill(false);

            self.Add(new Coroutine(FuckingBullshit(level, self)));
            if (lastJesusRefill.oneUse) lastJesusRefill.RemoveSelf();
        }

        orig(self);
    }

    private static IEnumerator FuckingBullshit(Level level, Player player)
    {
        bool temp = MCSession.CancelDeathTriggerTeleportingPlayer;
        MCSession.CancelDeathTriggerTeleportingPlayer = false;

        yield return null;
        level.Wipe?.Cancel();
        player.Sprite.Scale.X = 1;

        MCSession.PlayerIsPseudoDead = false;
        if (!temp) MCSession.JesusRefillStack.Pop();
    }

    private static void EvenOnRetry(ILContext il)
    {
        ILCursor cursor = new(il);


        /*
        IL_0380: ldarg.0
        IL_0381: call instance void Monocle.Scene::Update()
        IL_0386: br IL_0434
        */

        cursor.TryGotoNextBestFit(MoveTypes.BeforeMatchAfterLabel,
            static instr => instr.MatchLdarg0(),
            static instr => instr.MatchCall<Scene>("Update"),
            instr => instr.MatchBr(out _)
        ).ThrowOnFailure(il);

        ILLabel goBack = cursor.DefineLabel();
        cursor.MarkLabel(goBack);


        /*
        IL_038b: ldarg.0
        IL_038c: ldfld class Celeste.PlayerDeadBody Celeste.Level::RetryPlayerCorpse
        IL_0391: callvirt instance void Monocle.Entity::Update()
        */

        cursor.TryGotoNextBestFit(MoveTypes.BeforeMatchAfterLabel,
            static instr => instr.MatchLdarg0(),
            static instr => instr.MatchLdfld<Level>("RetryPlayerCorpse"),
            instr => instr.MatchCallvirt<Entity>("Update")
        ).ThrowOnFailure(il);

        cursor.EmitCall(
            typeof(PseudoDeathLogic).GetProperty(nameof(PseudoDeadAffectRetries), BindingFlags.NonPublic | BindingFlags.Static)!
                .GetGetMethod(true)!);
        cursor.EmitBrtrue(goBack);
    }

    private static void PanicReset(On.Celeste.Level.orig_Reload orig, Level self)
    {
        if (MCSession.JesusRefillStack.TryPeek(out JesusRefill? refill) && refill.SkipEverestEventOnDie)
        {
            typeof(Everest.Events.Player).GetMethod("Die", BindingFlags.NonPublic | BindingFlags.Static)?.Invoke(null, [self.GetPlayer()]);
        }
        MCSession.CancelDeathTriggerTeleportingPlayer = false;
        CustomRefill.ResetAllRefills();
        self.GetPlayer()?.RemoveSelf();

        orig(self);
    }

    private static void ModifyDashSpeed(ILContext il)
    {
        ILCursor cursor = new(il);


        /*
        IL_00c5: ldloc.1
        IL_00c6: ldflda valuetype [FNA]Microsoft.Xna.Framework.Vector2 Celeste.Player::beforeDashSpeed
        IL_00cb: ldfld float32 [FNA]Microsoft.Xna.Framework.Vector2::X
        IL_00d0: call int32 [mscorlib]System.Math::Sign(float32)
        IL_00d5: ldloc.3
        */

        cursor.TryGotoNextBestFit(MoveTypes.BeforeMatchAfterLabel,
            static instr => instr.MatchLdloc1(),
            static instr => instr.MatchLdflda<Player>("beforeDashSpeed"),
            static instr => instr.MatchLdfld<Vector2>("X"),
            static instr => instr.MatchCall(typeof(Math), "Sign"),
            static instr => instr.MatchLdloc3()
        ).ThrowOnFailure(il);

        ILLabel redirectable = cursor.DefineLabel();

        cursor.EmitDelegate(ShouldRedirect);
        cursor.EmitBrtrue(redirectable);


        /*
        IL_0107: ldfld float32 [FNA]Microsoft.Xna.Framework.Vector2::X
        IL_010c: stfld float32 [FNA]Microsoft.Xna.Framework.Vector2::X
        IL_0111: ldloc.1
        IL_0112: ldloc.3
        IL_0113: stfld valuetype [FNA]Microsoft.Xna.Framework.Vector2 Celeste.Player::Speed
        */

        cursor.TryGotoNextBestFit(MoveTypes.AfterMatch,
            static instr => instr.MatchLdfld<Vector2>("X"),
            static instr => instr.MatchStfld<Vector2>("X"),
            static instr => instr.MatchLdloc1(),
            static instr => instr.MatchLdloc3(),
            static instr => instr.MatchStfld<Player>("Speed")
        ).ThrowOnFailure(il);

        cursor.MarkLabel(redirectable);
        cursor.EmitLdloc3();
        cursor.EmitDelegate(Redirect);
    }

    private static bool ShouldRedirect() => MCSession.PlayerIsPseudoDead && GetJesusDash()?.ReadyCount > 0;

    private static void Redirect(Vector2 speed)
    {
        if (!ShouldRedirect()) return;
        Player player = MSearch.GetPlayer()!;
        JesusRefill lastJesusRefill = MCSession.JesusRefillStack.Peek();

        if (lastJesusRefill is not { StoreSpeed: true })
        {
            player.Speed = speed.SafeNormalize(240f);
            return;
        }

        if (lastJesusRefill is { Redirectable: true })
        {
            if (Math.Abs(player.beforeDashSpeed.X) > Math.Abs(speed.X))
            {
                speed.X = Math.Abs(player.beforeDashSpeed.X) * Math.Sign(speed.X);
            }
            player.Speed = speed.SafeNormalize(Math.Max(240f, lastJesusRefill.StoredSpeed.Length()));
        }
        else
        {
            if (Math.Sign(player.beforeDashSpeed.X) == Math.Sign(speed.X) && Math.Abs(player.beforeDashSpeed.X) > Math.Abs(speed.X))
            {
                speed.X = player.beforeDashSpeed.X;
            }
            player.Speed = speed;
        }
    }
}