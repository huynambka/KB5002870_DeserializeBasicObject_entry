using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.FileServices.Exceptions;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices.FileHandlerApi;

[ClientCallableType(RequiredRight = ResourceRight.None, ServerTypeId = "F59D8477-3872-4CAC-B80E-20202184D09D", ClientLibraryTargets = ClientLibraryTargets.RESTful, CollectionChildItemType = typeof(DriveAppAction), CollectionIndexerMethodClientName = "GetByName", RESTfulQueryResultMethodName = "GetRESTfulQueryResult")]
internal class DriveAppActionEntitySet : IEnumerable<DriveAppAction>, IEnumerable
{
	private List<DriveAppAction> m_actions;

	internal DriveAppActionEntitySet(List<DriveAppAction> actions)
	{
		m_actions = actions;
	}

	public IEnumerator<DriveAppAction> GetEnumerator()
	{
		return Enumerable.Empty<DriveAppAction>().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public DriveAppAction GetByName(string name)
	{
		throw new BadArgumentFileServiceException(MonitoringDataProvider.AppsActionsGetByIdMonitoringData, exposeMessageToClient: true, isExpected: true, null, "Cannot request a specific action");
	}

	internal RESTfulQueryResult<DriveAppAction> GetRESTfulQueryResult(RESTfulQuery query)
	{
		List<DriveAppAction> actions = m_actions;
		return new RESTfulQueryResult<DriveAppAction>(actions);
	}
}
