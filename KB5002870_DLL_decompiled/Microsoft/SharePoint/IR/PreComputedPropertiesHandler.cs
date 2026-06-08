using System.Collections.Generic;
using Microsoft.SharePoint.Administration.CrossFarm;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.TrackedItem;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IR;

internal class PreComputedPropertiesHandler : BaseHandler
{
	private bool forCheckingUpdate;

	internal PreComputedPropertiesHandler(bool forCheckingUpdate = false)
	{
		this.forCheckingUpdate = forCheckingUpdate;
	}

	internal override void HandleRequestImpl(SharedWithContext context, IRReference aIRReference)
	{
		context.SourceItemParentWeb = context.SourceItem.Web;
		context.SourceItemParentSite = context.SourceItemParentWeb.Site;
		if (!SPKillSwitch.IsActivated(ItemReferenceUtil.ImproveSyncJobPerfKillSwitch, "1/3/2018", "Improve the performance of the sync job"))
		{
			if (!forCheckingUpdate && context.SourceItemParentSite.RootWeb.WebTemplateId == 21)
			{
				context.SourceItemOwner = context.SourceItemParentSite.GetOwner(bNoAdminCheck: true);
			}
		}
		else if (context.SourceItemParentSite.RootWeb.WebTemplateId == 21)
		{
			context.SourceItemOwner = context.SourceItemParentSite.GetOwner(bNoAdminCheck: true);
		}
		if (!forCheckingUpdate)
		{
			context.SharedToPrincipalsCount = GetSharedToPrincipalsCount(context);
			switch (context.SharedWithEntryPointType)
			{
			case SharedWithEntryPointType.Direct:
			case SharedWithEntryPointType.PreRedeem:
			case SharedWithEntryPointType.Redeem:
				context.SharedToUserObjectType = UserObjectTypeEnum.LoginName;
				ClassifyShareWithUserObjectList(context, UserObjectTypeEnum.LoginName);
				break;
			case SharedWithEntryPointType.External:
				context.SharedToUserObjectType = UserObjectTypeEnum.Email;
				ClassifyShareWithUserObjectList(context, UserObjectTypeEnum.Email);
				break;
			}
		}
	}

	private static int GetSharedToPrincipalsCount(SharedWithContext context)
	{
		int result = 0;
		if (context.SharedToPrincipals != null)
		{
			result = context.SharedToPrincipals.Count;
		}
		return result;
	}

	internal static void ClassifyShareWithUserObjectList(SharedWithContext context, UserObjectTypeEnum UserObjectType)
	{
		List<SPPrincipal> sharedToPrincipals = context.SharedToPrincipals;
		if (sharedToPrincipals == null || sharedToPrincipals.Count == 0)
		{
			return;
		}
		context.SharedToUserObjectsAsLogin = new List<string>();
		context.SharedToUserObjectsAsEmail = new List<string>();
		foreach (SPPrincipal item in sharedToPrincipals)
		{
			if (!(item is SPUser sPUser))
			{
				ULS.SendTraceTag(23942597u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "The principal '{0}' is not a SPUser object and no need to send the shared with information.", item.LoginName);
			}
			else if (sPUser.PrincipalType != SPPrincipalType.User)
			{
				ULS.SendTraceTag(23942598u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "The principal '{0}' [Type: {1}] is not a user. No need to send shared with information.", item.LoginName, item.PrincipalType);
			}
			else if (sPUser.IsShareByLinkGuestUser)
			{
				ULS.SendTraceTag(23942599u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "The principal '{0}' is a guest user. We don't support guest user yet.", item.LoginName);
			}
			else if (sPUser.ID == 1073741823)
			{
				ULS.SendTraceTag(24160032u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "The principal '{0}' is a system account. We don't support it.", item.LoginName);
			}
			else if (UserObjectType == UserObjectTypeEnum.LoginName && !sPUser.IsShareByEmailGuestUser)
			{
				context.SharedToUserObjectsAsLogin.Add(sPUser.LoginName);
			}
			else
			{
				context.SharedToUserObjectsAsEmail.Add(sPUser.Email);
			}
		}
	}
}
