using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Portal.GlobalEnums;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal;

[ClientCallableType(ServerTypeId = "{3D378295-417C-4C66-AB00-ACE83A15E782}", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSiteManager
{
	private static readonly Guid checkModernSiteCreationSetting = new Guid("9069237F-BE11-4F6B-833A-7A43A9BDDE22");

	private static readonly Guid SPSiteManagerTemplateRestriction = new Guid("69B09FBA-9101-40A9-A341-5FE6F822EA8F");

	[ClientCallableMethod(RequiredRight = ResourceRight.None)]
	public SPSiteManager()
	{
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	public SPSiteCreationResponse Create(SPSiteCreationRequest request)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSite.Create", TaggingUtilities.ReserveTag(34100063u), TaggingUtilities.ReserveTag(34100064u), TaggingUtilities.ReserveTag(34100065u), SPComponentId.STS, SPFeatureId.STS_SPSite, SPOperationId.STS_SPSite_Create, (SPLogType)0);
		SPSite site = null;
		try
		{
			if (string.IsNullOrEmpty(request.Title))
			{
				throw new ArgumentNullException("title");
			}
			if (string.IsNullOrEmpty(request.Url))
			{
				throw new ArgumentNullException("url");
			}
			EnsureAllowedTemplate(request.WebTemplate);
			SiteSyncProvisioningState siteSyncProvisioningState = SiteSyncProvisioningState.NoWorkItemFound;
			SPSiteProvisioningManager sPSiteProvisioningManager = new SPSiteProvisioningManager(request);
			siteSyncProvisioningState = sPSiteProvisioningManager.SynchronouslyCreateSite(out site);
			SPSiteCreationResponse result = ConvertProvStateToSiteCreationResponse(siteSyncProvisioningState, site);
			switch (siteSyncProvisioningState)
			{
			case SiteSyncProvisioningState.Created:
				sPReliabilityMonitor.Success();
				break;
			case SiteSyncProvisioningState.RetryableException:
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(34100066u), "RetryableException");
				break;
			case SiteSyncProvisioningState.NonRetryableException:
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(34100067u), "NonRetryableException");
				break;
			case SiteSyncProvisioningState.Creating:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(34100096u), "Already started site provisioning");
				break;
			case SiteSyncProvisioningState.NoDatabaseAvailable:
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(34100097u), "NoDatabaseAvailable");
				break;
			case SiteSyncProvisioningState.NoSiteMaster:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(34100098u), "No site master, so this won't be synchronously provisioned");
				break;
			case SiteSyncProvisioningState.ThresholdReached:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(34100099u), "Another site is already synchronously provisioning on this machine");
				break;
			case SiteSyncProvisioningState.NoWorkItemFound:
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(34100100u), "NoWorkItemFound");
				break;
			case SiteSyncProvisioningState.NamingConflict:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(34100101u), "NamingConflict");
				break;
			default:
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(34100102u), "Error while provisioning synchronously: Unknown SiteSyncProvisioningState");
				break;
			}
			return result;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(34100103u), ex);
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
	public SPSiteCreationResponse GetSiteStatus(string url)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		CodeToRunElevated val = null;
		if (string.IsNullOrEmpty(url))
		{
			throw new ArgumentNullException("url");
		}
		SPSite existingSite = null;
		SiteSyncProvisioningState state = SiteSyncProvisioningState.NonRetryableException;
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					SPSiteProvisioningManager sPSiteProvisioningManager = new SPSiteProvisioningManager(url);
					state = sPSiteProvisioningManager.PollSiteState(out existingSite);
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

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	public void Delete(Guid siteId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SPSite val = new SPSite(siteId);
		try
		{
			if (val.GroupId != Guid.Empty)
			{
				ULS.SendTraceTag(36234568u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Monitorable, "Cannot delete a site with an attached AD group");
				throw new ArgumentException("siteId", SPUtility.GetLocalizedString("$Resources:spscore,GroupSite_Deletion_Disallowed;", (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID)));
			}
			EnsureAllowedTemplate(val.RootWeb.WebTemplate + "#" + val.RootWeb.Configuration);
			val.Delete(false, true);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void EnsureAllowedTemplate(string siteTemplate)
	{
		bool flag = !string.Equals(siteTemplate, "SITEPAGEPUBLISHING#0", StringComparison.OrdinalIgnoreCase) && !string.Equals(siteTemplate, "STS#3", StringComparison.OrdinalIgnoreCase);
		if (flag && SPKillSwitch.IsActivated(SPSiteManagerTemplateRestriction, "04/10/2018", "SPSiteManagerTemplateRestriction"))
		{
			flag = !string.Equals(siteTemplate, "GROUP#0", StringComparison.OrdinalIgnoreCase);
		}
		if (flag)
		{
			ULS.SendTraceTag(36234569u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Monitorable, "Cannot perform this action on a site with template " + siteTemplate);
			throw new ArgumentException("siteTemplate", SPUtility.GetLocalizedString("$Resources:spscore,Site_Operation_DisallowedTemplate;", (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID)));
		}
	}

	private static SPSiteCreationResponse ConvertProvStateToSiteCreationResponse(SiteSyncProvisioningState provState, SPSite existingSite)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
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
			if (SPContext.Current != null && SPContext.Current.Site != null)
			{
				Uri uri = SPFarm.Local.AlternateUrlCollections.RebaseUriWithAlternateUri(new Uri(existingSite.Url), (SPUrlZone?)SPContext.Current.Site.Zone);
				siteUrl = uri.AbsoluteUri;
			}
			else
			{
				siteUrl = existingSite.Url;
			}
		}
		SPSiteCreationResponse sPSiteCreationResponse = new SPSiteCreationResponse();
		sPSiteCreationResponse.SiteUrl = siteUrl;
		sPSiteCreationResponse.SiteStatus = siteStatus;
		return sPSiteCreationResponse;
	}
}
