using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;
using Microsoft.Online.DirectoryServices;

namespace Microsoft.Online.Administration;

[DataContract(Name = "AccidentalDeletionInformation", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class AccidentalDeletionInformation : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private uint? AccidentalDeletionThresholdField;

	private DirSyncDeletionPreventionType? DeletionPreventionTypeField;

	public ExtensionDataObject ExtensionData
	{
		get
		{
			return extensionDataField;
		}
		set
		{
			extensionDataField = value;
		}
	}

	[DataMember]
	public uint? AccidentalDeletionThreshold
	{
		get
		{
			return AccidentalDeletionThresholdField;
		}
		set
		{
			AccidentalDeletionThresholdField = value;
		}
	}

	[DataMember]
	public DirSyncDeletionPreventionType? DeletionPreventionType
	{
		get
		{
			return DeletionPreventionTypeField;
		}
		set
		{
			DeletionPreventionTypeField = value;
		}
	}
}
