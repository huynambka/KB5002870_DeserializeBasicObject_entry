using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AF7 RID: 10999
	internal sealed class WaitInfoExternal : SqlExtendedEvent
	{
		// Token: 0x17008576 RID: 34166
		// (get) Token: 0x0601A777 RID: 108407 RVA: 0x0094862B File Offset: 0x0094682B
		// (set) Token: 0x0601A778 RID: 108408 RVA: 0x00948633 File Offset: 0x00946833
		public SqlosWaitTypes WaitType { get; set; }

		// Token: 0x17008577 RID: 34167
		// (get) Token: 0x0601A779 RID: 108409 RVA: 0x0094863C File Offset: 0x0094683C
		// (set) Token: 0x0601A77A RID: 108410 RVA: 0x00948644 File Offset: 0x00946844
		public SqlosEventOpcode Opcode { get; set; }

		// Token: 0x17008578 RID: 34168
		// (get) Token: 0x0601A77B RID: 108411 RVA: 0x0094864D File Offset: 0x0094684D
		// (set) Token: 0x0601A77C RID: 108412 RVA: 0x00948655 File Offset: 0x00946855
		public ulong Duration { get; set; }

		// Token: 0x17008579 RID: 34169
		// (get) Token: 0x0601A77D RID: 108413 RVA: 0x0094865E File Offset: 0x0094685E
		// (set) Token: 0x0601A77E RID: 108414 RVA: 0x00948666 File Offset: 0x00946866
		public ulong MaxDuration { get; set; }

		// Token: 0x1700857A RID: 34170
		// (get) Token: 0x0601A77F RID: 108415 RVA: 0x0094866F File Offset: 0x0094686F
		// (set) Token: 0x0601A780 RID: 108416 RVA: 0x00948677 File Offset: 0x00946877
		public ulong TotalDuration { get; set; }

		// Token: 0x1700857B RID: 34171
		// (get) Token: 0x0601A781 RID: 108417 RVA: 0x00948680 File Offset: 0x00946880
		// (set) Token: 0x0601A782 RID: 108418 RVA: 0x00948688 File Offset: 0x00946888
		public ulong CompletedCount { get; set; }

		// Token: 0x1700857C RID: 34172
		// (get) Token: 0x0601A783 RID: 108419 RVA: 0x00948691 File Offset: 0x00946891
		public override string EventName
		{
			get
			{
				return "sqlos.wait_info_external";
			}
		}

		// Token: 0x0601A784 RID: 108420 RVA: 0x00948698 File Offset: 0x00946898
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.WaitType = (SqlosWaitTypes)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Opcode = (SqlosEventOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.MaxDuration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.TotalDuration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.CompletedCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
