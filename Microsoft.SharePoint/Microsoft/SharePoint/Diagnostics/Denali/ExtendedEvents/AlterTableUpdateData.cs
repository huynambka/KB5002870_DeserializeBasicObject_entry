using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002870 RID: 10352
	internal sealed class AlterTableUpdateData : SqlDenaliExtendedEvent
	{
		// Token: 0x1700775B RID: 30555
		// (get) Token: 0x060188F9 RID: 100601 RVA: 0x00927D82 File Offset: 0x00925F82
		// (set) Token: 0x060188FA RID: 100602 RVA: 0x00927D8A File Offset: 0x00925F8A
		public int ObjectId { get; set; }

		// Token: 0x1700775C RID: 30556
		// (get) Token: 0x060188FB RID: 100603 RVA: 0x00927D93 File Offset: 0x00925F93
		// (set) Token: 0x060188FC RID: 100604 RVA: 0x00927D9B File Offset: 0x00925F9B
		public SqlserverAlterTableUpdateDataReason Reason { get; set; }

		// Token: 0x1700775D RID: 30557
		// (get) Token: 0x060188FD RID: 100605 RVA: 0x00927DA4 File Offset: 0x00925FA4
		public override string EventName
		{
			get
			{
				return "sqlserver.alter_table_update_data";
			}
		}

		// Token: 0x060188FE RID: 100606 RVA: 0x00927DAC File Offset: 0x00925FAC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Reason = (SqlserverAlterTableUpdateDataReason)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
