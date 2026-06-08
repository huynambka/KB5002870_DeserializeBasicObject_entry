using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F2E RID: 3886
	[MessageContract(IsWrapped = false)]
	[DebuggerStepThrough]
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	internal class UnsubscribeResponse
	{
		// Token: 0x06009EFE RID: 40702 RVA: 0x0040CED1 File Offset: 0x0040B0D1
		public UnsubscribeResponse()
		{
		}

		// Token: 0x06009EFF RID: 40703 RVA: 0x0040CED9 File Offset: 0x0040B0D9
		public UnsubscribeResponse(ServerVersionInfo ServerVersionInfo, UnsubscribeResponseType UnsubscribeResponse1)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.UnsubscribeResponse1 = UnsubscribeResponse1;
		}

		// Token: 0x04005B2C RID: 23340
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005B2D RID: 23341
		[MessageBodyMember(Name = "UnsubscribeResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public UnsubscribeResponseType UnsubscribeResponse1;
	}
}
