using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BC2 RID: 11202
	internal sealed class SpStatementStarting : SqlExtendedEvent
	{
		// Token: 0x170089F8 RID: 35320
		// (get) Token: 0x0601B146 RID: 110918 RVA: 0x00952DEB File Offset: 0x00950FEB
		// (set) Token: 0x0601B147 RID: 110919 RVA: 0x00952DF3 File Offset: 0x00950FF3
		public ushort SourceDatabaseId { get; set; }

		// Token: 0x170089F9 RID: 35321
		// (get) Token: 0x0601B148 RID: 110920 RVA: 0x00952DFC File Offset: 0x00950FFC
		// (set) Token: 0x0601B149 RID: 110921 RVA: 0x00952E04 File Offset: 0x00951004
		public uint ObjectId { get; set; }

		// Token: 0x170089FA RID: 35322
		// (get) Token: 0x0601B14A RID: 110922 RVA: 0x00952E0D File Offset: 0x0095100D
		// (set) Token: 0x0601B14B RID: 110923 RVA: 0x00952E15 File Offset: 0x00951015
		public ushort ObjectType { get; set; }

		// Token: 0x170089FB RID: 35323
		// (get) Token: 0x0601B14C RID: 110924 RVA: 0x00952E1E File Offset: 0x0095101E
		// (set) Token: 0x0601B14D RID: 110925 RVA: 0x00952E26 File Offset: 0x00951026
		public SqlserverStatementState State { get; set; }

		// Token: 0x170089FC RID: 35324
		// (get) Token: 0x0601B14E RID: 110926 RVA: 0x00952E2F File Offset: 0x0095102F
		// (set) Token: 0x0601B14F RID: 110927 RVA: 0x00952E37 File Offset: 0x00951037
		public int Offset { get; set; }

		// Token: 0x170089FD RID: 35325
		// (get) Token: 0x0601B150 RID: 110928 RVA: 0x00952E40 File Offset: 0x00951040
		// (set) Token: 0x0601B151 RID: 110929 RVA: 0x00952E48 File Offset: 0x00951048
		public int OffsetEnd { get; set; }

		// Token: 0x170089FE RID: 35326
		// (get) Token: 0x0601B152 RID: 110930 RVA: 0x00952E51 File Offset: 0x00951051
		// (set) Token: 0x0601B153 RID: 110931 RVA: 0x00952E59 File Offset: 0x00951059
		public int NestLevel { get; set; }

		// Token: 0x170089FF RID: 35327
		// (get) Token: 0x0601B154 RID: 110932 RVA: 0x00952E62 File Offset: 0x00951062
		public override string EventName
		{
			get
			{
				return "sqlserver.sp_statement_starting";
			}
		}

		// Token: 0x0601B155 RID: 110933 RVA: 0x00952E6C File Offset: 0x0095106C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.SourceDatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ObjectId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ObjectType = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.State = (SqlserverStatementState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.Offset = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.OffsetEnd = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.NestLevel = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
