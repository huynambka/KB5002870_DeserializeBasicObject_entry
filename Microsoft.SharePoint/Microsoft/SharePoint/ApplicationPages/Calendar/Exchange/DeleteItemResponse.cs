using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F3C RID: 3900
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	[MessageContract(IsWrapped = false)]
	[DebuggerStepThrough]
	internal class DeleteItemResponse
	{
		// Token: 0x06009F1A RID: 40730 RVA: 0x0040D116 File Offset: 0x0040B316
		public DeleteItemResponse()
		{
		}

		// Token: 0x06009F1B RID: 40731 RVA: 0x0040D11E File Offset: 0x0040B31E
		public DeleteItemResponse(ServerVersionInfo ServerVersionInfo, DeleteItemResponseType DeleteItemResponse1)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.DeleteItemResponse1 = DeleteItemResponse1;
		}

		// Token: 0x04005B5D RID: 23389
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005B5E RID: 23390
		[MessageBodyMember(Name = "DeleteItemResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public DeleteItemResponseType DeleteItemResponse1;
	}
}
