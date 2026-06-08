using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Internal;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class SearchFeatureIds
{
	public static readonly Guid SearchCenterUrl = new Guid("7AC8CC56-D28E-41f5-AD04-D95109EB987A");

	public static readonly Guid SearchDrivenContent = new Guid("592CCB4A-9304-49AB-AAB1-66638198BB58");

	public static readonly Guid SearchConfig = new Guid("ACB15743-F07B-4C83-8AF3-FFCFDF354965");
}
