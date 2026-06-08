using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileDiscussionFieldIterator : SPMobileFolderFieldIterator
{
	protected override bool IsFormFieldExcluded(SPField field)
	{
		if (field == null)
		{
			throw new ArgumentNullException("field");
		}
		bool flag = field.InternalName == "Title";
		bool flag2 = field.InternalName == "Body";
		if (!flag)
		{
			return !flag2;
		}
		return false;
	}
}
