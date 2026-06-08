using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002860 RID: 10336
	internal sealed class SchedulerRingBufferRecorded : SqlDenaliExtendedEvent
	{
		// Token: 0x17007711 RID: 30481
		// (get) Token: 0x06018855 RID: 100437 RVA: 0x00927325 File Offset: 0x00925525
		// (set) Token: 0x06018856 RID: 100438 RVA: 0x0092732D File Offset: 0x0092552D
		public uint Id { get; set; }

		// Token: 0x17007712 RID: 30482
		// (get) Token: 0x06018857 RID: 100439 RVA: 0x00927336 File Offset: 0x00925536
		// (set) Token: 0x06018858 RID: 100440 RVA: 0x0092733E File Offset: 0x0092553E
		public ulong Timestamp { get; set; }

		// Token: 0x17007713 RID: 30483
		// (get) Token: 0x06018859 RID: 100441 RVA: 0x00927347 File Offset: 0x00925547
		// (set) Token: 0x0601885A RID: 100442 RVA: 0x0092734F File Offset: 0x0092554F
		public string SchedulerAddress { get; set; }

		// Token: 0x17007714 RID: 30484
		// (get) Token: 0x0601885B RID: 100443 RVA: 0x00927358 File Offset: 0x00925558
		// (set) Token: 0x0601885C RID: 100444 RVA: 0x00927360 File Offset: 0x00925560
		public ulong Ticks { get; set; }

		// Token: 0x17007715 RID: 30485
		// (get) Token: 0x0601885D RID: 100445 RVA: 0x00927369 File Offset: 0x00925569
		// (set) Token: 0x0601885E RID: 100446 RVA: 0x00927371 File Offset: 0x00925571
		public string SourceWorker { get; set; }

		// Token: 0x17007716 RID: 30486
		// (get) Token: 0x0601885F RID: 100447 RVA: 0x0092737A File Offset: 0x0092557A
		// (set) Token: 0x06018860 RID: 100448 RVA: 0x00927382 File Offset: 0x00925582
		public string TargetWorker { get; set; }

		// Token: 0x17007717 RID: 30487
		// (get) Token: 0x06018861 RID: 100449 RVA: 0x0092738B File Offset: 0x0092558B
		// (set) Token: 0x06018862 RID: 100450 RVA: 0x00927393 File Offset: 0x00925593
		public ulong WorkerSignalTime { get; set; }

		// Token: 0x17007718 RID: 30488
		// (get) Token: 0x06018863 RID: 100451 RVA: 0x0092739C File Offset: 0x0092559C
		// (set) Token: 0x06018864 RID: 100452 RVA: 0x009273A4 File Offset: 0x009255A4
		public uint DiskIoCompleted { get; set; }

		// Token: 0x17007719 RID: 30489
		// (get) Token: 0x06018865 RID: 100453 RVA: 0x009273AD File Offset: 0x009255AD
		// (set) Token: 0x06018866 RID: 100454 RVA: 0x009273B5 File Offset: 0x009255B5
		public uint TimerExpired { get; set; }

		// Token: 0x1700771A RID: 30490
		// (get) Token: 0x06018867 RID: 100455 RVA: 0x009273BE File Offset: 0x009255BE
		// (set) Token: 0x06018868 RID: 100456 RVA: 0x009273C6 File Offset: 0x009255C6
		public string Action { get; set; }

		// Token: 0x1700771B RID: 30491
		// (get) Token: 0x06018869 RID: 100457 RVA: 0x009273CF File Offset: 0x009255CF
		// (set) Token: 0x0601886A RID: 100458 RVA: 0x009273D7 File Offset: 0x009255D7
		public long[] CallStack { get; set; }

		// Token: 0x1700771C RID: 30492
		// (get) Token: 0x0601886B RID: 100459 RVA: 0x009273E0 File Offset: 0x009255E0
		public override string EventName
		{
			get
			{
				return "sqlos.scheduler_ring_buffer_recorded";
			}
		}

		// Token: 0x0601886C RID: 100460 RVA: 0x009273E8 File Offset: 0x009255E8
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
				this.SchedulerAddress = value;
				return;
			case 3:
				this.Ticks = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.SourceWorker = value;
				return;
			case 5:
				this.TargetWorker = value;
				return;
			case 6:
				this.WorkerSignalTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.DiskIoCompleted = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.TimerExpired = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.Action = value;
				return;
			case 10:
				this.CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
				return;
			default:
				return;
			}
		}
	}
}
