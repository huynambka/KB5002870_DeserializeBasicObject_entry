using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class RequiredFieldControl : Control
{
	private Unit _paddingTop;

	private Unit _paddingBottom;

	public Unit PaddingTop
	{
		get
		{
			return _paddingTop;
		}
		set
		{
			_paddingTop = value;
		}
	}

	public Unit PaddingBottom
	{
		get
		{
			return _paddingBottom;
		}
		set
		{
			_paddingBottom = value;
		}
	}

	public RequiredFieldControl()
	{
		PaddingTop = new Unit("0px");
		PaddingBottom = new Unit("0px");
	}

	protected override void Render(HtmlTextWriter writer)
	{
		string value = PJUtility.FormatString("\r\n   <tr>\r\n      <td colspan='2' align='{0}' style='padding-top: {2}; padding-bottom: {3};'>\r\n         <span class=\"ms-formvalidation\">*</span><label>&nbsp;{1}</label>\r\n      </td>\r\n   </tr>\r\n", PJContext.Current.LanguageDirection.right, PJUtility.GetLocalizedString("SHARED_REQUIRED_FIELD_TXT"), PaddingTop.ToString(), PaddingBottom.ToString());
		writer.Write(value);
	}
}
