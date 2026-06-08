using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F1A RID: 3866
	[MessageContract(IsWrapped = false)]
	[DebuggerStepThrough]
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	internal class FindFolderResponse
	{
		// Token: 0x06009ED6 RID: 40662 RVA: 0x0040CBAA File Offset: 0x0040ADAA
		public FindFolderResponse()
		{
		}

		// Token: 0x06009ED7 RID: 40663 RVA: 0x0040CBB2 File Offset: 0x0040ADB2
		public FindFolderResponse(ServerVersionInfo ServerVersionInfo, FindFolderResponseType FindFolderResponse1)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.FindFolderResponse1 = FindFolderResponse1;
		}

		// Token: 0x04005AE9 RID: 23273
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005AEA RID: 23274
		[MessageBodyMember(Name = "FindFolderResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public FindFolderResponseType FindFolderResponse1;
	}
}
