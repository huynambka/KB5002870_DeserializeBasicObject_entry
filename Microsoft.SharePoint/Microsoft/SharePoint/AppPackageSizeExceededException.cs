using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001D71 RID: 7537
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class AppPackageSizeExceededException : SPException
	{
		// Token: 0x06012A39 RID: 76345 RVA: 0x0072473F File Offset: 0x0072293F
		public AppPackageSizeExceededException()
		{
		}

		// Token: 0x06012A3A RID: 76346 RVA: 0x00724747 File Offset: 0x00722947
		public AppPackageSizeExceededException(string message)
			: base(message)
		{
		}

		// Token: 0x06012A3B RID: 76347 RVA: 0x00724750 File Offset: 0x00722950
		public AppPackageSizeExceededException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x06012A3C RID: 76348 RVA: 0x0072475A File Offset: 0x0072295A
		private AppPackageSizeExceededException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
