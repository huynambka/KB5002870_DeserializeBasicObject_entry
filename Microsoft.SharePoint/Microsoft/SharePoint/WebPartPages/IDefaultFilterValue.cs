using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FF6 RID: 12278
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public interface IDefaultFilterValue
	{
		// Token: 0x170098EE RID: 39150
		// (get) Token: 0x0601DBDE RID: 121822
		string DefaultValue { get; }
	}
}
