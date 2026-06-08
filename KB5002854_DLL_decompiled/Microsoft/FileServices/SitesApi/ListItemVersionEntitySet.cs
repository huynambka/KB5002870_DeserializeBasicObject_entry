using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.FileServices.SitesApi;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", CollectionChildItemType = typeof(ListItemVersion), CollectionIndexerMethodClientName = "GetByLabel", RequiredRight = ResourceRight.None, ServerTypeId = "1F4FFAED-007B-4668-859A-CBE4F18F52EC", ClientLibraryTargets = ClientLibraryTargets.RESTful, RESTfulQueryResultMethodName = "GetRESTfulQueryResult")]
internal class ListItemVersionEntitySet : IEnumerable<ListItemVersion>, IEnumerable
{
	private readonly ISPListItemVersionsWrapper m_spListItemVersionsWrapper;

	public ListItemVersionEntitySet(ISPListItemWrapper spListItemWrapper)
	{
		if (spListItemWrapper == null)
		{
			throw new ArgumentNullException("spListItemWrapper");
		}
		m_spListItemVersionsWrapper = spListItemWrapper.Versions;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public ListItemVersion GetByLabel(string label)
	{
		using ISPReliabilityMonitorWrapper monitor = SPObjectFactory.Instance.GetReliabilityMonitor(MonitoringDataProvider.GetListItemVersionByIdMonitoringData.APIName, TaggingUtilities.ReserveTag(23662794u), TaggingUtilities.ReserveTag(23662795u), TaggingUtilities.ReserveTag(23662796u));
		try
		{
			if (string.IsNullOrEmpty(label))
			{
				throw new BadArgumentFileServiceException(MonitoringDataProvider.GetListItemVersionByIdMonitoringData, exposeMessageToClient: true, isExpected: true, null, "Provided version ID is malformed.");
			}
			ISPListItemVersionWrapper byLabel = m_spListItemVersionsWrapper.GetByLabel(label);
			return new ListItemVersion(byLabel);
		}
		catch (ArgumentNullException)
		{
			throw new ItemNotFoundFileServiceException(MonitoringDataProvider.GetListItemVersionByIdMonitoringData, exposeMessageToClient: true, isExpected: true, null, "Provided version ID could not be found.");
		}
		catch (Exception e)
		{
			Exception ex2 = FileServiceErrorHandler.HandleException(MonitoringDataProvider.GetListItemVersionByIdMonitoringData, e, monitor);
			if (ex2 != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public IEnumerator<ListItemVersion> GetEnumerator()
	{
		return Enumerable.Empty<ListItemVersion>().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	internal RESTfulQueryResult<ListItemVersion> GetRESTfulQueryResult(RESTfulQuery query)
	{
		IEnumerable<ListItemVersion> enumerable = m_spListItemVersionsWrapper.Select((ISPListItemVersionWrapper v) => new ListItemVersion(v));
		ManualSkipToken manualSkipToken = ManualSkipToken.FromQuery(query);
		return manualSkipToken.ApplyToList(enumerable);
	}
}
