using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class ServiceResult
{
	[DataMember]
	[XmlElement(IsNullable = true)]
	public ServiceWarning Warning { get; set; }
}
