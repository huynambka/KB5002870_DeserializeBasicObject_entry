using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F13 RID: 3859
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public enum ExchangeVersionType
	{
		// Token: 0x04005ACB RID: 23243
		Exchange2007,
		// Token: 0x04005ACC RID: 23244
		Exchange2007_SP1
	}
}
