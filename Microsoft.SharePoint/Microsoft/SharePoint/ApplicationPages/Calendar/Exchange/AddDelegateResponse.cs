using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F4E RID: 3918
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	[MessageContract(IsWrapped = false)]
	[DebuggerStepThrough]
	internal class AddDelegateResponse
	{
		// Token: 0x06009F3E RID: 40766 RVA: 0x0040D401 File Offset: 0x0040B601
		public AddDelegateResponse()
		{
		}

		// Token: 0x06009F3F RID: 40767 RVA: 0x0040D409 File Offset: 0x0040B609
		public AddDelegateResponse(ServerVersionInfo ServerVersionInfo, AddDelegateResponseMessageType AddDelegateResponse1)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.AddDelegateResponse1 = AddDelegateResponse1;
		}

		// Token: 0x04005B9C RID: 23452
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005B9D RID: 23453
		[MessageBodyMember(Name = "AddDelegateResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public AddDelegateResponseMessageType AddDelegateResponse1;
	}
}
