using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "StrongAuthenticationMethod", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class StrongAuthenticationMethod : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private bool IsDefaultField;

	private string MethodTypeField;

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
	public bool IsDefault
	{
		get
		{
			return IsDefaultField;
		}
		set
		{
			IsDefaultField = value;
		}
	}

	[DataMember]
	public string MethodType
	{
		get
		{
			return MethodTypeField;
		}
		set
		{
			MethodTypeField = value;
		}
	}
}
