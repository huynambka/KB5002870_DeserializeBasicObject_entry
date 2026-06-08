using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A4A RID: 10826
	internal sealed class SecurityErrorRingBufferRecorded : SqlDenaliExtendedEvent
	{
		// Token: 0x17008294 RID: 33428
		// (get) Token: 0x0601A145 RID: 106821 RVA: 0x00941B25 File Offset: 0x0093FD25
		// (set) Token: 0x0601A146 RID: 106822 RVA: 0x00941B2D File Offset: 0x0093FD2D
		public uint Id { get; set; }

		// Token: 0x17008295 RID: 33429
		// (get) Token: 0x0601A147 RID: 106823 RVA: 0x00941B36 File Offset: 0x0093FD36
		// (set) Token: 0x0601A148 RID: 106824 RVA: 0x00941B3E File Offset: 0x0093FD3E
		public ulong Timestamp { get; set; }

		// Token: 0x17008296 RID: 33430
		// (get) Token: 0x0601A149 RID: 106825 RVA: 0x00941B47 File Offset: 0x0093FD47
		// (set) Token: 0x0601A14A RID: 106826 RVA: 0x00941B4F File Offset: 0x0093FD4F
		public short SessionId { get; set; }

		// Token: 0x17008297 RID: 33431
		// (get) Token: 0x0601A14B RID: 106827 RVA: 0x00941B58 File Offset: 0x0093FD58
		// (set) Token: 0x0601A14C RID: 106828 RVA: 0x00941B60 File Offset: 0x0093FD60
		public uint ErrorCode { get; set; }

		// Token: 0x17008298 RID: 33432
		// (get) Token: 0x0601A14D RID: 106829 RVA: 0x00941B69 File Offset: 0x0093FD69
		// (set) Token: 0x0601A14E RID: 106830 RVA: 0x00941B71 File Offset: 0x0093FD71
		public string ApiName { get; set; }

		// Token: 0x17008299 RID: 33433
		// (get) Token: 0x0601A14F RID: 106831 RVA: 0x00941B7A File Offset: 0x0093FD7A
		// (set) Token: 0x0601A150 RID: 106832 RVA: 0x00941B82 File Offset: 0x0093FD82
		public string CallingApiName { get; set; }

		// Token: 0x1700829A RID: 33434
		// (get) Token: 0x0601A151 RID: 106833 RVA: 0x00941B8B File Offset: 0x0093FD8B
		// (set) Token: 0x0601A152 RID: 106834 RVA: 0x00941B93 File Offset: 0x0093FD93
		public long[] CallStack { get; set; }

		// Token: 0x1700829B RID: 33435
		// (get) Token: 0x0601A153 RID: 106835 RVA: 0x00941B9C File Offset: 0x0093FD9C
		public override string EventName
		{
			get
			{
				return "sqlserver.security_error_ring_buffer_recorded";
			}
		}

		// Token: 0x0601A154 RID: 106836 RVA: 0x00941BA4 File Offset: 0x0093FDA4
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
				this.SessionId = Convert.ToInt16(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.ErrorCode = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.ApiName = value;
				return;
			case 5:
				this.CallingApiName = value;
				return;
			case 6:
				this.CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
				return;
			default:
				return;
			}
		}
	}
}
