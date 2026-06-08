using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class WikiFileField : FileField
{
	private bool m_AllowFirstFocus = true;

	protected override bool AllowFirstFocus => m_AllowFirstFocus;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		object obj = ListItem["BaseName"];
		string localizedString = SPUtility.GetLocalizedString("$Resources:core,WikiPageHomePageName;", "core", Web.Language);
		if (obj != null && SPUtility.StsCompareStrings((string)obj, localizedString))
		{
			TextBox textBox = (TextBox)TemplateContainer.FindControl("onetidIOFile");
			if (textBox != null)
			{
				textBox.Enabled = false;
				m_AllowFirstFocus = false;
			}
		}
	}
}
