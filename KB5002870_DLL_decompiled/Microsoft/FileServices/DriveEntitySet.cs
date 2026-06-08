using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cobalt;
using Cobalt.PerformanceTracing;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices;

[ClientCallableType(RequiredRight = ResourceRight.None, ServerTypeId = "1d44193b-2e00-4f61-a929-faa2ff488a05", ClientLibraryTargets = ClientLibraryTargets.RESTful, CollectionChildItemType = typeof(Drive), CollectionIndexerMethodClientName = "GetById", RESTfulQueryResultMethodName = "GetDrives")]
internal sealed class DriveEntitySet : IEnumerable<Drive>, IEnumerable
{
	private List<Drive> m_allDrives;

	private static readonly Guid VroomXGeoKillSwitch_DriveEntitySet = Guid.Parse("91B8CD31-21AE-448B-A02E-7B0BD40FB840");

	public DriveEntitySet()
	{
	}

	public DriveEntitySet(List<Drive> drives)
	{
		m_allDrives = drives;
		FileServiceHelper.EnqueueForDisposalOnRequestEnd(m_allDrives, ".ctor");
	}

	public IEnumerator<Drive> GetEnumerator()
	{
		return Enumerable.Empty<Drive>().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public Drive GetById(string id)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected O, but got Unknown
		using (ComponentTracer.Create(ComponentId.Fsv2GetDriveById, "GetById", "d:\\dbs\\el\\zlt\\dev\\spdx\\fsv2\\core\\DriveEntitySet.cs", 76))
		{
			using (new AzureTelemetryMonitoredScope("DriveEntitySet.GetById"))
			{
				SPSite val = null;
				SPWeb val2 = null;
				SPReliabilityMonitor val3 = new SPReliabilityMonitor(MonitoringDataProvider.DriveEntitySetGetByIdMonitoringData.APIName, TaggingUtilities.ReserveTag(8999881u), TaggingUtilities.ReserveTag(8999882u), TaggingUtilities.ReserveTag(8999883u), (SPLogType)0, (Dictionary<string, object>)null);
				try
				{
					if (string.IsNullOrWhiteSpace(id))
					{
						MonitoringData driveEntitySetGetByIdMonitoringData = MonitoringDataProvider.DriveEntitySetGetByIdMonitoringData;
						string message = "A valid drive id must be provided.";
						throw new BadArgumentFileServiceException(driveEntitySetGetByIdMonitoringData, exposeMessageToClient: true, isExpected: true, null, message);
					}
					CompositeDriveId compositeDriveId = DriveIdHelper.Decode(id);
					val = (SPSite)(FeatureHelper.Instance.IsKilled(VroomXGeoKillSwitch_DriveEntitySet, "10/20/2017", "VroomXGeoKillSwitch_DriveEntitySet") ? ((object)new SPSite(compositeDriveId.SiteId)) : ((object)new SPSiteWrapper(compositeDriveId.SiteId).WrappedSite));
					val2 = val.OpenWeb(compositeDriveId.WebId);
					SPDocumentLibrary documentLibrary = (SPDocumentLibrary)val2.Lists.GetList(compositeDriveId.ListId, false);
					Drive result = new Drive(val, val2, documentLibrary, isDefault: false);
					((SPReliabilityMonitorBase)val3).Success((Dictionary<string, object>)null);
					ULS.SendTraceTag(8999887u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Drive.GetById: Returning drive by the base64 encoded id");
					return result;
				}
				catch (Exception e)
				{
					if (val2 != null)
					{
						val2.Dispose();
					}
					if (val != null)
					{
						val.Dispose();
					}
					Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.DriveEntitySetGetByIdMonitoringData, e, val3);
					if (ex != null)
					{
						throw ex;
					}
					throw;
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
		}
	}

	internal RESTfulQueryResult<Drive> GetDrives(RESTfulQuery query)
	{
		if (m_allDrives == null)
		{
			m_allDrives = new List<Drive>();
			try
			{
				if (!FileServiceUtility.DeprecatedCheckIfMySiteContext())
				{
					SPContext current = SPContext.Current;
					ISPSiteWrapper siteWrapper = new SPSiteWrapper(current.Site);
					ISPWebWrapper webWrapper = new SPWebWrapper(current.Web);
					m_allDrives.AddRange(from x in webWrapper.GetAllDocumentLibraries()
						select new Drive(siteWrapper, webWrapper, x, isDefault: false));
				}
				else
				{
					m_allDrives.Add(new FileService().Drive);
				}
				FileServiceHelper.EnqueueForDisposalOnRequestEnd(m_allDrives, "GetDrives");
			}
			catch (ItemNotFoundFileServiceException)
			{
			}
		}
		return ManualSkipToken.FromQuery(query).ApplyToList(m_allDrives.Where((Drive x) => x.System == null || query.ShouldSelectProperty("system", excludeFromDefaultRetrieval: true)));
	}
}
