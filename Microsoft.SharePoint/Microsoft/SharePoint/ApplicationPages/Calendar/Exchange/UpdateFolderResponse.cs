using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F26 RID: 3878
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	[MessageContract(IsWrapped = false)]
	[DebuggerStepThrough]
	internal class UpdateFolderResponse
	{
		// Token: 0x06009EEE RID: 40686 RVA: 0x0040CD85 File Offset: 0x0040AF85
		public UpdateFolderResponse()
		{
		}

		// Token: 0x06009EEF RID: 40687 RVA: 0x0040CD8D File Offset: 0x0040AF8D
		public UpdateFolderResponse(ServerVersionInfo ServerVersionInfo, UpdateFolderResponseType UpdateFolderResponse1)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.UpdateFolderResponse1 = UpdateFolderResponse1;
		}

		// Token: 0x04005B10 RID: 23312
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005B11 RID: 23313
		[MessageBodyMember(Name = "UpdateFolderResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public UpdateFolderResponseType UpdateFolderResponse1;
	}
}
