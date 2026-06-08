using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E55 RID: 3669
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public enum ContainmentComparisonType
	{
		// Token: 0x040058F2 RID: 22770
		Exact,
		// Token: 0x040058F3 RID: 22771
		IgnoreCase,
		// Token: 0x040058F4 RID: 22772
		IgnoreNonSpacingCharacters,
		// Token: 0x040058F5 RID: 22773
		Loose,
		// Token: 0x040058F6 RID: 22774
		IgnoreCaseAndNonSpacingCharacters,
		// Token: 0x040058F7 RID: 22775
		LooseAndIgnoreCase,
		// Token: 0x040058F8 RID: 22776
		LooseAndIgnoreNonSpace,
		// Token: 0x040058F9 RID: 22777
		LooseAndIgnoreCaseAndIgnoreNonSpace
	}
}
