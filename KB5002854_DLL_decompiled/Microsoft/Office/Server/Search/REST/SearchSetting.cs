using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.REST;

[ClientCallableType(Name = "SearchSetting", ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{d507f6fc-c678-436f-86b9-7edd59788d66}")]
internal sealed class SearchSetting
{
	internal const bool DefaultSiteCollectionLevel = false;

	internal const int DefaultOffset = 0;

	internal const int DefaultNumberOfRules = 100;

	[ClientCallableMethod(RequiredRight = ResourceRight.None, ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Read)]
	public SearchSetting()
	{
	}

	[ClientCallableMethod(Name = "getpromotedresultqueryrules", RequiredRight = ResourceRight.None, OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal PromotedResultsOperationsResult GetPromotedResultQueryRules(bool siteCollectionLevel = false, int offset = 0, int numberOfRules = 100)
	{
		SearchExecutor searchExecutor = new SearchExecutor();
		return searchExecutor.GetPromotedResults(siteCollectionLevel, offset, numberOfRules);
	}

	[ClientCallableMethod(Name = "getqueryconfiguration", RequiredRight = ResourceRight.None, OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal QueryConfiguration GetQueryConfiguration(bool callLocalSearchFarmsOnly = false)
	{
		SearchExecutor searchExecutor = new SearchExecutor();
		return searchExecutor.GetQueryConfiguration(callLocalSearchFarmsOnly);
	}
}
