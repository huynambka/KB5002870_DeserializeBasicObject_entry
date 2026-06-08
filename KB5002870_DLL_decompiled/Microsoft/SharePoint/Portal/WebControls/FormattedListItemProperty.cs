using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class FormattedListItemProperty : Control
{
	public string FieldName
	{
		get
		{
			return ViewState["FieldName"] as string;
		}
		set
		{
			ViewState["FieldName"] = value;
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		writer.Write(SPHttpUtility.NoEncode(SPContext.Current.ListItem.GetFormattedValue(FieldName)));
	}
}
