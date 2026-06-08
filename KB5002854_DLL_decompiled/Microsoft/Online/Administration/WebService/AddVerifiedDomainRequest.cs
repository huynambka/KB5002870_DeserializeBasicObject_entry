using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "AddVerifiedDomainRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class AddVerifiedDomainRequest : Request
{
	private Domain DomainField;

	private DomainFederationSettings FederationSettingsField;

	[DataMember]
	public Domain Domain
	{
		get
		{
			return DomainField;
		}
		set
		{
			DomainField = value;
		}
	}

	[DataMember]
	public DomainFederationSettings FederationSettings
	{
		get
		{
			return FederationSettingsField;
		}
		set
		{
			FederationSettingsField = value;
		}
	}
}
