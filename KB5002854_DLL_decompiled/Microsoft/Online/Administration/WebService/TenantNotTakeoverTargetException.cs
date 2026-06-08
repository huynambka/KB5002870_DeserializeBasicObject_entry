using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "TenantNotTakeoverTargetException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class TenantNotTakeoverTargetException : InvalidParameterException
{
	private string PartnerIdField;

	[DataMember]
	public string PartnerId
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
}
