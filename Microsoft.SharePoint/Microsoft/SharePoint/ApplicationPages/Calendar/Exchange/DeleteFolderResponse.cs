using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F24 RID: 3876
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	[DebuggerStepThrough]
	[MessageContract(IsWrapped = false)]
	internal class DeleteFolderResponse
	{
		// Token: 0x06009EEA RID: 40682 RVA: 0x0040CD32 File Offset: 0x0040AF32
		public DeleteFolderResponse()
		{
		}

		// Token: 0x06009EEB RID: 40683 RVA: 0x0040CD3A File Offset: 0x0040AF3A
		public DeleteFolderResponse(ServerVersionInfo ServerVersionInfo, DeleteFolderResponseType DeleteFolderResponse1)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.DeleteFolderResponse1 = DeleteFolderResponse1;
		}

		// Token: 0x04005B09 RID: 23305
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005B0A RID: 23306
		[MessageBodyMember(Name = "DeleteFolderResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public DeleteFolderResponseType DeleteFolderResponse1;
	}
}
