using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;
using Microsoft.Office.Access.Services.Data;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class GetDataConnectivityStatusResult : ServiceResult, IServiceError
{
	private ServiceError m_serviceError;

	[DataMember]
	public List<ConnectivityStatusInformation> StatusInformations { get; set; }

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

	public GetDataConnectivityStatusResult()
		: this(null, null)
	{
	}

	internal GetDataConnectivityStatusResult(List<ConnectivityStatusInformation> statusInformations, ServiceError error)
	{
		StatusInformations = statusInformations;
		Error = error;
	}
}
