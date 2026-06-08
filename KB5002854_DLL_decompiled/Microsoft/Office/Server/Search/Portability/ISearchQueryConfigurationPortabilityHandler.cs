using System.Collections.Generic;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Portability;

[ServiceContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISearchQueryConfigurationPortabilityHandler
{
	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void ImportQueryConfiguration(SearchObjectOwner owningScope, SearchQueryConfigurationSettings package, Dictionary<string, string> queryTemplateParameters);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void ImportQueryConfigurationFull(SearchObjectOwner owningScope, SearchQueryConfigurationSettings package, Dictionary<string, string> queryTemplateParameters, bool isFullTenantImport);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void DeleteQueryConfiguration(SearchObjectOwner owningScope, SearchQueryConfigurationSettings package);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void ExportQueryConfiguration(SearchObjectOwner owningScope, out SearchQueryConfigurationSettings outPackage);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	bool ExportQueryConfigurationChunk(SearchObjectOwner owningScope, out SearchQueryConfigurationSettings outPackage, int chunkNo, int chunkSize);
}
