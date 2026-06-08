using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028FF RID: 10495
	internal sealed class DiskLogReadIgnore : SqlDenaliExtendedEvent
	{
		// Token: 0x17007A75 RID: 31349
		// (get) Token: 0x06018FBC RID: 102332 RVA: 0x0092F025 File Offset: 0x0092D225
		// (set) Token: 0x06018FBD RID: 102333 RVA: 0x0092F02D File Offset: 0x0092D22D
		public uint DatabaseId { get; set; }

		// Token: 0x17007A76 RID: 31350
		// (get) Token: 0x06018FBE RID: 102334 RVA: 0x0092F036 File Offset: 0x0092D236
		// (set) Token: 0x06018FBF RID: 102335 RVA: 0x0092F03E File Offset: 0x0092D23E
		public ulong StartLogBlockId { get; set; }

		// Token: 0x17007A77 RID: 31351
		// (get) Token: 0x06018FC0 RID: 102336 RVA: 0x0092F047 File Offset: 0x0092D247
		// (set) Token: 0x06018FC1 RID: 102337 RVA: 0x0092F04F File Offset: 0x0092D24F
		public bool IsReadAhead { get; set; }

		// Token: 0x17007A78 RID: 31352
		// (get) Token: 0x06018FC2 RID: 102338 RVA: 0x0092F058 File Offset: 0x0092D258
		// (set) Token: 0x06018FC3 RID: 102339 RVA: 0x0092F060 File Offset: 0x0092D260
		public ulong PrivateConsumerId { get; set; }

		// Token: 0x17007A79 RID: 31353
		// (get) Token: 0x06018FC4 RID: 102340 RVA: 0x0092F069 File Offset: 0x0092D269
		public override string EventName
		{
			get
			{
				return "sqlserver.disk_log_read_ignore";
			}
		}

		// Token: 0x06018FC5 RID: 102341 RVA: 0x0092F070 File Offset: 0x0092D270
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.StartLogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.IsReadAhead = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.PrivateConsumerId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
