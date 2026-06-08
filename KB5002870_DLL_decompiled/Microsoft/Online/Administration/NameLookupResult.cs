using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "NameLookupResult", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class NameLookupResult : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private Guid IdentifierField;

	private string NameField;

	private string ObjectTypeField;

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
	public Guid Identifier
	{
		get
		{
			return IdentifierField;
		}
		set
		{
			IdentifierField = value;
		}
	}

	[DataMember]
	public string Name
	{
		get
		{
			return NameField;
		}
		set
		{
			NameField = value;
		}
	}

	[DataMember]
	public string ObjectType
	{
		get
		{
			return ObjectTypeField;
		}
		set
		{
			ObjectTypeField = value;
		}
	}
}
