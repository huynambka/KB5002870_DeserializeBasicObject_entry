using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F2C RID: 3884
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	[DebuggerStepThrough]
	[MessageContract(IsWrapped = false)]
	internal class SubscribeResponse
	{
		// Token: 0x06009EFA RID: 40698 RVA: 0x0040CE7E File Offset: 0x0040B07E
		public SubscribeResponse()
		{
		}

		// Token: 0x06009EFB RID: 40699 RVA: 0x0040CE86 File Offset: 0x0040B086
		public SubscribeResponse(ServerVersionInfo ServerVersionInfo, SubscribeResponseType SubscribeResponse1)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.SubscribeResponse1 = SubscribeResponse1;
		}

		// Token: 0x04005B25 RID: 23333
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005B26 RID: 23334
		[MessageBodyMember(Name = "SubscribeResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public SubscribeResponseType SubscribeResponse1;
	}
}
