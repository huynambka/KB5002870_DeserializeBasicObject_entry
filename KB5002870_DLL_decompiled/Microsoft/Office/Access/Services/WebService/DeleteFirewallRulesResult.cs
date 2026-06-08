using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class DeleteFirewallRulesResult : ServiceResult, IServiceError
{
	private ServiceError m_serviceError;

	[DataMember]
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

	public DeleteFirewallRulesResult()
		: this(null)
	{
	}

	internal DeleteFirewallRulesResult(ServiceError error)
	{
		Error = error;
	}
}
