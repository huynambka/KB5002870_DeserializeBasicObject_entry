using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[DataContract]
public class OutGetSizeParams
{
	[DataMember]
	public ulong Size;
}
