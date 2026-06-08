using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028A3 RID: 10403
	internal sealed class BrokerTransmissionObjectDeleteEnd : SqlDenaliExtendedEvent
	{
		// Token: 0x170078B3 RID: 30899
		// (get) Token: 0x06018BDC RID: 101340 RVA: 0x0092AE0E File Offset: 0x0092900E
		// (set) Token: 0x06018BDD RID: 101341 RVA: 0x0092AE16 File Offset: 0x00929016
		public ulong AsbId { get; set; }

		// Token: 0x170078B4 RID: 30900
		// (get) Token: 0x06018BDE RID: 101342 RVA: 0x0092AE1F File Offset: 0x0092901F
		// (set) Token: 0x06018BDF RID: 101343 RVA: 0x0092AE27 File Offset: 0x00929027
		public uint DatabaseId { get; set; }

		// Token: 0x170078B5 RID: 30901
		// (get) Token: 0x06018BE0 RID: 101344 RVA: 0x0092AE30 File Offset: 0x00929030
		// (set) Token: 0x06018BE1 RID: 101345 RVA: 0x0092AE38 File Offset: 0x00929038
		public bool InitiatorFlag { get; set; }

		// Token: 0x170078B6 RID: 30902
		// (get) Token: 0x06018BE2 RID: 101346 RVA: 0x0092AE41 File Offset: 0x00929041
		// (set) Token: 0x06018BE3 RID: 101347 RVA: 0x0092AE49 File Offset: 0x00929049
		public ulong UniqueId { get; set; }

		// Token: 0x170078B7 RID: 30903
		// (get) Token: 0x06018BE4 RID: 101348 RVA: 0x0092AE52 File Offset: 0x00929052
		// (set) Token: 0x06018BE5 RID: 101349 RVA: 0x0092AE5A File Offset: 0x0092905A
		public bool RemovedFromWorktable { get; set; }

		// Token: 0x170078B8 RID: 30904
		// (get) Token: 0x06018BE6 RID: 101350 RVA: 0x0092AE63 File Offset: 0x00929063
		// (set) Token: 0x06018BE7 RID: 101351 RVA: 0x0092AE6B File Offset: 0x0092906B
		public Guid DialogId { get; set; }

		// Token: 0x170078B9 RID: 30905
		// (get) Token: 0x06018BE8 RID: 101352 RVA: 0x0092AE74 File Offset: 0x00929074
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_object_delete_end";
			}
		}

		// Token: 0x06018BE9 RID: 101353 RVA: 0x0092AE7C File Offset: 0x0092907C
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
				this.RemovedFromWorktable = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.DialogId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
