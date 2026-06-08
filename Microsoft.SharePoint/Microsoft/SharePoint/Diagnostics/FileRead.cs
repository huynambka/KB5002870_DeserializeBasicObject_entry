using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B8C RID: 11148
	internal sealed class FileRead : SqlExtendedEvent
	{
		// Token: 0x1700885D RID: 34909
		// (get) Token: 0x0601ADDA RID: 110042 RVA: 0x0094F1FB File Offset: 0x0094D3FB
		// (set) Token: 0x0601ADDB RID: 110043 RVA: 0x0094F203 File Offset: 0x0094D403
		public SqlserverFileIoMode Mode { get; set; }

		// Token: 0x1700885E RID: 34910
		// (get) Token: 0x0601ADDC RID: 110044 RVA: 0x0094F20C File Offset: 0x0094D40C
		// (set) Token: 0x0601ADDD RID: 110045 RVA: 0x0094F214 File Offset: 0x0094D414
		public long FileHandle { get; set; }

		// Token: 0x1700885F RID: 34911
		// (get) Token: 0x0601ADDE RID: 110046 RVA: 0x0094F21D File Offset: 0x0094D41D
		// (set) Token: 0x0601ADDF RID: 110047 RVA: 0x0094F225 File Offset: 0x0094D425
		public ulong Offset { get; set; }

		// Token: 0x17008860 RID: 34912
		// (get) Token: 0x0601ADE0 RID: 110048 RVA: 0x0094F22E File Offset: 0x0094D42E
		// (set) Token: 0x0601ADE1 RID: 110049 RVA: 0x0094F236 File Offset: 0x0094D436
		public ushort DatabaseId { get; set; }

		// Token: 0x17008861 RID: 34913
		// (get) Token: 0x0601ADE2 RID: 110050 RVA: 0x0094F23F File Offset: 0x0094D43F
		// (set) Token: 0x0601ADE3 RID: 110051 RVA: 0x0094F247 File Offset: 0x0094D447
		public ushort FileId { get; set; }

		// Token: 0x17008862 RID: 34914
		// (get) Token: 0x0601ADE4 RID: 110052 RVA: 0x0094F250 File Offset: 0x0094D450
		// (set) Token: 0x0601ADE5 RID: 110053 RVA: 0x0094F258 File Offset: 0x0094D458
		public ushort FileGroupId { get; set; }

		// Token: 0x17008863 RID: 34915
		// (get) Token: 0x0601ADE6 RID: 110054 RVA: 0x0094F261 File Offset: 0x0094D461
		// (set) Token: 0x0601ADE7 RID: 110055 RVA: 0x0094F269 File Offset: 0x0094D469
		public string Path { get; set; }

		// Token: 0x17008864 RID: 34916
		// (get) Token: 0x0601ADE8 RID: 110056 RVA: 0x0094F272 File Offset: 0x0094D472
		public override string EventName
		{
			get
			{
				return "sqlserver.file_read";
			}
		}

		// Token: 0x0601ADE9 RID: 110057 RVA: 0x0094F27C File Offset: 0x0094D47C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Mode = (SqlserverFileIoMode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.FileHandle = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Offset = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.FileGroupId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.Path = value;
				return;
			default:
				return;
			}
		}
	}
}
