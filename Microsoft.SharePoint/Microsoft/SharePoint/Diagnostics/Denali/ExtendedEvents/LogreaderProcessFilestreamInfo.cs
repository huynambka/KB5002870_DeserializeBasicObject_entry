using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029B0 RID: 10672
	internal sealed class LogreaderProcessFilestreamInfo : SqlDenaliExtendedEvent
	{
		// Token: 0x17007F65 RID: 32613
		// (get) Token: 0x06019A4D RID: 105037 RVA: 0x0093A5AF File Offset: 0x009387AF
		// (set) Token: 0x06019A4E RID: 105038 RVA: 0x0093A5B7 File Offset: 0x009387B7
		public SqlserverLogOp LogOperation { get; set; }

		// Token: 0x17007F66 RID: 32614
		// (get) Token: 0x06019A4F RID: 105039 RVA: 0x0093A5C0 File Offset: 0x009387C0
		// (set) Token: 0x06019A50 RID: 105040 RVA: 0x0093A5C8 File Offset: 0x009387C8
		public ulong FsiRowsetId { get; set; }

		// Token: 0x17007F67 RID: 32615
		// (get) Token: 0x06019A51 RID: 105041 RVA: 0x0093A5D1 File Offset: 0x009387D1
		// (set) Token: 0x06019A52 RID: 105042 RVA: 0x0093A5D9 File Offset: 0x009387D9
		public ulong FsiTxtFileIdLow { get; set; }

		// Token: 0x17007F68 RID: 32616
		// (get) Token: 0x06019A53 RID: 105043 RVA: 0x0093A5E2 File Offset: 0x009387E2
		// (set) Token: 0x06019A54 RID: 105044 RVA: 0x0093A5EA File Offset: 0x009387EA
		public ulong FsiTxtFileIdHigh { get; set; }

		// Token: 0x17007F69 RID: 32617
		// (get) Token: 0x06019A55 RID: 105045 RVA: 0x0093A5F3 File Offset: 0x009387F3
		// (set) Token: 0x06019A56 RID: 105046 RVA: 0x0093A5FB File Offset: 0x009387FB
		public int FsiColOffset { get; set; }

		// Token: 0x17007F6A RID: 32618
		// (get) Token: 0x06019A57 RID: 105047 RVA: 0x0093A604 File Offset: 0x00938804
		// (set) Token: 0x06019A58 RID: 105048 RVA: 0x0093A60C File Offset: 0x0093880C
		public ulong FsiCurrentLsn { get; set; }

		// Token: 0x17007F6B RID: 32619
		// (get) Token: 0x06019A59 RID: 105049 RVA: 0x0093A615 File Offset: 0x00938815
		// (set) Token: 0x06019A5A RID: 105050 RVA: 0x0093A61D File Offset: 0x0093881D
		public ulong FsiBaseLsn { get; set; }

		// Token: 0x17007F6C RID: 32620
		// (get) Token: 0x06019A5B RID: 105051 RVA: 0x0093A626 File Offset: 0x00938826
		// (set) Token: 0x06019A5C RID: 105052 RVA: 0x0093A62E File Offset: 0x0093882E
		public ushort FsiFilegroupId { get; set; }

		// Token: 0x17007F6D RID: 32621
		// (get) Token: 0x06019A5D RID: 105053 RVA: 0x0093A637 File Offset: 0x00938837
		// (set) Token: 0x06019A5E RID: 105054 RVA: 0x0093A63F File Offset: 0x0093883F
		public uint FsiDbId { get; set; }

		// Token: 0x17007F6E RID: 32622
		// (get) Token: 0x06019A5F RID: 105055 RVA: 0x0093A648 File Offset: 0x00938848
		// (set) Token: 0x06019A60 RID: 105056 RVA: 0x0093A650 File Offset: 0x00938850
		public uint FsiInfoFlags { get; set; }

		// Token: 0x17007F6F RID: 32623
		// (get) Token: 0x06019A61 RID: 105057 RVA: 0x0093A659 File Offset: 0x00938859
		// (set) Token: 0x06019A62 RID: 105058 RVA: 0x0093A661 File Offset: 0x00938861
		public ulong FsiSize { get; set; }

		// Token: 0x17007F70 RID: 32624
		// (get) Token: 0x06019A63 RID: 105059 RVA: 0x0093A66A File Offset: 0x0093886A
		// (set) Token: 0x06019A64 RID: 105060 RVA: 0x0093A672 File Offset: 0x00938872
		public ulong FsiOffset { get; set; }

		// Token: 0x17007F71 RID: 32625
		// (get) Token: 0x06019A65 RID: 105061 RVA: 0x0093A67B File Offset: 0x0093887B
		// (set) Token: 0x06019A66 RID: 105062 RVA: 0x0093A683 File Offset: 0x00938883
		public ulong FsiOldSize { get; set; }

		// Token: 0x17007F72 RID: 32626
		// (get) Token: 0x06019A67 RID: 105063 RVA: 0x0093A68C File Offset: 0x0093888C
		// (set) Token: 0x06019A68 RID: 105064 RVA: 0x0093A694 File Offset: 0x00938894
		public ulong FsiNewSize { get; set; }

		// Token: 0x17007F73 RID: 32627
		// (get) Token: 0x06019A69 RID: 105065 RVA: 0x0093A69D File Offset: 0x0093889D
		// (set) Token: 0x06019A6A RID: 105066 RVA: 0x0093A6A5 File Offset: 0x009388A5
		public ulong LogRowsetId { get; set; }

		// Token: 0x17007F74 RID: 32628
		// (get) Token: 0x06019A6B RID: 105067 RVA: 0x0093A6AE File Offset: 0x009388AE
		// (set) Token: 0x06019A6C RID: 105068 RVA: 0x0093A6B6 File Offset: 0x009388B6
		public ulong LogTxtFileIdLow { get; set; }

		// Token: 0x17007F75 RID: 32629
		// (get) Token: 0x06019A6D RID: 105069 RVA: 0x0093A6BF File Offset: 0x009388BF
		// (set) Token: 0x06019A6E RID: 105070 RVA: 0x0093A6C7 File Offset: 0x009388C7
		public ulong LogTxtFileIdHigh { get; set; }

		// Token: 0x17007F76 RID: 32630
		// (get) Token: 0x06019A6F RID: 105071 RVA: 0x0093A6D0 File Offset: 0x009388D0
		// (set) Token: 0x06019A70 RID: 105072 RVA: 0x0093A6D8 File Offset: 0x009388D8
		public ulong LogCurrentLsn { get; set; }

		// Token: 0x17007F77 RID: 32631
		// (get) Token: 0x06019A71 RID: 105073 RVA: 0x0093A6E1 File Offset: 0x009388E1
		// (set) Token: 0x06019A72 RID: 105074 RVA: 0x0093A6E9 File Offset: 0x009388E9
		public ulong LogBaseLsn { get; set; }

		// Token: 0x17007F78 RID: 32632
		// (get) Token: 0x06019A73 RID: 105075 RVA: 0x0093A6F2 File Offset: 0x009388F2
		// (set) Token: 0x06019A74 RID: 105076 RVA: 0x0093A6FA File Offset: 0x009388FA
		public ushort LogFilegroupId { get; set; }

		// Token: 0x17007F79 RID: 32633
		// (get) Token: 0x06019A75 RID: 105077 RVA: 0x0093A703 File Offset: 0x00938903
		// (set) Token: 0x06019A76 RID: 105078 RVA: 0x0093A70B File Offset: 0x0093890B
		public uint LogDbId { get; set; }

		// Token: 0x17007F7A RID: 32634
		// (get) Token: 0x06019A77 RID: 105079 RVA: 0x0093A714 File Offset: 0x00938914
		// (set) Token: 0x06019A78 RID: 105080 RVA: 0x0093A71C File Offset: 0x0093891C
		public string BeginLsn { get; set; }

		// Token: 0x17007F7B RID: 32635
		// (get) Token: 0x06019A79 RID: 105081 RVA: 0x0093A725 File Offset: 0x00938925
		// (set) Token: 0x06019A7A RID: 105082 RVA: 0x0093A72D File Offset: 0x0093892D
		public string EndLsn { get; set; }

		// Token: 0x17007F7C RID: 32636
		// (get) Token: 0x06019A7B RID: 105083 RVA: 0x0093A736 File Offset: 0x00938936
		public override string EventName
		{
			get
			{
				return "sqlserver.logreader_process_filestream_info";
			}
		}

		// Token: 0x06019A7C RID: 105084 RVA: 0x0093A740 File Offset: 0x00938940
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.LogOperation = (SqlserverLogOp)Convert.ToInt32(value, CultureInfo.InvariantCulture);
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
