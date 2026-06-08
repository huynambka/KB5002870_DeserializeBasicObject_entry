using System;
using System.Net;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033AA RID: 13226
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	internal class ClientSyncInternalServerErrorException : ClientServiceException
	{
		// Token: 0x17009FEF RID: 40943
		// (get) Token: 0x0601EF78 RID: 126840 RVA: 0x00AAC55A File Offset: 0x00AAA75A
		// (set) Token: 0x0601EF79 RID: 126841 RVA: 0x00AAC562 File Offset: 0x00AAA762
		internal int SyncError { get; private set; }

		// Token: 0x0601EF7A RID: 126842 RVA: 0x00AAC56B File Offset: 0x00AAA76B
		protected ClientSyncInternalServerErrorException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
			this.SyncError = 500;
		}

		// Token: 0x0601EF7B RID: 126843 RVA: 0x00AAC580 File Offset: 0x00AAA780
		public ClientSyncInternalServerErrorException(string message, Exception innerException)
			: base(message, innerException)
		{
			this.SyncError = 500;
		}

		// Token: 0x0601EF7C RID: 126844 RVA: 0x00AAC595 File Offset: 0x00AAA795
		internal ClientSyncInternalServerErrorException(int errorCode, string message, Exception innerException)
			: base(message, innerException)
		{
			this.SyncError = errorCode;
		}

		// Token: 0x0601EF7D RID: 126845 RVA: 0x00AAC5A8 File Offset: 0x00AAA7A8
		public ClientSyncInternalServerErrorException()
			: base("Sync_RestException_InternalServerError")
		{
			base.ErrorInformation = new ErrorInformation
			{
				HttpStatusCode = new HttpStatusCode?(HttpStatusCode.InternalServerError)
			};
			base.ErrorInformation.ErrorTypeName = "SPFileSyncException";
			this.SyncError = 500;
		}

		// Token: 0x0601EF7E RID: 126846 RVA: 0x00AAC5F8 File Offset: 0x00AAA7F8
		public ClientSyncInternalServerErrorException(string strMessage)
			: base(strMessage)
		{
			base.ErrorInformation = new ErrorInformation
			{
				HttpStatusCode = new HttpStatusCode?(HttpStatusCode.InternalServerError)
			};
			base.ErrorInformation.ErrorTypeName = "SPFileSyncException";
			this.SyncError = 500;
		}

		// Token: 0x0601EF7F RID: 126847 RVA: 0x00AAC644 File Offset: 0x00AAA844
		internal ClientSyncInternalServerErrorException(int errorCode, string strMessage)
			: base(strMessage)
		{
			base.ErrorInformation = new ErrorInformation
			{
				HttpStatusCode = new HttpStatusCode?(HttpStatusCode.InternalServerError)
			};
			base.ErrorInformation.ErrorTypeName = "SPFileSyncException";
			this.SyncError = errorCode;
		}

		// Token: 0x0601EF80 RID: 126848 RVA: 0x00AAC68C File Offset: 0x00AAA88C
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			this.GetObjectData(info, context);
		}
	}
}
