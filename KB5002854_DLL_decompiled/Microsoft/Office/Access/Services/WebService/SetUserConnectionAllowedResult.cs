using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class SetUserConnectionAllowedResult : ServiceResult
{
	[DataMember]
	[XmlAttribute]
	public bool IsUserConnectionAllowed { get; set; }
}
