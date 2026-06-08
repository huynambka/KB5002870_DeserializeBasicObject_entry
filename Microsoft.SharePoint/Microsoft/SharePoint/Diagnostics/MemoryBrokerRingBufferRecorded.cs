using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AD9 RID: 10969
	internal sealed class MemoryBrokerRingBufferRecorded : SqlExtendedEvent
	{
		// Token: 0x17008482 RID: 33922
		// (get) Token: 0x0601A571 RID: 107889 RVA: 0x009461B5 File Offset: 0x009443B5
		// (set) Token: 0x0601A572 RID: 107890 RVA: 0x009461BD File Offset: 0x009443BD
		public uint Id { get; set; }

		// Token: 0x17008483 RID: 33923
		// (get) Token: 0x0601A573 RID: 107891 RVA: 0x009461C6 File Offset: 0x009443C6
		// (set) Token: 0x0601A574 RID: 107892 RVA: 0x009461CE File Offset: 0x009443CE
		public ulong Timestamp { get; set; }

		// Token: 0x17008484 RID: 33924
		// (get) Token: 0x0601A575 RID: 107893 RVA: 0x009461D7 File Offset: 0x009443D7
		// (set) Token: 0x0601A576 RID: 107894 RVA: 0x009461DF File Offset: 0x009443DF
		public uint DeltaTime { get; set; }

		// Token: 0x17008485 RID: 33925
		// (get) Token: 0x0601A577 RID: 107895 RVA: 0x009461E8 File Offset: 0x009443E8
		// (set) Token: 0x0601A578 RID: 107896 RVA: 0x009461F0 File Offset: 0x009443F0
		public long MemoryRatio { get; set; }

		// Token: 0x17008486 RID: 33926
		// (get) Token: 0x0601A579 RID: 107897 RVA: 0x009461F9 File Offset: 0x009443F9
		// (set) Token: 0x0601A57A RID: 107898 RVA: 0x00946201 File Offset: 0x00944401
		public long NewTarget { get; set; }

		// Token: 0x17008487 RID: 33927
		// (get) Token: 0x0601A57B RID: 107899 RVA: 0x0094620A File Offset: 0x0094440A
		// (set) Token: 0x0601A57C RID: 107900 RVA: 0x00946212 File Offset: 0x00944412
		public long Overall { get; set; }

		// Token: 0x17008488 RID: 33928
		// (get) Token: 0x0601A57D RID: 107901 RVA: 0x0094621B File Offset: 0x0094441B
		// (set) Token: 0x0601A57E RID: 107902 RVA: 0x00946223 File Offset: 0x00944423
		public long Rate { get; set; }

		// Token: 0x17008489 RID: 33929
		// (get) Token: 0x0601A57F RID: 107903 RVA: 0x0094622C File Offset: 0x0094442C
		// (set) Token: 0x0601A580 RID: 107904 RVA: 0x00946234 File Offset: 0x00944434
		public long CurrentlyPredicated { get; set; }

		// Token: 0x1700848A RID: 33930
		// (get) Token: 0x0601A581 RID: 107905 RVA: 0x0094623D File Offset: 0x0094443D
		// (set) Token: 0x0601A582 RID: 107906 RVA: 0x00946245 File Offset: 0x00944445
		public long CurrentlyAllocated { get; set; }

		// Token: 0x1700848B RID: 33931
		// (get) Token: 0x0601A583 RID: 107907 RVA: 0x0094624E File Offset: 0x0094444E
		// (set) Token: 0x0601A584 RID: 107908 RVA: 0x00946256 File Offset: 0x00944456
		public long PreviouslyAllocated { get; set; }

		// Token: 0x1700848C RID: 33932
		// (get) Token: 0x0601A585 RID: 107909 RVA: 0x0094625F File Offset: 0x0094445F
		// (set) Token: 0x0601A586 RID: 107910 RVA: 0x00946267 File Offset: 0x00944467
		public string Broker { get; set; }

		// Token: 0x1700848D RID: 33933
		// (get) Token: 0x0601A587 RID: 107911 RVA: 0x00946270 File Offset: 0x00944470
		// (set) Token: 0x0601A588 RID: 107912 RVA: 0x00946278 File Offset: 0x00944478
		public string Notification { get; set; }

		// Token: 0x1700848E RID: 33934
		// (get) Token: 0x0601A589 RID: 107913 RVA: 0x00946281 File Offset: 0x00944481
		// (set) Token: 0x0601A58A RID: 107914 RVA: 0x00946289 File Offset: 0x00944489
		public long[] CallStack { get; set; }

		// Token: 0x1700848F RID: 33935
		// (get) Token: 0x0601A58B RID: 107915 RVA: 0x00946292 File Offset: 0x00944492
		public override string EventName
		{
			get
			{
				return "sqlos.memory_broker_ring_buffer_recorded";
			}
		}

		// Token: 0x0601A58C RID: 107916 RVA: 0x0094629C File Offset: 0x0094449C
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
