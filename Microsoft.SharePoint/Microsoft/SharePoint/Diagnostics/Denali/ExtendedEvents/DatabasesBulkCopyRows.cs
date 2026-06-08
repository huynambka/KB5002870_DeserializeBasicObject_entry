using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028E6 RID: 10470
	internal sealed class DatabasesBulkCopyRows : SqlDenaliExtendedEvent
	{
		// Token: 0x170079FC RID: 31228
		// (get) Token: 0x06018EB1 RID: 102065 RVA: 0x0092DE0B File Offset: 0x0092C00B
		// (set) Token: 0x06018EB2 RID: 102066 RVA: 0x0092DE13 File Offset: 0x0092C013
		public ulong Count { get; set; }

		// Token: 0x170079FD RID: 31229
		// (get) Token: 0x06018EB3 RID: 102067 RVA: 0x0092DE1C File Offset: 0x0092C01C
		// (set) Token: 0x06018EB4 RID: 102068 RVA: 0x0092DE24 File Offset: 0x0092C024
		public long Increment { get; set; }

		// Token: 0x170079FE RID: 31230
		// (get) Token: 0x06018EB5 RID: 102069 RVA: 0x0092DE2D File Offset: 0x0092C02D
		// (set) Token: 0x06018EB6 RID: 102070 RVA: 0x0092DE35 File Offset: 0x0092C035
		public uint DatabaseId { get; set; }

		// Token: 0x170079FF RID: 31231
		// (get) Token: 0x06018EB7 RID: 102071 RVA: 0x0092DE3E File Offset: 0x0092C03E
		public override string EventName
		{
			get
			{
				return "sqlserver.databases_bulk_copy_rows";
			}
		}

		// Token: 0x06018EB8 RID: 102072 RVA: 0x0092DE48 File Offset: 0x0092C048
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Increment = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
