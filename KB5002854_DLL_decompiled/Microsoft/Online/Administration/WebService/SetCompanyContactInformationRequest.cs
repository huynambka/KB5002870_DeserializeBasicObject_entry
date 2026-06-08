using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "SetCompanyContactInformationRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class SetCompanyContactInformationRequest : Request
{
	private string[] MarketingNotificationEmailsField;

	private string[] TechnicalNotificationEmailsField;

	[DataMember]
	public string[] MarketingNotificationEmails
	{
		get
		{
			return MarketingNotificationEmailsField;
		}
		set
		{
			MarketingNotificationEmailsField = value;
		}
	}

	[DataMember]
	public string[] TechnicalNotificationEmails
	{
		get
		{
			return TechnicalNotificationEmailsField;
		}
		set
		{
			TechnicalNotificationEmailsField = value;
		}
	}
}
