using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class SetDataMacroTracingResult : ServiceResult
{
	[DataMember]
	[XmlAttribute]
	public bool IsTracingOn { get; set; }
}
