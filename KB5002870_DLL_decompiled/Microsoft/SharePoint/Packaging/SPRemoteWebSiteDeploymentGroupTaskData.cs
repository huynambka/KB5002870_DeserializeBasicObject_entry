using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Packaging;

[DataContract]
internal class SPRemoteWebSiteDeploymentGroupTaskData : SPAppDeploymentGroupTaskData
{
	[DataMember]
	public Version PackageVersion { get; set; }

	[DataMember]
	public bool IsAutoDeployedPrincipal { get; set; }
}
