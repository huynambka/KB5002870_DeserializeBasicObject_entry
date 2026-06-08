using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FAC RID: 4012
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public interface IFormDigestValidator
	{
		// Token: 0x0600A330 RID: 41776
		bool ValidateFormDigest();
	}
}
