using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B95 RID: 11157
	internal sealed class FlushFileBuffers : SqlExtendedEvent
	{
		// Token: 0x170088AA RID: 34986
		// (get) Token: 0x0601AE7D RID: 110205 RVA: 0x0094FC67 File Offset: 0x0094DE67
		// (set) Token: 0x0601AE7E RID: 110206 RVA: 0x0094FC6F File Offset: 0x0094DE6F
		public long FileHandle { get; set; }

		// Token: 0x170088AB RID: 34987
		// (get) Token: 0x0601AE7F RID: 110207 RVA: 0x0094FC78 File Offset: 0x0094DE78
		// (set) Token: 0x0601AE80 RID: 110208 RVA: 0x0094FC80 File Offset: 0x0094DE80
		public bool Succeeded { get; set; }

		// Token: 0x170088AC RID: 34988
		// (get) Token: 0x0601AE81 RID: 110209 RVA: 0x0094FC89 File Offset: 0x0094DE89
		public override string EventName
		{
			get
			{
				return "sqlserver.flush_file_buffers";
			}
		}

		// Token: 0x0601AE82 RID: 110210 RVA: 0x0094FC90 File Offset: 0x0094DE90
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.FileHandle = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Succeeded = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
