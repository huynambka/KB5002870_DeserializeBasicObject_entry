using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F30 RID: 3888
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	[DebuggerStepThrough]
	[MessageContract(IsWrapped = false)]
	internal class GetEventsResponse
	{
		// Token: 0x06009F02 RID: 40706 RVA: 0x0040CF24 File Offset: 0x0040B124
		public GetEventsResponse()
		{
		}

		// Token: 0x06009F03 RID: 40707 RVA: 0x0040CF2C File Offset: 0x0040B12C
		public GetEventsResponse(ServerVersionInfo ServerVersionInfo, GetEventsResponseType GetEventsResponse1)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.GetEventsResponse1 = GetEventsResponse1;
		}

		// Token: 0x04005B33 RID: 23347
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005B34 RID: 23348
		[MessageBodyMember(Name = "GetEventsResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public GetEventsResponseType GetEventsResponse1;
	}
}
