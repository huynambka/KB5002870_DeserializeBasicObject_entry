using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.BOX.Shell.Hybrid;

[DataContract(Name = "GetServiceAvailabilityResponseHybrid", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.BOX.Shell.Hybrid")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
internal class GetServiceAvailabilityResponseHybrid : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private bool IsServiceUpField;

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
	internal bool IsServiceUp
	{
		get
		{
			return IsServiceUpField;
		}
		set
		{
			IsServiceUpField = value;
		}
	}
}
