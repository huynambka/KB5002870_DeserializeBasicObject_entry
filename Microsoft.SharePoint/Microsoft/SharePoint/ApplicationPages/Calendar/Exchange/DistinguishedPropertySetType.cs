using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E2B RID: 3627
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public enum DistinguishedPropertySetType
	{
		// Token: 0x04005785 RID: 22405
		Meeting,
		// Token: 0x04005786 RID: 22406
		Appointment,
		// Token: 0x04005787 RID: 22407
		Common,
		// Token: 0x04005788 RID: 22408
		PublicStrings,
		// Token: 0x04005789 RID: 22409
		Address,
		// Token: 0x0400578A RID: 22410
		InternetHeaders,
		// Token: 0x0400578B RID: 22411
		CalendarAssistant,
		// Token: 0x0400578C RID: 22412
		UnifiedMessaging,
		// Token: 0x0400578D RID: 22413
		Task
	}
}
