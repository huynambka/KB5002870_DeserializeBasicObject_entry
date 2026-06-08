using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.DocumentManagement.DocumentSets;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:DocumentSetPropertiesWebPart")]
public class DocumentSetPropertiesWebPart : DocumentSetBaseWebPart
{
	protected override void OnInit(EventArgs e)
	{
		((WebPart)this).OnInit(e);
		((WebPart)(object)this).AllowClose = false;
		((WebPart)(object)this).AllowConnect = false;
	}

	protected override void OnLoad(EventArgs e)
	{
		((Control)(object)this).OnLoad(e);
		if (base.DocumentSetItem == null)
		{
			_ = base.DocumentSetParentList;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		((Control)(object)this).EnsureChildControls();
	}

	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Expected O, but got Unknown
		if (base.DocumentSetFolder == null)
		{
			writer.Write("<div style=\"width:100%\">");
			writer.Write("<h2>");
			writer.Write(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSet_PropertiesWP_DocumentSet, CultureInfo.CurrentUICulture));
			writer.Write("</h2>");
			writer.Write("<div style=\"width:75%\">");
			writer.Write(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSet_PropertiesWP_Usage, CultureInfo.CurrentUICulture));
			writer.Write("</div>");
			writer.Write("<br/>");
			writer.Write("<table style=\"width:100%\">");
			for (int i = 0; i < 3; i++)
			{
				writer.Write("<tr><td valign=\"top\"><span class=\"ms-standardheader\">");
				writer.Write(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSet_PropertiesWP_Property, CultureInfo.CurrentUICulture));
				writer.Write("</span></td><td style=\"width:10px\" /><td valign=\"top\">");
				writer.Write(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSet_PropertiesWP_PropertyValue, CultureInfo.CurrentUICulture));
				writer.Write("</td><td style=\"width:10%\" /></tr>");
			}
			writer.Write("</table>");
			writer.Write("<br/>");
			writer.Write("</div>");
			return;
		}
		writer.Write("<div style=\"width:100%\" ");
		if (!string.IsNullOrEmpty(((Control)(object)this).ID))
		{
			writer.Write("id=\"{0}\"", ((Control)(object)this).ID);
		}
		writer.Write('>');
		writer.Write("<h2>");
		writer.Write(SPHttpUtility.HtmlEncode(base.DocumentSetFolder.Name));
		writer.Write("</h2>");
		if (!string.IsNullOrEmpty((string)((SPItem)base.DocumentSetItem)["DocumentSetDescription"]))
		{
			writer.Write("<div style=\"width:75%\">");
			writer.Write(SPHttpUtility.HtmlEncode((string)((SPItem)base.DocumentSetItem)["DocumentSetDescription"]));
			writer.Write("</div>");
			writer.Write("<br/>");
		}
		writer.Write("<table style=\"width:75%\">");
		DocumentSetTemplate documentSetTemplate = DocumentSetTemplate.GetDocumentSetTemplate(base.DocumentSetItem.ContentType);
		WelcomePageFieldCollection welcomePageFields = documentSetTemplate.WelcomePageFields;
		foreach (SPField item in welcomePageFields)
		{
			SPField val = item;
			writer.Write("<tr><td valign=\"top\" nowrap><h3 class=\"ms-standardheader\">");
			writer.Write(SPHttpUtility.HtmlEncode(val.Title));
			writer.Write("</h3></td><td style=\"width:10px\" /><td valign=\"top\">");
			if (base.DocumentSetItem[val.Id] != null)
			{
				if (val is SPFieldDateTime)
				{
					DateTime dateTime = (DateTime)base.DocumentSetItem[val.Id];
					DateTime dateTime2 = SPContext.Current.RegionalSettings.TimeZone.LocalTimeToUTC(dateTime);
					writer.Write(val.GetFieldValueAsHtml((object)dateTime2));
				}
				else
				{
					writer.Write(val.GetFieldValueAsHtml(base.DocumentSetItem[val.Id]));
				}
			}
			writer.Write("</td><td width=\"10%\" /></tr>");
		}
		writer.Write("</table>");
		writer.Write("<br/>");
		writer.Write("<a id=\"ViewPropsLink\" href=\"javascript:ViewAllProps();\">");
		writer.Write(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSet_PropertiesWP_ViewProperties, CultureInfo.CurrentUICulture));
		writer.Write("</a>");
		writer.Write("<br/>");
		writer.Write(GetEditPropertiesLinkHtml());
		writer.Write("<br/><p/>");
		writer.Write("</div>");
	}

	internal static string GetEditPropertiesLinkHtml()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<a id=\"EditPropsLink\" href=\"javascript:EditAllProps();\">");
		stringBuilder.Append(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSet_PropertiesWP_EditProperties, CultureInfo.CurrentUICulture));
		stringBuilder.Append("</a>");
		return stringBuilder.ToString();
	}
}
