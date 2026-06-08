using System;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Portal.WebControls.WSRPWebService;

[Serializable]
[XmlType(Namespace = "urn:oasis:names:tc:wsrp:v1:types")]
public enum StateChange
{
	readWrite,
	cloneBeforeWrite,
	readOnly
}
