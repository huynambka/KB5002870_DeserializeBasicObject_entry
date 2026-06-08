using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F38 RID: 3896
	[MessageContract(IsWrapped = false)]
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	[DebuggerStepThrough]
	internal class GetItemResponse
	{
		// Token: 0x06009F12 RID: 40722 RVA: 0x0040D070 File Offset: 0x0040B270
		public GetItemResponse()
		{
		}

		// Token: 0x06009F13 RID: 40723 RVA: 0x0040D078 File Offset: 0x0040B278
		public GetItemResponse(ServerVersionInfo ServerVersionInfo, GetItemResponseType GetItemResponse1)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.GetItemResponse1 = GetItemResponse1;
		}

		// Token: 0x04005B4F RID: 23375
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005B50 RID: 23376
		[MessageBodyMember(Name = "GetItemResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public GetItemResponseType GetItemResponse1;
	}
}
