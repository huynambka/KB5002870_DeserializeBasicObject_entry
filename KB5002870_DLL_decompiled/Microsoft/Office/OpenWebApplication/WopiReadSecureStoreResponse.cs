using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiReadSecureStoreResponse
{
	[DataMember]
	public string UserName { get; set; }

	[DataMember]
	public string Password { get; set; }

	[DataMember]
	public bool IsWindowsCredentials { get; set; }

	[DataMember]
	public bool IsGroup { get; set; }
}
