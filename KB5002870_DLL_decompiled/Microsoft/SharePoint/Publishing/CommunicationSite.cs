using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Publishing.ReliabilityMonitoring;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(Name = "CommunicationSite", ServerTypeId = "{9A1B7768-601D-4BA0-915A-9841FB4D4A91}", PutUpdateMethodClientName = "Create", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CommunicationSite
{
	[ClientCallable(IsBeta = true)]
	public CommunicationSite()
	{
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal CommunicationSiteCreationResponse Create(CommunicationSiteCreationRequest request)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CommunicationSite.Create", TaggingUtilities.ReserveTag(21549389u), TaggingUtilities.ReserveTag(21549390u), TaggingUtilities.ReserveTag(21549391u), (SPLogType)0);
		SPSite site = null;
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnforceSSSCSettingsOnSiteManager) && SPFarm.IsSPO && !SPTenantAdmin.IsCurrentUserTenantAdministrator() && SPContext.Current != null)
		{
			bool flag = true;
			bool flag2 = true;
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(SPContext.Current.Site.SiteSubscription, true);
			string text = default(string);
			if (settings.TryGetProperty("SSCShow", ref text) && text != null && bool.TryParse(text, out var result))
			{
				flag = result;
			}
			if (settings.TryGetProperty("GroupCreationNewUX", ref text) && text != null && bool.TryParse(text, out result))
			{
				flag2 = result;
			}
			if (!flag || !flag2)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25028354u), "Modern site creation is not allowed.");
				throw new SPException(SPUtility.GetLocalizedString("$Resources:spscore,Modern_Sites_Disallowed", "core", checked((uint)CultureInfo.CurrentUICulture.LCID)));
			}
		}
		try
		{
			CommonUtilities.ConfirmNotNullOrEmptyString(request.Title, "title");
			CommonUtilities.ConfirmNotNullOrEmptyString(request.Url, "url");
			SiteSyncProvisioningState siteSyncProvisioningState = SiteSyncProvisioningState.NoWorkItemFound;
			SitePagePublishingProvisioningManager sitePagePublishingProvisioningManager = new SitePagePublishingProvisioningManager(request);
			siteSyncProvisioningState = sitePagePublishingProvisioningManager.SynchronouslyCreateSite(out site);
			CommunicationSiteCreationResponse result2 = ConvertProvStateToSiteCreationResponse(siteSyncProvisioningState, site);
			switch (siteSyncProvisioningState)
			{
			case SiteSyncProvisioningState.Created:
				sPReliabilityMonitor.Success();
				break;
			case SiteSyncProvisioningState.RetryableException:
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21549392u), "RetryableException");
				break;
			case SiteSyncProvisioningState.NonRetryableException:
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21549393u), "NonRetryableException");
				break;
			case SiteSyncProvisioningState.Creating:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21549394u), "Already started site provisioning");
				break;
			case SiteSyncProvisioningState.NoDatabaseAvailable:
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21549395u), "NoDatabaseAvailable");
				break;
			case SiteSyncProvisioningState.NoSiteMaster:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21549396u), "No site master, so this won't be synchronously provisioned");
				break;
			case SiteSyncProvisioningState.ThresholdReached:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21549397u), "Another site is already synchronously provisioning on this machine");
				break;
			case SiteSyncProvisioningState.NoWorkItemFound:
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21549398u), "NoWorkItemFound");
				break;
			case SiteSyncProvisioningState.NamingConflict:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21549399u), "NamingConflict");
				break;
			default:
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21549400u), "Error while provisioning synchronously: Unknown SiteSyncProvisioningState");
				break;
			}
			return result2;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21549401u), ex);
			throw;
		}
		finally
		{
			if (site != null)
			{
				site.Dispose();
			}
		}
	}

	[ClientCallableMethod(OperationType = OperationType.Read, Name = "Status")]
	internal CommunicationSiteCreationResponse GetSiteStatus(string url)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		CodeToRunElevated val = null;
		CommonUtilities.ConfirmNotNullOrEmptyString(url, "url");
		SPSite existingSite = null;
		SiteSyncProvisioningState state = SiteSyncProvisioningState.NonRetryableException;
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					SitePagePublishingProvisioningManager sitePagePublishingProvisioningManager = new SitePagePublishingProvisioningManager(url);
					state = sitePagePublishingProvisioningManager.PollSiteState(out existingSite);
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
			return ConvertProvStateToSiteCreationResponse(state, existingSite);
		}
		finally
		{
			if (existingSite != null)
			{
				existingSite.Dispose();
			}
		}
	}

	private static CommunicationSiteCreationResponse ConvertProvStateToSiteCreationResponse(SiteSyncProvisioningState provState, SPSite existingSite)
	{
		string siteUrl = string.Empty;
		SiteStatus siteStatus;
		switch (provState)
		{
		case SiteSyncProvisioningState.Created:
			siteStatus = SiteStatus.Ready;
			break;
		case SiteSyncProvisioningState.Creating:
		case SiteSyncProvisioningState.ThresholdReached:
		case SiteSyncProvisioningState.NoSiteMaster:
			siteStatus = SiteStatus.Provisioning;
			break;
		case SiteSyncProvisioningState.NoWorkItemFound:
			siteStatus = SiteStatus.NotFound;
			break;
		default:
			siteStatus = SiteStatus.Error;
			break;
		}
		if (existingSite != null)
		{
			siteUrl = existingSite.Url;
		}
		CommunicationSiteCreationResponse communicationSiteCreationResponse = new CommunicationSiteCreationResponse();
		communicationSiteCreationResponse.SiteUrl = siteUrl;
		communicationSiteCreationResponse.SiteStatus = siteStatus;
		return communicationSiteCreationResponse;
	}
}
