using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200299C RID: 10652
	internal sealed class LogBlocksUncache : SqlDenaliExtendedEvent
	{
		// Token: 0x17007EE8 RID: 32488
		// (get) Token: 0x0601993F RID: 104767 RVA: 0x0093937F File Offset: 0x0093757F
		// (set) Token: 0x06019940 RID: 104768 RVA: 0x00939387 File Offset: 0x00937587
		public uint DatabaseId { get; set; }

		// Token: 0x17007EE9 RID: 32489
		// (get) Token: 0x06019941 RID: 104769 RVA: 0x00939390 File Offset: 0x00937590
		// (set) Token: 0x06019942 RID: 104770 RVA: 0x00939398 File Offset: 0x00937598
		public ulong StartLogBlockId { get; set; }

		// Token: 0x17007EEA RID: 32490
		// (get) Token: 0x06019943 RID: 104771 RVA: 0x009393A1 File Offset: 0x009375A1
		// (set) Token: 0x06019944 RID: 104772 RVA: 0x009393A9 File Offset: 0x009375A9
		public ulong LastLogBlockId { get; set; }

		// Token: 0x17007EEB RID: 32491
		// (get) Token: 0x06019945 RID: 104773 RVA: 0x009393B2 File Offset: 0x009375B2
		// (set) Token: 0x06019946 RID: 104774 RVA: 0x009393BA File Offset: 0x009375BA
		public ulong PrivateConsumerId { get; set; }

		// Token: 0x17007EEC RID: 32492
		// (get) Token: 0x06019947 RID: 104775 RVA: 0x009393C3 File Offset: 0x009375C3
		// (set) Token: 0x06019948 RID: 104776 RVA: 0x009393CB File Offset: 0x009375CB
		public ushort Weight { get; set; }

		// Token: 0x17007EED RID: 32493
		// (get) Token: 0x06019949 RID: 104777 RVA: 0x009393D4 File Offset: 0x009375D4
		// (set) Token: 0x0601994A RID: 104778 RVA: 0x009393DC File Offset: 0x009375DC
		public string CacheBufferPointer { get; set; }

		// Token: 0x17007EEE RID: 32494
		// (get) Token: 0x0601994B RID: 104779 RVA: 0x009393E5 File Offset: 0x009375E5
		public override string EventName
		{
			get
			{
				return "sqlserver.log_blocks_uncache";
			}
		}

		// Token: 0x0601994C RID: 104780 RVA: 0x009393EC File Offset: 0x009375EC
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
				this.LastLogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.PrivateConsumerId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.Weight = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.CacheBufferPointer = value;
				return;
			default:
				return;
			}
		}
	}
}
