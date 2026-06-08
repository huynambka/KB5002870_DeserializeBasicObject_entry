using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B1C RID: 6940
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public abstract class SPClaimHierarchyProviderFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x17005455 RID: 21589
		// (get) Token: 0x0601140F RID: 70671
		public abstract string ClaimHierarchyProviderAssembly { get; }

		// Token: 0x17005456 RID: 21590
		// (get) Token: 0x06011410 RID: 70672
		public abstract string ClaimHierarchyProviderType { get; }

		// Token: 0x17005457 RID: 21591
		// (get) Token: 0x06011411 RID: 70673
		public abstract string ClaimHierarchyProviderDisplayName { get; }

		// Token: 0x06011412 RID: 70674 RVA: 0x006B22F0 File Offset: 0x006B04F0
		public override void FeatureInstalled(SPFeatureReceiverProperties properties)
		{
		}

		// Token: 0x06011413 RID: 70675 RVA: 0x006B22F2 File Offset: 0x006B04F2
		public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
		{
		}

		// Token: 0x06011414 RID: 70676 RVA: 0x006B22F4 File Offset: 0x006B04F4
		public override void FeatureActivated(SPFeatureReceiverProperties properties)
		{
			ULS.SendTraceTag(1701148465U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Registering Claim Hierarchy Provider '{0}'", new object[] { this.ClaimHierarchyProviderDisplayName });
			try
			{
				SPClaimProviderManager local = SPClaimProviderManager.Local;
				local.UpdateClaimHierarchyProviderInfo(this.ClaimHierarchyProviderAssembly, this.ClaimHierarchyProviderType);
				local.Update();
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(1701148466U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Error registering Claim Hierarchy Provider '{0}', exception {1}.", new object[] { this.ClaimHierarchyProviderDisplayName, ex });
				throw;
			}
			ULS.SendTraceTag(1701148467U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Done registering Claim Hierarchy Provider '{0}'", new object[] { this.ClaimHierarchyProviderDisplayName });
		}

		// Token: 0x06011415 RID: 70677 RVA: 0x006B23B0 File Offset: 0x006B05B0
		public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
		{
			ULS.SendTraceTag(1701148468U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Clearing Claim Hierarchy Provider '{0}'", new object[] { this.ClaimHierarchyProviderDisplayName });
			try
			{
				SPClaimProviderManager local = SPClaimProviderManager.Local;
				local.ResetClaimHierarchyProvider();
				local.Update();
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(1701148469U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Error clearing Claim Hierarchy Provider '{0}', exception {1}.", new object[] { this.ClaimHierarchyProviderDisplayName, ex });
			}
			ULS.SendTraceTag(1701148470U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Done clearing Claim Hierarchy Provider '{0}'", new object[] { this.ClaimHierarchyProviderDisplayName });
		}
	}
}
