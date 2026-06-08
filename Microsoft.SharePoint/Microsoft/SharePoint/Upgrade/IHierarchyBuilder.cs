using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003053 RID: 12371
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IHierarchyBuilder
	{
		// Token: 0x170099F4 RID: 39412
		// (get) Token: 0x0601DEDB RID: 122587
		bool IsApplicable { get; }

		// Token: 0x0601DEDC RID: 122588
		void AddNextLevelObjects();
	}
}
