using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F28 RID: 3880
	[DebuggerStepThrough]
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	[MessageContract(IsWrapped = false)]
	internal class MoveFolderResponse
	{
		// Token: 0x06009EF2 RID: 40690 RVA: 0x0040CDD8 File Offset: 0x0040AFD8
		public MoveFolderResponse()
		{
		}

		// Token: 0x06009EF3 RID: 40691 RVA: 0x0040CDE0 File Offset: 0x0040AFE0
		public MoveFolderResponse(ServerVersionInfo ServerVersionInfo, MoveFolderResponseType MoveFolderResponse1)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.MoveFolderResponse1 = MoveFolderResponse1;
		}

		// Token: 0x04005B17 RID: 23319
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005B18 RID: 23320
		[MessageBodyMember(Name = "MoveFolderResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public MoveFolderResponseType MoveFolderResponse1;
	}
}
