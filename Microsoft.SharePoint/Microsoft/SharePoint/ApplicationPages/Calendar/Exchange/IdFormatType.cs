using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DC0 RID: 3520
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public enum IdFormatType
	{
		// Token: 0x0400554A RID: 21834
		EwsLegacyId,
		// Token: 0x0400554B RID: 21835
		EwsId,
		// Token: 0x0400554C RID: 21836
		EntryId,
		// Token: 0x0400554D RID: 21837
		HexEntryId,
		// Token: 0x0400554E RID: 21838
		StoreId,
		// Token: 0x0400554F RID: 21839
		OwaId
	}
}
