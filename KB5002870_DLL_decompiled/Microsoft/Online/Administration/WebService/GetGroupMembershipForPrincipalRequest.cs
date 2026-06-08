using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "GetGroupMembershipForPrincipalRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class GetGroupMembershipForPrincipalRequest : Request
{
	private Guid[] GroupObjectIdsField;

	private PrincipalIdentifier PrincipalField;

	[DataMember]
	public Guid[] GroupObjectIds
	{
		get
		{
			return GroupObjectIdsField;
		}
		set
		{
			GroupObjectIdsField = value;
		}
	}

	[DataMember]
	public PrincipalIdentifier Principal
	{
		get
		{
			return PrincipalField;
		}
		set
		{
			PrincipalField = value;
		}
	}
}
