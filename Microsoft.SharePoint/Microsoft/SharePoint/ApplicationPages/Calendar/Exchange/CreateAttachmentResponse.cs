using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F46 RID: 3910
	[MessageContract(IsWrapped = false)]
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	[DebuggerStepThrough]
	internal class CreateAttachmentResponse
	{
		// Token: 0x06009F2E RID: 40750 RVA: 0x0040D2B5 File Offset: 0x0040B4B5
		public CreateAttachmentResponse()
		{
		}

		// Token: 0x06009F2F RID: 40751 RVA: 0x0040D2BD File Offset: 0x0040B4BD
		public CreateAttachmentResponse(ServerVersionInfo ServerVersionInfo, CreateAttachmentResponseType CreateAttachmentResponse1)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.CreateAttachmentResponse1 = CreateAttachmentResponse1;
		}

		// Token: 0x04005B80 RID: 23424
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005B81 RID: 23425
		[MessageBodyMember(Name = "CreateAttachmentResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public CreateAttachmentResponseType CreateAttachmentResponse1;
	}
}
