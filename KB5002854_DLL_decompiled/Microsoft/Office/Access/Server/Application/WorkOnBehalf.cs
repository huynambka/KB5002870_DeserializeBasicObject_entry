using System.Xml.Serialization;

namespace Microsoft.Office.Access.Server.Application;

[XmlType(Namespace = "http://schemas.microsoft.com/office/Excel/Server/WebServices/ExcelServerInternalService/")]
public class WorkOnBehalf
{
	public string UserName;

	public string UserSid;

	[XmlElement(DataType = "base64Binary")]
	public byte[] UserToken;

	public int UserTokenTtl;
}
