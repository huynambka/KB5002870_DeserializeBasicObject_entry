using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "FolderPermissionInfo", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public class FolderPermissionInfo
{
	[DataMember(IsRequired = true)]
	public string FolderName { get; set; }

	[DataMember(IsRequired = true)]
	public string FolderUrl { get; set; }

	[DataMember(IsRequired = true)]
	public List<PermissionInfo> Permissions { get; internal set; }

	public FolderPermissionInfo()
	{
		Permissions = null;
	}
}
