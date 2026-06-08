using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "UserSearchByStrongAuthenticationDefinition", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class UserSearchByStrongAuthenticationDefinition : SearchDefinition
{
	private string[] IncludedPropertiesField;

	private bool RequirementUnsetOnlyField;

	private StrongAuthenticationRequirement[] RequirementsField;

	private Guid? RoleObjectIdField;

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
	public bool RequirementUnsetOnly
	{
		get
		{
			return RequirementUnsetOnlyField;
		}
		set
		{
			RequirementUnsetOnlyField = value;
		}
	}

	[DataMember]
	public StrongAuthenticationRequirement[] Requirements
	{
		get
		{
			return RequirementsField;
		}
		set
		{
			RequirementsField = value;
		}
	}

	[DataMember]
	public Guid? RoleObjectId
	{
		get
		{
			return RoleObjectIdField;
		}
		set
		{
			RoleObjectIdField = value;
		}
	}
}
