using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F3E RID: 3902
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	[DebuggerStepThrough]
	[MessageContract(IsWrapped = false)]
	internal class UpdateItemResponse
	{
		// Token: 0x06009F1E RID: 40734 RVA: 0x0040D169 File Offset: 0x0040B369
		public UpdateItemResponse()
		{
		}

		// Token: 0x06009F1F RID: 40735 RVA: 0x0040D171 File Offset: 0x0040B371
		public UpdateItemResponse(ServerVersionInfo ServerVersionInfo, UpdateItemResponseType UpdateItemResponse1)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.UpdateItemResponse1 = UpdateItemResponse1;
		}

		// Token: 0x04005B64 RID: 23396
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005B65 RID: 23397
		[MessageBodyMember(Name = "UpdateItemResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public UpdateItemResponseType UpdateItemResponse1;
	}
}
