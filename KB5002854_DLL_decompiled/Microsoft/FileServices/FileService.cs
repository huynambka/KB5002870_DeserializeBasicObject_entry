using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.CoreServices;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.SitesApi;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices;

[ClientCallableType(ServerTypeId = "717C02F1-3A48-4FB7-9548-12B8DCB71F71", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
internal sealed class FileService
{
	private static readonly Guid AllowUnauthenticatedKillswitch = Guid.Parse("80D80B39-5F1F-42FD-8800-A2CF06CBF75E");

	private static readonly Guid UseDefinedPolicyMessagesKillSwitch = Guid.Parse("003b83da-9aad-4c29-95ac-8dc34364f52d");

	private static readonly Guid VroomXGeoKillSwitch_FileServiceDrive = Guid.Parse("AD86254B-DE1B-4382-BC93-C94EF362B93A");

	private static readonly CultureInfo EnUsCulture = CultureInfo.GetCultureInfo("en-us");

	[ClientCallable(RequiredRight = ResourceRight.None)]
	internal Drive Drive
	{
		get
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.DriveMonitoringData.APIName, TaggingUtilities.ReserveTag(7647702u), TaggingUtilities.ReserveTag(7647703u), TaggingUtilities.ReserveTag(7647704u), (SPLogType)0, (Dictionary<string, object>)null);
			try
			{
				Drive drive = null;
				if (FileServiceUtility.CheckIfMySiteHostContext())
				{
					try
					{
						drive = new CurrentUserRequestContext().Drive;
					}
					catch (UserNotFoundException innerException)
					{
						throw new BadArgumentFileServiceException(MonitoringDataProvider.DriveMonitoringData, exposeMessageToClient: true, isExpected: true, innerException, "Unable to determine the user associated with the provided token. App-only tokens are not supported for this scenario.");
					}
				}
				else
				{
					if (!FeatureHelper.Instance.IsKilled(VroomXGeoKillSwitch_FileServiceDrive, "10/20/2017", "VroomXGeoKillSwitch_FileServiceDrive"))
					{
						FileServiceHelper.ValidateCurrentSiteWebForPermissionsAndXGeo();
					}
					SPDocumentLibrary val2 = DefaultDocumentLibrary(SPContext.Current.Web);
					SPWeb parentWeb = ((SPList)val2).ParentWeb;
					SPSite site = parentWeb.Site;
					drive = new Drive(site, parentWeb, val2, isDefault: true);
				}
				((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
				return drive;
			}
			catch (Exception e)
			{
				Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.DriveMonitoringData, e, val);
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

	[ClientCallable(RequiredRight = ResourceRight.None)]
	internal DriveEntitySet Drives
	{
		get
		{
			using (new AzureTelemetryMonitoredScope("FileService.Drives"))
			{
				return new DriveEntitySet();
			}
		}
	}

	[ClientCallable(RequiredRight = ResourceRight.None)]
	internal Internal Internal => new Internal();

	[ClientCallable(RequiredRight = ResourceRight.None)]
	internal Microsoft.FileServices.SitesApi.SharePoint SharePoint
	{
		get
		{
			using (new AzureTelemetryMonitoredScope("FileService.SharePoint"))
			{
				return new Microsoft.FileServices.SitesApi.SharePoint();
			}
		}
	}

	[ClientCallable(RequiredRight = ResourceRight.None)]
	internal ShareEntitySet Shares
	{
		get
		{
			using (new AzureTelemetryMonitoredScope("FileServices.Shares"))
			{
				return new ShareEntitySet();
			}
		}
	}

	[ClientCallable(RequiredRight = ResourceRight.None)]
	internal SiteEntitySet Sites
	{
		get
		{
			using (new AzureTelemetryMonitoredScope("FileService.Sites"))
			{
				return new SiteEntitySet(useLegacyBetaBehavior: false);
			}
		}
	}

	[ClientCallable(RequiredRight = ResourceRight.None)]
	public FileService()
	{
		if (!FeatureHelper.Instance.IsKilled(AllowUnauthenticatedKillswitch, "5/4/2017", "AllowUnauthenticatedKillswitch"))
		{
			if (SPUtilityInternal.IsUserAuthenticated)
			{
				FileServiceHelper.ValidateOAuthOnlyCalls();
			}
		}
		else
		{
			FileServiceHelper.ValidateOAuthOnlyCalls();
		}
	}

	internal static SPDocumentLibrary DefaultDocumentLibrary(SPWeb web)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		using (new AzureTelemetryMonitoredScope("FileService.DefaultDocumentLibrary"))
		{
			return (SPDocumentLibrary)web.DefaultDocumentLibrary();
		}
	}
}
