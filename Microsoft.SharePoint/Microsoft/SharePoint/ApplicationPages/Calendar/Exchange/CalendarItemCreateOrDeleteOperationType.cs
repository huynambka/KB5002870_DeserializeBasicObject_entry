using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F01 RID: 3841
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public enum CalendarItemCreateOrDeleteOperationType
	{
		// Token: 0x04005A93 RID: 23187
		SendToNone,
		// Token: 0x04005A94 RID: 23188
		SendOnlyToAll,
		// Token: 0x04005A95 RID: 23189
		SendToAllAndSaveCopy
	}
}
