using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileGroupBoardWhatsNewItemFieldIterator : SPMobileItemFieldIterator
{
	protected override bool IsFormFieldExcluded(SPField field)
	{
		if (field == null || field.InternalName == null)
		{
			return true;
		}
		string value = "Content";
		bool flag = base.IsFormFieldExcluded(field);
		bool result = field.Type == SPFieldType.URL && field.InternalName.Equals(value);
		if (!flag)
		{
			return result;
		}
		return true;
	}
}
