using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
public struct SecurityDescriptor
{
	[DataMember]
	public byte[] SD;

	[DataMember]
	public bool isNTSD;
}
