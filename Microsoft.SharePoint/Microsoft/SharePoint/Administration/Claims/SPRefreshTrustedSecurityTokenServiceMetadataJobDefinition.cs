using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B63 RID: 7011
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPRefreshTrustedSecurityTokenServiceMetadataJobDefinition : SPFirstAvailableServiceJobDefinition
	{
		// Token: 0x060116EF RID: 71407 RVA: 0x006C832D File Offset: 0x006C652D
		public SPRefreshTrustedSecurityTokenServiceMetadataJobDefinition()
		{
		}

		// Token: 0x060116F0 RID: 71408 RVA: 0x006C8335 File Offset: 0x006C6535
		public SPRefreshTrustedSecurityTokenServiceMetadataJobDefinition(SPService service)
			: base("RefreshMetadataFeed", service)
		{
		}

		// Token: 0x17005534 RID: 21812
		// (get) Token: 0x060116F1 RID: 71409 RVA: 0x006C8343 File Offset: 0x006C6543
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("RefreshMetadataFeedJobDisplayName", new object[0]);
			}
		}

		// Token: 0x060116F2 RID: 71410 RVA: 0x006C8358 File Offset: 0x006C6558
		public override void Execute(SPJobState jobState)
		{
			SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
			this.RefreshProvidersCollection<SPTrustedAccessProvider>(localOrThrow.TrustedAccessProviders);
			this.RefreshProvidersCollection<SPTrustedLoginProvider>(localOrThrow.TrustedLoginProviders);
			this.RefreshProvidersCollection<SPTrustedSecurityTokenService>(localOrThrow.TrustedSecurityTokenServices);
		}

		// Token: 0x060116F3 RID: 71411 RVA: 0x006C8390 File Offset: 0x006C6590
		private void RefreshProvidersCollection<T>(SPTrustedProviderCollection<T> providersCollection) where T : SPTrustedProviderBase
		{
			foreach (T t in providersCollection)
			{
				if (t.IsAutomaticallyUpdated)
				{
					ULS.SendTraceTag(20510277U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Refresh Job: Refreshing provider:'{0}' from metadata endpoint:'{1}'.", new object[]
					{
						t.Name,
						t.MetadataEndPoint.AbsoluteUri
					});
					t.UpdateFromMetadataFeed(false);
					t.Update();
				}
			}
		}

		// Token: 0x060116F4 RID: 71412 RVA: 0x006C8440 File Offset: 0x006C6640
		internal static void EnsureJob()
		{
			SPRefreshTrustedSecurityTokenServiceMetadataJobDefinition sprefreshTrustedSecurityTokenServiceMetadataJobDefinition = SPFarm.LocalOrThrow.TimerService.JobDefinitions.GetValue(typeof(SPRefreshTrustedSecurityTokenServiceMetadataJobDefinition), "RefreshMetadataFeed") as SPRefreshTrustedSecurityTokenServiceMetadataJobDefinition;
			if (null == sprefreshTrustedSecurityTokenServiceMetadataJobDefinition)
			{
				new SPRefreshTrustedSecurityTokenServiceMetadataJobDefinition(SPFarm.LocalOrThrow.TimerService)
				{
					Schedule = new SPDailySchedule()
				}.Update();
			}
		}

		// Token: 0x060116F5 RID: 71413 RVA: 0x006C84A0 File Offset: 0x006C66A0
		protected override void Validate()
		{
			if (!SPKillSwitch.IsActivated(SPRefreshTrustedSecurityTokenServiceMetadataJobDefinition.MetadataTimerJobProtectKillSwitch, "12/08/2016", "SPIN_Auth_ProtectMetadataTimerJob"))
			{
				if (base.IsDisabled && base.WasCreated)
				{
					ULS.SendTraceTag(20992539U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Blocking RefreshMetadataFeed Timer job from disablement.");
				}
				base.Validate();
				ULS.SendTraceTag(20992540U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "RefreshMetadataFeed TimerJob Successfully Validated.");
			}
		}

		// Token: 0x0400B79B RID: 47003
		private const string DefaultName = "RefreshMetadataFeed";

		// Token: 0x0400B79C RID: 47004
		private static readonly Guid MetadataTimerJobProtectKillSwitch = new Guid("ee584387-163e-4f16-84fe-f1b770ba96fe");
	}
}
