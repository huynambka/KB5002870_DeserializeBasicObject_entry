using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020013A9 RID: 5033
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public enum SPFileLockExceptionType
	{
		// Token: 0x04008206 RID: 33286
		BadLockArguments,
		// Token: 0x04008207 RID: 33287
		SharedLockExists,
		// Token: 0x04008208 RID: 33288
		ExclusiveLockExists,
		// Token: 0x04008209 RID: 33289
		NoLockExists
	}
}
