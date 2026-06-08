using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F34 RID: 3892
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	[MessageContract(IsWrapped = false)]
	[DebuggerStepThrough]
	internal class SyncFolderItemsResponse
	{
		// Token: 0x06009F0A RID: 40714 RVA: 0x0040CFCA File Offset: 0x0040B1CA
		public SyncFolderItemsResponse()
		{
		}

		// Token: 0x06009F0B RID: 40715 RVA: 0x0040CFD2 File Offset: 0x0040B1D2
		public SyncFolderItemsResponse(ServerVersionInfo ServerVersionInfo, SyncFolderItemsResponseType SyncFolderItemsResponse1)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.SyncFolderItemsResponse1 = SyncFolderItemsResponse1;
		}

		// Token: 0x04005B41 RID: 23361
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005B42 RID: 23362
		[MessageBodyMember(Name = "SyncFolderItemsResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public SyncFolderItemsResponseType SyncFolderItemsResponse1;
	}
}
