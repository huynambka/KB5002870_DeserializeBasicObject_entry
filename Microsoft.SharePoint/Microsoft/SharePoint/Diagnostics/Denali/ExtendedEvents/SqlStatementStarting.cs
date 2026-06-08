using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A63 RID: 10851
	internal sealed class SqlStatementStarting : SqlDenaliExtendedEvent
	{
		// Token: 0x17008347 RID: 33607
		// (get) Token: 0x0601A2C4 RID: 107204 RVA: 0x0094352D File Offset: 0x0094172D
		// (set) Token: 0x0601A2C5 RID: 107205 RVA: 0x00943535 File Offset: 0x00941735
		public SqlserverStatementStartingState State { get; set; }

		// Token: 0x17008348 RID: 33608
		// (get) Token: 0x0601A2C6 RID: 107206 RVA: 0x0094353E File Offset: 0x0094173E
		// (set) Token: 0x0601A2C7 RID: 107207 RVA: 0x00943546 File Offset: 0x00941746
		public int LineNumber { get; set; }

		// Token: 0x17008349 RID: 33609
		// (get) Token: 0x0601A2C8 RID: 107208 RVA: 0x0094354F File Offset: 0x0094174F
		// (set) Token: 0x0601A2C9 RID: 107209 RVA: 0x00943557 File Offset: 0x00941757
		public int Offset { get; set; }

		// Token: 0x1700834A RID: 33610
		// (get) Token: 0x0601A2CA RID: 107210 RVA: 0x00943560 File Offset: 0x00941760
		// (set) Token: 0x0601A2CB RID: 107211 RVA: 0x00943568 File Offset: 0x00941768
		public int OffsetEnd { get; set; }

		// Token: 0x1700834B RID: 33611
		// (get) Token: 0x0601A2CC RID: 107212 RVA: 0x00943571 File Offset: 0x00941771
		// (set) Token: 0x0601A2CD RID: 107213 RVA: 0x00943579 File Offset: 0x00941779
		public string Statement { get; set; }

		// Token: 0x1700834C RID: 33612
		// (get) Token: 0x0601A2CE RID: 107214 RVA: 0x00943582 File Offset: 0x00941782
		public override string EventName
		{
			get
			{
				return "sqlserver.sql_statement_starting";
			}
		}

		// Token: 0x0601A2CF RID: 107215 RVA: 0x0094358C File Offset: 0x0094178C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.State = (SqlserverStatementStartingState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.LineNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Offset = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.OffsetEnd = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.Statement = value;
				return;
			default:
				return;
			}
		}
	}
}
