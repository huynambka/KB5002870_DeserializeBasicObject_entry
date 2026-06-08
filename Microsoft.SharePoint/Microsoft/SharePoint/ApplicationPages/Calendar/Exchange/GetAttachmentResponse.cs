using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F4A RID: 3914
	[DebuggerStepThrough]
	[MessageContract(IsWrapped = false)]
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	internal class GetAttachmentResponse
	{
		// Token: 0x06009F36 RID: 40758 RVA: 0x0040D35B File Offset: 0x0040B55B
		public GetAttachmentResponse()
		{
		}

		// Token: 0x06009F37 RID: 40759 RVA: 0x0040D363 File Offset: 0x0040B563
		public GetAttachmentResponse(ServerVersionInfo ServerVersionInfo, GetAttachmentResponseType GetAttachmentResponse1)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.GetAttachmentResponse1 = GetAttachmentResponse1;
		}

		// Token: 0x04005B8E RID: 23438
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005B8F RID: 23439
		[MessageBodyMember(Name = "GetAttachmentResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public GetAttachmentResponseType GetAttachmentResponse1;
	}
}
