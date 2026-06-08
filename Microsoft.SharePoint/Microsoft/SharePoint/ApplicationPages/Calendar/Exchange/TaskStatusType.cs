using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E18 RID: 3608
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public enum TaskStatusType
	{
		// Token: 0x0400576D RID: 22381
		NotStarted,
		// Token: 0x0400576E RID: 22382
		InProgress,
		// Token: 0x0400576F RID: 22383
		Completed,
		// Token: 0x04005770 RID: 22384
		WaitingOnOthers,
		// Token: 0x04005771 RID: 22385
		Deferred
	}
}
