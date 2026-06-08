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
public sealed class SPMobileCommentsItemFieldIterator : SPMobileItemFieldIterator
{
	protected override bool IsFormFieldExcluded(SPField field)
	{
		if (field == null || field.InternalName == null)
		{
			return true;
		}
		bool flag = base.IsFormFieldExcluded(field);
		bool result = field.Type == SPFieldType.Lookup && field.InternalName.Equals("PostTitle");
		if (!flag)
		{
			return result;
		}
		return true;
	}
}
