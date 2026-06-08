using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AD2 RID: 10962
	internal sealed class ExceptionRingBufferRecorded : SqlExtendedEvent
	{
		// Token: 0x1700845F RID: 33887
		// (get) Token: 0x0601A524 RID: 107812 RVA: 0x00945CA1 File Offset: 0x00943EA1
		// (set) Token: 0x0601A525 RID: 107813 RVA: 0x00945CA9 File Offset: 0x00943EA9
		public uint Id { get; set; }

		// Token: 0x17008460 RID: 33888
		// (get) Token: 0x0601A526 RID: 107814 RVA: 0x00945CB2 File Offset: 0x00943EB2
		// (set) Token: 0x0601A527 RID: 107815 RVA: 0x00945CBA File Offset: 0x00943EBA
		public ulong Timestamp { get; set; }

		// Token: 0x17008461 RID: 33889
		// (get) Token: 0x0601A528 RID: 107816 RVA: 0x00945CC3 File Offset: 0x00943EC3
		// (set) Token: 0x0601A529 RID: 107817 RVA: 0x00945CCB File Offset: 0x00943ECB
		public long TaskAddress { get; set; }

		// Token: 0x17008462 RID: 33890
		// (get) Token: 0x0601A52A RID: 107818 RVA: 0x00945CD4 File Offset: 0x00943ED4
		// (set) Token: 0x0601A52B RID: 107819 RVA: 0x00945CDC File Offset: 0x00943EDC
		public int Error { get; set; }

		// Token: 0x17008463 RID: 33891
		// (get) Token: 0x0601A52C RID: 107820 RVA: 0x00945CE5 File Offset: 0x00943EE5
		// (set) Token: 0x0601A52D RID: 107821 RVA: 0x00945CED File Offset: 0x00943EED
		public int Severity { get; set; }

		// Token: 0x17008464 RID: 33892
		// (get) Token: 0x0601A52E RID: 107822 RVA: 0x00945CF6 File Offset: 0x00943EF6
		// (set) Token: 0x0601A52F RID: 107823 RVA: 0x00945CFE File Offset: 0x00943EFE
		public int State { get; set; }

		// Token: 0x17008465 RID: 33893
		// (get) Token: 0x0601A530 RID: 107824 RVA: 0x00945D07 File Offset: 0x00943F07
		// (set) Token: 0x0601A531 RID: 107825 RVA: 0x00945D0F File Offset: 0x00943F0F
		public bool UserDefined { get; set; }

		// Token: 0x17008466 RID: 33894
		// (get) Token: 0x0601A532 RID: 107826 RVA: 0x00945D18 File Offset: 0x00943F18
		// (set) Token: 0x0601A533 RID: 107827 RVA: 0x00945D20 File Offset: 0x00943F20
		public long[] CallStack { get; set; }

		// Token: 0x17008467 RID: 33895
		// (get) Token: 0x0601A534 RID: 107828 RVA: 0x00945D29 File Offset: 0x00943F29
		public override string EventName
		{
			get
			{
				return "sqlos.exception_ring_buffer_recorded";
			}
		}

		// Token: 0x0601A535 RID: 107829 RVA: 0x00945D30 File Offset: 0x00943F30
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
				this.TaskAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.Error = Convert.ToInt32(value, CultureInfo.InvariantCulture);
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
				this.CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
				return;
			default:
				return;
			}
		}
	}
}
