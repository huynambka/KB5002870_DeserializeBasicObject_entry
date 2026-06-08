using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class EmbeddedFormField : FormField
{
	[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
	public string Content
	{
		get
		{
			if (Field is SPFieldMultiLineText sPFieldMultiLineText)
			{
				return sPFieldMultiLineText.GetFieldValueAsHtml(ItemFieldValue, ListItem);
			}
			return Field.GetFieldValueAsHtml(ItemFieldValue);
		}
		set
		{
			ItemFieldValue = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		output.AddAttribute(HtmlTextWriterAttribute.Id, ClientID);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		base.Render(output);
		output.RenderEndTag();
	}
}
