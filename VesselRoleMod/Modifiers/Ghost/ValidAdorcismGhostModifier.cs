using MiraAPI.Translation;
using MiraAPI.Utilities;
using Reactor.Utilities;
using TownOfUs.Utilities;
using TownOfUs.Utilities.ControlSystem;
using UnityEngine;
using VesselRoleMod.Assets;

namespace VesselRoleMod.Modifiers.Ghost;

public sealed class ValidAdorcismGhostModifier(PlayerControl vessel) : OpenAdorcismModifier, IVesselSeekingModifier
{
	public override string ModifierName => "ValidAdorcismGhost";
	public override bool Unique => false;
	public PlayerControl Ghost => Player;
	public override PlayerControl Vessel => vessel;

	private LobbyNotificationMessage? notification;

	public override void OnActivate()
	{
		base.OnActivate();

		Coroutines.Start(MiscUtils.CoFlash(VesselRoleModColors.Vessel));
	}

	public void CreateNotification()
	{
		if (Vessel == null || Player == null || !Player.AmOwner)
		{
			return;
		}

		if (notification == null)
		{
			var notificationText = MiraLocaleManager.Get("VesselRoleVesselIsDeciding");
			notification = Helpers.CreateAndShowNotification(
				$"<b>{VesselRoleModColors.Vessel.ToTextColor()}{notificationText.Replace("<player>", Vessel.Data.PlayerName)}</color></b>",
				Color.white, new Vector3(0f, 2f, -20f), spr: VesselRoleIcons.Vessel.LoadAsset());
			notification?.AdjustNotification();
		}
	}

	public void ClearNotifications()
	{
		ControlledFeedbackUtilities.ClearNotification(ref notification);
	}
}
