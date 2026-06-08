using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E97 RID: 3735
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Flags]
	[Serializable]
	public enum FreeBusyViewType
	{
		// Token: 0x040059B0 RID: 22960
		None = 1,
		// Token: 0x040059B1 RID: 22961
		MergedOnly = 2,
		// Token: 0x040059B2 RID: 22962
		FreeBusy = 4,
		// Token: 0x040059B3 RID: 22963
		FreeBusyMerged = 8,
		// Token: 0x040059B4 RID: 22964
		Detailed = 16,
		// Token: 0x040059B5 RID: 22965
		DetailedMerged = 32
	}
}
