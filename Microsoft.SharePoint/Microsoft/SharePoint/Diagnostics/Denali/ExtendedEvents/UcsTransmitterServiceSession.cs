using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A84 RID: 10884
	internal sealed class UcsTransmitterServiceSession : SqlDenaliExtendedEvent
	{
		// Token: 0x17008407 RID: 33799
		// (get) Token: 0x0601A465 RID: 107621 RVA: 0x00945049 File Offset: 0x00943249
		// (set) Token: 0x0601A466 RID: 107622 RVA: 0x00945051 File Offset: 0x00943251
		public UcsTransmitterServiceSessionOperation Operation { get; set; }

		// Token: 0x17008408 RID: 33800
		// (get) Token: 0x0601A467 RID: 107623 RVA: 0x0094505A File Offset: 0x0094325A
		// (set) Token: 0x0601A468 RID: 107624 RVA: 0x00945062 File Offset: 0x00943262
		public string ServiceAddress { get; set; }

		// Token: 0x17008409 RID: 33801
		// (get) Token: 0x0601A469 RID: 107625 RVA: 0x0094506B File Offset: 0x0094326B
		// (set) Token: 0x0601A46A RID: 107626 RVA: 0x00945073 File Offset: 0x00943273
		public ulong ServiceId { get; set; }

		// Token: 0x1700840A RID: 33802
		// (get) Token: 0x0601A46B RID: 107627 RVA: 0x0094507C File Offset: 0x0094327C
		// (set) Token: 0x0601A46C RID: 107628 RVA: 0x00945084 File Offset: 0x00943284
		public ulong LocalKey { get; set; }

		// Token: 0x1700840B RID: 33803
		// (get) Token: 0x0601A46D RID: 107629 RVA: 0x0094508D File Offset: 0x0094328D
		// (set) Token: 0x0601A46E RID: 107630 RVA: 0x00945095 File Offset: 0x00943295
		public string SessionAddress { get; set; }

		// Token: 0x1700840C RID: 33804
		// (get) Token: 0x0601A46F RID: 107631 RVA: 0x0094509E File Offset: 0x0094329E
		// (set) Token: 0x0601A470 RID: 107632 RVA: 0x009450A6 File Offset: 0x009432A6
		public bool SessionInitiator { get; set; }

		// Token: 0x1700840D RID: 33805
		// (get) Token: 0x0601A471 RID: 107633 RVA: 0x009450AF File Offset: 0x009432AF
		// (set) Token: 0x0601A472 RID: 107634 RVA: 0x009450B7 File Offset: 0x009432B7
		public int NumMessages { get; set; }

		// Token: 0x1700840E RID: 33806
		// (get) Token: 0x0601A473 RID: 107635 RVA: 0x009450C0 File Offset: 0x009432C0
		// (set) Token: 0x0601A474 RID: 107636 RVA: 0x009450C8 File Offset: 0x009432C8
		public int NumSessions { get; set; }

		// Token: 0x1700840F RID: 33807
		// (get) Token: 0x0601A475 RID: 107637 RVA: 0x009450D1 File Offset: 0x009432D1
		// (set) Token: 0x0601A476 RID: 107638 RVA: 0x009450D9 File Offset: 0x009432D9
		public UcsEndpointType EndpointType { get; set; }

		// Token: 0x17008410 RID: 33808
		// (get) Token: 0x0601A477 RID: 107639 RVA: 0x009450E2 File Offset: 0x009432E2
		// (set) Token: 0x0601A478 RID: 107640 RVA: 0x009450EA File Offset: 0x009432EA
		public Guid SessionId { get; set; }

		// Token: 0x17008411 RID: 33809
		// (get) Token: 0x0601A479 RID: 107641 RVA: 0x009450F3 File Offset: 0x009432F3
		// (set) Token: 0x0601A47A RID: 107642 RVA: 0x009450FB File Offset: 0x009432FB
		public string ServiceName { get; set; }

		// Token: 0x17008412 RID: 33810
		// (get) Token: 0x0601A47B RID: 107643 RVA: 0x00945104 File Offset: 0x00943304
		// (set) Token: 0x0601A47C RID: 107644 RVA: 0x0094510C File Offset: 0x0094330C
		public string ServiceInstance { get; set; }

		// Token: 0x17008413 RID: 33811
		// (get) Token: 0x0601A47D RID: 107645 RVA: 0x00945115 File Offset: 0x00943315
		public override string EventName
		{
			get
			{
				return "ucs.ucs_transmitter_service_session";
			}
		}

		// Token: 0x0601A47E RID: 107646 RVA: 0x0094511C File Offset: 0x0094331C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Operation = (UcsTransmitterServiceSessionOperation)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ServiceAddress = value;
				return;
			case 2:
				this.ServiceId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.LocalKey = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.SessionAddress = value;
				return;
			case 5:
				this.SessionInitiator = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.NumMessages = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.NumSessions = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.EndpointType = (UcsEndpointType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.SessionId = Guid.Parse(value);
				return;
			case 10:
				this.ServiceName = value;
				return;
			case 11:
				this.ServiceInstance = value;
				return;
			default:
				return;
			}
		}
	}
}
