using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "LookupObjectIdByEmailAddressRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class LookupObjectIdByEmailAddressRequest : Request
{
	private string[] EmailAddressListField;

	[DataMember]
	public string[] EmailAddressList
	{
		get
		{
			return EmailAddressListField;
		}
		set
		{
			EmailAddressListField = value;
		}
	}
}
