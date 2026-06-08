using System;
using System.Net;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033A9 RID: 13225
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	internal class ClientSyncMethodNotAllowedException : ClientServiceException
	{
		// Token: 0x17009FEE RID: 40942
		// (get) Token: 0x0601EF6F RID: 126831 RVA: 0x00AAC43E File Offset: 0x00AAA63E
		// (set) Token: 0x0601EF70 RID: 126832 RVA: 0x00AAC446 File Offset: 0x00AAA646
		internal int SyncError { get; private set; }

		// Token: 0x0601EF71 RID: 126833 RVA: 0x00AAC44F File Offset: 0x00AAA64F
		protected ClientSyncMethodNotAllowedException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
			this.SyncError = 405;
		}

		// Token: 0x0601EF72 RID: 126834 RVA: 0x00AAC464 File Offset: 0x00AAA664
		public ClientSyncMethodNotAllowedException(string message, Exception innerException)
			: base(message, innerException)
		{
			this.SyncError = 405;
		}

		// Token: 0x0601EF73 RID: 126835 RVA: 0x00AAC479 File Offset: 0x00AAA679
		internal ClientSyncMethodNotAllowedException(int errorCode, string message, Exception innerException)
			: base(message, innerException)
		{
			this.SyncError = errorCode;
		}

		// Token: 0x0601EF74 RID: 126836 RVA: 0x00AAC48C File Offset: 0x00AAA68C
		public ClientSyncMethodNotAllowedException()
			: base("SyncMethodNotAllowed")
		{
			base.ErrorInformation = new ErrorInformation
			{
				HttpStatusCode = new HttpStatusCode?(HttpStatusCode.MethodNotAllowed)
			};
			base.ErrorInformation.ErrorTypeName = "SPFileSyncException";
			this.SyncError = 405;
		}

		// Token: 0x0601EF75 RID: 126837 RVA: 0x00AAC4DC File Offset: 0x00AAA6DC
		public ClientSyncMethodNotAllowedException(string strMessage)
			: base(strMessage)
		{
			base.ErrorInformation = new ErrorInformation
			{
				HttpStatusCode = new HttpStatusCode?(HttpStatusCode.MethodNotAllowed)
			};
			this.SyncError = 405;
		}

		// Token: 0x0601EF76 RID: 126838 RVA: 0x00AAC518 File Offset: 0x00AAA718
		internal ClientSyncMethodNotAllowedException(int errorCode, string strMessage)
			: base(strMessage)
		{
			base.ErrorInformation = new ErrorInformation
			{
				HttpStatusCode = new HttpStatusCode?(HttpStatusCode.MethodNotAllowed)
			};
			this.SyncError = errorCode;
		}

		// Token: 0x0601EF77 RID: 126839 RVA: 0x00AAC550 File Offset: 0x00AAA750
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			this.GetObjectData(info, context);
		}
	}
}
