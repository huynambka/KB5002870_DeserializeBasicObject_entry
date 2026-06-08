using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "DomainDnsMXRecord", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class DomainDnsMXRecord : DomainDnsRecord
{
	private string MailExchangeField;

	private int? PreferenceField;

	[DataMember]
	public string MailExchange
	{
		get
		{
			return MailExchangeField;
		}
		set
		{
			MailExchangeField = value;
		}
	}

	[DataMember]
	public int? Preference
	{
		get
		{
			return PreferenceField;
		}
		set
		{
			PreferenceField = value;
		}
	}
}
