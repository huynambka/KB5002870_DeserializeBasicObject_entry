using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "RoleScopedMemberSearchDefinition", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class RoleScopedMemberSearchDefinition : RoleMemberSearchDefinition
{
	private Guid? AdministrativeUnitObjectIdField;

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
}
