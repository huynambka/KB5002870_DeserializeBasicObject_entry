using System.Collections.Generic;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[ServiceContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISearchTaxonomyOperations
{
	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	SearchTaxonomySets GetSearchTaxonomySets();

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void PushSearchTaxonomyUpdate(IEnumerable<SearchTaxonomyUpdate> updates);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void RemoveOldTaxonomyTerms();
}
