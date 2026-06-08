using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "IdLookupEntry", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class IdLookupEntry : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private string[] ObjectTypesField;

	private string PrincipalNameField;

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
	public string[] ObjectTypes
	{
		get
		{
			return ObjectTypesField;
		}
		set
		{
			ObjectTypesField = value;
		}
	}

	[DataMember]
	public string PrincipalName
	{
		get
		{
			return PrincipalNameField;
		}
		set
		{
			PrincipalNameField = value;
		}
	}
}
