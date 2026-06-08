using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class FormAuthorEditorFormattedString : FormComponent
{
	public override bool ComponentRequiresPostback => false;

	public bool IsAuthorField { get; set; }

	public string UserOnlyFormatText { get; set; }

	public string AppOnlyFormatText { get; set; }

	public string UserAppFormatText { get; set; }

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		if (!(base.Item is SPListItem sPListItem))
		{
			return;
		}
		string fieldName = (IsAuthorField ? "Author" : "Editor");
		string text = (IsAuthorField ? "AppAuthor" : "AppEditor");
		SPField fieldByInternalName = sPListItem.Fields.GetFieldByInternalName(text, bThrowException: false);
		string formatText = UserOnlyFormatText;
		if (fieldByInternalName != null)
		{
			object fieldValue = sPListItem.GetFieldValue(text);
			if (fieldValue is SPFieldLookupValue)
			{
				formatText = UserAppFormatText;
				fieldValue = sPListItem.GetFieldValue(fieldName);
				if (fieldValue is SPFieldLookupValue { LookupId: 1073741822 })
				{
					formatText = AppOnlyFormatText;
				}
			}
		}
		FormattedString.RenderFormattedString(output, ClientID, formatText, SPEncodeMethod.HtmlEncode, Controls);
	}
}
