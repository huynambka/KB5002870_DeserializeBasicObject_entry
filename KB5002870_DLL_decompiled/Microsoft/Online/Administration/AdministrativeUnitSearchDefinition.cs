using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "AdministrativeUnitSearchDefinition", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class AdministrativeUnitSearchDefinition : SearchDefinition
{
	private string[] IncludedPropertiesField;

	private Guid? UserObjectIdField;

	private string UserPrincipalNameField;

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
