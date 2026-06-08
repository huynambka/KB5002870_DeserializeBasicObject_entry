using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "ServiceIsNotOfferedException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class ServiceIsNotOfferedException : InvalidParameterException
{
	private Guid PartnerIdField;

	private AuthorizedService ServiceField;

	[DataMember]
	public Guid PartnerId
	{
		get
		{
			return PartnerIdField;
		}
		set
		{
			PartnerIdField = value;
		}
	}

	[DataMember]
	public AuthorizedService Service
	{
		get
		{
			return ServiceField;
		}
		set
		{
			ServiceField = value;
		}
	}
}
