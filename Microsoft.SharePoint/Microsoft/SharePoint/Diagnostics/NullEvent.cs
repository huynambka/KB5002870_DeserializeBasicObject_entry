using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AC6 RID: 10950
	internal sealed class NullEvent : SqlExtendedEvent
	{
		// Token: 0x1700841E RID: 33822
		// (get) Token: 0x0601A496 RID: 107670 RVA: 0x00945389 File Offset: 0x00943589
		public override string EventName
		{
			get
			{
				return "package0.NullEvent";
			}
		}

		// Token: 0x0601A497 RID: 107671 RVA: 0x00945390 File Offset: 0x00943590
		public override void SetData(int id, string value)
		{
		}
	}
}
