using System;
using System.Net;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033AC RID: 13228
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	internal class ClientSyncBadRequestException : ClientServiceException
	{
		// Token: 0x17009FF1 RID: 40945
		// (get) Token: 0x0601EF8A RID: 126858 RVA: 0x00AAC7B2 File Offset: 0x00AAA9B2
		// (set) Token: 0x0601EF8B RID: 126859 RVA: 0x00AAC7BA File Offset: 0x00AAA9BA
		internal int SyncError { get; private set; }

		// Token: 0x0601EF8C RID: 126860 RVA: 0x00AAC7C3 File Offset: 0x00AAA9C3
		protected ClientSyncBadRequestException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
			this.SyncError = 400;
		}

		// Token: 0x0601EF8D RID: 126861 RVA: 0x00AAC7D8 File Offset: 0x00AAA9D8
		public ClientSyncBadRequestException(string message, Exception innerException)
			: base(message, innerException)
		{
			this.SyncError = 400;
		}

		// Token: 0x0601EF8E RID: 126862 RVA: 0x00AAC7ED File Offset: 0x00AAA9ED
		internal ClientSyncBadRequestException(int errorCode, string message, Exception innerException)
			: base(message, innerException)
		{
			this.SyncError = errorCode;
		}

		// Token: 0x0601EF8F RID: 126863 RVA: 0x00AAC800 File Offset: 0x00AAAA00
		public ClientSyncBadRequestException()
			: base("ClientSyncBadRequestException")
		{
			base.ErrorInformation = new ErrorInformation
			{
				HttpStatusCode = new HttpStatusCode?(HttpStatusCode.BadRequest)
			};
			this.SyncError = 400;
		}

		// Token: 0x0601EF90 RID: 126864 RVA: 0x00AAC840 File Offset: 0x00AAAA40
		public ClientSyncBadRequestException(string strMessage)
			: base(strMessage)
		{
			base.ErrorInformation = new ErrorInformation
			{
				HttpStatusCode = new HttpStatusCode?(HttpStatusCode.BadRequest)
			};
			this.SyncError = 400;
		}

		// Token: 0x0601EF91 RID: 126865 RVA: 0x00AAC87C File Offset: 0x00AAAA7C
		internal ClientSyncBadRequestException(int errorCode, string strMessage)
			: base(strMessage)
		{
			base.ErrorInformation = new ErrorInformation
			{
				HttpStatusCode = new HttpStatusCode?(HttpStatusCode.BadRequest)
			};
			this.SyncError = errorCode;
		}

		// Token: 0x0601EF92 RID: 126866 RVA: 0x00AAC8B4 File Offset: 0x00AAAAB4
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			this.GetObjectData(info, context);
		}
	}
}
