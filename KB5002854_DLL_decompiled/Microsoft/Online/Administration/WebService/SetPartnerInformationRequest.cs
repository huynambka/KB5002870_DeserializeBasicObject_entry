using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "SetPartnerInformationRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class SetPartnerInformationRequest : Request
{
	private PartnerInformation PartnerInformationField;

	[DataMember]
	public PartnerInformation PartnerInformation
	{
		get
		{
			return PartnerInformationField;
		}
		set
		{
			PartnerInformationField = value;
		}
	}
}
