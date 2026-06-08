using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.DirectorySoap;

[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/")]
public enum DistributionGroupFlags
{
	None,
	OnlyAllowAuthenticatedEmail
}
