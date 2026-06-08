using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DB8 RID: 3512
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public enum DelegateFolderPermissionLevelType
	{
		// Token: 0x0400553C RID: 21820
		None,
		// Token: 0x0400553D RID: 21821
		Editor,
		// Token: 0x0400553E RID: 21822
		Reviewer,
		// Token: 0x0400553F RID: 21823
		Author,
		// Token: 0x04005540 RID: 21824
		Custom
	}
}
