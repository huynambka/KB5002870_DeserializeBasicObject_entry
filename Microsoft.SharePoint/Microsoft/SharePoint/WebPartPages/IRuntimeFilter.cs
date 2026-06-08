using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E60 RID: 11872
	[Obsolete("Use IRuntimeFilter2 instead.")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public interface IRuntimeFilter
	{
		// Token: 0x0601CAE7 RID: 117479
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
		bool CheckRuntimeRender(string IsIncludedFilter);

		// Token: 0x0601CAE8 RID: 117480
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
		string ValidateIsIncludedFilter(string persistedString);

		// Token: 0x0601CAE9 RID: 117481
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
		ArrayList InitializeStrings(CultureInfo cultureInfo);

		// Token: 0x0601CAEA RID: 117482
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
		bool IsFilterActive();
	}
}
