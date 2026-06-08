using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DCB RID: 3531
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public enum ResponseTypeType
	{
		// Token: 0x040055D6 RID: 21974
		Unknown,
		// Token: 0x040055D7 RID: 21975
		Organizer,
		// Token: 0x040055D8 RID: 21976
		Tentative,
		// Token: 0x040055D9 RID: 21977
		Accept,
		// Token: 0x040055DA RID: 21978
		Decline,
		// Token: 0x040055DB RID: 21979
		NoResponseReceived
	}
}
