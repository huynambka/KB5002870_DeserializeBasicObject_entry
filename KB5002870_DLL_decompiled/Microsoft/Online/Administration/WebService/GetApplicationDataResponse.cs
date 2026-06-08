using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Xml;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "GetApplicationDataResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class GetApplicationDataResponse : Response
{
	private XmlElement ReturnValueField;

	[DataMember]
	public XmlElement ReturnValue
	{
		get
		{
			return ReturnValueField;
		}
		set
		{
			ReturnValueField = value;
		}
	}
}
