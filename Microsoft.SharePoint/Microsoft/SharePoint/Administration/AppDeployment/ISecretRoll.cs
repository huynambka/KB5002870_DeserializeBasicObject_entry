using System;
using Microsoft.SharePoint.Lifecycle;

namespace Microsoft.SharePoint.Administration.AppDeployment
{
	// Token: 0x02000D18 RID: 3352
	internal interface ISecretRoll
	{
		// Token: 0x06008F32 RID: 36658
		TaskSuccess SecretRoll();

		// Token: 0x06008F33 RID: 36659
		TaskSuccess RollbackSecretRoll(bool overwrite);
	}
}
