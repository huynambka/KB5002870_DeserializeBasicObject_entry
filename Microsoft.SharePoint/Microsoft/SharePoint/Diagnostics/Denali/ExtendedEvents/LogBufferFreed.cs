using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200299E RID: 10654
	internal sealed class LogBufferFreed : SqlDenaliExtendedEvent
	{
		// Token: 0x17007EF4 RID: 32500
		// (get) Token: 0x06019959 RID: 104793 RVA: 0x0093953B File Offset: 0x0093773B
		// (set) Token: 0x0601995A RID: 104794 RVA: 0x00939543 File Offset: 0x00937743
		public string Address { get; set; }

		// Token: 0x17007EF5 RID: 32501
		// (get) Token: 0x0601995B RID: 104795 RVA: 0x0093954C File Offset: 0x0093774C
		// (set) Token: 0x0601995C RID: 104796 RVA: 0x00939554 File Offset: 0x00937754
		public uint CurrentCount { get; set; }

		// Token: 0x17007EF6 RID: 32502
		// (get) Token: 0x0601995D RID: 104797 RVA: 0x0093955D File Offset: 0x0093775D
		public override string EventName
		{
			get
			{
				return "sqlserver.log_buffer_freed";
			}
		}

		// Token: 0x0601995E RID: 104798 RVA: 0x00939564 File Offset: 0x00937764
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Address = value;
				return;
			case 1:
				this.CurrentCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
