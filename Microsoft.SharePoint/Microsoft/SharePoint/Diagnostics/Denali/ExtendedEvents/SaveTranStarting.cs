using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A3F RID: 10815
	internal sealed class SaveTranStarting : SqlDenaliExtendedEvent
	{
		// Token: 0x17008268 RID: 33384
		// (get) Token: 0x0601A0E2 RID: 106722 RVA: 0x009414C5 File Offset: 0x0093F6C5
		// (set) Token: 0x0601A0E3 RID: 106723 RVA: 0x009414CD File Offset: 0x0093F6CD
		public string Statement { get; set; }

		// Token: 0x17008269 RID: 33385
		// (get) Token: 0x0601A0E4 RID: 106724 RVA: 0x009414D6 File Offset: 0x0093F6D6
		public override string EventName
		{
			get
			{
				return "sqlserver.save_tran_starting";
			}
		}

		// Token: 0x0601A0E5 RID: 106725 RVA: 0x009414E0 File Offset: 0x0093F6E0
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.Statement = value;
		}
	}
}
