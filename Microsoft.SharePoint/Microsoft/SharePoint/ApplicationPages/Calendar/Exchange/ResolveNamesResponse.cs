using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F16 RID: 3862
	[MessageContract(IsWrapped = false)]
	[DebuggerStepThrough]
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	internal class ResolveNamesResponse
	{
		// Token: 0x06009ECE RID: 40654 RVA: 0x0040CB04 File Offset: 0x0040AD04
		public ResolveNamesResponse()
		{
		}

		// Token: 0x06009ECF RID: 40655 RVA: 0x0040CB0C File Offset: 0x0040AD0C
		public ResolveNamesResponse(ServerVersionInfo ServerVersionInfo, ResolveNamesResponseType ResolveNamesResponse1)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.ResolveNamesResponse1 = ResolveNamesResponse1;
		}

		// Token: 0x04005ADB RID: 23259
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005ADC RID: 23260
		[MessageBodyMember(Name = "ResolveNamesResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public ResolveNamesResponseType ResolveNamesResponse1;
	}
}
