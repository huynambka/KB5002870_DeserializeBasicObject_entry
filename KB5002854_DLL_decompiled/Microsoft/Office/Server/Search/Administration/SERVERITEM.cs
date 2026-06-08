using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
public struct SERVERITEM
{
	[DataMember]
	public string serverId;

	[DataMember]
	public string displayUrl;
}
