using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BA5 RID: 11173
	internal sealed class LogBufferAllocated : SqlExtendedEvent
	{
		// Token: 0x1700892F RID: 35119
		// (get) Token: 0x0601AF97 RID: 110487 RVA: 0x0095106B File Offset: 0x0094F26B
		// (set) Token: 0x0601AF98 RID: 110488 RVA: 0x00951073 File Offset: 0x0094F273
		public long Address { get; set; }

		// Token: 0x17008930 RID: 35120
		// (get) Token: 0x0601AF99 RID: 110489 RVA: 0x0095107C File Offset: 0x0094F27C
		// (set) Token: 0x0601AF9A RID: 110490 RVA: 0x00951084 File Offset: 0x0094F284
		public uint Size { get; set; }

		// Token: 0x17008931 RID: 35121
		// (get) Token: 0x0601AF9B RID: 110491 RVA: 0x0095108D File Offset: 0x0094F28D
		// (set) Token: 0x0601AF9C RID: 110492 RVA: 0x00951095 File Offset: 0x0094F295
		public SqlserverLogBlockAllocationType Type { get; set; }

		// Token: 0x17008932 RID: 35122
		// (get) Token: 0x0601AF9D RID: 110493 RVA: 0x0095109E File Offset: 0x0094F29E
		// (set) Token: 0x0601AF9E RID: 110494 RVA: 0x009510A6 File Offset: 0x0094F2A6
		public uint CurrentCount { get; set; }

		// Token: 0x17008933 RID: 35123
		// (get) Token: 0x0601AF9F RID: 110495 RVA: 0x009510AF File Offset: 0x0094F2AF
		public override string EventName
		{
			get
			{
				return "sqlserver.log_buffer_allocated";
			}
		}

		// Token: 0x0601AFA0 RID: 110496 RVA: 0x009510B8 File Offset: 0x0094F2B8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Address = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Size = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Type = (SqlserverLogBlockAllocationType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.CurrentCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
