using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033AE RID: 13230
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	internal class SyncException : SPException
	{
		// Token: 0x17009FF3 RID: 40947
		// (get) Token: 0x0601EF9C RID: 126876 RVA: 0x00AAC9CA File Offset: 0x00AAABCA
		// (set) Token: 0x0601EF9D RID: 126877 RVA: 0x00AAC9D2 File Offset: 0x00AAABD2
		internal int SyncError { get; private set; }

		// Token: 0x0601EF9E RID: 126878 RVA: 0x00AAC9DB File Offset: 0x00AAABDB
		internal SyncException()
		{
			this.SyncError = 3010;
		}

		// Token: 0x0601EF9F RID: 126879 RVA: 0x00AAC9EE File Offset: 0x00AAABEE
		internal SyncException(string message)
			: base(message)
		{
			this.SyncError = 3010;
		}

		// Token: 0x0601EFA0 RID: 126880 RVA: 0x00AACA02 File Offset: 0x00AAAC02
		protected SyncException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this.SyncError = 3010;
		}

		// Token: 0x0601EFA1 RID: 126881 RVA: 0x00AACA17 File Offset: 0x00AAAC17
		internal SyncException(string message, Exception innerException)
			: base(message, innerException)
		{
			this.SyncError = 3010;
		}

		// Token: 0x0601EFA2 RID: 126882 RVA: 0x00AACA2C File Offset: 0x00AAAC2C
		internal SyncException(int errorCode)
		{
			this.SyncError = errorCode;
		}

		// Token: 0x0601EFA3 RID: 126883 RVA: 0x00AACA3B File Offset: 0x00AAAC3B
		internal SyncException(int errorCode, string message)
			: base(message, errorCode)
		{
			this.SyncError = errorCode;
		}

		// Token: 0x0601EFA4 RID: 126884 RVA: 0x00AACA4C File Offset: 0x00AAAC4C
		protected SyncException(int errorCode, SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this.SyncError = errorCode;
		}

		// Token: 0x0601EFA5 RID: 126885 RVA: 0x00AACA5D File Offset: 0x00AAAC5D
		internal SyncException(int errorCode, string message, Exception innerException)
			: base(message, innerException)
		{
			this.SyncError = errorCode;
		}

		// Token: 0x0601EFA6 RID: 126886 RVA: 0x00AACA70 File Offset: 0x00AAAC70
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				"SyncError:[",
				this.SyncError,
				"]. ",
				base.ToString()
			});
		}
	}
}
