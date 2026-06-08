using System;
using System.ComponentModel;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020013DD RID: 5085
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPFeatureUpgradeInformativeWarningException : SPException
	{
		// Token: 0x0600CB19 RID: 51993 RVA: 0x005152AA File Offset: 0x005134AA
		public SPFeatureUpgradeInformativeWarningException()
		{
		}

		// Token: 0x0600CB1A RID: 51994 RVA: 0x005152B2 File Offset: 0x005134B2
		public SPFeatureUpgradeInformativeWarningException(string message)
			: base(message)
		{
		}

		// Token: 0x0600CB1B RID: 51995 RVA: 0x005152BB File Offset: 0x005134BB
		public SPFeatureUpgradeInformativeWarningException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x0600CB1C RID: 51996 RVA: 0x005152C5 File Offset: 0x005134C5
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPFeatureUpgradeInformativeWarningException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
