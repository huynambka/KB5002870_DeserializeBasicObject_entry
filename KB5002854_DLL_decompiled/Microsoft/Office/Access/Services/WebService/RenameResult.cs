using System.Runtime.Serialization;
using System.Xml.Serialization;
using Microsoft.Office.Access.Services.Design;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class RenameResult : ServiceResult, IServiceError
{
	private ServiceError m_serviceError;

	[DataMember]
	[XmlElement(ElementName = "AccessObject")]
	public AccessObject Object { get; set; }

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

	[DataMember(IsRequired = false)]
	[XmlElement(IsNullable = true)]
	public AccessObjectList UpdatedObjects { get; set; }

	public RenameResult()
	{
	}

	internal RenameResult(AccessObject accessObject, ServiceError error)
	{
		Object = accessObject;
		Error = error;
	}

	internal RenameResult(AccessObject accessObject, AccessObjectList updatedObjects, ServiceError error)
	{
		Object = accessObject;
		Error = error;
		UpdatedObjects = updatedObjects;
	}
}
