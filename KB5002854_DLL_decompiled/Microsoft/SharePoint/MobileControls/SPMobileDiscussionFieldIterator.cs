using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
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
