using System;
using System.Net;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033A8 RID: 13224
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	internal class ClientSyncResoureNotFoundException : ClientServiceException
	{
		// Token: 0x17009FED RID: 40941
		// (get) Token: 0x0601EF66 RID: 126822 RVA: 0x00AAC334 File Offset: 0x00AAA534
		// (set) Token: 0x0601EF67 RID: 126823 RVA: 0x00AAC33C File Offset: 0x00AAA53C
		internal int SyncError { get; private set; }

		// Token: 0x0601EF68 RID: 126824 RVA: 0x00AAC345 File Offset: 0x00AAA545
		protected ClientSyncResoureNotFoundException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
			this.SyncError = 404;
		}

		// Token: 0x0601EF69 RID: 126825 RVA: 0x00AAC35A File Offset: 0x00AAA55A
		public ClientSyncResoureNotFoundException(string message, Exception innerException)
			: base(message, innerException)
		{
			this.SyncError = 404;
		}

		// Token: 0x0601EF6A RID: 126826 RVA: 0x00AAC36F File Offset: 0x00AAA56F
		internal ClientSyncResoureNotFoundException(int errorCode, string message, Exception innerException)
			: base(message, innerException)
		{
			this.SyncError = errorCode;
		}

		// Token: 0x0601EF6B RID: 126827 RVA: 0x00AAC380 File Offset: 0x00AAA580
		public ClientSyncResoureNotFoundException()
			: base("ClientSyncResoureNotFoundException")
		{
			base.ErrorInformation = new ErrorInformation
			{
				HttpStatusCode = new HttpStatusCode?(HttpStatusCode.NotFound)
			};
			this.SyncError = 404;
		}

		// Token: 0x0601EF6C RID: 126828 RVA: 0x00AAC3C0 File Offset: 0x00AAA5C0
		public ClientSyncResoureNotFoundException(string strMessage)
			: base(strMessage)
		{
			base.ErrorInformation = new ErrorInformation
			{
				HttpStatusCode = new HttpStatusCode?(HttpStatusCode.NotFound)
			};
			this.SyncError = 404;
		}

		// Token: 0x0601EF6D RID: 126829 RVA: 0x00AAC3FC File Offset: 0x00AAA5FC
		internal ClientSyncResoureNotFoundException(int errorCode, string strMessage)
			: base(strMessage)
		{
			base.ErrorInformation = new ErrorInformation
			{
				HttpStatusCode = new HttpStatusCode?(HttpStatusCode.NotFound)
			};
			this.SyncError = errorCode;
		}

		// Token: 0x0601EF6E RID: 126830 RVA: 0x00AAC434 File Offset: 0x00AAA634
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			this.GetObjectData(info, context);
		}
	}
}
