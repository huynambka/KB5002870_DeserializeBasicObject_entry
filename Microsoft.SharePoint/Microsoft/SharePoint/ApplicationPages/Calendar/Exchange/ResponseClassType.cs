using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DB1 RID: 3505
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public enum ResponseClassType
	{
		// Token: 0x0400551C RID: 21788
		Success,
		// Token: 0x0400551D RID: 21789
		Warning,
		// Token: 0x0400551E RID: 21790
		Error
	}
}
