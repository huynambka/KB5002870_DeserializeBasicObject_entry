using System;
using System.ComponentModel;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020013DB RID: 5083
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPFeatureDependencyNotActivatedException : SPException
	{
		// Token: 0x0600CB11 RID: 51985 RVA: 0x00515260 File Offset: 0x00513460
		public SPFeatureDependencyNotActivatedException()
		{
		}

		// Token: 0x0600CB12 RID: 51986 RVA: 0x00515268 File Offset: 0x00513468
		public SPFeatureDependencyNotActivatedException(string message)
			: base(message)
		{
		}

		// Token: 0x0600CB13 RID: 51987 RVA: 0x00515271 File Offset: 0x00513471
		public SPFeatureDependencyNotActivatedException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x0600CB14 RID: 51988 RVA: 0x0051527B File Offset: 0x0051347B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPFeatureDependencyNotActivatedException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
