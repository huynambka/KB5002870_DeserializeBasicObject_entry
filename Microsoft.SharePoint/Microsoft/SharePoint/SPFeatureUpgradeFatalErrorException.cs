using System;
using System.ComponentModel;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020013DC RID: 5084
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPFeatureUpgradeFatalErrorException : SPException
	{
		// Token: 0x0600CB15 RID: 51989 RVA: 0x00515285 File Offset: 0x00513485
		public SPFeatureUpgradeFatalErrorException()
		{
		}

		// Token: 0x0600CB16 RID: 51990 RVA: 0x0051528D File Offset: 0x0051348D
		public SPFeatureUpgradeFatalErrorException(string message)
			: base(message)
		{
		}

		// Token: 0x0600CB17 RID: 51991 RVA: 0x00515296 File Offset: 0x00513496
		public SPFeatureUpgradeFatalErrorException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x0600CB18 RID: 51992 RVA: 0x005152A0 File Offset: 0x005134A0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPFeatureUpgradeFatalErrorException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
