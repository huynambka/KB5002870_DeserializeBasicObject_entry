using System.Runtime.Serialization;
using System.Xml.Serialization;
using Microsoft.Office.Access.Services.Data;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class SetDataConnectivityStatusResult : ServiceResult, IServiceError
{
	private ServiceError m_serviceError;

	[DataMember]
	public ConnectivityStatusInformation ConnectivityStatusInformation { get; set; }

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

	public SetDataConnectivityStatusResult()
		: this(null, null)
	{
	}

	internal SetDataConnectivityStatusResult(ConnectivityStatusInformation connectivityStatusInformation, ServiceError error)
	{
		ConnectivityStatusInformation = connectivityStatusInformation;
		Error = error;
	}
}
