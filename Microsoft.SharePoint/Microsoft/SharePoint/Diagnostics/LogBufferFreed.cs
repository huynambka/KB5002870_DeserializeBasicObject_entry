using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BA6 RID: 11174
	internal sealed class LogBufferFreed : SqlExtendedEvent
	{
		// Token: 0x17008934 RID: 35124
		// (get) Token: 0x0601AFA2 RID: 110498 RVA: 0x0095112D File Offset: 0x0094F32D
		// (set) Token: 0x0601AFA3 RID: 110499 RVA: 0x00951135 File Offset: 0x0094F335
		public long Address { get; set; }

		// Token: 0x17008935 RID: 35125
		// (get) Token: 0x0601AFA4 RID: 110500 RVA: 0x0095113E File Offset: 0x0094F33E
		// (set) Token: 0x0601AFA5 RID: 110501 RVA: 0x00951146 File Offset: 0x0094F346
		public uint CurrentCount { get; set; }

		// Token: 0x17008936 RID: 35126
		// (get) Token: 0x0601AFA6 RID: 110502 RVA: 0x0095114F File Offset: 0x0094F34F
		public override string EventName
		{
			get
			{
				return "sqlserver.log_buffer_freed";
			}
		}

		// Token: 0x0601AFA7 RID: 110503 RVA: 0x00951158 File Offset: 0x0094F358
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Address = Convert.ToInt64(value, CultureInfo.InvariantCulture);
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
