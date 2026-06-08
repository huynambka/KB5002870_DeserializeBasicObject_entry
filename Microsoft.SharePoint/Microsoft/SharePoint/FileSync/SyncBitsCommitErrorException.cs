using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033BA RID: 13242
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	internal class SyncBitsCommitErrorException : SyncException
	{
		// Token: 0x17009FF6 RID: 40950
		// (get) Token: 0x0601EFF0 RID: 126960 RVA: 0x00AACE85 File Offset: 0x00AAB085
		// (set) Token: 0x0601EFF1 RID: 126961 RVA: 0x00AACE8D File Offset: 0x00AAB08D
		internal WriteStatus WriteStatus { get; private set; }

		// Token: 0x0601EFF2 RID: 126962 RVA: 0x00AACE96 File Offset: 0x00AAB096
		protected SyncBitsCommitErrorException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
		}

		// Token: 0x0601EFF3 RID: 126963 RVA: 0x00AACEA0 File Offset: 0x00AAB0A0
		public SyncBitsCommitErrorException(string message, Exception innerException)
			: base(3013, message, innerException)
		{
		}

		// Token: 0x0601EFF4 RID: 126964 RVA: 0x00AACEAF File Offset: 0x00AAB0AF
		internal SyncBitsCommitErrorException(int errorCode, string message, Exception innerException)
			: base(errorCode, message, innerException)
		{
		}

		// Token: 0x0601EFF5 RID: 126965 RVA: 0x00AACEBA File Offset: 0x00AAB0BA
		public SyncBitsCommitErrorException()
			: base(3013)
		{
		}

		// Token: 0x0601EFF6 RID: 126966 RVA: 0x00AACEC7 File Offset: 0x00AAB0C7
		public SyncBitsCommitErrorException(string message)
			: base(3013, message)
		{
		}

		// Token: 0x0601EFF7 RID: 126967 RVA: 0x00AACED5 File Offset: 0x00AAB0D5
		public SyncBitsCommitErrorException(WriteStatus writeStatus)
			: base(3013)
		{
			this.WriteStatus = writeStatus;
		}

		// Token: 0x0601EFF8 RID: 126968 RVA: 0x00AACEE9 File Offset: 0x00AAB0E9
		internal SyncBitsCommitErrorException(WriteStatus writeStatus, string message)
			: base(3013, message)
		{
			this.WriteStatus = writeStatus;
		}
	}
}
