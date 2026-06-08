using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029EC RID: 10732
	internal sealed class QueryCacheRemovalStatistics : SqlDenaliExtendedEvent
	{
		// Token: 0x170080E3 RID: 32995
		// (get) Token: 0x06019D85 RID: 105861 RVA: 0x0093DCDB File Offset: 0x0093BEDB
		// (set) Token: 0x06019D86 RID: 105862 RVA: 0x0093DCE3 File Offset: 0x0093BEE3
		public ulong RecompileCount { get; set; }

		// Token: 0x170080E4 RID: 32996
		// (get) Token: 0x06019D87 RID: 105863 RVA: 0x0093DCEC File Offset: 0x0093BEEC
		// (set) Token: 0x06019D88 RID: 105864 RVA: 0x0093DCF4 File Offset: 0x0093BEF4
		public SqlserverStatisticObjectType CompiledObjectType { get; set; }

		// Token: 0x170080E5 RID: 32997
		// (get) Token: 0x06019D89 RID: 105865 RVA: 0x0093DCFD File Offset: 0x0093BEFD
		// (set) Token: 0x06019D8A RID: 105866 RVA: 0x0093DD05 File Offset: 0x0093BF05
		public int CompiledObjectId { get; set; }

		// Token: 0x170080E6 RID: 32998
		// (get) Token: 0x06019D8B RID: 105867 RVA: 0x0093DD0E File Offset: 0x0093BF0E
		// (set) Token: 0x06019D8C RID: 105868 RVA: 0x0093DD16 File Offset: 0x0093BF16
		public int BeginOffset { get; set; }

		// Token: 0x170080E7 RID: 32999
		// (get) Token: 0x06019D8D RID: 105869 RVA: 0x0093DD1F File Offset: 0x0093BF1F
		// (set) Token: 0x06019D8E RID: 105870 RVA: 0x0093DD27 File Offset: 0x0093BF27
		public int EndOffset { get; set; }

		// Token: 0x170080E8 RID: 33000
		// (get) Token: 0x06019D8F RID: 105871 RVA: 0x0093DD30 File Offset: 0x0093BF30
		// (set) Token: 0x06019D90 RID: 105872 RVA: 0x0093DD38 File Offset: 0x0093BF38
		public byte[] PlanHandle { get; set; }

		// Token: 0x170080E9 RID: 33001
		// (get) Token: 0x06019D91 RID: 105873 RVA: 0x0093DD41 File Offset: 0x0093BF41
		// (set) Token: 0x06019D92 RID: 105874 RVA: 0x0093DD49 File Offset: 0x0093BF49
		public byte[] SqlHandle { get; set; }

		// Token: 0x170080EA RID: 33002
		// (get) Token: 0x06019D93 RID: 105875 RVA: 0x0093DD52 File Offset: 0x0093BF52
		// (set) Token: 0x06019D94 RID: 105876 RVA: 0x0093DD5A File Offset: 0x0093BF5A
		public string ExecutionStatistics { get; set; }

		// Token: 0x170080EB RID: 33003
		// (get) Token: 0x06019D95 RID: 105877 RVA: 0x0093DD63 File Offset: 0x0093BF63
		public override string EventName
		{
			get
			{
				return "sqlserver.query_cache_removal_statistics";
			}
		}

		// Token: 0x06019D96 RID: 105878 RVA: 0x0093DD6C File Offset: 0x0093BF6C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.RecompileCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.CompiledObjectType = (SqlserverStatisticObjectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.CompiledObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.BeginOffset = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.EndOffset = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.PlanHandle = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			case 6:
				this.SqlHandle = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			case 7:
				this.ExecutionStatistics = value;
				return;
			default:
				return;
			}
		}
	}
}
