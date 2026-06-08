using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.BOX.Shell.Hybrid;

[DataContract(Name = "ShellWebServiceFaultHybrid", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.BOX.Shell.Hybrid")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
internal class ShellWebServiceFaultHybrid : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private FaultCodeHybrid FaultCodeField;

	private string MessageField;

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
	internal FaultCodeHybrid FaultCode
	{
		get
		{
			return FaultCodeField;
		}
		set
		{
			FaultCodeField = value;
		}
	}

	[DataMember]
	internal string Message
	{
		get
		{
			return MessageField;
		}
		set
		{
			MessageField = value;
		}
	}
}
