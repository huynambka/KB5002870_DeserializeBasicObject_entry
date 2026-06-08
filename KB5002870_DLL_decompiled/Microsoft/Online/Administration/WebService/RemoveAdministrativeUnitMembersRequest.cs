using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "RemoveAdministrativeUnitMembersRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class RemoveAdministrativeUnitMembersRequest : Request
{
	private AdministrativeUnitMember[] AdministrativeUnitMembersField;

	private Guid AdministrativeUnitObjectIdField;

	[DataMember]
	public AdministrativeUnitMember[] AdministrativeUnitMembers
	{
		get
		{
			return AdministrativeUnitMembersField;
		}
		set
		{
			AdministrativeUnitMembersField = value;
		}
	}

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
}
