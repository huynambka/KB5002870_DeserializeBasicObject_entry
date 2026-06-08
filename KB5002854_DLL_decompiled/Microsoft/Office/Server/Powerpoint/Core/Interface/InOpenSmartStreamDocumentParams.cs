using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[DataContract]
public sealed class InOpenSmartStreamDocumentParams
{
	[DataMember]
	public string StreamName;

	[DataMember]
	public bool FFullLoad;

	[DataMember]
	public bool FSetupSparseSave;

	[DataMember]
	public string SparseSaveDirRoot;

	[DataMember]
	public string FileExtension;
}
