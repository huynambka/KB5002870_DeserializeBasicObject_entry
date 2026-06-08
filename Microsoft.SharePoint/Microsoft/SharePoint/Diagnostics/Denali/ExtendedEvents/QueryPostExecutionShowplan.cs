using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029EF RID: 10735
	internal sealed class QueryPostExecutionShowplan : SqlDenaliExtendedEvent
	{
		// Token: 0x17008100 RID: 33024
		// (get) Token: 0x06019DC2 RID: 105922 RVA: 0x0093E105 File Offset: 0x0093C305
		// (set) Token: 0x06019DC3 RID: 105923 RVA: 0x0093E10D File Offset: 0x0093C30D
		public uint SourceDatabaseId { get; set; }

		// Token: 0x17008101 RID: 33025
		// (get) Token: 0x06019DC4 RID: 105924 RVA: 0x0093E116 File Offset: 0x0093C316
		// (set) Token: 0x06019DC5 RID: 105925 RVA: 0x0093E11E File Offset: 0x0093C31E
		public SqlserverObjectType ObjectType { get; set; }

		// Token: 0x17008102 RID: 33026
		// (get) Token: 0x06019DC6 RID: 105926 RVA: 0x0093E127 File Offset: 0x0093C327
		// (set) Token: 0x06019DC7 RID: 105927 RVA: 0x0093E12F File Offset: 0x0093C32F
		public int ObjectId { get; set; }

		// Token: 0x17008103 RID: 33027
		// (get) Token: 0x06019DC8 RID: 105928 RVA: 0x0093E138 File Offset: 0x0093C338
		// (set) Token: 0x06019DC9 RID: 105929 RVA: 0x0093E140 File Offset: 0x0093C340
		public ushort NestLevel { get; set; }

		// Token: 0x17008104 RID: 33028
		// (get) Token: 0x06019DCA RID: 105930 RVA: 0x0093E149 File Offset: 0x0093C349
		// (set) Token: 0x06019DCB RID: 105931 RVA: 0x0093E151 File Offset: 0x0093C351
		public ulong CpuTime { get; set; }

		// Token: 0x17008105 RID: 33029
		// (get) Token: 0x06019DCC RID: 105932 RVA: 0x0093E15A File Offset: 0x0093C35A
		// (set) Token: 0x06019DCD RID: 105933 RVA: 0x0093E162 File Offset: 0x0093C362
		public ulong Duration { get; set; }

		// Token: 0x17008106 RID: 33030
		// (get) Token: 0x06019DCE RID: 105934 RVA: 0x0093E16B File Offset: 0x0093C36B
		// (set) Token: 0x06019DCF RID: 105935 RVA: 0x0093E173 File Offset: 0x0093C373
		public int EstimatedRows { get; set; }

		// Token: 0x17008107 RID: 33031
		// (get) Token: 0x06019DD0 RID: 105936 RVA: 0x0093E17C File Offset: 0x0093C37C
		// (set) Token: 0x06019DD1 RID: 105937 RVA: 0x0093E184 File Offset: 0x0093C384
		public int EstimatedCost { get; set; }

		// Token: 0x17008108 RID: 33032
		// (get) Token: 0x06019DD2 RID: 105938 RVA: 0x0093E18D File Offset: 0x0093C38D
		// (set) Token: 0x06019DD3 RID: 105939 RVA: 0x0093E195 File Offset: 0x0093C395
		public string ObjectName { get; set; }

		// Token: 0x17008109 RID: 33033
		// (get) Token: 0x06019DD4 RID: 105940 RVA: 0x0093E19E File Offset: 0x0093C39E
		// (set) Token: 0x06019DD5 RID: 105941 RVA: 0x0093E1A6 File Offset: 0x0093C3A6
		public string ShowplanXml { get; set; }

		// Token: 0x1700810A RID: 33034
		// (get) Token: 0x06019DD6 RID: 105942 RVA: 0x0093E1AF File Offset: 0x0093C3AF
		// (set) Token: 0x06019DD7 RID: 105943 RVA: 0x0093E1B7 File Offset: 0x0093C3B7
		public string DatabaseName { get; set; }

		// Token: 0x1700810B RID: 33035
		// (get) Token: 0x06019DD8 RID: 105944 RVA: 0x0093E1C0 File Offset: 0x0093C3C0
		public override string EventName
		{
			get
			{
				return "sqlserver.query_post_execution_showplan";
			}
		}

		// Token: 0x06019DD9 RID: 105945 RVA: 0x0093E1C8 File Offset: 0x0093C3C8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.SourceDatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ObjectType = (SqlserverObjectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.NestLevel = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.CpuTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.EstimatedRows = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.EstimatedCost = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.ObjectName = value;
				return;
			case 9:
				this.ShowplanXml = value;
				return;
			case 10:
				this.DatabaseName = value;
				return;
			default:
				return;
			}
		}
	}
}
