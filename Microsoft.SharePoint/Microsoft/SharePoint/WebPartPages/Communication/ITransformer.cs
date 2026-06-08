using System;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002D9A RID: 11674
	internal interface ITransformer : IConnector
	{
		// Token: 0x17009369 RID: 37737
		// (get) Token: 0x0601C4E2 RID: 115938
		string ConsumerInterfaceName { get; }

		// Token: 0x1700936A RID: 37738
		// (get) Token: 0x0601C4E3 RID: 115939
		string ProviderInterfaceName { get; }

		// Token: 0x1700936B RID: 37739
		// (set) Token: 0x0601C4E4 RID: 115940
		ConnectionRunAt RunAt { set; }

		// Token: 0x1700936C RID: 37740
		// (get) Token: 0x0601C4E5 RID: 115941
		// (set) Token: 0x0601C4E6 RID: 115942
		int Qualifier { get; set; }

		// Token: 0x0601C4E7 RID: 115943
		string GetTransformName();

		// Token: 0x0601C4E8 RID: 115944
		string GetClientSideRegisterScript();
	}
}
