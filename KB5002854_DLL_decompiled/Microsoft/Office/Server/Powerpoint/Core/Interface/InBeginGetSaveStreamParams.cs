using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[DataContract]
public sealed class InBeginGetSaveStreamParams
{
	[DataMember]
	public string EventName;

	[DataMember]
	public bool FWireFormat;

	[DataMember]
	public string FileExtension;

	[DataMember]
	public bool FGenerateContextualMergeHashes;

	[DataMember]
	public bool FGenerateZipItemInfo;
}
