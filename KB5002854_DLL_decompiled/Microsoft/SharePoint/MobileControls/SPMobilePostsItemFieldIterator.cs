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
public sealed class SPMobilePostsItemFieldIterator : SPMobileItemFieldIterator
{
	internal override bool RenderModerationStatusField => false;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (IsForm)
		{
			CreateChildControlsForListForm();
		}
		else
		{
			base.CreateChildControls();
		}
	}

	protected override bool IsFormFieldExcluded(SPField field)
	{
		if (field == null || field.InternalName == null)
		{
			return true;
		}
		bool flag = base.IsFormFieldExcluded(field);
		bool flag2 = field.Type == SPFieldType.Note && field.InternalName.Equals("Body");
		bool flag3 = field.Type == SPFieldType.DateTime && field.InternalName.Equals("PublishedDate");
		bool result = field.Type == SPFieldType.Text && field.InternalName.Equals("Title");
		if (!flag && !flag2 && !flag3)
		{
			return result;
		}
		return true;
	}
}
