using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002900 RID: 10496
	internal sealed class DtcTransaction : SqlDenaliExtendedEvent
	{
		// Token: 0x17007A7A RID: 31354
		// (get) Token: 0x06018FC7 RID: 102343 RVA: 0x0092F0E5 File Offset: 0x0092D2E5
		// (set) Token: 0x06018FC8 RID: 102344 RVA: 0x0092F0ED File Offset: 0x0092D2ED
		public SqlserverTransactionIsolationLevel IsolationLevel { get; set; }

		// Token: 0x17007A7B RID: 31355
		// (get) Token: 0x06018FC9 RID: 102345 RVA: 0x0092F0F6 File Offset: 0x0092D2F6
		// (set) Token: 0x06018FCA RID: 102346 RVA: 0x0092F0FE File Offset: 0x0092D2FE
		public SqlserverDtcTransactionActivity TransactionState { get; set; }

		// Token: 0x17007A7C RID: 31356
		// (get) Token: 0x06018FCB RID: 102347 RVA: 0x0092F107 File Offset: 0x0092D307
		// (set) Token: 0x06018FCC RID: 102348 RVA: 0x0092F10F File Offset: 0x0092D30F
		public long TransactionId { get; set; }

		// Token: 0x17007A7D RID: 31357
		// (get) Token: 0x06018FCD RID: 102349 RVA: 0x0092F118 File Offset: 0x0092D318
		// (set) Token: 0x06018FCE RID: 102350 RVA: 0x0092F120 File Offset: 0x0092D320
		public Guid UnitOfWorkId { get; set; }

		// Token: 0x17007A7E RID: 31358
		// (get) Token: 0x06018FCF RID: 102351 RVA: 0x0092F129 File Offset: 0x0092D329
		public override string EventName
		{
			get
			{
				return "sqlserver.dtc_transaction";
			}
		}

		// Token: 0x06018FD0 RID: 102352 RVA: 0x0092F130 File Offset: 0x0092D330
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.IsolationLevel = (SqlserverTransactionIsolationLevel)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.TransactionState = (SqlserverDtcTransactionActivity)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.TransactionId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.UnitOfWorkId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
