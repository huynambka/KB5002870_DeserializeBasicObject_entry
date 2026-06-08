using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "Role", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class Role : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private string DescriptionField;

	private bool? IsEnabledField;

	private bool? IsSystemField;

	private string NameField;

	private Guid? ObjectIdField;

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
	public string Description
	{
		get
		{
			return DescriptionField;
		}
		set
		{
			DescriptionField = value;
		}
	}

	[DataMember]
	public bool? IsEnabled
	{
		get
		{
			return IsEnabledField;
		}
		set
		{
			IsEnabledField = value;
		}
	}

	[DataMember]
	public bool? IsSystem
	{
		get
		{
			return IsSystemField;
		}
		set
		{
			IsSystemField = value;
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
	public Guid? ObjectId
	{
		get
		{
			return ObjectIdField;
		}
		set
		{
			ObjectIdField = value;
		}
	}
}
