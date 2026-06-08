using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;
using Microsoft.Office.Access.Services.Design;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class UpdateResult : ServiceResult, IServiceError
{
	private ServiceError m_serviceError;

	[DataMember]
	public AccessObjectList Objects { get; set; }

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
	public bool RefreshRequired { get; set; }

	public UpdateResult()
		: this(null)
	{
	}

	internal UpdateResult(IList<AccessObject> objects)
		: this(objects, null)
	{
	}

	internal UpdateResult(IList<AccessObject> objects, ServiceError error)
		: this(objects, error, refreshRequired: false)
	{
	}

	internal UpdateResult(IList<AccessObject> objects, ServiceError error, bool refreshRequired)
	{
		Objects = new AccessObjectList(objects as List<AccessObject>);
		Error = error;
		RefreshRequired = refreshRequired;
	}
}
