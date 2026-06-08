using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F18 RID: 3864
	[DebuggerStepThrough]
	[MessageContract(IsWrapped = false)]
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	internal class ExpandDLResponse
	{
		// Token: 0x06009ED2 RID: 40658 RVA: 0x0040CB57 File Offset: 0x0040AD57
		public ExpandDLResponse()
		{
		}

		// Token: 0x06009ED3 RID: 40659 RVA: 0x0040CB5F File Offset: 0x0040AD5F
		public ExpandDLResponse(ServerVersionInfo ServerVersionInfo, ExpandDLResponseType ExpandDLResponse1)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.ExpandDLResponse1 = ExpandDLResponse1;
		}

		// Token: 0x04005AE2 RID: 23266
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005AE3 RID: 23267
		[MessageBodyMember(Name = "ExpandDLResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public ExpandDLResponseType ExpandDLResponse1;
	}
}
