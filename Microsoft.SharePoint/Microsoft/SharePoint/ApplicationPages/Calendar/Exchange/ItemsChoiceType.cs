using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E6C RID: 3692
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceType
	{
		// Token: 0x04005919 RID: 22809
		CopiedEvent,
		// Token: 0x0400591A RID: 22810
		CreatedEvent,
		// Token: 0x0400591B RID: 22811
		DeletedEvent,
		// Token: 0x0400591C RID: 22812
		ModifiedEvent,
		// Token: 0x0400591D RID: 22813
		MovedEvent,
		// Token: 0x0400591E RID: 22814
		NewMailEvent,
		// Token: 0x0400591F RID: 22815
		StatusEvent
	}
}
