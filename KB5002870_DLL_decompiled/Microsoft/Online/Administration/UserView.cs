using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "UserView", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class UserView : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private UserSearchDefinition FilterField;

	private Guid? ObjectIdField;

	private string UserViewNameField;

	private UserViewType? ViewTypeField;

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
	public UserSearchDefinition Filter
	{
		get
		{
			return FilterField;
		}
		set
		{
			FilterField = value;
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

	[DataMember]
	public string UserViewName
	{
		get
		{
			return UserViewNameField;
		}
		set
		{
			UserViewNameField = value;
		}
	}

	[DataMember]
	public UserViewType? ViewType
	{
		get
		{
			return ViewTypeField;
		}
		set
		{
			ViewTypeField = value;
		}
	}
}
