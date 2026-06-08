using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EC1 RID: 3777
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public enum NotificationEventTypeType
	{
		// Token: 0x04005A04 RID: 23044
		CopiedEvent,
		// Token: 0x04005A05 RID: 23045
		CreatedEvent,
		// Token: 0x04005A06 RID: 23046
		DeletedEvent,
		// Token: 0x04005A07 RID: 23047
		ModifiedEvent,
		// Token: 0x04005A08 RID: 23048
		MovedEvent,
		// Token: 0x04005A09 RID: 23049
		NewMailEvent
	}
}
