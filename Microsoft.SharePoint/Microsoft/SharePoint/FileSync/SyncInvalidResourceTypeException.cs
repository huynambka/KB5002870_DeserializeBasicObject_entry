using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033BC RID: 13244
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	internal class SyncInvalidResourceTypeException : SyncException
	{
		// Token: 0x0601F002 RID: 126978 RVA: 0x00AACF92 File Offset: 0x00AAB192
		protected SyncInvalidResourceTypeException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
		}

		// Token: 0x0601F003 RID: 126979 RVA: 0x00AACF9C File Offset: 0x00AAB19C
		public SyncInvalidResourceTypeException(string message, Exception innerException)
			: base(3009, message, innerException)
		{
		}

		// Token: 0x0601F004 RID: 126980 RVA: 0x00AACFAB File Offset: 0x00AAB1AB
		internal SyncInvalidResourceTypeException(int errorCode, string message, Exception innerException)
			: base(errorCode, message, innerException)
		{
		}

		// Token: 0x0601F005 RID: 126981 RVA: 0x00AACFB6 File Offset: 0x00AAB1B6
		public SyncInvalidResourceTypeException()
			: base(3009)
		{
		}

		// Token: 0x0601F006 RID: 126982 RVA: 0x00AACFC3 File Offset: 0x00AAB1C3
		public SyncInvalidResourceTypeException(string message)
			: base(3009, message)
		{
		}

		// Token: 0x0601F007 RID: 126983 RVA: 0x00AACFD1 File Offset: 0x00AAB1D1
		internal SyncInvalidResourceTypeException(int errorCode)
			: base(errorCode)
		{
		}

		// Token: 0x0601F008 RID: 126984 RVA: 0x00AACFDA File Offset: 0x00AAB1DA
		internal SyncInvalidResourceTypeException(int errorCode, string message)
			: base(errorCode, message)
		{
		}
	}
}
