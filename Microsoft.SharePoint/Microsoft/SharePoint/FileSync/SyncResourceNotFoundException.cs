using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033B7 RID: 13239
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	internal class SyncResourceNotFoundException : SyncException
	{
		// Token: 0x0601EFDD RID: 126941 RVA: 0x00AACDA1 File Offset: 0x00AAAFA1
		protected SyncResourceNotFoundException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
		}

		// Token: 0x0601EFDE RID: 126942 RVA: 0x00AACDAB File Offset: 0x00AAAFAB
		public SyncResourceNotFoundException(string message, Exception innerException)
			: base(404, message, innerException)
		{
		}

		// Token: 0x0601EFDF RID: 126943 RVA: 0x00AACDBA File Offset: 0x00AAAFBA
		internal SyncResourceNotFoundException(int errorCode, string message, Exception innerException)
			: base(errorCode, message, innerException)
		{
		}

		// Token: 0x0601EFE0 RID: 126944 RVA: 0x00AACDC5 File Offset: 0x00AAAFC5
		public SyncResourceNotFoundException()
			: base(404)
		{
		}

		// Token: 0x0601EFE1 RID: 126945 RVA: 0x00AACDD2 File Offset: 0x00AAAFD2
		public SyncResourceNotFoundException(string strMessage)
			: base(404, strMessage)
		{
		}

		// Token: 0x0601EFE2 RID: 126946 RVA: 0x00AACDE0 File Offset: 0x00AAAFE0
		internal SyncResourceNotFoundException(int errorCode, string strMessage)
			: base(errorCode, strMessage)
		{
		}
	}
}
