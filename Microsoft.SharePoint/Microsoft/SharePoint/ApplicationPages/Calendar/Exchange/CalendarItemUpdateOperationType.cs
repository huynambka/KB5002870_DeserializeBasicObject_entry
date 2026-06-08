using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F06 RID: 3846
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public enum CalendarItemUpdateOperationType
	{
		// Token: 0x04005AA9 RID: 23209
		SendToNone,
		// Token: 0x04005AAA RID: 23210
		SendOnlyToAll,
		// Token: 0x04005AAB RID: 23211
		SendOnlyToChanged,
		// Token: 0x04005AAC RID: 23212
		SendToAllAndSaveCopy,
		// Token: 0x04005AAD RID: 23213
		SendToChangedAndSaveCopy
	}
}
