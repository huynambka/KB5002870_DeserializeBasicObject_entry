using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ToolboxData("<{0}:AppendOnlyHistory runat=\"server\" />")]
public sealed class AppendOnlyHistory : FieldMetadata
{
	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (Field == null || base.List == null)
			{
				return false;
			}
			if (Field is SPFieldMultiLineText)
			{
				SPFieldMultiLineText sPFieldMultiLineText = Field as SPFieldMultiLineText;
				if (base.List.EnableVersioning && sPFieldMultiLineText.AppendOnly)
				{
					return base.ControlMode != SPControlMode.New;
				}
				return false;
			}
			return false;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.Visible = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		SPFieldMultiLineText sPFieldMultiLineText = Field as SPFieldMultiLineText;
		int num = int.MaxValue;
		if (!base.ItemContext.IsCurrentItemVersion)
		{
			num = base.ItemContext.ItemVersion;
		}
		SPFieldCollection fields = Field.Fields;
		if (base.ItemContext.List != null)
		{
			fields = base.ItemContext.List.Fields;
		}
		SPFieldUser sPFieldUser = fields.GetFieldByInternalName("Author") as SPFieldUser;
		SPFieldDateTime sPFieldDateTime = fields.GetFieldByInternalName("Modified") as SPFieldDateTime;
		StringBuilder stringBuilder = new StringBuilder(1000);
		if (ListItem == null || ListItem.IsNew)
		{
			return;
		}
		SPListItemVersionCollection versions = ListItem.Versions;
		if (versions != null)
		{
			string keyOrValueToEncode = base.List.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			string text = 4.ToString(CultureInfo.InvariantCulture);
			string text2 = Web.Url + "/";
			string text3 = text2;
			text2 = text3 + SPUtility.ContextLayoutsFolder + "/listform.aspx?ListId=" + SPHttpUtility.UrlKeyValueEncode(keyOrValueToEncode) + "&PageType=" + text + "&ID=" + ListItem.ID.ToString(CultureInfo.InvariantCulture) + "&Source=" + SPHttpUtility.UrlKeyValueEncode(SPRequestParameterUtility.GetValue<string>(base.ItemContext.HttpRequestContext.Request, "Source"));
			foreach (SPListItemVersion item in versions)
			{
				if (item.VersionId > num)
				{
					continue;
				}
				string text4 = sPFieldMultiLineText.GetFieldValueAsHtml(item[sPFieldMultiLineText.InternalName]);
				if (string.IsNullOrEmpty(text4))
				{
					continue;
				}
				int num2 = -1;
				if (sPFieldMultiLineText.RichText)
				{
					text4 = text4.Trim();
					if (string.IsNullOrEmpty(text4))
					{
						continue;
					}
					if (text4.IndexOf("<div") == 0)
					{
						num2 = text4.IndexOf('>');
					}
				}
				if (num2 > 0)
				{
					stringBuilder.Append(text4.Substring(0, num2 + 1));
				}
				stringBuilder.Append(sPFieldUser.GetFieldValueAsHtml(item.CreatedBy, item.VersionId));
				stringBuilder.Append(" (<a href=\"" + text2 + "&amp;VersionNo=" + item.VersionId.ToString(CultureInfo.InvariantCulture) + "\">");
				stringBuilder.Append(sPFieldDateTime.GetFieldValueAsHtml(item.Created) + "</a>): ");
				if (num2 > 0)
				{
					stringBuilder.Append(text4.Substring(num2 + 1, text4.Length - (num2 + 1)));
					continue;
				}
				stringBuilder.Append(text4);
				stringBuilder.Append("<br></br>\r\n");
			}
		}
		if (stringBuilder.Length != 0)
		{
			output.Write("<div>");
			output.Write(stringBuilder.ToString());
			output.Write("</div>");
		}
		else if (string.IsNullOrEmpty(sPFieldMultiLineText.Description))
		{
			output.Write("<div>");
			output.Write(SPResource.GetString("AppendOnlyNoEntries"));
			output.Write("</div>");
		}
	}
}
