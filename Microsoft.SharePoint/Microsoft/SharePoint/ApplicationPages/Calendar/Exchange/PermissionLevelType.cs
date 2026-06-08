using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E46 RID: 3654
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public enum PermissionLevelType
	{
		// Token: 0x040058BC RID: 22716
		None,
		// Token: 0x040058BD RID: 22717
		Owner,
		// Token: 0x040058BE RID: 22718
		PublishingEditor,
		// Token: 0x040058BF RID: 22719
		Editor,
		// Token: 0x040058C0 RID: 22720
		PublishingAuthor,
		// Token: 0x040058C1 RID: 22721
		Author,
		// Token: 0x040058C2 RID: 22722
		NoneditingAuthor,
		// Token: 0x040058C3 RID: 22723
		Reviewer,
		// Token: 0x040058C4 RID: 22724
		Contributor,
		// Token: 0x040058C5 RID: 22725
		Custom
	}
}
