using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.BOX.Shell.Hybrid;

[DataContract(Name = "ShellInfoHybrid", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.BOX.Shell.Hybrid")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
internal class ShellInfoHybrid : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private string NavBarDataJsonField;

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
	internal string NavBarDataJson
	{
		get
		{
			return NavBarDataJsonField;
		}
		set
		{
			NavBarDataJsonField = value;
		}
	}
}
