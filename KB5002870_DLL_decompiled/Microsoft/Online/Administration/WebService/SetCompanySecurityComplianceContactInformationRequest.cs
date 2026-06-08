using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "SetCompanySecurityComplianceContactInformationRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class SetCompanySecurityComplianceContactInformationRequest : Request
{
	private string[] SecurityComplianceNotificationEmailsField;

	private string[] SecurityComplianceNotificationPhonesField;

	[DataMember]
	public string[] SecurityComplianceNotificationEmails
	{
		get
		{
			return SecurityComplianceNotificationEmailsField;
		}
		set
		{
			SecurityComplianceNotificationEmailsField = value;
		}
	}

	[DataMember]
	public string[] SecurityComplianceNotificationPhones
	{
		get
		{
			return SecurityComplianceNotificationPhonesField;
		}
		set
		{
			SecurityComplianceNotificationPhonesField = value;
		}
	}
}
