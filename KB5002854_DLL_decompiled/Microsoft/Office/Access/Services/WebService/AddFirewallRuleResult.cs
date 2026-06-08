using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class AddFirewallRuleResult : ServiceResult, IServiceError
{
	private ServiceError m_serviceError;

	[DataMember]
	[XmlAttribute]
	public string RuleName { get; set; }

	[DataMember(IsRequired = false)]
	[XmlElement(IsNullable = true)]
	public ServiceError Error
	{
		get
		{
			return m_serviceError;
		}
		set
		{
			m_serviceError = value;
		}
	}

	public AddFirewallRuleResult()
		: this(null, null)
	{
	}

	internal AddFirewallRuleResult(string ruleName, ServiceError error)
	{
		RuleName = ruleName;
		Error = error;
	}
}
