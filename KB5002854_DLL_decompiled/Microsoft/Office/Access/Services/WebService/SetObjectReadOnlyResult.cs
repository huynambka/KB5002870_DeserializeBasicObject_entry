using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class SetObjectReadOnlyResult : ServiceResult, IServiceError
{
	private ServiceError m_serviceError;

	[DataMember]
	[XmlAttribute]
	public bool IsReadOnly { get; set; }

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

	public SetObjectReadOnlyResult()
	{
	}

	internal SetObjectReadOnlyResult(bool isReadOnly, ServiceError error)
	{
		IsReadOnly = isReadOnly;
		Error = error;
	}
}
