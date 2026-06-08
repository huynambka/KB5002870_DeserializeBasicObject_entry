using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Pipeline;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.REST;

[ServiceContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IPromotedResultsOperations
{
	[FaultContract(typeof(QueryPipelineFault))]
	[OperationContract]
	PromotedResultsOperationsResult GetPromotedResultQueryRules(SearchObjectOwner searchObjectOwner, int offset, int numberOfRules);
}
