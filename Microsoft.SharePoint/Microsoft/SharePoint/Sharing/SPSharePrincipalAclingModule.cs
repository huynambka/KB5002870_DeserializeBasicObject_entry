using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001ED7 RID: 7895
	internal class SPSharePrincipalAclingModule : ISPShareOperationsModule
	{
		// Token: 0x06013907 RID: 80135 RVA: 0x00790F60 File Offset: 0x0078F160
		public SPSharePrincipalAclingModule(bool newShare)
		{
			this.shareIsNew = newShare;
		}

		// Token: 0x17005EC3 RID: 24259
		// (get) Token: 0x06013908 RID: 80136 RVA: 0x00790F6F File Offset: 0x0078F16F
		public string Name
		{
			get
			{
				return "SPSharePrincipalAclingModule";
			}
		}

		// Token: 0x06013909 RID: 80137 RVA: 0x00790F78 File Offset: 0x0078F178
		public bool Process(SPSharePipelineWorkingObject pipelineWorkingObject)
		{
			bool flag = false;
			bool allowUnsafeUpdates = pipelineWorkingObject.Share.Web.AllowUnsafeUpdates;
			try
			{
				pipelineWorkingObject.Share.Web.AllowUnsafeUpdates = true;
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
				{
					flag = SPShareByLinkHelper.EnsureSharingPrincipalsSecurableAccess(pipelineWorkingObject.Share.Web, pipelineWorkingObject.Share, this.shareIsNew, pipelineWorkingObject.SystemWeb, pipelineWorkingObject.Settings.PreventACLPropagation);
				}
			}
			finally
			{
				pipelineWorkingObject.Share.Web.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
			ULS.SendTraceTag(22057107U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ACL update for sharing principals was {0}.", new object[] { flag ? "Successful" : "Unsuccessful" });
			return flag;
		}

		// Token: 0x0601390A RID: 80138 RVA: 0x00791054 File Offset: 0x0078F254
		public bool RollBack(SPSharePipelineWorkingObject pipelineWorkingObject)
		{
			return true;
		}

		// Token: 0x0400CC2A RID: 52266
		private readonly bool shareIsNew;
	}
}
