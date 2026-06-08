using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F52 RID: 3922
	[DebuggerStepThrough]
	[MessageContract(IsWrapped = false)]
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	internal class UpdateDelegateResponse
	{
		// Token: 0x06009F46 RID: 40774 RVA: 0x0040D4A7 File Offset: 0x0040B6A7
		public UpdateDelegateResponse()
		{
		}

		// Token: 0x06009F47 RID: 40775 RVA: 0x0040D4AF File Offset: 0x0040B6AF
		public UpdateDelegateResponse(ServerVersionInfo ServerVersionInfo, UpdateDelegateResponseMessageType UpdateDelegateResponse1)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.UpdateDelegateResponse1 = UpdateDelegateResponse1;
		}

		// Token: 0x04005BAA RID: 23466
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005BAB RID: 23467
		[MessageBodyMember(Name = "UpdateDelegateResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public UpdateDelegateResponseMessageType UpdateDelegateResponse1;
	}
}
