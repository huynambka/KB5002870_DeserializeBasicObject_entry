using System;
using System.Collections.Generic;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices.SitesApi;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "sharePoint", RequiredRight = ResourceRight.None, ServerTypeId = "D59EE411-ECD2-4628-B657-B7036E8125A5", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class SharePoint
{
	internal static readonly Guid VroomXGeoKillSwitch_SharePoint = Guid.Parse("6C91A85C-91F3-4FC7-AE13-5C3FE0E1E847");

	[ClientCallable(Name = "site", RequiredRight = ResourceRight.None)]
	public Site Site
	{
		get
		{
			using (SPObjectFactory.Instance.GetAzureTelemetryMonitoredScope("SharePoint.Site"))
			{
				if (!FeatureHelper.Instance.IsKilled(VroomXGeoKillSwitch_SharePoint, "10/20/2017", "VroomXGeoKillSwitch_SharePoint"))
				{
					FileServiceHelper.ValidateCurrentSiteWebForPermissionsAndXGeo();
				}
				return new Site(useLegacyBetaBehavior: true, SPObjectFactory.Instance.CurrentSite, SPObjectFactory.Instance.CurrentWeb);
			}
		}
	}

	[ClientCallable(Name = "sites", RequiredRight = ResourceRight.None)]
	public SiteEntitySet Sites
	{
		get
		{
			using (SPObjectFactory.Instance.GetAzureTelemetryMonitoredScope("SharePoint.Sites"))
			{
				return new SiteEntitySet(useLegacyBetaBehavior: true);
			}
		}
	}

	[ClientCallableMethod(OperationType = OperationType.Read, Name = "getBaseItemByUrl", RequiredRight = ResourceRight.None)]
	public BaseItem GetBaseItemByUrl(string url)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.GetBaseItemByUrlMonitoringData.APIName, TaggingUtilities.ReserveTag(19695104u), TaggingUtilities.ReserveTag(19695105u), TaggingUtilities.ReserveTag(19695106u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			if (string.IsNullOrEmpty(url))
			{
				throw new BadArgumentFileServiceException(MonitoringDataProvider.GetBaseItemByUrlMonitoringData, exposeMessageToClient: true, isExpected: true, null, "Url not provided");
			}
			if (!url.StartsWith("http", StringComparison.OrdinalIgnoreCase))
			{
				url = SPUrlUtility.CombineUrl(SPObjectFactory.Instance.CurrentWeb.Url, url);
			}
			using ISPSiteWrapper iSPSiteWrapper = SPObjectFactory.Instance.GetSite(url);
			using ISPWebWrapper iSPWebWrapper = iSPSiteWrapper.GetWeb();
			Site site = new Site(useLegacyBetaBehavior: true, iSPSiteWrapper, iSPWebWrapper);
			ISPListWrapper list = iSPWebWrapper.GetList(url);
			ISPListItemWrapper listItem = iSPWebWrapper.GetListItem(url);
			if (list != null)
			{
				List list2 = new List(site, list);
				if (listItem != null)
				{
					ListItem result = new ListItem(list2, listItem);
					((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
					return result;
				}
				((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
				return list2;
			}
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			return site;
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.GetBaseItemByUrlMonitoringData, e, val);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
