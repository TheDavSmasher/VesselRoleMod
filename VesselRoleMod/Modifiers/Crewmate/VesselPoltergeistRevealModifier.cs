using MiraAPI.Modifiers;
using MiraAPI.Utilities;
using TownOfUs.Modifiers;
using TownOfUs.Modules;
using TownOfUs.Patches;
using TownOfUs.Utilities;

namespace VesselRoleMod.Modifiers.Crewmate
{
	public sealed class VesselPoltergeistRevealModifier(PlayerControl ghost, PlayerControl vessel) : BaseRevealModifier
	{
		public override string ModifierName => "Vessel - Ghost Role Reveal";
		public override bool HideOnUi => true;

		public override void OnActivate()
		{
			base.OnActivate();

			RoleBehaviour ghostRole = ghost.GetRoleWhenAlive();

			// Only given on vessel client to ghost player
			if (Player == ghost)
			{
				if (!vessel.AmOwner)
				{
					Player.RemoveModifier(this);
					return;
				}

				SetNewInfo(true, null, null, ghostRole);
			}
			// Given to vessel globally, only visible to self and dead players
			else if (Player == vessel)
			{
				string roleName = MiscUtils.GetToggledRoleTmpIcon(ghostRole, HudManagerPatches.IconOnRoleName) + ghostRole.GetRoleName();
				SetNewInfo(false, null, $" ({ghostRole.TeamColor.ToTextColor()}{roleName}</color>)");
			}
		}

		public override void Update()
		{
			base.Update();

			if (Player == vessel)
			{
				Visible = vessel.AmOwner || PlayerControl.LocalPlayer.HasDied();
			}
		}
	}
}
