using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Taxonomy.Internal;

[ServiceContract(Namespace = "http://schemas.microsoft.com/sharepoint/taxonomy/soap/")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal interface IDataAccessReadWrite : IDataAccessReadOnly
{
	[OperationContract]
	void Write(string data);

	[OperationContract]
	void WriteUsedTerm(Guid rawPartitionId, Guid webAppId, Guid contentDatabaseId, Guid siteId, Guid termSetId, Guid termId);

	[OperationContract]
	void WriteUsedTerms(Guid rawPartitionId, Guid webAppId, Guid contentDatabaseId, Guid siteId, List<Guid> termSetIds, List<Guid> termIds);

	[OperationContract]
	void WriteClearUsedTerms(Guid rawPartitionId, Guid webAppId, Guid contentDatabaseId, Guid siteId);

	[OperationContract]
	void RemoveUsedTermSet(Guid rawPartitionId, Guid termSetId);

	[OperationContract]
	void CleanUpECMChangeLog();

	[OperationContract]
	void CleanUpECMChangeLogForDatabase(Guid contentDatabaseId);
}
