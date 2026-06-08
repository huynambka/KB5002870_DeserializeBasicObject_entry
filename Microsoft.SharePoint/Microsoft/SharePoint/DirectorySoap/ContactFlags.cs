using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.DirectorySoap
{
	// Token: 0x0200133D RID: 4925
	[XmlType(Namespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/")]
	[GeneratedCode("wsdl", "2.0.50727.42")]
	[Serializable]
	public enum ContactFlags
	{
		// Token: 0x0400740F RID: 29711
		None,
		// Token: 0x04007410 RID: 29712
		OnlyAllowAuthenticatedEmail
	}
}
