using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F48 RID: 3912
	[DebuggerStepThrough]
	[MessageContract(IsWrapped = false)]
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	internal class DeleteAttachmentResponse
	{
		// Token: 0x06009F32 RID: 40754 RVA: 0x0040D308 File Offset: 0x0040B508
		public DeleteAttachmentResponse()
		{
		}

		// Token: 0x06009F33 RID: 40755 RVA: 0x0040D310 File Offset: 0x0040B510
		public DeleteAttachmentResponse(ServerVersionInfo ServerVersionInfo, DeleteAttachmentResponseType DeleteAttachmentResponse1)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.DeleteAttachmentResponse1 = DeleteAttachmentResponse1;
		}

		// Token: 0x04005B87 RID: 23431
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005B88 RID: 23432
		[MessageBodyMember(Name = "DeleteAttachmentResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public DeleteAttachmentResponseType DeleteAttachmentResponse1;
	}
}
