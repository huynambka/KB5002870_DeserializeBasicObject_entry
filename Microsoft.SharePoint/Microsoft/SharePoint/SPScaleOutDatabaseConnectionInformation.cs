using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02002717 RID: 10007
	internal class SPScaleOutDatabaseConnectionInformation
	{
		// Token: 0x06018222 RID: 98850 RVA: 0x0091E34C File Offset: 0x0091C54C
		public SPScaleOutDatabaseConnectionInformation(string connectionString, bool isSqlAzure)
		{
			this.ConnectionString = connectionString;
			this.IsSqlAzure = isSqlAzure;
		}

		// Token: 0x1700744D RID: 29773
		// (get) Token: 0x06018223 RID: 98851 RVA: 0x0091E362 File Offset: 0x0091C562
		// (set) Token: 0x06018224 RID: 98852 RVA: 0x0091E36A File Offset: 0x0091C56A
		public string ConnectionString { get; private set; }

		// Token: 0x1700744E RID: 29774
		// (get) Token: 0x06018225 RID: 98853 RVA: 0x0091E373 File Offset: 0x0091C573
		// (set) Token: 0x06018226 RID: 98854 RVA: 0x0091E37B File Offset: 0x0091C57B
		public bool IsSqlAzure { get; private set; }
	}
}
