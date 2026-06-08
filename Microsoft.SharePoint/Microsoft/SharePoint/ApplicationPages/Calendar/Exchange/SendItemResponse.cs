using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F40 RID: 3904
	[MessageContract(IsWrapped = false)]
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	[DebuggerStepThrough]
	internal class SendItemResponse
	{
		// Token: 0x06009F22 RID: 40738 RVA: 0x0040D1BC File Offset: 0x0040B3BC
		public SendItemResponse()
		{
		}

		// Token: 0x06009F23 RID: 40739 RVA: 0x0040D1C4 File Offset: 0x0040B3C4
		public SendItemResponse(ServerVersionInfo ServerVersionInfo, SendItemResponseType SendItemResponse1)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.SendItemResponse1 = SendItemResponse1;
		}

		// Token: 0x04005B6B RID: 23403
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005B6C RID: 23404
		[MessageBodyMember(Name = "SendItemResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public SendItemResponseType SendItemResponse1;
	}
}
