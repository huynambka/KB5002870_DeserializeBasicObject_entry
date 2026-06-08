using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F44 RID: 3908
	[MessageContract(IsWrapped = false)]
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	[DebuggerStepThrough]
	internal class CopyItemResponse
	{
		// Token: 0x06009F2A RID: 40746 RVA: 0x0040D262 File Offset: 0x0040B462
		public CopyItemResponse()
		{
		}

		// Token: 0x06009F2B RID: 40747 RVA: 0x0040D26A File Offset: 0x0040B46A
		public CopyItemResponse(ServerVersionInfo ServerVersionInfo, CopyItemResponseType CopyItemResponse1)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.CopyItemResponse1 = CopyItemResponse1;
		}

		// Token: 0x04005B79 RID: 23417
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005B7A RID: 23418
		[MessageBodyMember(Name = "CopyItemResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public CopyItemResponseType CopyItemResponse1;
	}
}
