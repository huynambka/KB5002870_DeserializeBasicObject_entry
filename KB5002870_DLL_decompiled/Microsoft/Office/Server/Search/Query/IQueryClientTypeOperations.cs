using System.Collections.Generic;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Pipeline;
using Microsoft.Office.Server.Search.Query.Throttling;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[ServiceContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IQueryClientTypeOperations
{
	[FaultContract(typeof(QueryPipelineFault))]
	[OperationContract]
	List<QueryClientTypeMapping> GetQueryClientTypeMappings(SearchObjectOwner owner);

	[FaultContract(typeof(QueryPipelineFault))]
	[OperationContract]
	QueryClientTypeMapping GetQueryClientTypeMappingById(int clientTypeId, SearchObjectOwner owner);

	[FaultContract(typeof(QueryPipelineFault))]
	[OperationContract]
	QueryClientTypeMapping GetQueryClientTypeMappingByName(string clientType, SearchObjectOwner owner);

	[FaultContract(typeof(QueryPipelineFault))]
	[OperationContract]
	List<QueryClientTypeMapping> GetQueryClientTypeMappingsByThrottlingTier(QueryThrottlingTier tier, SearchObjectOwner owner);

	[FaultContract(typeof(QueryPipelineFault))]
	[OperationContract]
	void CommitQueryClientTypeMapping(QueryClientTypeMapping clientTypeMapping);

	[FaultContract(typeof(QueryPipelineFault))]
	[OperationContract]
	void DeleteQueryClientTypeMapping(QueryClientTypeMapping clientTypeMapping);

	[FaultContract(typeof(QueryPipelineFault))]
	[OperationContract]
	bool IsQueryThrottlingEnabled();
}
