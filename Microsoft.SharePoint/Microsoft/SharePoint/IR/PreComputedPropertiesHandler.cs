using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration.CrossFarm;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.TrackedItem;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BD4 RID: 7124
	internal class PreComputedPropertiesHandler : BaseHandler
	{
		// Token: 0x06011B45 RID: 72517 RVA: 0x006D86B8 File Offset: 0x006D68B8
		internal PreComputedPropertiesHandler(bool forCheckingUpdate = false)
		{
			this.forCheckingUpdate = forCheckingUpdate;
		}

		// Token: 0x06011B46 RID: 72518 RVA: 0x006D86C8 File Offset: 0x006D68C8
		internal override void HandleRequestImpl(SharedWithContext context, IRReference aIRReference)
		{
			context.SourceItemParentWeb = context.SourceItem.Web;
			context.SourceItemParentSite = context.SourceItemParentWeb.Site;
			if (!SPKillSwitch.IsActivated(ItemReferenceUtil.ImproveSyncJobPerfKillSwitch, "1/3/2018", "Improve the performance of the sync job"))
			{
				if (!this.forCheckingUpdate && context.SourceItemParentSite.RootWeb.WebTemplateId == 21)
				{
					context.SourceItemOwner = context.SourceItemParentSite.GetOwner(true);
				}
			}
			else if (context.SourceItemParentSite.RootWeb.WebTemplateId == 21)
			{
				context.SourceItemOwner = context.SourceItemParentSite.GetOwner(true);
			}
			if (this.forCheckingUpdate)
			{
				return;
			}
			context.SharedToPrincipalsCount = PreComputedPropertiesHandler.GetSharedToPrincipalsCount(context);
			switch (context.SharedWithEntryPointType)
			{
			case SharedWithEntryPointType.Direct:
			case SharedWithEntryPointType.PreRedeem:
			case SharedWithEntryPointType.Redeem:
				context.SharedToUserObjectType = UserObjectTypeEnum.LoginName;
				PreComputedPropertiesHandler.ClassifyShareWithUserObjectList(context, UserObjectTypeEnum.LoginName);
				return;
			case SharedWithEntryPointType.External:
				context.SharedToUserObjectType = UserObjectTypeEnum.Email;
				PreComputedPropertiesHandler.ClassifyShareWithUserObjectList(context, UserObjectTypeEnum.Email);
				return;
			default:
				return;
			}
		}

		// Token: 0x06011B47 RID: 72519 RVA: 0x006D87B4 File Offset: 0x006D69B4
		private static int GetSharedToPrincipalsCount(SharedWithContext context)
		{
			int num = 0;
			if (context.SharedToPrincipals != null)
			{
				num = context.SharedToPrincipals.Count;
			}
			return num;
		}

		// Token: 0x06011B48 RID: 72520 RVA: 0x006D87D8 File Offset: 0x006D69D8
		internal static void ClassifyShareWithUserObjectList(SharedWithContext context, UserObjectTypeEnum UserObjectType)
		{
			List<SPPrincipal> sharedToPrincipals = context.SharedToPrincipals;
			if (sharedToPrincipals == null || sharedToPrincipals.Count == 0)
			{
				return;
			}
			context.SharedToUserObjectsAsLogin = new List<string>();
			context.SharedToUserObjectsAsEmail = new List<string>();
			foreach (SPPrincipal spprincipal in sharedToPrincipals)
			{
				SPUser spuser = spprincipal as SPUser;
				if (spuser == null)
				{
					ULS.SendTraceTag(23942597U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "The principal '{0}' is not a SPUser object and no need to send the shared with information.", new object[] { spprincipal.LoginName });
				}
				else if (spuser.PrincipalType != SPPrincipalType.User)
				{
					ULS.SendTraceTag(23942598U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "The principal '{0}' [Type: {1}] is not a user. No need to send shared with information.", new object[] { spprincipal.LoginName, spprincipal.PrincipalType });
				}
				else if (spuser.IsShareByLinkGuestUser)
				{
					ULS.SendTraceTag(23942599U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "The principal '{0}' is a guest user. We don't support guest user yet.", new object[] { spprincipal.LoginName });
				}
				else if (spuser.ID == 1073741823)
				{
					ULS.SendTraceTag(24160032U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "The principal '{0}' is a system account. We don't support it.", new object[] { spprincipal.LoginName });
				}
				else if (UserObjectType == UserObjectTypeEnum.LoginName && !spuser.IsShareByEmailGuestUser)
				{
					context.SharedToUserObjectsAsLogin.Add(spuser.LoginName);
				}
				else
				{
					context.SharedToUserObjectsAsEmail.Add(spuser.Email);
				}
			}
		}

		// Token: 0x0400B9DE RID: 47582
		private bool forCheckingUpdate;
	}
}
