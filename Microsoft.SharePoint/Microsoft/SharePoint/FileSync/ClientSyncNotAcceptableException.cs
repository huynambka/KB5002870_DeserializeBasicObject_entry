using System;
using System.Net;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033AD RID: 13229
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	internal class ClientSyncNotAcceptableException : ClientServiceException
	{
		// Token: 0x17009FF2 RID: 40946
		// (get) Token: 0x0601EF93 RID: 126867 RVA: 0x00AAC8BE File Offset: 0x00AAAABE
		// (set) Token: 0x0601EF94 RID: 126868 RVA: 0x00AAC8C6 File Offset: 0x00AAAAC6
		internal int SyncError { get; private set; }

		// Token: 0x0601EF95 RID: 126869 RVA: 0x00AAC8CF File Offset: 0x00AAAACF
		protected ClientSyncNotAcceptableException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
			this.SyncError = 406;
		}

		// Token: 0x0601EF96 RID: 126870 RVA: 0x00AAC8E4 File Offset: 0x00AAAAE4
		public ClientSyncNotAcceptableException(string message, Exception innerException)
			: base(message, innerException)
		{
			this.SyncError = 406;
		}

		// Token: 0x0601EF97 RID: 126871 RVA: 0x00AAC8F9 File Offset: 0x00AAAAF9
		internal ClientSyncNotAcceptableException(int errorCode, string message, Exception innerException)
			: base(message, innerException)
		{
			this.SyncError = errorCode;
		}

		// Token: 0x0601EF98 RID: 126872 RVA: 0x00AAC90C File Offset: 0x00AAAB0C
		public ClientSyncNotAcceptableException()
			: base("ClientSyncNotAcceptableException")
		{
			base.ErrorInformation = new ErrorInformation
			{
				HttpStatusCode = new HttpStatusCode?(HttpStatusCode.NotAcceptable)
			};
			this.SyncError = 406;
		}

		// Token: 0x0601EF99 RID: 126873 RVA: 0x00AAC94C File Offset: 0x00AAAB4C
		public ClientSyncNotAcceptableException(string strMessage)
			: base(strMessage)
		{
			base.ErrorInformation = new ErrorInformation
			{
				HttpStatusCode = new HttpStatusCode?(HttpStatusCode.NotAcceptable)
			};
			this.SyncError = 406;
		}

		// Token: 0x0601EF9A RID: 126874 RVA: 0x00AAC988 File Offset: 0x00AAAB88
		internal ClientSyncNotAcceptableException(int errorCode, string strMessage)
			: base(strMessage)
		{
			base.ErrorInformation = new ErrorInformation
			{
				HttpStatusCode = new HttpStatusCode?(HttpStatusCode.NotAcceptable)
			};
			this.SyncError = errorCode;
		}

		// Token: 0x0601EF9B RID: 126875 RVA: 0x00AAC9C0 File Offset: 0x00AAABC0
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			this.GetObjectData(info, context);
		}
	}
}
