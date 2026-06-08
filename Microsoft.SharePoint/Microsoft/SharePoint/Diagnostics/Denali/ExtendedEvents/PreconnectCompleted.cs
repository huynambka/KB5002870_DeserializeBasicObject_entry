using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029DF RID: 10719
	internal sealed class PreconnectCompleted : SqlDenaliExtendedEvent
	{
		// Token: 0x170080A3 RID: 32931
		// (get) Token: 0x06019CF8 RID: 105720 RVA: 0x0093D3DB File Offset: 0x0093B5DB
		// (set) Token: 0x06019CF9 RID: 105721 RVA: 0x0093D3E3 File Offset: 0x0093B5E3
		public SqlserverPreconnectType PreconnectType { get; set; }

		// Token: 0x170080A4 RID: 32932
		// (get) Token: 0x06019CFA RID: 105722 RVA: 0x0093D3EC File Offset: 0x0093B5EC
		// (set) Token: 0x06019CFB RID: 105723 RVA: 0x0093D3F4 File Offset: 0x0093B5F4
		public uint DatabaseId { get; set; }

		// Token: 0x170080A5 RID: 32933
		// (get) Token: 0x06019CFC RID: 105724 RVA: 0x0093D3FD File Offset: 0x0093B5FD
		// (set) Token: 0x06019CFD RID: 105725 RVA: 0x0093D405 File Offset: 0x0093B605
		public int ObjectId { get; set; }

		// Token: 0x170080A6 RID: 32934
		// (get) Token: 0x06019CFE RID: 105726 RVA: 0x0093D40E File Offset: 0x0093B60E
		// (set) Token: 0x06019CFF RID: 105727 RVA: 0x0093D416 File Offset: 0x0093B616
		public SqlserverObjectType ObjectType { get; set; }

		// Token: 0x170080A7 RID: 32935
		// (get) Token: 0x06019D00 RID: 105728 RVA: 0x0093D41F File Offset: 0x0093B61F
		// (set) Token: 0x06019D01 RID: 105729 RVA: 0x0093D427 File Offset: 0x0093B627
		public ulong Duration { get; set; }

		// Token: 0x170080A8 RID: 32936
		// (get) Token: 0x06019D02 RID: 105730 RVA: 0x0093D430 File Offset: 0x0093B630
		// (set) Token: 0x06019D03 RID: 105731 RVA: 0x0093D438 File Offset: 0x0093B638
		public ulong CpuTime { get; set; }

		// Token: 0x170080A9 RID: 32937
		// (get) Token: 0x06019D04 RID: 105732 RVA: 0x0093D441 File Offset: 0x0093B641
		// (set) Token: 0x06019D05 RID: 105733 RVA: 0x0093D449 File Offset: 0x0093B649
		public ulong PhysicalReads { get; set; }

		// Token: 0x170080AA RID: 32938
		// (get) Token: 0x06019D06 RID: 105734 RVA: 0x0093D452 File Offset: 0x0093B652
		// (set) Token: 0x06019D07 RID: 105735 RVA: 0x0093D45A File Offset: 0x0093B65A
		public ulong LogicalReads { get; set; }

		// Token: 0x170080AB RID: 32939
		// (get) Token: 0x06019D08 RID: 105736 RVA: 0x0093D463 File Offset: 0x0093B663
		// (set) Token: 0x06019D09 RID: 105737 RVA: 0x0093D46B File Offset: 0x0093B66B
		public ulong Writes { get; set; }

		// Token: 0x170080AC RID: 32940
		// (get) Token: 0x06019D0A RID: 105738 RVA: 0x0093D474 File Offset: 0x0093B674
		// (set) Token: 0x06019D0B RID: 105739 RVA: 0x0093D47C File Offset: 0x0093B67C
		public int ErrorNumber { get; set; }

		// Token: 0x170080AD RID: 32941
		// (get) Token: 0x06019D0C RID: 105740 RVA: 0x0093D485 File Offset: 0x0093B685
		// (set) Token: 0x06019D0D RID: 105741 RVA: 0x0093D48D File Offset: 0x0093B68D
		public int ErrorState { get; set; }

		// Token: 0x170080AE RID: 32942
		// (get) Token: 0x06019D0E RID: 105742 RVA: 0x0093D496 File Offset: 0x0093B696
		// (set) Token: 0x06019D0F RID: 105743 RVA: 0x0093D49E File Offset: 0x0093B69E
		public string ObjectName { get; set; }

		// Token: 0x170080AF RID: 32943
		// (get) Token: 0x06019D10 RID: 105744 RVA: 0x0093D4A7 File Offset: 0x0093B6A7
		// (set) Token: 0x06019D11 RID: 105745 RVA: 0x0093D4AF File Offset: 0x0093B6AF
		public string WorkloadGroupName { get; set; }

		// Token: 0x170080B0 RID: 32944
		// (get) Token: 0x06019D12 RID: 105746 RVA: 0x0093D4B8 File Offset: 0x0093B6B8
		// (set) Token: 0x06019D13 RID: 105747 RVA: 0x0093D4C0 File Offset: 0x0093B6C0
		public string DatabaseName { get; set; }

		// Token: 0x170080B1 RID: 32945
		// (get) Token: 0x06019D14 RID: 105748 RVA: 0x0093D4C9 File Offset: 0x0093B6C9
		public override string EventName
		{
			get
			{
				return "sqlserver.preconnect_completed";
			}
		}

		// Token: 0x06019D15 RID: 105749 RVA: 0x0093D4D0 File Offset: 0x0093B6D0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.PreconnectType = (SqlserverPreconnectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.ObjectType = (SqlserverObjectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.CpuTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.PhysicalReads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.LogicalReads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.Writes = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.ErrorNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.ErrorState = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.ObjectName = value;
				return;
			case 12:
				this.WorkloadGroupName = value;
				return;
			case 13:
				this.DatabaseName = value;
				return;
			default:
				return;
			}
		}
	}
}
