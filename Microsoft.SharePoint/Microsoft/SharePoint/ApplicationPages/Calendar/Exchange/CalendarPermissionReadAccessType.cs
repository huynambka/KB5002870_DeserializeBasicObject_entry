using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E41 RID: 3649
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public enum CalendarPermissionReadAccessType
	{
		// Token: 0x040058A0 RID: 22688
		None,
		// Token: 0x040058A1 RID: 22689
		TimeOnly,
		// Token: 0x040058A2 RID: 22690
		TimeAndSubjectAndLocation,
		// Token: 0x040058A3 RID: 22691
		FullDetails
	}
}
