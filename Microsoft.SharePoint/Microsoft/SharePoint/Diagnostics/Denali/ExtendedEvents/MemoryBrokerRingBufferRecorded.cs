using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002847 RID: 10311
	internal sealed class MemoryBrokerRingBufferRecorded : SqlDenaliExtendedEvent
	{
		// Token: 0x17007626 RID: 30246
		// (get) Token: 0x06018666 RID: 99942 RVA: 0x00925092 File Offset: 0x00923292
		// (set) Token: 0x06018667 RID: 99943 RVA: 0x0092509A File Offset: 0x0092329A
		public uint Id { get; set; }

		// Token: 0x17007627 RID: 30247
		// (get) Token: 0x06018668 RID: 99944 RVA: 0x009250A3 File Offset: 0x009232A3
		// (set) Token: 0x06018669 RID: 99945 RVA: 0x009250AB File Offset: 0x009232AB
		public ulong Timestamp { get; set; }

		// Token: 0x17007628 RID: 30248
		// (get) Token: 0x0601866A RID: 99946 RVA: 0x009250B4 File Offset: 0x009232B4
		// (set) Token: 0x0601866B RID: 99947 RVA: 0x009250BC File Offset: 0x009232BC
		public uint DeltaTime { get; set; }

		// Token: 0x17007629 RID: 30249
		// (get) Token: 0x0601866C RID: 99948 RVA: 0x009250C5 File Offset: 0x009232C5
		// (set) Token: 0x0601866D RID: 99949 RVA: 0x009250CD File Offset: 0x009232CD
		public long MemoryRatio { get; set; }

		// Token: 0x1700762A RID: 30250
		// (get) Token: 0x0601866E RID: 99950 RVA: 0x009250D6 File Offset: 0x009232D6
		// (set) Token: 0x0601866F RID: 99951 RVA: 0x009250DE File Offset: 0x009232DE
		public long NewTarget { get; set; }

		// Token: 0x1700762B RID: 30251
		// (get) Token: 0x06018670 RID: 99952 RVA: 0x009250E7 File Offset: 0x009232E7
		// (set) Token: 0x06018671 RID: 99953 RVA: 0x009250EF File Offset: 0x009232EF
		public long Overall { get; set; }

		// Token: 0x1700762C RID: 30252
		// (get) Token: 0x06018672 RID: 99954 RVA: 0x009250F8 File Offset: 0x009232F8
		// (set) Token: 0x06018673 RID: 99955 RVA: 0x00925100 File Offset: 0x00923300
		public long Rate { get; set; }

		// Token: 0x1700762D RID: 30253
		// (get) Token: 0x06018674 RID: 99956 RVA: 0x00925109 File Offset: 0x00923309
		// (set) Token: 0x06018675 RID: 99957 RVA: 0x00925111 File Offset: 0x00923311
		public long CurrentlyPredicated { get; set; }

		// Token: 0x1700762E RID: 30254
		// (get) Token: 0x06018676 RID: 99958 RVA: 0x0092511A File Offset: 0x0092331A
		// (set) Token: 0x06018677 RID: 99959 RVA: 0x00925122 File Offset: 0x00923322
		public long CurrentlyAllocated { get; set; }

		// Token: 0x1700762F RID: 30255
		// (get) Token: 0x06018678 RID: 99960 RVA: 0x0092512B File Offset: 0x0092332B
		// (set) Token: 0x06018679 RID: 99961 RVA: 0x00925133 File Offset: 0x00923333
		public long PreviouslyAllocated { get; set; }

		// Token: 0x17007630 RID: 30256
		// (get) Token: 0x0601867A RID: 99962 RVA: 0x0092513C File Offset: 0x0092333C
		// (set) Token: 0x0601867B RID: 99963 RVA: 0x00925144 File Offset: 0x00923344
		public string Broker { get; set; }

		// Token: 0x17007631 RID: 30257
		// (get) Token: 0x0601867C RID: 99964 RVA: 0x0092514D File Offset: 0x0092334D
		// (set) Token: 0x0601867D RID: 99965 RVA: 0x00925155 File Offset: 0x00923355
		public string Notification { get; set; }

		// Token: 0x17007632 RID: 30258
		// (get) Token: 0x0601867E RID: 99966 RVA: 0x0092515E File Offset: 0x0092335E
		// (set) Token: 0x0601867F RID: 99967 RVA: 0x00925166 File Offset: 0x00923366
		public long[] CallStack { get; set; }

		// Token: 0x17007633 RID: 30259
		// (get) Token: 0x06018680 RID: 99968 RVA: 0x0092516F File Offset: 0x0092336F
		public override string EventName
		{
			get
			{
				return "sqlos.memory_broker_ring_buffer_recorded";
			}
		}

		// Token: 0x06018681 RID: 99969 RVA: 0x00925178 File Offset: 0x00923378
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Id = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Timestamp = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.DeltaTime = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.MemoryRatio = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.NewTarget = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.Overall = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.Rate = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.CurrentlyPredicated = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.CurrentlyAllocated = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.PreviouslyAllocated = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.Broker = value;
				return;
			case 11:
				this.Notification = value;
				return;
			case 12:
				this.CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
				return;
			default:
				return;
			}
		}
	}
}
