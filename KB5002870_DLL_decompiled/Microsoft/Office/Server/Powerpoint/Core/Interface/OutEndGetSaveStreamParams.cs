using System.Runtime.Serialization;
using Microsoft.Office.Ofc.IO;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[DataContract]
public sealed class OutEndGetSaveStreamParams
{
	[DataMember]
	public string StreamName;

	[DataMember]
	public ContextHash[] ContextHashes;

	[DataMember]
	public ZipItemInfo[] ZipItemInfos;
}
