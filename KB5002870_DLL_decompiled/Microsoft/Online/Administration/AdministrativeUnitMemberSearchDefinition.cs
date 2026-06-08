using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "AdministrativeUnitMemberSearchDefinition", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class AdministrativeUnitMemberSearchDefinition : SearchDefinition
{
	private Guid AdministrativeUnitObjectIdField;

	private string[] IncludedPropertiesField;

	[DataMember]
	public Guid AdministrativeUnitObjectId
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
}
