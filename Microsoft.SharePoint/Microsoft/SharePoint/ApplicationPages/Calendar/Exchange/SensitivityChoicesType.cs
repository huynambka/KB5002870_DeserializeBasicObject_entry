using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DE3 RID: 3555
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public enum SensitivityChoicesType
	{
		// Token: 0x0400562A RID: 22058
		Normal,
		// Token: 0x0400562B RID: 22059
		Personal,
		// Token: 0x0400562C RID: 22060
		Private,
		// Token: 0x0400562D RID: 22061
		Confidential
	}
}
