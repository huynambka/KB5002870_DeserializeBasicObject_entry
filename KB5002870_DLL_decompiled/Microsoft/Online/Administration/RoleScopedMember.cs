using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "RoleScopedMember", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class RoleScopedMember : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private Guid? AdministrativeUnitObjectIdField;

	private string DisplayNameField;

	private Guid? ObjectIdField;

	private RoleMemberType RoleMemberTypeField;

	private string UserPrincipalNameField;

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
	public Guid? AdministrativeUnitObjectId
	{
		get
		{
			return AdministrativeUnitObjectIdField;
		}
		set
		{
			AdministrativeUnitObjectIdField = value;
		}
	}

	[DataMember]
	public string DisplayName
	{
		get
		{
			return DisplayNameField;
		}
		set
		{
			DisplayNameField = value;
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
	public RoleMemberType RoleMemberType
	{
		get
		{
			return RoleMemberTypeField;
		}
		set
		{
			RoleMemberTypeField = value;
		}
	}

	[DataMember]
	public string UserPrincipalName
	{
		get
		{
			return UserPrincipalNameField;
		}
		set
		{
			UserPrincipalNameField = value;
		}
	}
}
