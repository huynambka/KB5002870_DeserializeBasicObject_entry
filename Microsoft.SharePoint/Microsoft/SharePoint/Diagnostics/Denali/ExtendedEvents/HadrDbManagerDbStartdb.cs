using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200293D RID: 10557
	internal sealed class HadrDbManagerDbStartdb : SqlDenaliExtendedEvent
	{
		// Token: 0x17007BDE RID: 31710
		// (get) Token: 0x060192CC RID: 103116 RVA: 0x009322F8 File Offset: 0x009304F8
		// (set) Token: 0x060192CD RID: 103117 RVA: 0x00932300 File Offset: 0x00930500
		public uint DatabaseId { get; set; }

		// Token: 0x17007BDF RID: 31711
		// (get) Token: 0x060192CE RID: 103118 RVA: 0x00932309 File Offset: 0x00930509
		// (set) Token: 0x060192CF RID: 103119 RVA: 0x00932311 File Offset: 0x00930511
		public SqlserverHadrDbMgrEnableDisable LogAccept { get; set; }

		// Token: 0x17007BE0 RID: 31712
		// (get) Token: 0x060192D0 RID: 103120 RVA: 0x0093231A File Offset: 0x0093051A
		// (set) Token: 0x060192D1 RID: 103121 RVA: 0x00932322 File Offset: 0x00930522
		public Guid GroupId { get; set; }

		// Token: 0x17007BE1 RID: 31713
		// (get) Token: 0x060192D2 RID: 103122 RVA: 0x0093232B File Offset: 0x0093052B
		// (set) Token: 0x060192D3 RID: 103123 RVA: 0x00932333 File Offset: 0x00930533
		public Guid ReplicaId { get; set; }

		// Token: 0x17007BE2 RID: 31714
		// (get) Token: 0x060192D4 RID: 103124 RVA: 0x0093233C File Offset: 0x0093053C
		// (set) Token: 0x060192D5 RID: 103125 RVA: 0x00932344 File Offset: 0x00930544
		public Guid AgDatabaseId { get; set; }

		// Token: 0x17007BE3 RID: 31715
		// (get) Token: 0x060192D6 RID: 103126 RVA: 0x0093234D File Offset: 0x0093054D
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_db_manager_db_startdb";
			}
		}

		// Token: 0x060192D7 RID: 103127 RVA: 0x00932354 File Offset: 0x00930554
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.LogAccept = (SqlserverHadrDbMgrEnableDisable)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.GroupId = Guid.Parse(value);
				return;
			case 3:
				this.ReplicaId = Guid.Parse(value);
				return;
			case 4:
				this.AgDatabaseId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
