using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "GroupSearchDefinition", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class GroupSearchDefinition : SearchDefinition
{
	private AccountSkuIdentifier AccountSkuField;

	private GroupType? GroupTypeField;

	private bool? HasErrorsOnlyField;

	private bool? HasLicenseErrorsOnlyField;

	private string[] IncludedPropertiesField;

	private bool? IsAgentRoleField;

	private Guid? UserObjectIdField;

	private string UserPrincipalNameField;

	[DataMember]
	public AccountSkuIdentifier AccountSku
	{
		get
		{
			return AccountSkuField;
		}
		set
		{
			AccountSkuField = value;
		}
	}

	[DataMember]
	public GroupType? GroupType
	{
		get
		{
			return GroupTypeField;
		}
		set
		{
			GroupTypeField = value;
		}
	}

	[DataMember]
	public bool? HasErrorsOnly
	{
		get
		{
			return HasErrorsOnlyField;
		}
		set
		{
			HasErrorsOnlyField = value;
		}
	}

	[DataMember]
	public bool? HasLicenseErrorsOnly
	{
		get
		{
			return HasLicenseErrorsOnlyField;
		}
		set
		{
			HasLicenseErrorsOnlyField = value;
		}
	}

	[DataMember]
	public string[] IncludedProperties
	{
		get
		{
			return IncludedPropertiesField;
		}
		set
		{
			IncludedPropertiesField = value;
		}
	}

	[DataMember]
	public bool? IsAgentRole
	{
		get
		{
			return IsAgentRoleField;
		}
		set
		{
			IsAgentRoleField = value;
		}
	}

	[DataMember]
	public Guid? UserObjectId
	{
		get
		{
			return UserObjectIdField;
		}
		set
		{
			UserObjectIdField = value;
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
