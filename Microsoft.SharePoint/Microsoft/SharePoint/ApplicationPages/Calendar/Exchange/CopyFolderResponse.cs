using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F2A RID: 3882
	[DebuggerStepThrough]
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	[MessageContract(IsWrapped = false)]
	internal class CopyFolderResponse
	{
		// Token: 0x06009EF6 RID: 40694 RVA: 0x0040CE2B File Offset: 0x0040B02B
		public CopyFolderResponse()
		{
		}

		// Token: 0x06009EF7 RID: 40695 RVA: 0x0040CE33 File Offset: 0x0040B033
		public CopyFolderResponse(ServerVersionInfo ServerVersionInfo, CopyFolderResponseType CopyFolderResponse1)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.CopyFolderResponse1 = CopyFolderResponse1;
		}

		// Token: 0x04005B1E RID: 23326
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005B1F RID: 23327
		[MessageBodyMember(Name = "CopyFolderResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public CopyFolderResponseType CopyFolderResponse1;
	}
}
