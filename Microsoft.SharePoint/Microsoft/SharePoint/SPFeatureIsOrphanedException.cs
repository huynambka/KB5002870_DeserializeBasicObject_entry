using System;
using System.ComponentModel;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020013DA RID: 5082
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPFeatureIsOrphanedException : SPException
	{
		// Token: 0x0600CB0D RID: 51981 RVA: 0x0051523B File Offset: 0x0051343B
		public SPFeatureIsOrphanedException()
		{
		}

		// Token: 0x0600CB0E RID: 51982 RVA: 0x00515243 File Offset: 0x00513443
		public SPFeatureIsOrphanedException(string message)
			: base(message)
		{
		}

		// Token: 0x0600CB0F RID: 51983 RVA: 0x0051524C File Offset: 0x0051344C
		public SPFeatureIsOrphanedException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x0600CB10 RID: 51984 RVA: 0x00515256 File Offset: 0x00513456
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPFeatureIsOrphanedException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
