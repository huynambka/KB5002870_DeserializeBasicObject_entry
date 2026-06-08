using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F55 RID: 3925
	[MessageContract(IsWrapped = false)]
	[DebuggerStepThrough]
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	internal class GetUserAvailabilityResponse
	{
		// Token: 0x06009F4A RID: 40778 RVA: 0x0040D4EA File Offset: 0x0040B6EA
		public GetUserAvailabilityResponse()
		{
		}

		// Token: 0x06009F4B RID: 40779 RVA: 0x0040D4F2 File Offset: 0x0040B6F2
		public GetUserAvailabilityResponse(ServerVersionInfo ServerVersionInfo, GetUserAvailabilityResponseType GetUserAvailabilityResponse1)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.GetUserAvailabilityResponse1 = GetUserAvailabilityResponse1;
		}

		// Token: 0x04005BB2 RID: 23474
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005BB3 RID: 23475
		[MessageBodyMember(Name = "GetUserAvailabilityResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public GetUserAvailabilityResponseType GetUserAvailabilityResponse1;
	}
}
