using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class ImportDataResult : ServiceResult, IServiceError
{
	private ServiceError m_serviceError;

	[DataMember]
	[XmlAttribute]
	public int RowsProcessed { get; set; }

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

	public ImportDataResult()
	{
	}

	internal ImportDataResult(int rowsProcessed, ServiceError error)
	{
		RowsProcessed = rowsProcessed;
		Error = error;
	}
}
