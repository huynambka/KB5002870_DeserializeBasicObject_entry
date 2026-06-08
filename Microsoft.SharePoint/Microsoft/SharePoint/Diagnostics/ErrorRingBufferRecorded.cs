using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B87 RID: 11143
	internal sealed class ErrorRingBufferRecorded : SqlExtendedEvent
	{
		// Token: 0x1700884A RID: 34890
		// (get) Token: 0x0601ADAF RID: 109999 RVA: 0x0094EF55 File Offset: 0x0094D155
		// (set) Token: 0x0601ADB0 RID: 110000 RVA: 0x0094EF5D File Offset: 0x0094D15D
		public uint Id { get; set; }

		// Token: 0x1700884B RID: 34891
		// (get) Token: 0x0601ADB1 RID: 110001 RVA: 0x0094EF66 File Offset: 0x0094D166
		// (set) Token: 0x0601ADB2 RID: 110002 RVA: 0x0094EF6E File Offset: 0x0094D16E
		public ulong Timestamp { get; set; }

		// Token: 0x1700884C RID: 34892
		// (get) Token: 0x0601ADB3 RID: 110003 RVA: 0x0094EF77 File Offset: 0x0094D177
		// (set) Token: 0x0601ADB4 RID: 110004 RVA: 0x0094EF7F File Offset: 0x0094D17F
		public short SessionId { get; set; }

		// Token: 0x1700884D RID: 34893
		// (get) Token: 0x0601ADB5 RID: 110005 RVA: 0x0094EF88 File Offset: 0x0094D188
		// (set) Token: 0x0601ADB6 RID: 110006 RVA: 0x0094EF90 File Offset: 0x0094D190
		public uint ErrorCode { get; set; }

		// Token: 0x1700884E RID: 34894
		// (get) Token: 0x0601ADB7 RID: 110007 RVA: 0x0094EF99 File Offset: 0x0094D199
		// (set) Token: 0x0601ADB8 RID: 110008 RVA: 0x0094EFA1 File Offset: 0x0094D1A1
		public string ApiName { get; set; }

		// Token: 0x1700884F RID: 34895
		// (get) Token: 0x0601ADB9 RID: 110009 RVA: 0x0094EFAA File Offset: 0x0094D1AA
		// (set) Token: 0x0601ADBA RID: 110010 RVA: 0x0094EFB2 File Offset: 0x0094D1B2
		public string CallingApiName { get; set; }

		// Token: 0x17008850 RID: 34896
		// (get) Token: 0x0601ADBB RID: 110011 RVA: 0x0094EFBB File Offset: 0x0094D1BB
		// (set) Token: 0x0601ADBC RID: 110012 RVA: 0x0094EFC3 File Offset: 0x0094D1C3
		public long[] CallStack { get; set; }

		// Token: 0x17008851 RID: 34897
		// (get) Token: 0x0601ADBD RID: 110013 RVA: 0x0094EFCC File Offset: 0x0094D1CC
		public override string EventName
		{
			get
			{
				return "sqlserver.error_ring_buffer_recorded";
			}
		}

		// Token: 0x0601ADBE RID: 110014 RVA: 0x0094EFD4 File Offset: 0x0094D1D4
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
