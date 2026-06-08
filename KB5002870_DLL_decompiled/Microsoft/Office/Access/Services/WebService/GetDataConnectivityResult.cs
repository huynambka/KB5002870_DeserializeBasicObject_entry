using System.Runtime.Serialization;
using System.Xml.Serialization;
using Microsoft.Office.Access.Services.Data;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class GetDataConnectivityResult : ServiceResult, IServiceError
{
	private ServiceError m_serviceError;

	[DataMember]
	[XmlAttribute]
	public string UserName { get; set; }

	[DataMember]
	[XmlAttribute]
	public string Password { get; set; }

	[DataMember]
	[XmlAttribute]
	public ConnectivityPermissionLevel Permission { get; set; }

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

	public GetDataConnectivityResult()
		: this(ConnectivityPermissionLevel.Reader, null, null)
	{
	}

	internal GetDataConnectivityResult(ConnectivityPermissionLevel permission, string userName, string password)
	{
		UserName = userName;
		Password = password;
		Permission = permission;
		Error = null;
	}

	internal GetDataConnectivityResult(ConnectivityPermissionLevel permission, ServiceError error)
	{
		UserName = null;
		Password = null;
		Permission = permission;
		Error = error;
	}
}
