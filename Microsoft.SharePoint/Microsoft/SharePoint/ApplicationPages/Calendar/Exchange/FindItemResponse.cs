using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F1C RID: 3868
	[DebuggerStepThrough]
	[MessageContract(IsWrapped = false)]
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	internal class FindItemResponse
	{
		// Token: 0x06009EDA RID: 40666 RVA: 0x0040CBFD File Offset: 0x0040ADFD
		public FindItemResponse()
		{
		}

		// Token: 0x06009EDB RID: 40667 RVA: 0x0040CC05 File Offset: 0x0040AE05
		public FindItemResponse(ServerVersionInfo ServerVersionInfo, FindItemResponseType FindItemResponse1)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.FindItemResponse1 = FindItemResponse1;
		}

		// Token: 0x04005AF0 RID: 23280
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005AF1 RID: 23281
		[MessageBodyMember(Name = "FindItemResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public FindItemResponseType FindItemResponse1;
	}
}
