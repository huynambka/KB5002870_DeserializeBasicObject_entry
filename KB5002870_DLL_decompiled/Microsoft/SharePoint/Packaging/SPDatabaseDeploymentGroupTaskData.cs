using System.Runtime.Serialization;
using Microsoft.SharePoint.Administration.DatabaseProvider;

namespace Microsoft.SharePoint.Packaging;

[DataContract]
internal class SPDatabaseDeploymentGroupTaskData : SPAppDeploymentGroupTaskData
{
	[DataMember]
	internal SqlAuthenticationMode RequiredSqlAuthMode { get; set; }

	[DataMember]
	internal string PackageType { get; set; }

	[DataMember]
	internal string Collation { get; set; }
}
