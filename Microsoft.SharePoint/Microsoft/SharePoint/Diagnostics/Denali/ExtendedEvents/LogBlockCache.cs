using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002998 RID: 10648
	internal sealed class LogBlockCache : SqlDenaliExtendedEvent
	{
		// Token: 0x17007ED0 RID: 32464
		// (get) Token: 0x0601990B RID: 104715 RVA: 0x00938FE3 File Offset: 0x009371E3
		// (set) Token: 0x0601990C RID: 104716 RVA: 0x00938FEB File Offset: 0x009371EB
		public uint DatabaseId { get; set; }

		// Token: 0x17007ED1 RID: 32465
		// (get) Token: 0x0601990D RID: 104717 RVA: 0x00938FF4 File Offset: 0x009371F4
		// (set) Token: 0x0601990E RID: 104718 RVA: 0x00938FFC File Offset: 0x009371FC
		public ulong LogBlockId { get; set; }

		// Token: 0x17007ED2 RID: 32466
		// (get) Token: 0x0601990F RID: 104719 RVA: 0x00939005 File Offset: 0x00937205
		// (set) Token: 0x06019910 RID: 104720 RVA: 0x0093900D File Offset: 0x0093720D
		public ushort LogBlockSize { get; set; }

		// Token: 0x17007ED3 RID: 32467
		// (get) Token: 0x06019911 RID: 104721 RVA: 0x00939016 File Offset: 0x00937216
		// (set) Token: 0x06019912 RID: 104722 RVA: 0x0093901E File Offset: 0x0093721E
		public bool FromDisk { get; set; }

		// Token: 0x17007ED4 RID: 32468
		// (get) Token: 0x06019913 RID: 104723 RVA: 0x00939027 File Offset: 0x00937227
		// (set) Token: 0x06019914 RID: 104724 RVA: 0x0093902F File Offset: 0x0093722F
		public bool Incomplete { get; set; }

		// Token: 0x17007ED5 RID: 32469
		// (get) Token: 0x06019915 RID: 104725 RVA: 0x00939038 File Offset: 0x00937238
		// (set) Token: 0x06019916 RID: 104726 RVA: 0x00939040 File Offset: 0x00937240
		public bool IsReadAhead { get; set; }

		// Token: 0x17007ED6 RID: 32470
		// (get) Token: 0x06019917 RID: 104727 RVA: 0x00939049 File Offset: 0x00937249
		// (set) Token: 0x06019918 RID: 104728 RVA: 0x00939051 File Offset: 0x00937251
		public ulong PrivateConsumerId { get; set; }

		// Token: 0x17007ED7 RID: 32471
		// (get) Token: 0x06019919 RID: 104729 RVA: 0x0093905A File Offset: 0x0093725A
		// (set) Token: 0x0601991A RID: 104730 RVA: 0x00939062 File Offset: 0x00937262
		public string CacheBufferPointer { get; set; }

		// Token: 0x17007ED8 RID: 32472
		// (get) Token: 0x0601991B RID: 104731 RVA: 0x0093906B File Offset: 0x0093726B
		public override string EventName
		{
			get
			{
				return "sqlserver.log_block_cache";
			}
		}

		// Token: 0x0601991C RID: 104732 RVA: 0x00939074 File Offset: 0x00937274
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.LogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.LogBlockSize = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.FromDisk = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.Incomplete = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.IsReadAhead = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.PrivateConsumerId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.CacheBufferPointer = value;
				return;
			default:
				return;
			}
		}
	}
}
