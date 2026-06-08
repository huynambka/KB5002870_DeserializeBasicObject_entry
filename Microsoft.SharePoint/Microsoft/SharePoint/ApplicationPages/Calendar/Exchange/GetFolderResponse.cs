using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F1E RID: 3870
	[MessageContract(IsWrapped = false)]
	[DebuggerStepThrough]
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	internal class GetFolderResponse
	{
		// Token: 0x06009EDE RID: 40670 RVA: 0x0040CC50 File Offset: 0x0040AE50
		public GetFolderResponse()
		{
		}

		// Token: 0x06009EDF RID: 40671 RVA: 0x0040CC58 File Offset: 0x0040AE58
		public GetFolderResponse(ServerVersionInfo ServerVersionInfo, GetFolderResponseType GetFolderResponse1)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.GetFolderResponse1 = GetFolderResponse1;
		}

		// Token: 0x04005AF7 RID: 23287
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005AF8 RID: 23288
		[MessageBodyMember(Name = "GetFolderResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public GetFolderResponseType GetFolderResponse1;
	}
}
