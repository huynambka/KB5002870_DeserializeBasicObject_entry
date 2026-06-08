using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028DD RID: 10461
	internal sealed class DatabaseFileSizeChange : SqlDenaliExtendedEvent
	{
		// Token: 0x170079D1 RID: 31185
		// (get) Token: 0x06018E52 RID: 101970 RVA: 0x0092D801 File Offset: 0x0092BA01
		// (set) Token: 0x06018E53 RID: 101971 RVA: 0x0092D809 File Offset: 0x0092BA09
		public ulong Duration { get; set; }

		// Token: 0x170079D2 RID: 31186
		// (get) Token: 0x06018E54 RID: 101972 RVA: 0x0092D812 File Offset: 0x0092BA12
		// (set) Token: 0x06018E55 RID: 101973 RVA: 0x0092D81A File Offset: 0x0092BA1A
		public uint DatabaseId { get; set; }

		// Token: 0x170079D3 RID: 31187
		// (get) Token: 0x06018E56 RID: 101974 RVA: 0x0092D823 File Offset: 0x0092BA23
		// (set) Token: 0x06018E57 RID: 101975 RVA: 0x0092D82B File Offset: 0x0092BA2B
		public ushort FileId { get; set; }

		// Token: 0x170079D4 RID: 31188
		// (get) Token: 0x06018E58 RID: 101976 RVA: 0x0092D834 File Offset: 0x0092BA34
		// (set) Token: 0x06018E59 RID: 101977 RVA: 0x0092D83C File Offset: 0x0092BA3C
		public SqlserverDatabaseFileType FileType { get; set; }

		// Token: 0x170079D5 RID: 31189
		// (get) Token: 0x06018E5A RID: 101978 RVA: 0x0092D845 File Offset: 0x0092BA45
		// (set) Token: 0x06018E5B RID: 101979 RVA: 0x0092D84D File Offset: 0x0092BA4D
		public bool IsAutomatic { get; set; }

		// Token: 0x170079D6 RID: 31190
		// (get) Token: 0x06018E5C RID: 101980 RVA: 0x0092D856 File Offset: 0x0092BA56
		// (set) Token: 0x06018E5D RID: 101981 RVA: 0x0092D85E File Offset: 0x0092BA5E
		public ulong TotalSizeKb { get; set; }

		// Token: 0x170079D7 RID: 31191
		// (get) Token: 0x06018E5E RID: 101982 RVA: 0x0092D867 File Offset: 0x0092BA67
		// (set) Token: 0x06018E5F RID: 101983 RVA: 0x0092D86F File Offset: 0x0092BA6F
		public long SizeChangeKb { get; set; }

		// Token: 0x170079D8 RID: 31192
		// (get) Token: 0x06018E60 RID: 101984 RVA: 0x0092D878 File Offset: 0x0092BA78
		// (set) Token: 0x06018E61 RID: 101985 RVA: 0x0092D880 File Offset: 0x0092BA80
		public string FileName { get; set; }

		// Token: 0x170079D9 RID: 31193
		// (get) Token: 0x06018E62 RID: 101986 RVA: 0x0092D889 File Offset: 0x0092BA89
		// (set) Token: 0x06018E63 RID: 101987 RVA: 0x0092D891 File Offset: 0x0092BA91
		public string DatabaseName { get; set; }

		// Token: 0x170079DA RID: 31194
		// (get) Token: 0x06018E64 RID: 101988 RVA: 0x0092D89A File Offset: 0x0092BA9A
		public override string EventName
		{
			get
			{
				return "sqlserver.database_file_size_change";
			}
		}

		// Token: 0x06018E65 RID: 101989 RVA: 0x0092D8A4 File Offset: 0x0092BAA4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.FileType = (SqlserverDatabaseFileType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.IsAutomatic = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.TotalSizeKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.SizeChangeKb = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.FileName = value;
				return;
			case 8:
				this.DatabaseName = value;
				return;
			default:
				return;
			}
		}
	}
}
