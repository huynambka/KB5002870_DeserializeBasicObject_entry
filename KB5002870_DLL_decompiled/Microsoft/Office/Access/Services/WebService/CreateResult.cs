using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;
using Microsoft.Office.Access.Services.Design;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class CreateResult : ServiceResult, IServiceError
{
	private ServiceError m_serviceError;

	[DataMember]
	public AccessObjectList Objects { get; set; }

	[DataMember]
	public bool RefreshRequired { get; set; }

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

	public CreateResult()
		: this(null)
	{
		Objects = new AccessObjectList();
	}

	internal CreateResult(IList<AccessObject> objects)
		: this(objects, refreshRequired: false)
	{
	}

	internal CreateResult(IList<AccessObject> objects, bool refreshRequired)
	{
		Objects = new AccessObjectList(objects as List<AccessObject>);
		RefreshRequired = refreshRequired;
	}
}
