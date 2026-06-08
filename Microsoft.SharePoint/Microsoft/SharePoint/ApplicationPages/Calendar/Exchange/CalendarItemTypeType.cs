using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DCA RID: 3530
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public enum CalendarItemTypeType
	{
		// Token: 0x040055D1 RID: 21969
		Single,
		// Token: 0x040055D2 RID: 21970
		Occurrence,
		// Token: 0x040055D3 RID: 21971
		Exception,
		// Token: 0x040055D4 RID: 21972
		RecurringMaster
	}
}
