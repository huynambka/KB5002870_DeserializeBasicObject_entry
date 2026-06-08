using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001EA2 RID: 7842
	internal class SPShareObjectUpdateModule : ISPShareOperationsModule
	{
		// Token: 0x17005E17 RID: 24087
		// (get) Token: 0x06013615 RID: 79381 RVA: 0x007724B7 File Offset: 0x007706B7
		public string Name
		{
			get
			{
				return "SPShareObjectUpdateModule";
			}
		}

		// Token: 0x06013616 RID: 79382 RVA: 0x007724C0 File Offset: 0x007706C0
		public bool Process(SPSharePipelineWorkingObject pipelineWorkingObject)
		{
			if (pipelineWorkingObject.Share != null)
			{
				if (pipelineWorkingObject.Share.ShareKind == SharingLinkKind.Flexible)
				{
					pipelineWorkingObject.Share.AllowAnonymous = pipelineWorkingObject.Settings.AllowAnonymousAccess;
					pipelineWorkingObject.Share.SharingGroupRoleDefinition = pipelineWorkingObject.Settings.RoleDefinition;
					if (!SPKillSwitch.IsActivated(SPShareObjectUpdateModule.ModifyInviteesListOnFlexibleLinkUpdateKillSwitchId, "3/5/2018", "Sharing_ModifyInviteesListOnFlexibleLinkUpdate"))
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

		// Token: 0x06013617 RID: 79383 RVA: 0x007725EC File Offset: 0x007707EC
		public bool RollBack(SPSharePipelineWorkingObject pipelineWorkingObject)
		{
			ULS.SendTraceTag(19522975U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Rollback of share update is not possible.");
			return true;
		}

		// Token: 0x0400CA3F RID: 51775
		private static readonly Guid ModifyInviteesListOnFlexibleLinkUpdateKillSwitchId = new Guid("0F21084E-BA08-40F6-8D55-A94E0BE9D5BF");
	}
}
