using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.DirectorySoap
{
	// Token: 0x02001341 RID: 4929
	[XmlType(Namespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/")]
	[GeneratedCode("wsdl", "2.0.50727.42")]
	[Serializable]
	public enum DistributionGroupFlags
	{
		// Token: 0x04007425 RID: 29733
		None,
		// Token: 0x04007426 RID: 29734
		OnlyAllowAuthenticatedEmail
	}
}
