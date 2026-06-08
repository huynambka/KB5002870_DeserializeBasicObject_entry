using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033AF RID: 13231
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	internal class SyncBadRequestException : SyncException
	{
		// Token: 0x0601EFA7 RID: 126887 RVA: 0x00AACAB1 File Offset: 0x00AAACB1
		protected SyncBadRequestException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
		}

		// Token: 0x0601EFA8 RID: 126888 RVA: 0x00AACABB File Offset: 0x00AAACBB
		public SyncBadRequestException(string message, Exception innerException)
			: base(4004, message, innerException)
		{
		}

		// Token: 0x0601EFA9 RID: 126889 RVA: 0x00AACACA File Offset: 0x00AAACCA
		internal SyncBadRequestException(int errorCode, string message, Exception innerException)
			: base(errorCode, message, innerException)
		{
		}

		// Token: 0x0601EFAA RID: 126890 RVA: 0x00AACAD5 File Offset: 0x00AAACD5
		public SyncBadRequestException()
			: base(4004)
		{
		}

		// Token: 0x0601EFAB RID: 126891 RVA: 0x00AACAE2 File Offset: 0x00AAACE2
		public SyncBadRequestException(string message)
			: base(4004, message)
		{
		}

		// Token: 0x0601EFAC RID: 126892 RVA: 0x00AACAF0 File Offset: 0x00AAACF0
		internal SyncBadRequestException(int errorCode)
			: base(errorCode)
		{
		}

		// Token: 0x0601EFAD RID: 126893 RVA: 0x00AACAF9 File Offset: 0x00AAACF9
		internal SyncBadRequestException(int errorCode, string message)
			: base(errorCode, message)
		{
		}
	}
}
