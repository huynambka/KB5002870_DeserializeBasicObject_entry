using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200303C RID: 12348
	[AttributeUsage(AttributeTargets.Class)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class UpgradableAttribute : Attribute
	{
	}
}
