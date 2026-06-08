using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "IdLookupResult", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class IdLookupResult : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private Guid[] IdentifiersField;

	private bool IsPartialResultsField;

	private bool IsProcessedField;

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
	public Guid[] Identifiers
	{
		get
		{
			return IdentifiersField;
		}
		set
		{
			IdentifiersField = value;
		}
	}

	[DataMember]
	public bool IsPartialResults
	{
		get
		{
			return IsPartialResultsField;
		}
		set
		{
			IsPartialResultsField = value;
		}
	}

	[DataMember]
	public bool IsProcessed
	{
		get
		{
			return IsProcessedField;
		}
		set
		{
			IsProcessedField = value;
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
