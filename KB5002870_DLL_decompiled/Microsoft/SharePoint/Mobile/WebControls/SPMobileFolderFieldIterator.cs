using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileFolderFieldIterator : SPMobileItemFieldIterator
{
	public override string DefaultTemplateName => "Adv_MobileFolderFieldIterator";

	protected override bool IsFormFieldExcluded(SPField field)
	{
		if (field == null)
		{
			throw new ArgumentNullException("field");
		}
		return !field.InternalName.Equals("FileLeafRef");
	}
}
