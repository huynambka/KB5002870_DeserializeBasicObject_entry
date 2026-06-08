using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "RemoveForeignGroupFromRoleRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class RemoveForeignGroupFromRoleRequest : Request
{
	private Guid ForeignCompanyObjectIdField;

	private Guid ForeignGroupObjectIdField;

	private Guid RoleObjectIdField;

	[DataMember]
	public Guid ForeignCompanyObjectId
	{
		get
		{
			return ForeignCompanyObjectIdField;
		}
		set
		{
			ForeignCompanyObjectIdField = value;
		}
	}

	[DataMember]
	public Guid ForeignGroupObjectId
	{
		get
		{
			return ForeignGroupObjectIdField;
		}
		set
		{
			ForeignGroupObjectIdField = value;
		}
	}

	[DataMember]
	public Guid RoleObjectId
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
