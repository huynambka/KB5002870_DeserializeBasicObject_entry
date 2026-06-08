using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029AF RID: 10671
	internal sealed class LogreaderApplyFilterProc : SqlDenaliExtendedEvent
	{
		// Token: 0x17007F60 RID: 32608
		// (get) Token: 0x06019A42 RID: 105026 RVA: 0x0093A4F7 File Offset: 0x009386F7
		// (set) Token: 0x06019A43 RID: 105027 RVA: 0x0093A4FF File Offset: 0x009386FF
		public uint DatabaseId { get; set; }

		// Token: 0x17007F61 RID: 32609
		// (get) Token: 0x06019A44 RID: 105028 RVA: 0x0093A508 File Offset: 0x00938708
		// (set) Token: 0x06019A45 RID: 105029 RVA: 0x0093A510 File Offset: 0x00938710
		public uint FilterProcId { get; set; }

		// Token: 0x17007F62 RID: 32610
		// (get) Token: 0x06019A46 RID: 105030 RVA: 0x0093A519 File Offset: 0x00938719
		// (set) Token: 0x06019A47 RID: 105031 RVA: 0x0093A521 File Offset: 0x00938721
		public bool UseRow { get; set; }

		// Token: 0x17007F63 RID: 32611
		// (get) Token: 0x06019A48 RID: 105032 RVA: 0x0093A52A File Offset: 0x0093872A
		// (set) Token: 0x06019A49 RID: 105033 RVA: 0x0093A532 File Offset: 0x00938732
		public string CurrentLsn { get; set; }

		// Token: 0x17007F64 RID: 32612
		// (get) Token: 0x06019A4A RID: 105034 RVA: 0x0093A53B File Offset: 0x0093873B
		public override string EventName
		{
			get
			{
				return "sqlserver.logreader_apply_filter_proc";
			}
		}

		// Token: 0x06019A4B RID: 105035 RVA: 0x0093A544 File Offset: 0x00938744
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.FilterProcId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.UseRow = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.CurrentLsn = value;
				return;
			default:
				return;
			}
		}
	}
}
