using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "RestoreUserError", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class RestoreUserError : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private Guid? ConflictingObjectIdField;

	private string CurrentValueField;

	private string ErrorIdField;

	private string ErrorTypeField;

	private string ObjectTypeField;

	private string SuggestedValueField;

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
	public Guid? ConflictingObjectId
	{
		get
		{
			return ConflictingObjectIdField;
		}
		set
		{
			ConflictingObjectIdField = value;
		}
	}

	[DataMember]
	public string CurrentValue
	{
		get
		{
			return CurrentValueField;
		}
		set
		{
			CurrentValueField = value;
		}
	}

	[DataMember]
	public string ErrorId
	{
		get
		{
			return ErrorIdField;
		}
		set
		{
			ErrorIdField = value;
		}
	}

	[DataMember]
	public string ErrorType
	{
		get
		{
			return ErrorTypeField;
		}
		set
		{
			ErrorTypeField = value;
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

	[DataMember]
	public string SuggestedValue
	{
		get
		{
			return SuggestedValueField;
		}
		set
		{
			SuggestedValueField = value;
		}
	}
}
