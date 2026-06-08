using System.Runtime.Serialization;
using System.Xml;

namespace Microsoft.Office.Project.Server.Interfaces;

[DataContract(Namespace = "http://Microsoft.Office.Project.Interfaces/")]
public class ServerExecutionFault : DefaultServerFault
{
	private XmlElement xmlExceptionDetails;

	[DataMember]
	public XmlElement ExceptionDetails
	{
		get
		{
			return xmlExceptionDetails;
		}
		set
		{
			xmlExceptionDetails = value;
		}
	}

	public ServerExecutionFault(XmlElement xmlExceptionDetails)
		: base(null)
	{
		this.xmlExceptionDetails = xmlExceptionDetails;
	}

	public ServerExecutionFault(XmlNode xmlExceptionDetailsNode)
		: base(null)
	{
		xmlExceptionDetails = (XmlElement)xmlExceptionDetailsNode;
	}
}
