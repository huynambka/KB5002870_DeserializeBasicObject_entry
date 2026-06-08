using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BAC RID: 11180
	internal sealed class LogreaderProcessFilestreamInfo : SqlExtendedEvent
	{
		// Token: 0x1700895B RID: 35163
		// (get) Token: 0x0601AFF6 RID: 110582 RVA: 0x009516A3 File Offset: 0x0094F8A3
		// (set) Token: 0x0601AFF7 RID: 110583 RVA: 0x009516AB File Offset: 0x0094F8AB
		public SqlserverLogOp OpCode { get; set; }

		// Token: 0x1700895C RID: 35164
		// (get) Token: 0x0601AFF8 RID: 110584 RVA: 0x009516B4 File Offset: 0x0094F8B4
		// (set) Token: 0x0601AFF9 RID: 110585 RVA: 0x009516BC File Offset: 0x0094F8BC
		public ulong FsiRowsetId { get; set; }

		// Token: 0x1700895D RID: 35165
		// (get) Token: 0x0601AFFA RID: 110586 RVA: 0x009516C5 File Offset: 0x0094F8C5
		// (set) Token: 0x0601AFFB RID: 110587 RVA: 0x009516CD File Offset: 0x0094F8CD
		public ulong FsiTxtFileIdLow { get; set; }

		// Token: 0x1700895E RID: 35166
		// (get) Token: 0x0601AFFC RID: 110588 RVA: 0x009516D6 File Offset: 0x0094F8D6
		// (set) Token: 0x0601AFFD RID: 110589 RVA: 0x009516DE File Offset: 0x0094F8DE
		public ulong FsiTxtFileIdHigh { get; set; }

		// Token: 0x1700895F RID: 35167
		// (get) Token: 0x0601AFFE RID: 110590 RVA: 0x009516E7 File Offset: 0x0094F8E7
		// (set) Token: 0x0601AFFF RID: 110591 RVA: 0x009516EF File Offset: 0x0094F8EF
		public int FsiColOffset { get; set; }

		// Token: 0x17008960 RID: 35168
		// (get) Token: 0x0601B000 RID: 110592 RVA: 0x009516F8 File Offset: 0x0094F8F8
		// (set) Token: 0x0601B001 RID: 110593 RVA: 0x00951700 File Offset: 0x0094F900
		public ulong FsiCurrentLsn { get; set; }

		// Token: 0x17008961 RID: 35169
		// (get) Token: 0x0601B002 RID: 110594 RVA: 0x00951709 File Offset: 0x0094F909
		// (set) Token: 0x0601B003 RID: 110595 RVA: 0x00951711 File Offset: 0x0094F911
		public ulong FsiBaseLsn { get; set; }

		// Token: 0x17008962 RID: 35170
		// (get) Token: 0x0601B004 RID: 110596 RVA: 0x0095171A File Offset: 0x0094F91A
		// (set) Token: 0x0601B005 RID: 110597 RVA: 0x00951722 File Offset: 0x0094F922
		public ushort FsiFilegroupId { get; set; }

		// Token: 0x17008963 RID: 35171
		// (get) Token: 0x0601B006 RID: 110598 RVA: 0x0095172B File Offset: 0x0094F92B
		// (set) Token: 0x0601B007 RID: 110599 RVA: 0x00951733 File Offset: 0x0094F933
		public uint FsiDbId { get; set; }

		// Token: 0x17008964 RID: 35172
		// (get) Token: 0x0601B008 RID: 110600 RVA: 0x0095173C File Offset: 0x0094F93C
		// (set) Token: 0x0601B009 RID: 110601 RVA: 0x00951744 File Offset: 0x0094F944
		public uint FsiInfoFlags { get; set; }

		// Token: 0x17008965 RID: 35173
		// (get) Token: 0x0601B00A RID: 110602 RVA: 0x0095174D File Offset: 0x0094F94D
		// (set) Token: 0x0601B00B RID: 110603 RVA: 0x00951755 File Offset: 0x0094F955
		public ulong FsiSize { get; set; }

		// Token: 0x17008966 RID: 35174
		// (get) Token: 0x0601B00C RID: 110604 RVA: 0x0095175E File Offset: 0x0094F95E
		// (set) Token: 0x0601B00D RID: 110605 RVA: 0x00951766 File Offset: 0x0094F966
		public ulong FsiOffset { get; set; }

		// Token: 0x17008967 RID: 35175
		// (get) Token: 0x0601B00E RID: 110606 RVA: 0x0095176F File Offset: 0x0094F96F
		// (set) Token: 0x0601B00F RID: 110607 RVA: 0x00951777 File Offset: 0x0094F977
		public ulong FsiOldSize { get; set; }

		// Token: 0x17008968 RID: 35176
		// (get) Token: 0x0601B010 RID: 110608 RVA: 0x00951780 File Offset: 0x0094F980
		// (set) Token: 0x0601B011 RID: 110609 RVA: 0x00951788 File Offset: 0x0094F988
		public ulong FsiNewSize { get; set; }

		// Token: 0x17008969 RID: 35177
		// (get) Token: 0x0601B012 RID: 110610 RVA: 0x00951791 File Offset: 0x0094F991
		// (set) Token: 0x0601B013 RID: 110611 RVA: 0x00951799 File Offset: 0x0094F999
		public ulong LogRowsetId { get; set; }

		// Token: 0x1700896A RID: 35178
		// (get) Token: 0x0601B014 RID: 110612 RVA: 0x009517A2 File Offset: 0x0094F9A2
		// (set) Token: 0x0601B015 RID: 110613 RVA: 0x009517AA File Offset: 0x0094F9AA
		public ulong LogTxtFileIdLow { get; set; }

		// Token: 0x1700896B RID: 35179
		// (get) Token: 0x0601B016 RID: 110614 RVA: 0x009517B3 File Offset: 0x0094F9B3
		// (set) Token: 0x0601B017 RID: 110615 RVA: 0x009517BB File Offset: 0x0094F9BB
		public ulong LogTxtFileIdHigh { get; set; }

		// Token: 0x1700896C RID: 35180
		// (get) Token: 0x0601B018 RID: 110616 RVA: 0x009517C4 File Offset: 0x0094F9C4
		// (set) Token: 0x0601B019 RID: 110617 RVA: 0x009517CC File Offset: 0x0094F9CC
		public ulong LogCurrentLsn { get; set; }

		// Token: 0x1700896D RID: 35181
		// (get) Token: 0x0601B01A RID: 110618 RVA: 0x009517D5 File Offset: 0x0094F9D5
		// (set) Token: 0x0601B01B RID: 110619 RVA: 0x009517DD File Offset: 0x0094F9DD
		public ulong LogBaseLsn { get; set; }

		// Token: 0x1700896E RID: 35182
		// (get) Token: 0x0601B01C RID: 110620 RVA: 0x009517E6 File Offset: 0x0094F9E6
		// (set) Token: 0x0601B01D RID: 110621 RVA: 0x009517EE File Offset: 0x0094F9EE
		public ushort LogFilegroupId { get; set; }

		// Token: 0x1700896F RID: 35183
		// (get) Token: 0x0601B01E RID: 110622 RVA: 0x009517F7 File Offset: 0x0094F9F7
		// (set) Token: 0x0601B01F RID: 110623 RVA: 0x009517FF File Offset: 0x0094F9FF
		public uint LogDbId { get; set; }

		// Token: 0x17008970 RID: 35184
		// (get) Token: 0x0601B020 RID: 110624 RVA: 0x00951808 File Offset: 0x0094FA08
		// (set) Token: 0x0601B021 RID: 110625 RVA: 0x00951810 File Offset: 0x0094FA10
		public string BeginLsn { get; set; }

		// Token: 0x17008971 RID: 35185
		// (get) Token: 0x0601B022 RID: 110626 RVA: 0x00951819 File Offset: 0x0094FA19
		// (set) Token: 0x0601B023 RID: 110627 RVA: 0x00951821 File Offset: 0x0094FA21
		public string EndLsn { get; set; }

		// Token: 0x17008972 RID: 35186
		// (get) Token: 0x0601B024 RID: 110628 RVA: 0x0095182A File Offset: 0x0094FA2A
		public override string EventName
		{
			get
			{
				return "sqlserver.logreader_process_filestream_info";
			}
		}

		// Token: 0x0601B025 RID: 110629 RVA: 0x00951834 File Offset: 0x0094FA34
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.OpCode = (SqlserverLogOp)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.FsiRowsetId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.FsiTxtFileIdLow = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.FsiTxtFileIdHigh = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.FsiColOffset = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.FsiCurrentLsn = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.FsiBaseLsn = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.FsiFilegroupId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.FsiDbId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.FsiInfoFlags = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.FsiSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.FsiOffset = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.FsiOldSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 13:
				this.FsiNewSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 14:
				this.LogRowsetId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 15:
				this.LogTxtFileIdLow = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 16:
				this.LogTxtFileIdHigh = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 17:
				this.LogCurrentLsn = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 18:
				this.LogBaseLsn = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 19:
				this.LogFilegroupId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 20:
				this.LogDbId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 21:
				this.BeginLsn = value;
				return;
			case 22:
				this.EndLsn = value;
				return;
			default:
				return;
			}
		}
	}
}
