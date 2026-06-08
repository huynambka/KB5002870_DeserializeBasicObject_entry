using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029C3 RID: 10691
	internal sealed class ModuleEnd : SqlDenaliExtendedEvent
	{
		// Token: 0x17007FBE RID: 32702
		// (get) Token: 0x06019B12 RID: 105234 RVA: 0x0093B2A0 File Offset: 0x009394A0
		// (set) Token: 0x06019B13 RID: 105235 RVA: 0x0093B2A8 File Offset: 0x009394A8
		public uint SourceDatabaseId { get; set; }

		// Token: 0x17007FBF RID: 32703
		// (get) Token: 0x06019B14 RID: 105236 RVA: 0x0093B2B1 File Offset: 0x009394B1
		// (set) Token: 0x06019B15 RID: 105237 RVA: 0x0093B2B9 File Offset: 0x009394B9
		public int ObjectId { get; set; }

		// Token: 0x17007FC0 RID: 32704
		// (get) Token: 0x06019B16 RID: 105238 RVA: 0x0093B2C2 File Offset: 0x009394C2
		// (set) Token: 0x06019B17 RID: 105239 RVA: 0x0093B2CA File Offset: 0x009394CA
		public ulong Duration { get; set; }

		// Token: 0x17007FC1 RID: 32705
		// (get) Token: 0x06019B18 RID: 105240 RVA: 0x0093B2D3 File Offset: 0x009394D3
		// (set) Token: 0x06019B19 RID: 105241 RVA: 0x0093B2DB File Offset: 0x009394DB
		public ulong RowCount { get; set; }

		// Token: 0x17007FC2 RID: 32706
		// (get) Token: 0x06019B1A RID: 105242 RVA: 0x0093B2E4 File Offset: 0x009394E4
		// (set) Token: 0x06019B1B RID: 105243 RVA: 0x0093B2EC File Offset: 0x009394EC
		public int LineNumber { get; set; }

		// Token: 0x17007FC3 RID: 32707
		// (get) Token: 0x06019B1C RID: 105244 RVA: 0x0093B2F5 File Offset: 0x009394F5
		// (set) Token: 0x06019B1D RID: 105245 RVA: 0x0093B2FD File Offset: 0x009394FD
		public int Offset { get; set; }

		// Token: 0x17007FC4 RID: 32708
		// (get) Token: 0x06019B1E RID: 105246 RVA: 0x0093B306 File Offset: 0x00939506
		// (set) Token: 0x06019B1F RID: 105247 RVA: 0x0093B30E File Offset: 0x0093950E
		public int OffsetEnd { get; set; }

		// Token: 0x17007FC5 RID: 32709
		// (get) Token: 0x06019B20 RID: 105248 RVA: 0x0093B317 File Offset: 0x00939517
		// (set) Token: 0x06019B21 RID: 105249 RVA: 0x0093B31F File Offset: 0x0093951F
		public string ObjectType { get; set; }

		// Token: 0x17007FC6 RID: 32710
		// (get) Token: 0x06019B22 RID: 105250 RVA: 0x0093B328 File Offset: 0x00939528
		// (set) Token: 0x06019B23 RID: 105251 RVA: 0x0093B330 File Offset: 0x00939530
		public string ObjectName { get; set; }

		// Token: 0x17007FC7 RID: 32711
		// (get) Token: 0x06019B24 RID: 105252 RVA: 0x0093B339 File Offset: 0x00939539
		// (set) Token: 0x06019B25 RID: 105253 RVA: 0x0093B341 File Offset: 0x00939541
		public string Statement { get; set; }

		// Token: 0x17007FC8 RID: 32712
		// (get) Token: 0x06019B26 RID: 105254 RVA: 0x0093B34A File Offset: 0x0093954A
		public override string EventName
		{
			get
			{
				return "sqlserver.module_end";
			}
		}

		// Token: 0x06019B27 RID: 105255 RVA: 0x0093B354 File Offset: 0x00939554
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.SourceDatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.RowCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.LineNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.Offset = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.OffsetEnd = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.ObjectType = value;
				return;
			case 8:
				this.ObjectName = value;
				return;
			case 9:
				this.Statement = value;
				return;
			default:
				return;
			}
		}
	}
}
