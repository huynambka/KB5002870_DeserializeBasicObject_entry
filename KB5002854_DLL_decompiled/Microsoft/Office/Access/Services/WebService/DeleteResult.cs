using System.Runtime.Serialization;
using System.Xml.Serialization;
using Microsoft.Office.Access.Services.Design;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class DeleteResult : ServiceResult, IServiceError
{
	private ServiceError m_serviceError;

	[DataMember]
	[XmlAttribute]
	public int ID { get; set; }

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

	[DataMember]
	[XmlElement(ElementName = "AccessObject")]
	public AccessObject Object { get; set; }

	public DeleteResult()
	{
	}

	internal DeleteResult(int id)
		: this(id, null, null)
	{
	}

	internal DeleteResult(int id, ServiceError error, AccessObject accessObject)
	{
		ID = id;
		Error = error;
		Object = accessObject;
	}
}
