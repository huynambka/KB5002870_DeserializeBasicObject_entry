using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F3A RID: 3898
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	[MessageContract(IsWrapped = false)]
	[DebuggerStepThrough]
	internal class CreateItemResponse
	{
		// Token: 0x06009F16 RID: 40726 RVA: 0x0040D0C3 File Offset: 0x0040B2C3
		public CreateItemResponse()
		{
		}

		// Token: 0x06009F17 RID: 40727 RVA: 0x0040D0CB File Offset: 0x0040B2CB
		public CreateItemResponse(ServerVersionInfo ServerVersionInfo, CreateItemResponseType CreateItemResponse1)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.CreateItemResponse1 = CreateItemResponse1;
		}

		// Token: 0x04005B56 RID: 23382
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005B57 RID: 23383
		[MessageBodyMember(Name = "CreateItemResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public CreateItemResponseType CreateItemResponse1;
	}
}
