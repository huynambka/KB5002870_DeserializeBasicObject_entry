using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028A2 RID: 10402
	internal sealed class BrokerTransmissionObjectDeleteBegin : SqlDenaliExtendedEvent
	{
		// Token: 0x170078AD RID: 30893
		// (get) Token: 0x06018BCF RID: 101327 RVA: 0x0092AD2A File Offset: 0x00928F2A
		// (set) Token: 0x06018BD0 RID: 101328 RVA: 0x0092AD32 File Offset: 0x00928F32
		public ulong AsbId { get; set; }

		// Token: 0x170078AE RID: 30894
		// (get) Token: 0x06018BD1 RID: 101329 RVA: 0x0092AD3B File Offset: 0x00928F3B
		// (set) Token: 0x06018BD2 RID: 101330 RVA: 0x0092AD43 File Offset: 0x00928F43
		public uint DatabaseId { get; set; }

		// Token: 0x170078AF RID: 30895
		// (get) Token: 0x06018BD3 RID: 101331 RVA: 0x0092AD4C File Offset: 0x00928F4C
		// (set) Token: 0x06018BD4 RID: 101332 RVA: 0x0092AD54 File Offset: 0x00928F54
		public bool InitiatorFlag { get; set; }

		// Token: 0x170078B0 RID: 30896
		// (get) Token: 0x06018BD5 RID: 101333 RVA: 0x0092AD5D File Offset: 0x00928F5D
		// (set) Token: 0x06018BD6 RID: 101334 RVA: 0x0092AD65 File Offset: 0x00928F65
		public ulong UniqueId { get; set; }

		// Token: 0x170078B1 RID: 30897
		// (get) Token: 0x06018BD7 RID: 101335 RVA: 0x0092AD6E File Offset: 0x00928F6E
		// (set) Token: 0x06018BD8 RID: 101336 RVA: 0x0092AD76 File Offset: 0x00928F76
		public Guid DialogId { get; set; }

		// Token: 0x170078B2 RID: 30898
		// (get) Token: 0x06018BD9 RID: 101337 RVA: 0x0092AD7F File Offset: 0x00928F7F
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_object_delete_begin";
			}
		}

		// Token: 0x06018BDA RID: 101338 RVA: 0x0092AD88 File Offset: 0x00928F88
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
