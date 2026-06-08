using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200282A RID: 10282
	internal sealed class NullEvent : SqlDenaliExtendedEvent
	{
		// Token: 0x17007568 RID: 30056
		// (get) Token: 0x060184CD RID: 99533 RVA: 0x009235C9 File Offset: 0x009217C9
		public override string EventName
		{
			get
			{
				return "package0.NullEvent";
			}
		}

		// Token: 0x060184CE RID: 99534 RVA: 0x009235D0 File Offset: 0x009217D0
		public override void SetData(int id, string value)
		{
		}
	}
}
