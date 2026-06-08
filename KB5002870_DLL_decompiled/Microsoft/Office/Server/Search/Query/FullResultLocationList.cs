using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class FullResultLocationList : LocationList
{
	internal override ExecutionStrategies ExecutionStrategy => _xstrategy;

	internal FullResultLocationList()
	{
		_itemsPerPage = 10;
		ULS.SendTraceTag(1684828209u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "New FullResultLocationList");
	}
}
