using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;
using Microsoft.Office.Access.Services.Data;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class GetFirewallRulesResult : ServiceResult, IServiceError
{
	private ServiceError m_serviceError;

	[DataMember]
	public List<FirewallRule> FirewallRules { get; set; }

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

	public GetFirewallRulesResult()
		: this(null, null)
	{
	}

	internal GetFirewallRulesResult(List<FirewallRule> firewallrules, ServiceError error)
	{
		FirewallRules = firewallrules;
		Error = error;
	}
}
