using System;
using System.Data;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x020036E3 RID: 14051
	internal interface IDataRowProvider
	{
		// Token: 0x060207E6 RID: 133094
		DataRow EntityAsDataRow(DataTable tableToAddRowTo);

		// Token: 0x060207E7 RID: 133095
		DataRow EntityAsFormattedDataRow(DataTable tableToAddRowTo);
	}
}
