using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028C4 RID: 10436
	internal sealed class CommitTranStarting : SqlDenaliExtendedEvent
	{
		// Token: 0x1700796F RID: 31087
		// (get) Token: 0x06018D75 RID: 101749 RVA: 0x0092C9AB File Offset: 0x0092ABAB
		// (set) Token: 0x06018D76 RID: 101750 RVA: 0x0092C9B3 File Offset: 0x0092ABB3
		public bool NewTransactionStarted { get; set; }

		// Token: 0x17007970 RID: 31088
		// (get) Token: 0x06018D77 RID: 101751 RVA: 0x0092C9BC File Offset: 0x0092ABBC
		// (set) Token: 0x06018D78 RID: 101752 RVA: 0x0092C9C4 File Offset: 0x0092ABC4
		public string Statement { get; set; }

		// Token: 0x17007971 RID: 31089
		// (get) Token: 0x06018D79 RID: 101753 RVA: 0x0092C9CD File Offset: 0x0092ABCD
		public override string EventName
		{
			get
			{
				return "sqlserver.commit_tran_starting";
			}
		}

		// Token: 0x06018D7A RID: 101754 RVA: 0x0092C9D4 File Offset: 0x0092ABD4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.NewTransactionStarted = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Statement = value;
				return;
			default:
				return;
			}
		}
	}
}
