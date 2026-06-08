using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033BB RID: 13243
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	internal class SyncResourceAlreadyExistsException : SyncException
	{
		// Token: 0x0601EFF9 RID: 126969 RVA: 0x00AACEFE File Offset: 0x00AAB0FE
		protected SyncResourceAlreadyExistsException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
		}

		// Token: 0x0601EFFA RID: 126970 RVA: 0x00AACF0F File Offset: 0x00AAB10F
		public SyncResourceAlreadyExistsException(string message, Exception innerException)
			: base(3008, message, innerException)
		{
		}

		// Token: 0x0601EFFB RID: 126971 RVA: 0x00AACF25 File Offset: 0x00AAB125
		internal SyncResourceAlreadyExistsException(int errorCode, string message, Exception innerException)
			: base(errorCode, message, innerException)
		{
		}

		// Token: 0x0601EFFC RID: 126972 RVA: 0x00AACF37 File Offset: 0x00AAB137
		public SyncResourceAlreadyExistsException()
			: base(3008)
		{
		}

		// Token: 0x0601EFFD RID: 126973 RVA: 0x00AACF4B File Offset: 0x00AAB14B
		public SyncResourceAlreadyExistsException(string message)
			: base(3008, message)
		{
		}

		// Token: 0x0601EFFE RID: 126974 RVA: 0x00AACF60 File Offset: 0x00AAB160
		internal SyncResourceAlreadyExistsException(int errorCode)
			: base(errorCode)
		{
		}

		// Token: 0x0601EFFF RID: 126975 RVA: 0x00AACF70 File Offset: 0x00AAB170
		internal SyncResourceAlreadyExistsException(int errorCode, string message)
			: base(errorCode, message)
		{
		}

		// Token: 0x17009FF7 RID: 40951
		// (get) Token: 0x0601F000 RID: 126976 RVA: 0x00AACF81 File Offset: 0x00AAB181
		// (set) Token: 0x0601F001 RID: 126977 RVA: 0x00AACF89 File Offset: 0x00AAB189
		internal WriteStatus ItemExistsStatus
		{
			get
			{
				return this.m_itemExistsStatus;
			}
			set
			{
				this.m_itemExistsStatus = value;
			}
		}

		// Token: 0x040198F7 RID: 104695
		private WriteStatus m_itemExistsStatus = WriteStatus.ItemAlreadyExists;
	}
}
