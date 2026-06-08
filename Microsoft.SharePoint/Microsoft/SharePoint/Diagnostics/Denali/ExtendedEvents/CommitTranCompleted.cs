using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028C3 RID: 10435
	internal sealed class CommitTranCompleted : SqlDenaliExtendedEvent
	{
		// Token: 0x1700796A RID: 31082
		// (get) Token: 0x06018D6A RID: 101738 RVA: 0x0092C8F5 File Offset: 0x0092AAF5
		// (set) Token: 0x06018D6B RID: 101739 RVA: 0x0092C8FD File Offset: 0x0092AAFD
		public int ErrorNumber { get; set; }

		// Token: 0x1700796B RID: 31083
		// (get) Token: 0x06018D6C RID: 101740 RVA: 0x0092C906 File Offset: 0x0092AB06
		// (set) Token: 0x06018D6D RID: 101741 RVA: 0x0092C90E File Offset: 0x0092AB0E
		public bool Success { get; set; }

		// Token: 0x1700796C RID: 31084
		// (get) Token: 0x06018D6E RID: 101742 RVA: 0x0092C917 File Offset: 0x0092AB17
		// (set) Token: 0x06018D6F RID: 101743 RVA: 0x0092C91F File Offset: 0x0092AB1F
		public bool NewTransactionStarted { get; set; }

		// Token: 0x1700796D RID: 31085
		// (get) Token: 0x06018D70 RID: 101744 RVA: 0x0092C928 File Offset: 0x0092AB28
		// (set) Token: 0x06018D71 RID: 101745 RVA: 0x0092C930 File Offset: 0x0092AB30
		public string Statement { get; set; }

		// Token: 0x1700796E RID: 31086
		// (get) Token: 0x06018D72 RID: 101746 RVA: 0x0092C939 File Offset: 0x0092AB39
		public override string EventName
		{
			get
			{
				return "sqlserver.commit_tran_completed";
			}
		}

		// Token: 0x06018D73 RID: 101747 RVA: 0x0092C940 File Offset: 0x0092AB40
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ErrorNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Success = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.NewTransactionStarted = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.Statement = value;
				return;
			default:
				return;
			}
		}
	}
}
