using System;
using System.Net;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033AB RID: 13227
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	internal class ClientSyncNotImplementedException : ClientServiceException
	{
		// Token: 0x17009FF0 RID: 40944
		// (get) Token: 0x0601EF81 RID: 126849 RVA: 0x00AAC696 File Offset: 0x00AAA896
		// (set) Token: 0x0601EF82 RID: 126850 RVA: 0x00AAC69E File Offset: 0x00AAA89E
		internal int SyncError { get; private set; }

		// Token: 0x0601EF83 RID: 126851 RVA: 0x00AAC6A7 File Offset: 0x00AAA8A7
		protected ClientSyncNotImplementedException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
			this.SyncError = 501;
		}

		// Token: 0x0601EF84 RID: 126852 RVA: 0x00AAC6BC File Offset: 0x00AAA8BC
		public ClientSyncNotImplementedException(string message, Exception innerException)
			: base(message, innerException)
		{
			this.SyncError = 501;
		}

		// Token: 0x0601EF85 RID: 126853 RVA: 0x00AAC6D1 File Offset: 0x00AAA8D1
		internal ClientSyncNotImplementedException(int errorCode, string message, Exception innerException)
			: base(message, innerException)
		{
			this.SyncError = errorCode;
		}

		// Token: 0x0601EF86 RID: 126854 RVA: 0x00AAC6E4 File Offset: 0x00AAA8E4
		public ClientSyncNotImplementedException()
			: base("ClientSyncNotImplementedException")
		{
			base.ErrorInformation = new ErrorInformation
			{
				HttpStatusCode = new HttpStatusCode?(HttpStatusCode.NotImplemented)
			};
			base.ErrorInformation.ErrorTypeName = "SPFileSyncException";
			this.SyncError = 501;
		}

		// Token: 0x0601EF87 RID: 126855 RVA: 0x00AAC734 File Offset: 0x00AAA934
		public ClientSyncNotImplementedException(string strMessage)
			: base(strMessage)
		{
			base.ErrorInformation = new ErrorInformation
			{
				HttpStatusCode = new HttpStatusCode?(HttpStatusCode.NotImplemented)
			};
			this.SyncError = 501;
		}

		// Token: 0x0601EF88 RID: 126856 RVA: 0x00AAC770 File Offset: 0x00AAA970
		internal ClientSyncNotImplementedException(int errorCode, string strMessage)
			: base(strMessage)
		{
			base.ErrorInformation = new ErrorInformation
			{
				HttpStatusCode = new HttpStatusCode?(HttpStatusCode.NotImplemented)
			};
			this.SyncError = errorCode;
		}

		// Token: 0x0601EF89 RID: 126857 RVA: 0x00AAC7A8 File Offset: 0x00AAA9A8
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			this.GetObjectData(info, context);
		}
	}
}
