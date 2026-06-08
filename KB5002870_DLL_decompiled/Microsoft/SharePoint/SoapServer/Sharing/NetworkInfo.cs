using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "NetworkInfo", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public class NetworkInfo
{
	[DataMember(IsRequired = true)]
	public PrincipalInfo Network { get; set; }

	[DataMember(IsRequired = true)]
	public List<Role> AvailableRoles { get; internal set; }

	public NetworkInfo()
	{
		AvailableRoles = null;
	}
}
