using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPRefreshTrustedSecurityTokenServiceMetadataJobDefinition : SPFirstAvailableServiceJobDefinition
{
	private const string DefaultName = "RefreshMetadataFeed";

	private static readonly Guid MetadataTimerJobProtectKillSwitch = new Guid("ee584387-163e-4f16-84fe-f1b770ba96fe");

	public override string DisplayName => SPResource.GetString("RefreshMetadataFeedJobDisplayName");

	public SPRefreshTrustedSecurityTokenServiceMetadataJobDefinition()
	{
	}

	public SPRefreshTrustedSecurityTokenServiceMetadataJobDefinition(SPService service)
		: base("RefreshMetadataFeed", service)
	{
	}

	public override void Execute(SPJobState jobState)
	{
		SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
		RefreshProvidersCollection(localOrThrow.TrustedAccessProviders);
		RefreshProvidersCollection(localOrThrow.TrustedLoginProviders);
		RefreshProvidersCollection(localOrThrow.TrustedSecurityTokenServices);
	}

	private void RefreshProvidersCollection<T>(SPTrustedProviderCollection<T> providersCollection) where T : SPTrustedProviderBase
	{
		foreach (T item in providersCollection)
		{
			T current = item;
			if (current.IsAutomaticallyUpdated)
			{
				ULS.SendTraceTag(20510277u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Refresh Job: Refreshing provider:'{0}' from metadata endpoint:'{1}'.", current.Name, current.MetadataEndPoint.AbsoluteUri);
				current.UpdateFromMetadataFeed();
				current.Update();
			}
		}
	}

	internal static void EnsureJob()
	{
		SPRefreshTrustedSecurityTokenServiceMetadataJobDefinition sPRefreshTrustedSecurityTokenServiceMetadataJobDefinition = SPFarm.LocalOrThrow.TimerService.JobDefinitions.GetValue(typeof(SPRefreshTrustedSecurityTokenServiceMetadataJobDefinition), "RefreshMetadataFeed") as SPRefreshTrustedSecurityTokenServiceMetadataJobDefinition;
		if (null == sPRefreshTrustedSecurityTokenServiceMetadataJobDefinition)
		{
			sPRefreshTrustedSecurityTokenServiceMetadataJobDefinition = new SPRefreshTrustedSecurityTokenServiceMetadataJobDefinition(SPFarm.LocalOrThrow.TimerService);
			sPRefreshTrustedSecurityTokenServiceMetadataJobDefinition.Schedule = new SPDailySchedule();
			sPRefreshTrustedSecurityTokenServiceMetadataJobDefinition.Update();
		}
	}

	protected override void Validate()
	{
		if (!SPKillSwitch.IsActivated(MetadataTimerJobProtectKillSwitch, "12/08/2016", "SPIN_Auth_ProtectMetadataTimerJob"))
		{
			if (base.IsDisabled && base.WasCreated)
			{
				ULS.SendTraceTag(20992539u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Blocking RefreshMetadataFeed Timer job from disablement.");
			}
			base.Validate();
			ULS.SendTraceTag(20992540u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "RefreshMetadataFeed TimerJob Successfully Validated.");
		}
	}
}
