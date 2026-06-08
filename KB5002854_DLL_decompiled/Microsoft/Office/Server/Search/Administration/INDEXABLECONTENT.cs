using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
public struct INDEXABLECONTENT
{
	[DataMember]
	public byte[] content;

	[DataMember]
	public string extension;

	[DataMember]
	public string contentType;
}
