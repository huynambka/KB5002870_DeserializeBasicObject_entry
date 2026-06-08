using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F32 RID: 3890
	[DebuggerStepThrough]
	[MessageContract(IsWrapped = false)]
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	internal class SyncFolderHierarchyResponse
	{
		// Token: 0x06009F06 RID: 40710 RVA: 0x0040CF77 File Offset: 0x0040B177
		public SyncFolderHierarchyResponse()
		{
		}

		// Token: 0x06009F07 RID: 40711 RVA: 0x0040CF7F File Offset: 0x0040B17F
		public SyncFolderHierarchyResponse(ServerVersionInfo ServerVersionInfo, SyncFolderHierarchyResponseType SyncFolderHierarchyResponse1)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.SyncFolderHierarchyResponse1 = SyncFolderHierarchyResponse1;
		}

		// Token: 0x04005B3A RID: 23354
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005B3B RID: 23355
		[MessageBodyMember(Name = "SyncFolderHierarchyResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public SyncFolderHierarchyResponseType SyncFolderHierarchyResponse1;
	}
}
