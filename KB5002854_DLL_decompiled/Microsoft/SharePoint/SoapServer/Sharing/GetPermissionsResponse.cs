using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "GetPermissionsOperationResponse", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public class GetPermissionsResponse
{
	[DataMember(IsRequired = true)]
	public string PermissionsUrl { get; set; }

	[DataMember(IsRequired = true)]
	public string TokenizedViewLink { get; set; }

	[DataMember(IsRequired = true)]
	public string TokenizedEditLink { get; set; }

	[DataMember(IsRequired = true)]
	public PrincipalInfo Owner { get; set; }

	[DataMember(IsRequired = true)]
	public bool CanEditFileLevelPermissions { get; set; }

	[DataMember(IsRequired = true)]
	public List<PermissionInfo> FileLevelPermissions { get; internal set; }

	[DataMember(IsRequired = true)]
	public bool CanEditInheritedPermissions { get; set; }

	[DataMember(IsRequired = true)]
	public List<FolderPermissionInfo> InheritedPermissions { get; internal set; }

	public GetPermissionsResponse()
	{
		PermissionsUrl = string.Empty;
		TokenizedViewLink = string.Empty;
		TokenizedEditLink = string.Empty;
		CanEditFileLevelPermissions = true;
		CanEditInheritedPermissions = false;
		InheritedPermissions = null;
	}
}
