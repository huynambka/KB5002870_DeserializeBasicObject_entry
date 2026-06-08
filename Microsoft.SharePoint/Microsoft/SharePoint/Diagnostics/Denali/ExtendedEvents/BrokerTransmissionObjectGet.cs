using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028A4 RID: 10404
	internal sealed class BrokerTransmissionObjectGet : SqlDenaliExtendedEvent
	{
		// Token: 0x170078BA RID: 30906
		// (get) Token: 0x06018BEB RID: 101355 RVA: 0x0092AF18 File Offset: 0x00929118
		// (set) Token: 0x06018BEC RID: 101356 RVA: 0x0092AF20 File Offset: 0x00929120
		public ulong AsbId { get; set; }

		// Token: 0x170078BB RID: 30907
		// (get) Token: 0x06018BED RID: 101357 RVA: 0x0092AF29 File Offset: 0x00929129
		// (set) Token: 0x06018BEE RID: 101358 RVA: 0x0092AF31 File Offset: 0x00929131
		public uint DatabaseId { get; set; }

		// Token: 0x170078BC RID: 30908
		// (get) Token: 0x06018BEF RID: 101359 RVA: 0x0092AF3A File Offset: 0x0092913A
		// (set) Token: 0x06018BF0 RID: 101360 RVA: 0x0092AF42 File Offset: 0x00929142
		public bool InitiatorFlag { get; set; }

		// Token: 0x170078BD RID: 30909
		// (get) Token: 0x06018BF1 RID: 101361 RVA: 0x0092AF4B File Offset: 0x0092914B
		// (set) Token: 0x06018BF2 RID: 101362 RVA: 0x0092AF53 File Offset: 0x00929153
		public ulong UniqueId { get; set; }

		// Token: 0x170078BE RID: 30910
		// (get) Token: 0x06018BF3 RID: 101363 RVA: 0x0092AF5C File Offset: 0x0092915C
		// (set) Token: 0x06018BF4 RID: 101364 RVA: 0x0092AF64 File Offset: 0x00929164
		public bool IsFromWorktable { get; set; }

		// Token: 0x170078BF RID: 30911
		// (get) Token: 0x06018BF5 RID: 101365 RVA: 0x0092AF6D File Offset: 0x0092916D
		// (set) Token: 0x06018BF6 RID: 101366 RVA: 0x0092AF75 File Offset: 0x00929175
		public bool IsNewObject { get; set; }

		// Token: 0x170078C0 RID: 30912
		// (get) Token: 0x06018BF7 RID: 101367 RVA: 0x0092AF7E File Offset: 0x0092917E
		// (set) Token: 0x06018BF8 RID: 101368 RVA: 0x0092AF86 File Offset: 0x00929186
		public bool IsGetOnly { get; set; }

		// Token: 0x170078C1 RID: 30913
		// (get) Token: 0x06018BF9 RID: 101369 RVA: 0x0092AF8F File Offset: 0x0092918F
		// (set) Token: 0x06018BFA RID: 101370 RVA: 0x0092AF97 File Offset: 0x00929197
		public bool ExceptionOccurred { get; set; }

		// Token: 0x170078C2 RID: 30914
		// (get) Token: 0x06018BFB RID: 101371 RVA: 0x0092AFA0 File Offset: 0x009291A0
		// (set) Token: 0x06018BFC RID: 101372 RVA: 0x0092AFA8 File Offset: 0x009291A8
		public Guid DialogId { get; set; }

		// Token: 0x170078C3 RID: 30915
		// (get) Token: 0x06018BFD RID: 101373 RVA: 0x0092AFB1 File Offset: 0x009291B1
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_object_get";
			}
		}

		// Token: 0x06018BFE RID: 101374 RVA: 0x0092AFB8 File Offset: 0x009291B8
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
