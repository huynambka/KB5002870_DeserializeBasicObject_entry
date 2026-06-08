using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F4C RID: 3916
	[MessageContract(IsWrapped = false)]
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	[DebuggerStepThrough]
	internal class GetDelegateResponse
	{
		// Token: 0x06009F3A RID: 40762 RVA: 0x0040D3AE File Offset: 0x0040B5AE
		public GetDelegateResponse()
		{
		}

		// Token: 0x06009F3B RID: 40763 RVA: 0x0040D3B6 File Offset: 0x0040B5B6
		public GetDelegateResponse(ServerVersionInfo ServerVersionInfo, GetDelegateResponseMessageType GetDelegateResponse1)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.GetDelegateResponse1 = GetDelegateResponse1;
		}

		// Token: 0x04005B95 RID: 23445
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005B96 RID: 23446
		[MessageBodyMember(Name = "GetDelegateResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public GetDelegateResponseMessageType GetDelegateResponse1;
	}
}
