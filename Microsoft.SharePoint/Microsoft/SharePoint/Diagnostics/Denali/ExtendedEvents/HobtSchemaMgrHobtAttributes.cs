using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200297C RID: 10620
	internal sealed class HobtSchemaMgrHobtAttributes : SqlDenaliExtendedEvent
	{
		// Token: 0x17007D5A RID: 32090
		// (get) Token: 0x06019603 RID: 103939 RVA: 0x009358E7 File Offset: 0x00933AE7
		// (set) Token: 0x06019604 RID: 103940 RVA: 0x009358EF File Offset: 0x00933AEF
		public ushort SchemaMgrDatabaseId { get; set; }

		// Token: 0x17007D5B RID: 32091
		// (get) Token: 0x06019605 RID: 103941 RVA: 0x009358F8 File Offset: 0x00933AF8
		// (set) Token: 0x06019606 RID: 103942 RVA: 0x00935900 File Offset: 0x00933B00
		public uint Version { get; set; }

		// Token: 0x17007D5C RID: 32092
		// (get) Token: 0x06019607 RID: 103943 RVA: 0x00935909 File Offset: 0x00933B09
		// (set) Token: 0x06019608 RID: 103944 RVA: 0x00935911 File Offset: 0x00933B11
		public SqlserverHobtSchemaMgrOperation Operation { get; set; }

		// Token: 0x17007D5D RID: 32093
		// (get) Token: 0x06019609 RID: 103945 RVA: 0x0093591A File Offset: 0x00933B1A
		// (set) Token: 0x0601960A RID: 103946 RVA: 0x00935922 File Offset: 0x00933B22
		public ulong HobtId { get; set; }

		// Token: 0x17007D5E RID: 32094
		// (get) Token: 0x0601960B RID: 103947 RVA: 0x0093592B File Offset: 0x00933B2B
		// (set) Token: 0x0601960C RID: 103948 RVA: 0x00935933 File Offset: 0x00933B33
		public ulong RowCount { get; set; }

		// Token: 0x17007D5F RID: 32095
		// (get) Token: 0x0601960D RID: 103949 RVA: 0x0093593C File Offset: 0x00933B3C
		// (set) Token: 0x0601960E RID: 103950 RVA: 0x00935944 File Offset: 0x00933B44
		public ushort FileStreamFileGroupId { get; set; }

		// Token: 0x17007D60 RID: 32096
		// (get) Token: 0x0601960F RID: 103951 RVA: 0x0093594D File Offset: 0x00933B4D
		// (set) Token: 0x06019610 RID: 103952 RVA: 0x00935955 File Offset: 0x00933B55
		public SqlserverHobtSchemaMgrHobtCompressLevel CompressLevel { get; set; }

		// Token: 0x17007D61 RID: 32097
		// (get) Token: 0x06019611 RID: 103953 RVA: 0x0093595E File Offset: 0x00933B5E
		// (set) Token: 0x06019612 RID: 103954 RVA: 0x00935966 File Offset: 0x00933B66
		public SqlserverHobtSchemaMgrHobtLobStatus LobStatus { get; set; }

		// Token: 0x17007D62 RID: 32098
		// (get) Token: 0x06019613 RID: 103955 RVA: 0x0093596F File Offset: 0x00933B6F
		// (set) Token: 0x06019614 RID: 103956 RVA: 0x00935977 File Offset: 0x00933B77
		public bool Unique { get; set; }

		// Token: 0x17007D63 RID: 32099
		// (get) Token: 0x06019615 RID: 103957 RVA: 0x00935980 File Offset: 0x00933B80
		// (set) Token: 0x06019616 RID: 103958 RVA: 0x00935988 File Offset: 0x00933B88
		public bool Replicated { get; set; }

		// Token: 0x17007D64 RID: 32100
		// (get) Token: 0x06019617 RID: 103959 RVA: 0x00935991 File Offset: 0x00933B91
		// (set) Token: 0x06019618 RID: 103960 RVA: 0x00935999 File Offset: 0x00933B99
		public bool LogOffRowsForReplication { get; set; }

		// Token: 0x17007D65 RID: 32101
		// (get) Token: 0x06019619 RID: 103961 RVA: 0x009359A2 File Offset: 0x00933BA2
		// (set) Token: 0x0601961A RID: 103962 RVA: 0x009359AA File Offset: 0x00933BAA
		public bool ColumnStore { get; set; }

		// Token: 0x17007D66 RID: 32102
		// (get) Token: 0x0601961B RID: 103963 RVA: 0x009359B3 File Offset: 0x00933BB3
		// (set) Token: 0x0601961C RID: 103964 RVA: 0x009359BB File Offset: 0x00933BBB
		public bool SeReplicated { get; set; }

		// Token: 0x17007D67 RID: 32103
		// (get) Token: 0x0601961D RID: 103965 RVA: 0x009359C4 File Offset: 0x00933BC4
		public override string EventName
		{
			get
			{
				return "sqlserver.hobt_schema_mgr_hobt_attributes";
			}
		}

		// Token: 0x0601961E RID: 103966 RVA: 0x009359CC File Offset: 0x00933BCC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.SchemaMgrDatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Version = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Operation = (SqlserverHobtSchemaMgrOperation)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.HobtId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.RowCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.FileStreamFileGroupId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.CompressLevel = (SqlserverHobtSchemaMgrHobtCompressLevel)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.LobStatus = (SqlserverHobtSchemaMgrHobtLobStatus)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.Unique = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.Replicated = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.LogOffRowsForReplication = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.ColumnStore = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.SeReplicated = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
