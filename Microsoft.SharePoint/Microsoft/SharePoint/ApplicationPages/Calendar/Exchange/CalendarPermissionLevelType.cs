using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E42 RID: 3650
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public enum CalendarPermissionLevelType
	{
		// Token: 0x040058A5 RID: 22693
		None,
		// Token: 0x040058A6 RID: 22694
		Owner,
		// Token: 0x040058A7 RID: 22695
		PublishingEditor,
		// Token: 0x040058A8 RID: 22696
		Editor,
		// Token: 0x040058A9 RID: 22697
		PublishingAuthor,
		// Token: 0x040058AA RID: 22698
		Author,
		// Token: 0x040058AB RID: 22699
		NoneditingAuthor,
		// Token: 0x040058AC RID: 22700
		Reviewer,
		// Token: 0x040058AD RID: 22701
		Contributor,
		// Token: 0x040058AE RID: 22702
		FreeBusyTimeOnly,
		// Token: 0x040058AF RID: 22703
		FreeBusyTimeAndSubjectAndLocation,
		// Token: 0x040058B0 RID: 22704
		Custom
	}
}
