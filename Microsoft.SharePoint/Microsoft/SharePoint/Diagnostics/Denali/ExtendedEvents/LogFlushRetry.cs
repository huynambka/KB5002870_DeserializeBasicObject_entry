using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029A5 RID: 10661
	internal sealed class LogFlushRetry : SqlDenaliExtendedEvent
	{
		// Token: 0x17007F18 RID: 32536
		// (get) Token: 0x060199A8 RID: 104872 RVA: 0x00939A99 File Offset: 0x00937C99
		// (set) Token: 0x060199A9 RID: 104873 RVA: 0x00939AA1 File Offset: 0x00937CA1
		public uint DatabaseId { get; set; }

		// Token: 0x17007F19 RID: 32537
		// (get) Token: 0x060199AA RID: 104874 RVA: 0x00939AAA File Offset: 0x00937CAA
		// (set) Token: 0x060199AB RID: 104875 RVA: 0x00939AB2 File Offset: 0x00937CB2
		public uint FileId { get; set; }

		// Token: 0x17007F1A RID: 32538
		// (get) Token: 0x060199AC RID: 104876 RVA: 0x00939ABB File Offset: 0x00937CBB
		// (set) Token: 0x060199AD RID: 104877 RVA: 0x00939AC3 File Offset: 0x00937CC3
		public ulong LogBlockId { get; set; }

		// Token: 0x17007F1B RID: 32539
		// (get) Token: 0x060199AE RID: 104878 RVA: 0x00939ACC File Offset: 0x00937CCC
		// (set) Token: 0x060199AF RID: 104879 RVA: 0x00939AD4 File Offset: 0x00937CD4
		public uint WriteSize { get; set; }

		// Token: 0x17007F1C RID: 32540
		// (get) Token: 0x060199B0 RID: 104880 RVA: 0x00939ADD File Offset: 0x00937CDD
		// (set) Token: 0x060199B1 RID: 104881 RVA: 0x00939AE5 File Offset: 0x00937CE5
		public uint Error { get; set; }

		// Token: 0x17007F1D RID: 32541
		// (get) Token: 0x060199B2 RID: 104882 RVA: 0x00939AEE File Offset: 0x00937CEE
		public override string EventName
		{
			get
			{
				return "sqlserver.log_flush_retry";
			}
		}

		// Token: 0x060199B3 RID: 104883 RVA: 0x00939AF8 File Offset: 0x00937CF8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.FileId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.LogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.WriteSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.Error = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
