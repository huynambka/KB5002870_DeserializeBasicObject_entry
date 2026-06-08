using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DEA RID: 3562
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public enum FileAsMappingType
	{
		// Token: 0x0400565E RID: 22110
		None,
		// Token: 0x0400565F RID: 22111
		LastCommaFirst,
		// Token: 0x04005660 RID: 22112
		FirstSpaceLast,
		// Token: 0x04005661 RID: 22113
		Company,
		// Token: 0x04005662 RID: 22114
		LastCommaFirstCompany,
		// Token: 0x04005663 RID: 22115
		CompanyLastFirst,
		// Token: 0x04005664 RID: 22116
		LastFirst,
		// Token: 0x04005665 RID: 22117
		LastFirstCompany,
		// Token: 0x04005666 RID: 22118
		CompanyLastCommaFirst,
		// Token: 0x04005667 RID: 22119
		LastFirstSuffix,
		// Token: 0x04005668 RID: 22120
		LastSpaceFirstCompany,
		// Token: 0x04005669 RID: 22121
		CompanyLastSpaceFirst,
		// Token: 0x0400566A RID: 22122
		LastSpaceFirst
	}
}
