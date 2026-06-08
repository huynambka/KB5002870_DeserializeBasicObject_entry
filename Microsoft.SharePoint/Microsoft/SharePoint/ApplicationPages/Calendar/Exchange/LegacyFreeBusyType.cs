using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DC9 RID: 3529
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public enum LegacyFreeBusyType
	{
		// Token: 0x040055CB RID: 21963
		Free,
		// Token: 0x040055CC RID: 21964
		Tentative,
		// Token: 0x040055CD RID: 21965
		Busy,
		// Token: 0x040055CE RID: 21966
		OOF,
		// Token: 0x040055CF RID: 21967
		NoData
	}
}
