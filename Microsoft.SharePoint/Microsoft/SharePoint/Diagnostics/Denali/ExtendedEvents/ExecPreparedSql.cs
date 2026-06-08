using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002904 RID: 10500
	internal sealed class ExecPreparedSql : SqlDenaliExtendedEvent
	{
		// Token: 0x17007A8D RID: 31373
		// (get) Token: 0x06018FF1 RID: 102385 RVA: 0x0092F3A1 File Offset: 0x0092D5A1
		// (set) Token: 0x06018FF2 RID: 102386 RVA: 0x0092F3A9 File Offset: 0x0092D5A9
		public int StatementHandle { get; set; }

		// Token: 0x17007A8E RID: 31374
		// (get) Token: 0x06018FF3 RID: 102387 RVA: 0x0092F3B2 File Offset: 0x0092D5B2
		public override string EventName
		{
			get
			{
				return "sqlserver.exec_prepared_sql";
			}
		}

		// Token: 0x06018FF4 RID: 102388 RVA: 0x0092F3BC File Offset: 0x0092D5BC
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.StatementHandle = Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
