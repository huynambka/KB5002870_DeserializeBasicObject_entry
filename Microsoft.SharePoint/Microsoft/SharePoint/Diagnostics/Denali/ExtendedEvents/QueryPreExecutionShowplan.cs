using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029F0 RID: 10736
	internal sealed class QueryPreExecutionShowplan : SqlDenaliExtendedEvent
	{
		// Token: 0x1700810C RID: 33036
		// (get) Token: 0x06019DDB RID: 105947 RVA: 0x0093E2B9 File Offset: 0x0093C4B9
		// (set) Token: 0x06019DDC RID: 105948 RVA: 0x0093E2C1 File Offset: 0x0093C4C1
		public uint SourceDatabaseId { get; set; }

		// Token: 0x1700810D RID: 33037
		// (get) Token: 0x06019DDD RID: 105949 RVA: 0x0093E2CA File Offset: 0x0093C4CA
		// (set) Token: 0x06019DDE RID: 105950 RVA: 0x0093E2D2 File Offset: 0x0093C4D2
		public SqlserverObjectType ObjectType { get; set; }

		// Token: 0x1700810E RID: 33038
		// (get) Token: 0x06019DDF RID: 105951 RVA: 0x0093E2DB File Offset: 0x0093C4DB
		// (set) Token: 0x06019DE0 RID: 105952 RVA: 0x0093E2E3 File Offset: 0x0093C4E3
		public int ObjectId { get; set; }

		// Token: 0x1700810F RID: 33039
		// (get) Token: 0x06019DE1 RID: 105953 RVA: 0x0093E2EC File Offset: 0x0093C4EC
		// (set) Token: 0x06019DE2 RID: 105954 RVA: 0x0093E2F4 File Offset: 0x0093C4F4
		public ushort NestLevel { get; set; }

		// Token: 0x17008110 RID: 33040
		// (get) Token: 0x06019DE3 RID: 105955 RVA: 0x0093E2FD File Offset: 0x0093C4FD
		// (set) Token: 0x06019DE4 RID: 105956 RVA: 0x0093E305 File Offset: 0x0093C505
		public int EstimatedRows { get; set; }

		// Token: 0x17008111 RID: 33041
		// (get) Token: 0x06019DE5 RID: 105957 RVA: 0x0093E30E File Offset: 0x0093C50E
		// (set) Token: 0x06019DE6 RID: 105958 RVA: 0x0093E316 File Offset: 0x0093C516
		public int EstimatedCost { get; set; }

		// Token: 0x17008112 RID: 33042
		// (get) Token: 0x06019DE7 RID: 105959 RVA: 0x0093E31F File Offset: 0x0093C51F
		// (set) Token: 0x06019DE8 RID: 105960 RVA: 0x0093E327 File Offset: 0x0093C527
		public string ObjectName { get; set; }

		// Token: 0x17008113 RID: 33043
		// (get) Token: 0x06019DE9 RID: 105961 RVA: 0x0093E330 File Offset: 0x0093C530
		// (set) Token: 0x06019DEA RID: 105962 RVA: 0x0093E338 File Offset: 0x0093C538
		public string ShowplanXml { get; set; }

		// Token: 0x17008114 RID: 33044
		// (get) Token: 0x06019DEB RID: 105963 RVA: 0x0093E341 File Offset: 0x0093C541
		// (set) Token: 0x06019DEC RID: 105964 RVA: 0x0093E349 File Offset: 0x0093C549
		public string DatabaseName { get; set; }

		// Token: 0x17008115 RID: 33045
		// (get) Token: 0x06019DED RID: 105965 RVA: 0x0093E352 File Offset: 0x0093C552
		public override string EventName
		{
			get
			{
				return "sqlserver.query_pre_execution_showplan";
			}
		}

		// Token: 0x06019DEE RID: 105966 RVA: 0x0093E35C File Offset: 0x0093C55C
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
				this.EstimatedRows = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.EstimatedCost = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.ObjectName = value;
				return;
			case 7:
				this.ShowplanXml = value;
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
