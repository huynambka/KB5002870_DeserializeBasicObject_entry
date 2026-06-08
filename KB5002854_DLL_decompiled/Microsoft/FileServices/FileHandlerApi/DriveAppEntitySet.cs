using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.FileServices.Exceptions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices.FileHandlerApi;

[ClientCallableType(RequiredRight = ResourceRight.None, ServerTypeId = "42BC3DB5-1BE3-417D-ADCF-1CD37D884136", ClientLibraryTargets = ClientLibraryTargets.RESTful, CollectionChildItemType = typeof(DriveApp), CollectionIndexerMethodClientName = "GetById", RESTfulQueryResultMethodName = "GetRESTfulQueryResult")]
internal class DriveAppEntitySet : IEnumerable<DriveApp>, IEnumerable
{
	protected List<DriveApp> m_driveApps;

	internal DriveAppEntitySet(List<DriveApp> apps)
	{
		m_driveApps = apps;
	}

	public IEnumerator<DriveApp> GetEnumerator()
	{
		return Enumerable.Empty<DriveApp>().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public DriveApp GetById(string id)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.AppsGetByIdMonitoringData.APIName, TaggingUtilities.ReserveTag(22364436u), TaggingUtilities.ReserveTag(22364437u), TaggingUtilities.ReserveTag(22364438u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			DriveApp driveApp = m_driveApps.FirstOrDefault((DriveApp x) => x.Id == id);
			if (driveApp == null)
			{
				throw new ItemNotFoundFileServiceException(MonitoringDataProvider.AppsGetByIdMonitoringData);
			}
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			return driveApp;
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.AppsGetByIdMonitoringData, e, val);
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

	internal RESTfulQueryResult<DriveApp> GetRESTfulQueryResult(RESTfulQuery query)
	{
		List<DriveApp> list = m_driveApps;
		if (list == null)
		{
			list = new List<DriveApp>();
		}
		return new RESTfulQueryResult<DriveApp>(list);
	}
}
