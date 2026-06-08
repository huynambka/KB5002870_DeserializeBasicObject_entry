using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F36 RID: 3894
	[DebuggerStepThrough]
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	[MessageContract(IsWrapped = false)]
	internal class CreateManagedFolderResponse
	{
		// Token: 0x06009F0E RID: 40718 RVA: 0x0040D01D File Offset: 0x0040B21D
		public CreateManagedFolderResponse()
		{
		}

		// Token: 0x06009F0F RID: 40719 RVA: 0x0040D025 File Offset: 0x0040B225
		public CreateManagedFolderResponse(ServerVersionInfo ServerVersionInfo, CreateManagedFolderResponseType CreateManagedFolderResponse1)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.CreateManagedFolderResponse1 = CreateManagedFolderResponse1;
		}

		// Token: 0x04005B48 RID: 23368
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005B49 RID: 23369
		[MessageBodyMember(Name = "CreateManagedFolderResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public CreateManagedFolderResponseType CreateManagedFolderResponse1;
	}
}
