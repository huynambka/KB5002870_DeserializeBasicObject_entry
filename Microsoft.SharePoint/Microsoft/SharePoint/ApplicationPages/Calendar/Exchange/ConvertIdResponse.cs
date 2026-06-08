using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F20 RID: 3872
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	[MessageContract(IsWrapped = false)]
	[DebuggerStepThrough]
	internal class ConvertIdResponse
	{
		// Token: 0x06009EE2 RID: 40674 RVA: 0x0040CC8C File Offset: 0x0040AE8C
		public ConvertIdResponse()
		{
		}

		// Token: 0x06009EE3 RID: 40675 RVA: 0x0040CC94 File Offset: 0x0040AE94
		public ConvertIdResponse(ServerVersionInfo ServerVersionInfo, ConvertIdResponseType ConvertIdResponse1)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.ConvertIdResponse1 = ConvertIdResponse1;
		}

		// Token: 0x04005AFB RID: 23291
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005AFC RID: 23292
		[MessageBodyMember(Name = "ConvertIdResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public ConvertIdResponseType ConvertIdResponse1;
	}
}
