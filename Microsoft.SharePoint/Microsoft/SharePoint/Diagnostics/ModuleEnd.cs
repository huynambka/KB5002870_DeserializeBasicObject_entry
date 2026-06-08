using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BB0 RID: 11184
	internal sealed class ModuleEnd : SqlExtendedEvent
	{
		// Token: 0x17008990 RID: 35216
		// (get) Token: 0x0601B064 RID: 110692 RVA: 0x00951E7F File Offset: 0x0095007F
		// (set) Token: 0x0601B065 RID: 110693 RVA: 0x00951E87 File Offset: 0x00950087
		public ushort SourceDatabaseId { get; set; }

		// Token: 0x17008991 RID: 35217
		// (get) Token: 0x0601B066 RID: 110694 RVA: 0x00951E90 File Offset: 0x00950090
		// (set) Token: 0x0601B067 RID: 110695 RVA: 0x00951E98 File Offset: 0x00950098
		public int ObjectId { get; set; }

		// Token: 0x17008992 RID: 35218
		// (get) Token: 0x0601B068 RID: 110696 RVA: 0x00951EA1 File Offset: 0x009500A1
		// (set) Token: 0x0601B069 RID: 110697 RVA: 0x00951EA9 File Offset: 0x009500A9
		public ulong Duration { get; set; }

		// Token: 0x17008993 RID: 35219
		// (get) Token: 0x0601B06A RID: 110698 RVA: 0x00951EB2 File Offset: 0x009500B2
		// (set) Token: 0x0601B06B RID: 110699 RVA: 0x00951EBA File Offset: 0x009500BA
		public ulong RowCount { get; set; }

		// Token: 0x17008994 RID: 35220
		// (get) Token: 0x0601B06C RID: 110700 RVA: 0x00951EC3 File Offset: 0x009500C3
		// (set) Token: 0x0601B06D RID: 110701 RVA: 0x00951ECB File Offset: 0x009500CB
		public string ObjectType { get; set; }

		// Token: 0x17008995 RID: 35221
		// (get) Token: 0x0601B06E RID: 110702 RVA: 0x00951ED4 File Offset: 0x009500D4
		// (set) Token: 0x0601B06F RID: 110703 RVA: 0x00951EDC File Offset: 0x009500DC
		public string ObjectName { get; set; }

		// Token: 0x17008996 RID: 35222
		// (get) Token: 0x0601B070 RID: 110704 RVA: 0x00951EE5 File Offset: 0x009500E5
		public override string EventName
		{
			get
			{
				return "sqlserver.module_end";
			}
		}

		// Token: 0x0601B071 RID: 110705 RVA: 0x00951EEC File Offset: 0x009500EC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.SourceDatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.RowCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.ObjectType = value;
				return;
			case 5:
				this.ObjectName = value;
				return;
			default:
				return;
			}
		}
	}
}
