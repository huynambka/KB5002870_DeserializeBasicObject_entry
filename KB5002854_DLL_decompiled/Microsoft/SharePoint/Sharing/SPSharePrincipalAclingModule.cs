using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing;

internal class SPSharePrincipalAclingModule : ISPShareOperationsModule
{
	private readonly bool shareIsNew;

	public string Name => "SPSharePrincipalAclingModule";

	public SPSharePrincipalAclingModule(bool newShare)
	{
		shareIsNew = newShare;
	}

	public bool Process(SPSharePipelineWorkingObject pipelineWorkingObject)
	{
		bool flag = false;
		bool allowUnsafeUpdates = pipelineWorkingObject.Share.Web.AllowUnsafeUpdates;
		try
		{
			pipelineWorkingObject.Share.Web.AllowUnsafeUpdates = true;
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				flag = SPShareByLinkHelper.EnsureSharingPrincipalsSecurableAccess(pipelineWorkingObject.Share.Web, pipelineWorkingObject.Share, shareIsNew, pipelineWorkingObject.SystemWeb, pipelineWorkingObject.Settings.PreventACLPropagation);
			}
		}
		finally
		{
			pipelineWorkingObject.Share.Web.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
		ULS.SendTraceTag(22057107u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ACL update for sharing principals was {0}.", flag ? "Successful" : "Unsuccessful");
		return flag;
	}

	public bool RollBack(SPSharePipelineWorkingObject pipelineWorkingObject)
	{
		return true;
	}
}
