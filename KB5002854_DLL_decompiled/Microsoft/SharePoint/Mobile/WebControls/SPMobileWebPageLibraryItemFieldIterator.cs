using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileWebPageLibraryItemFieldIterator : SPMobileItemFieldIterator
{
	protected override bool IsFormFieldExcluded(SPField field)
	{
		if (field == null)
		{
			throw new ArgumentNullException("field");
		}
		bool flag = field.InternalName.Equals("WikiField") && field.Type == SPFieldType.Note;
		bool flag2 = field.InternalName.Equals("FileLeafRef") && field.Type == SPFieldType.File;
		if (flag || flag2)
		{
			return true;
		}
		return base.IsFormFieldExcluded(field);
	}
}
