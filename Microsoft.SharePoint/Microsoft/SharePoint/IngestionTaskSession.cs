using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020011B8 RID: 4536
	internal class IngestionTaskSession
	{
		// Token: 0x0600B5B5 RID: 46517 RVA: 0x0048FA50 File Offset: 0x0048DC50
		internal IngestionTaskSession(string tenantId, string connectionString)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x0600B5B6 RID: 46518 RVA: 0x0048FA5D File Offset: 0x0048DC5D
		internal IngestionTaskSession(string tenantId, string storageAccountName, string accessKey)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x0600B5B7 RID: 46519 RVA: 0x0048FA6A File Offset: 0x0048DC6A
		internal IngestionTaskSession(string tenantId, string storageAccountName, string accessKey, string jobId)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x04006A8A RID: 27274
		private const int OperationBatchSize = 100;

		// Token: 0x04006A8B RID: 27275
		private const int QueryBatchSize = 1000;

		// Token: 0x04006A8C RID: 27276
		private const string AzureTableNamePrefix = "IngestionTask";
	}
}
