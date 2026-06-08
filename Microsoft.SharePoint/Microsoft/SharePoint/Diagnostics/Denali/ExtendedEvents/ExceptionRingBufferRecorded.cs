using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200283A RID: 10298
	internal sealed class ExceptionRingBufferRecorded : SqlDenaliExtendedEvent
	{
		// Token: 0x170075BA RID: 30138
		// (get) Token: 0x06018581 RID: 99713 RVA: 0x00924111 File Offset: 0x00922311
		// (set) Token: 0x06018582 RID: 99714 RVA: 0x00924119 File Offset: 0x00922319
		public uint Id { get; set; }

		// Token: 0x170075BB RID: 30139
		// (get) Token: 0x06018583 RID: 99715 RVA: 0x00924122 File Offset: 0x00922322
		// (set) Token: 0x06018584 RID: 99716 RVA: 0x0092412A File Offset: 0x0092232A
		public ulong Timestamp { get; set; }

		// Token: 0x170075BC RID: 30140
		// (get) Token: 0x06018585 RID: 99717 RVA: 0x00924133 File Offset: 0x00922333
		// (set) Token: 0x06018586 RID: 99718 RVA: 0x0092413B File Offset: 0x0092233B
		public string TaskAddress { get; set; }

		// Token: 0x170075BD RID: 30141
		// (get) Token: 0x06018587 RID: 99719 RVA: 0x00924144 File Offset: 0x00922344
		// (set) Token: 0x06018588 RID: 99720 RVA: 0x0092414C File Offset: 0x0092234C
		public int ErrorNumber { get; set; }

		// Token: 0x170075BE RID: 30142
		// (get) Token: 0x06018589 RID: 99721 RVA: 0x00924155 File Offset: 0x00922355
		// (set) Token: 0x0601858A RID: 99722 RVA: 0x0092415D File Offset: 0x0092235D
		public int Severity { get; set; }

		// Token: 0x170075BF RID: 30143
		// (get) Token: 0x0601858B RID: 99723 RVA: 0x00924166 File Offset: 0x00922366
		// (set) Token: 0x0601858C RID: 99724 RVA: 0x0092416E File Offset: 0x0092236E
		public int State { get; set; }

		// Token: 0x170075C0 RID: 30144
		// (get) Token: 0x0601858D RID: 99725 RVA: 0x00924177 File Offset: 0x00922377
		// (set) Token: 0x0601858E RID: 99726 RVA: 0x0092417F File Offset: 0x0092237F
		public bool UserDefined { get; set; }

		// Token: 0x170075C1 RID: 30145
		// (get) Token: 0x0601858F RID: 99727 RVA: 0x00924188 File Offset: 0x00922388
		// (set) Token: 0x06018590 RID: 99728 RVA: 0x00924190 File Offset: 0x00922390
		public SqlosExceptionOrigin Origin { get; set; }

		// Token: 0x170075C2 RID: 30146
		// (get) Token: 0x06018591 RID: 99729 RVA: 0x00924199 File Offset: 0x00922399
		// (set) Token: 0x06018592 RID: 99730 RVA: 0x009241A1 File Offset: 0x009223A1
		public long[] CallStack { get; set; }

		// Token: 0x170075C3 RID: 30147
		// (get) Token: 0x06018593 RID: 99731 RVA: 0x009241AA File Offset: 0x009223AA
		public override string EventName
		{
			get
			{
				return "sqlos.exception_ring_buffer_recorded";
			}
		}

		// Token: 0x06018594 RID: 99732 RVA: 0x009241B4 File Offset: 0x009223B4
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
				this.TaskAddress = value;
				return;
			case 3:
				this.ErrorNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.Severity = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.State = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.UserDefined = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.Origin = (SqlosExceptionOrigin)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
				return;
			default:
				return;
			}
		}
	}
}
