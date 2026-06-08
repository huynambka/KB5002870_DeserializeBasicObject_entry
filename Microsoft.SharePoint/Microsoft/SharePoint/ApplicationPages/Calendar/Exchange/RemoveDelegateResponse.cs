using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F50 RID: 3920
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	[DebuggerStepThrough]
	[MessageContract(IsWrapped = false)]
	internal class RemoveDelegateResponse
	{
		// Token: 0x06009F42 RID: 40770 RVA: 0x0040D454 File Offset: 0x0040B654
		public RemoveDelegateResponse()
		{
		}

		// Token: 0x06009F43 RID: 40771 RVA: 0x0040D45C File Offset: 0x0040B65C
		public RemoveDelegateResponse(ServerVersionInfo ServerVersionInfo, RemoveDelegateResponseMessageType RemoveDelegateResponse1)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.RemoveDelegateResponse1 = RemoveDelegateResponse1;
		}

		// Token: 0x04005BA3 RID: 23459
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005BA4 RID: 23460
		[MessageBodyMember(Name = "RemoveDelegateResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public RemoveDelegateResponseMessageType RemoveDelegateResponse1;
	}
}
