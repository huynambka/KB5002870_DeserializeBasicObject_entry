using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F22 RID: 3874
	[DebuggerStepThrough]
	[MessageContract(IsWrapped = false)]
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	internal class CreateFolderResponse
	{
		// Token: 0x06009EE6 RID: 40678 RVA: 0x0040CCDF File Offset: 0x0040AEDF
		public CreateFolderResponse()
		{
		}

		// Token: 0x06009EE7 RID: 40679 RVA: 0x0040CCE7 File Offset: 0x0040AEE7
		public CreateFolderResponse(ServerVersionInfo ServerVersionInfo, CreateFolderResponseType CreateFolderResponse1)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.CreateFolderResponse1 = CreateFolderResponse1;
		}

		// Token: 0x04005B02 RID: 23298
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005B03 RID: 23299
		[MessageBodyMember(Name = "CreateFolderResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public CreateFolderResponseType CreateFolderResponse1;
	}
}
