using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F05 RID: 3845
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public enum MessageDispositionType
	{
		// Token: 0x04005AA5 RID: 23205
		SaveOnly,
		// Token: 0x04005AA6 RID: 23206
		SendOnly,
		// Token: 0x04005AA7 RID: 23207
		SendAndSaveCopy
	}
}
