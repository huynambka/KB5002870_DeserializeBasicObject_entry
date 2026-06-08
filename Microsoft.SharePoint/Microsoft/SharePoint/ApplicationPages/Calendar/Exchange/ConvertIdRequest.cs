using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F1F RID: 3871
	[MessageContract(IsWrapped = false)]
	[DebuggerStepThrough]
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	internal class ConvertIdRequest
	{
		// Token: 0x06009EE0 RID: 40672 RVA: 0x0040CC6E File Offset: 0x0040AE6E
		public ConvertIdRequest()
		{
		}

		// Token: 0x06009EE1 RID: 40673 RVA: 0x0040CC76 File Offset: 0x0040AE76
		public ConvertIdRequest(RequestServerVersion RequestServerVersion, ConvertIdType ConvertId)
		{
			this.RequestServerVersion = RequestServerVersion;
			this.ConvertId = ConvertId;
		}

		// Token: 0x04005AF9 RID: 23289
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public RequestServerVersion RequestServerVersion;

		// Token: 0x04005AFA RID: 23290
		[MessageBodyMember(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public ConvertIdType ConvertId;
	}
}
