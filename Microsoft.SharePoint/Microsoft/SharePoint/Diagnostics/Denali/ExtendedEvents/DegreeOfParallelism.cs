using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028FB RID: 10491
	internal sealed class DegreeOfParallelism : SqlDenaliExtendedEvent
	{
		// Token: 0x17007A64 RID: 31332
		// (get) Token: 0x06018F96 RID: 102294 RVA: 0x0092EDB7 File Offset: 0x0092CFB7
		// (set) Token: 0x06018F97 RID: 102295 RVA: 0x0092EDBF File Offset: 0x0092CFBF
		public uint Dop { get; set; }

		// Token: 0x17007A65 RID: 31333
		// (get) Token: 0x06018F98 RID: 102296 RVA: 0x0092EDC8 File Offset: 0x0092CFC8
		// (set) Token: 0x06018F99 RID: 102297 RVA: 0x0092EDD0 File Offset: 0x0092CFD0
		public SqlserverDopStatementType StatementType { get; set; }

		// Token: 0x17007A66 RID: 31334
		// (get) Token: 0x06018F9A RID: 102298 RVA: 0x0092EDD9 File Offset: 0x0092CFD9
		// (set) Token: 0x06018F9B RID: 102299 RVA: 0x0092EDE1 File Offset: 0x0092CFE1
		public uint WorkspaceMemoryGrantKb { get; set; }

		// Token: 0x17007A67 RID: 31335
		// (get) Token: 0x06018F9C RID: 102300 RVA: 0x0092EDEA File Offset: 0x0092CFEA
		public override string EventName
		{
			get
			{
				return "sqlserver.degree_of_parallelism";
			}
		}

		// Token: 0x06018F9D RID: 102301 RVA: 0x0092EDF4 File Offset: 0x0092CFF4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Dop = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.StatementType = (SqlserverDopStatementType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.WorkspaceMemoryGrantKb = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
