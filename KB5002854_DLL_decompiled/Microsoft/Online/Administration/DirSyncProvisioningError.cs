using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "DirSyncProvisioningError", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class DirSyncProvisioningError : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private string ErrorCategoryField;

	private string PropertyNameField;

	private string PropertyValueField;

	private DateTime? WhenStartedField;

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
	public string ErrorCategory
	{
		get
		{
			return ErrorCategoryField;
		}
		set
		{
			ErrorCategoryField = value;
		}
	}

	[DataMember]
	public string PropertyName
	{
		get
		{
			return PropertyNameField;
		}
		set
		{
			PropertyNameField = value;
		}
	}

	[DataMember]
	public string PropertyValue
	{
		get
		{
			return PropertyValueField;
		}
		set
		{
			PropertyValueField = value;
		}
	}

	[DataMember]
	public DateTime? WhenStarted
	{
		get
		{
			return WhenStartedField;
		}
		set
		{
			WhenStartedField = value;
		}
	}
}
