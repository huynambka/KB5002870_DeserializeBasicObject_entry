using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Sharing;

internal class SPShareObjectUpdateModule : ISPShareOperationsModule
{
	private static readonly Guid ModifyInviteesListOnFlexibleLinkUpdateKillSwitchId = new Guid("0F21084E-BA08-40F6-8D55-A94E0BE9D5BF");

	public string Name => "SPShareObjectUpdateModule";

	public bool Process(SPSharePipelineWorkingObject pipelineWorkingObject)
	{
		if (pipelineWorkingObject.Share != null)
		{
			if (pipelineWorkingObject.Share.ShareKind == SharingLinkKind.Flexible)
			{
				pipelineWorkingObject.Share.AllowAnonymous = pipelineWorkingObject.Settings.AllowAnonymousAccess;
				pipelineWorkingObject.Share.SharingGroupRoleDefinition = pipelineWorkingObject.Settings.RoleDefinition;
				if (!SPKillSwitch.IsActivated(ModifyInviteesListOnFlexibleLinkUpdateKillSwitchId, "3/5/2018", "Sharing_ModifyInviteesListOnFlexibleLinkUpdate"))
				{
					if (pipelineWorkingObject.Settings.Invitees != null)
					{
						pipelineWorkingObject.Share.AddInviteesToList(pipelineWorkingObject.Settings.Invitees);
					}
					if (pipelineWorkingObject.Settings.InviteesToRemove != null)
					{
						pipelineWorkingObject.Share.RemoveInviteesFromListAndSharingGroupMemberships(pipelineWorkingObject.SystemWeb, pipelineWorkingObject.Settings.InviteesToRemove, out pipelineWorkingObject.InviteesRemoved, out pipelineWorkingObject.UsersRemovedFromGroup);
					}
				}
			}
			if (pipelineWorkingObject.Settings.UpdatePassword)
			{
				pipelineWorkingObject.Share.SetPassword(pipelineWorkingObject.Settings.Password, pipelineWorkingObject.SystemWeb);
			}
			pipelineWorkingObject.Share.ExpirationDateTime = pipelineWorkingObject.Settings.ExpirationDateTime;
			pipelineWorkingObject.Share.NoACLPropagation = pipelineWorkingObject.Settings.PreventACLPropagation;
			return pipelineWorkingObject.Share.Update(pipelineWorkingObject.SystemWeb);
		}
		return false;
	}

	public bool RollBack(SPSharePipelineWorkingObject pipelineWorkingObject)
	{
		ULS.SendTraceTag(19522975u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Rollback of share update is not possible.");
		return true;
	}
}
