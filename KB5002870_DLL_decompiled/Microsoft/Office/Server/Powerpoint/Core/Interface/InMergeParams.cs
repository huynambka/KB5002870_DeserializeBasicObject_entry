using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[DataContract]
public sealed class InMergeParams
{
	[DataMember]
	public string BaseStreamName;

	[DataMember]
	public string DownloadStreamName;

	[DataMember]
	public bool FGenerateMergeResultXml;

	[DataMember]
	public bool UseModernMerge;

	[DataMember]
	public bool OverwriteWorkingFile;

	[DataMember]
	public bool UpdateDocCopy;
}
