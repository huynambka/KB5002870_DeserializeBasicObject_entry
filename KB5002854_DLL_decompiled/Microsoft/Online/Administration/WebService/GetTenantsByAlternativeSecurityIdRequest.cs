using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "GetTenantsByAlternativeSecurityIdRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class GetTenantsByAlternativeSecurityIdRequest : Request
{
	private AlternativeSecurityId AlternativeSecurityIdField;

	private bool UseLegacyBehaviourField;

	[DataMember]
	public AlternativeSecurityId AlternativeSecurityId
	{
		get
		{
			return AlternativeSecurityIdField;
		}
		set
		{
			AlternativeSecurityIdField = value;
		}
	}

	[DataMember]
	public bool UseLegacyBehaviour
	{
		get
		{
			return UseLegacyBehaviourField;
		}
		set
		{
			UseLegacyBehaviourField = value;
		}
	}
}
