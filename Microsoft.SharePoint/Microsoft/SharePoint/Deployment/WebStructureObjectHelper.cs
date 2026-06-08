using System;
using System.Data.SqlClient;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020018B3 RID: 6323
	internal class WebStructureObjectHelper : ObjectHelper
	{
		// Token: 0x06010012 RID: 65554 RVA: 0x00650367 File Offset: 0x0064E567
		public override void RetrieveData(ExportObject exportObject)
		{
			exportObject.Type = typeof(DeploymentWebStructure);
		}

		// Token: 0x06010013 RID: 65555 RVA: 0x00650379 File Offset: 0x0064E579
		protected override SqlCommand GetNextBatchQuery()
		{
			throw new NotImplementedException();
		}
	}
}
