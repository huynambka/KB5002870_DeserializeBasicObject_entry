using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F71 RID: 8049
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPUserCodeWebPartWrapper : SPUserCodeWrapper
	{
		// Token: 0x06013DDA RID: 81370 RVA: 0x007B2674 File Offset: 0x007B0874
		public override object Execute(SPUserCodeExecutionContext executionContext)
		{
			return null;
		}
	}
}
