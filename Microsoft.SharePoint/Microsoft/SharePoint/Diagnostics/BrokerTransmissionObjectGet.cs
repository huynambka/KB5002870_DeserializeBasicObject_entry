using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B11 RID: 11025
	internal sealed class BrokerTransmissionObjectGet : SqlExtendedEvent
	{
		// Token: 0x17008627 RID: 34343
		// (get) Token: 0x0601A8F3 RID: 108787 RVA: 0x00949FC8 File Offset: 0x009481C8
		// (set) Token: 0x0601A8F4 RID: 108788 RVA: 0x00949FD0 File Offset: 0x009481D0
		public ulong AsbId { get; set; }

		// Token: 0x17008628 RID: 34344
		// (get) Token: 0x0601A8F5 RID: 108789 RVA: 0x00949FD9 File Offset: 0x009481D9
		// (set) Token: 0x0601A8F6 RID: 108790 RVA: 0x00949FE1 File Offset: 0x009481E1
		public uint DatabaseId { get; set; }

		// Token: 0x17008629 RID: 34345
		// (get) Token: 0x0601A8F7 RID: 108791 RVA: 0x00949FEA File Offset: 0x009481EA
		// (set) Token: 0x0601A8F8 RID: 108792 RVA: 0x00949FF2 File Offset: 0x009481F2
		public bool InitiatorFlag { get; set; }

		// Token: 0x1700862A RID: 34346
		// (get) Token: 0x0601A8F9 RID: 108793 RVA: 0x00949FFB File Offset: 0x009481FB
		// (set) Token: 0x0601A8FA RID: 108794 RVA: 0x0094A003 File Offset: 0x00948203
		public ulong UniqueId { get; set; }

		// Token: 0x1700862B RID: 34347
		// (get) Token: 0x0601A8FB RID: 108795 RVA: 0x0094A00C File Offset: 0x0094820C
		// (set) Token: 0x0601A8FC RID: 108796 RVA: 0x0094A014 File Offset: 0x00948214
		public bool IsFromWorktable { get; set; }

		// Token: 0x1700862C RID: 34348
		// (get) Token: 0x0601A8FD RID: 108797 RVA: 0x0094A01D File Offset: 0x0094821D
		// (set) Token: 0x0601A8FE RID: 108798 RVA: 0x0094A025 File Offset: 0x00948225
		public bool IsNewObject { get; set; }

		// Token: 0x1700862D RID: 34349
		// (get) Token: 0x0601A8FF RID: 108799 RVA: 0x0094A02E File Offset: 0x0094822E
		// (set) Token: 0x0601A900 RID: 108800 RVA: 0x0094A036 File Offset: 0x00948236
		public bool IsGetOnly { get; set; }

		// Token: 0x1700862E RID: 34350
		// (get) Token: 0x0601A901 RID: 108801 RVA: 0x0094A03F File Offset: 0x0094823F
		// (set) Token: 0x0601A902 RID: 108802 RVA: 0x0094A047 File Offset: 0x00948247
		public bool ExceptionOccurred { get; set; }

		// Token: 0x1700862F RID: 34351
		// (get) Token: 0x0601A903 RID: 108803 RVA: 0x0094A050 File Offset: 0x00948250
		// (set) Token: 0x0601A904 RID: 108804 RVA: 0x0094A058 File Offset: 0x00948258
		public Guid DialogId { get; set; }

		// Token: 0x17008630 RID: 34352
		// (get) Token: 0x0601A905 RID: 108805 RVA: 0x0094A061 File Offset: 0x00948261
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_object_get";
			}
		}

		// Token: 0x0601A906 RID: 108806 RVA: 0x0094A068 File Offset: 0x00948268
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
				this.IsFromWorktable = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.IsNewObject = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.IsGetOnly = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.ExceptionOccurred = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.DialogId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
