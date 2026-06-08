using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B37 RID: 6967
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public abstract class SPClaimProviderFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x1700548E RID: 21646
		// (get) Token: 0x060114F9 RID: 70905
		public abstract string ClaimProviderAssembly { get; }

		// Token: 0x1700548F RID: 21647
		// (get) Token: 0x060114FA RID: 70906
		public abstract string ClaimProviderType { get; }

		// Token: 0x17005490 RID: 21648
		// (get) Token: 0x060114FB RID: 70907
		public abstract string ClaimProviderDisplayName { get; }

		// Token: 0x17005491 RID: 21649
		// (get) Token: 0x060114FC RID: 70908
		public abstract string ClaimProviderDescription { get; }

		// Token: 0x17005492 RID: 21650
		// (get) Token: 0x060114FD RID: 70909 RVA: 0x006BB811 File Offset: 0x006B9A11
		public virtual bool ClaimProviderEnabled
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17005493 RID: 21651
		// (get) Token: 0x060114FE RID: 70910 RVA: 0x006BB814 File Offset: 0x006B9A14
		public virtual bool ClaimProviderUsedByDefault
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060114FF RID: 70911 RVA: 0x006BB817 File Offset: 0x006B9A17
		public override void FeatureInstalled(SPFeatureReceiverProperties properties)
		{
		}

		// Token: 0x06011500 RID: 70912 RVA: 0x006BB819 File Offset: 0x006B9A19
		public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
		{
		}

		// Token: 0x06011501 RID: 70913 RVA: 0x006BB81C File Offset: 0x006B9A1C
		public override void FeatureActivated(SPFeatureReceiverProperties properties)
		{
			ULS.SendTraceTag(1647458354U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Registering Claim Provider '{0}'", new object[] { this.ClaimProviderDisplayName });
			SPClaimProviderManager manager = SPClaimProviderFeatureReceiver.GetManager();
			try
			{
				SPClaimProviderDefinition definition = this.GetDefinition();
				definition.IsEnabled = this.ClaimProviderEnabled;
				definition.IsUsedByDefault = this.ClaimProviderUsedByDefault;
				manager.AddClaimProvider(definition);
				manager.Update();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1647458355U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Error registering Claim Provider '{0}', exception: {1}.", new object[] { this.ClaimProviderDisplayName, ex });
				throw;
			}
			ULS.SendTraceTag(1647458356U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Done registering Claim Provider '{0}'", new object[] { this.ClaimProviderDisplayName });
		}

		// Token: 0x06011502 RID: 70914 RVA: 0x006BB8F0 File Offset: 0x006B9AF0
		public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
		{
			SPClaimProviderDefinition definition = this.GetDefinition();
			definition.IsEnabled = true;
			this.RemoveClaimProvider(definition.ClaimProvider.Name);
		}

		// Token: 0x06011503 RID: 70915 RVA: 0x006BB91C File Offset: 0x006B9B1C
		protected void RemoveClaimProvider(string claimProviderName)
		{
			if (claimProviderName == null)
			{
				throw new ArgumentNullException("claimProviderName");
			}
			if (string.IsNullOrEmpty(claimProviderName))
			{
				throw new ArgumentException("claimProviderName");
			}
			ULS.SendTraceTag(1647458357U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Removing Claim Provider '{0}'", new object[] { claimProviderName });
			SPClaimProviderManager manager = SPClaimProviderFeatureReceiver.GetManager();
			if (manager.DoesClaimProviderExist(claimProviderName))
			{
				manager.DeleteClaimProvider(claimProviderName);
				manager.Update();
			}
			ULS.SendTraceTag(1647458358U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Done removing Claim Provider '{0}'", new object[] { claimProviderName });
		}

		// Token: 0x06011504 RID: 70916 RVA: 0x006BB9AC File Offset: 0x006B9BAC
		private SPClaimProviderDefinition GetDefinition()
		{
			return new SPClaimProviderDefinition(this.ClaimProviderDisplayName, this.ClaimProviderDescription, this.ClaimProviderAssembly, this.ClaimProviderType);
		}

		// Token: 0x06011505 RID: 70917 RVA: 0x006BB9D8 File Offset: 0x006B9BD8
		private static SPClaimProviderManager GetManager()
		{
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			if (null == local)
			{
				ULS.SendTraceTag(1647458360U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimProviderManager not provisioned.");
				throw new InvalidOperationException();
			}
			return local;
		}
	}
}
