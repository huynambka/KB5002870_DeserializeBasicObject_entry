using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[DataContract]
public sealed class OutMergeParams
{
	[DataMember]
	public byte[] MergeResultXml;
}
