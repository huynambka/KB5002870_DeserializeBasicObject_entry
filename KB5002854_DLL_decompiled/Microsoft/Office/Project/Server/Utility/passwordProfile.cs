using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.Utility;

[DataContract]
internal class passwordProfile
{
	[DataMember]
	public string password { get; set; }

	[DataMember]
	public bool forceChangePasswordNextLogins { get; set; }
}
