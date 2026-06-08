using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B14 RID: 11028
	internal sealed class BrokerTransmissionObjectWorktableSaveBegin : SqlExtendedEvent
	{
		// Token: 0x1700863E RID: 34366
		// (get) Token: 0x0601A924 RID: 108836 RVA: 0x0094A334 File Offset: 0x00948534
		// (set) Token: 0x0601A925 RID: 108837 RVA: 0x0094A33C File Offset: 0x0094853C
		public ulong AsbId { get; set; }

		// Token: 0x1700863F RID: 34367
		// (get) Token: 0x0601A926 RID: 108838 RVA: 0x0094A345 File Offset: 0x00948545
		// (set) Token: 0x0601A927 RID: 108839 RVA: 0x0094A34D File Offset: 0x0094854D
		public uint DatabaseId { get; set; }

		// Token: 0x17008640 RID: 34368
		// (get) Token: 0x0601A928 RID: 108840 RVA: 0x0094A356 File Offset: 0x00948556
		// (set) Token: 0x0601A929 RID: 108841 RVA: 0x0094A35E File Offset: 0x0094855E
		public bool InitiatorFlag { get; set; }

		// Token: 0x17008641 RID: 34369
		// (get) Token: 0x0601A92A RID: 108842 RVA: 0x0094A367 File Offset: 0x00948567
		// (set) Token: 0x0601A92B RID: 108843 RVA: 0x0094A36F File Offset: 0x0094856F
		public ulong UniqueId { get; set; }

		// Token: 0x17008642 RID: 34370
		// (get) Token: 0x0601A92C RID: 108844 RVA: 0x0094A378 File Offset: 0x00948578
		// (set) Token: 0x0601A92D RID: 108845 RVA: 0x0094A380 File Offset: 0x00948580
		public Guid DialogId { get; set; }

		// Token: 0x17008643 RID: 34371
		// (get) Token: 0x0601A92E RID: 108846 RVA: 0x0094A389 File Offset: 0x00948589
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_object_worktable_save_begin";
			}
		}

		// Token: 0x0601A92F RID: 108847 RVA: 0x0094A390 File Offset: 0x00948590
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.AsbId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.InitiatorFlag = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.UniqueId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.DialogId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
