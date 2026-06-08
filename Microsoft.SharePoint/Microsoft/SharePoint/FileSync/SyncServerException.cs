using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033BD RID: 13245
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	internal class SyncServerException : SyncException
	{
		// Token: 0x0601F009 RID: 126985 RVA: 0x00AACFE4 File Offset: 0x00AAB1E4
		protected SyncServerException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
		}

		// Token: 0x0601F00A RID: 126986 RVA: 0x00AACFEE File Offset: 0x00AAB1EE
		public SyncServerException(string message, Exception innerException)
			: base(3009, message, innerException)
		{
		}

		// Token: 0x0601F00B RID: 126987 RVA: 0x00AACFFD File Offset: 0x00AAB1FD
		internal SyncServerException(int errorCode, string message, Exception innerException)
			: base(errorCode, message, innerException)
		{
		}

		// Token: 0x0601F00C RID: 126988 RVA: 0x00AAD008 File Offset: 0x00AAB208
		public SyncServerException()
			: base(3009)
		{
		}

		// Token: 0x0601F00D RID: 126989 RVA: 0x00AAD015 File Offset: 0x00AAB215
		public SyncServerException(string message)
			: base(3010, message)
		{
		}

		// Token: 0x0601F00E RID: 126990 RVA: 0x00AAD023 File Offset: 0x00AAB223
		internal SyncServerException(int errorCode)
			: base(errorCode)
		{
		}

		// Token: 0x0601F00F RID: 126991 RVA: 0x00AAD02C File Offset: 0x00AAB22C
		internal SyncServerException(int errorCode, Exception innerException)
			: base(errorCode, string.Empty, innerException)
		{
		}

		// Token: 0x0601F010 RID: 126992 RVA: 0x00AAD03B File Offset: 0x00AAB23B
		internal SyncServerException(int errorCode, string message)
			: base(errorCode, message)
		{
		}
	}
}
