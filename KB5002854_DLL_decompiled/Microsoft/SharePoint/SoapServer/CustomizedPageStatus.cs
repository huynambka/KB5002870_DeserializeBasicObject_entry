using System.Xml.Serialization;

namespace Microsoft.SharePoint.SoapServer;

[XmlType(TypeName = "CustomizedPageStatus")]
public enum CustomizedPageStatus
{
	None,
	Uncustomized,
	Customized
}
