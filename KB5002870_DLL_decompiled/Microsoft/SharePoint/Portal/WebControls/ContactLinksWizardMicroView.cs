using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Xml.Serialization;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:sharepoint:portal:contactlinkswizard")]
public class ContactLinksWizardMicroView : PrivacyItemWizardMicroView
{
	public ContactLinksWizardMicroView()
		: base(new ContactLinkProvider())
	{
		((DataResultBase)this).ResultListID = "SPS_CLMWIZ";
	}

	protected override void OnInit(object sender, EventArgs e)
	{
		((DataResultBase)this).ColumnWidths = "40%;";
		((DataResultBase)this).ColumnWidths = ((DataResultBase)this).ColumnWidths + "20%;";
		((DataResultBase)this).ColumnWidths = ((DataResultBase)this).ColumnWidths + "20%;";
		((DataResultBase)this).ColumnWidths = ((DataResultBase)this).ColumnWidths + "20%;";
		((DataResultBase)this).ColumnDisplayNames = StringResourceManager.GetString((LocStringId)4317) + "; ";
		((DataResultBase)this).ColumnDisplayNames = ((DataResultBase)this).ColumnDisplayNames + StringResourceManager.GetString((LocStringId)4342) + "; ";
		((DataResultBase)this).ColumnDisplayNames = ((DataResultBase)this).ColumnDisplayNames + StringResourceManager.GetString((LocStringId)4477) + "; ";
		((DataResultBase)this).ColumnDisplayNames = ((DataResultBase)this).ColumnDisplayNames + string.Empty + "; ";
		((DataResultBase)this).ColumnURIs = "Title; ";
		((DataResultBase)this).ColumnURIs = ((DataResultBase)this).ColumnURIs + "Privacy; ";
		((DataResultBase)this).ColumnURIs = ((DataResultBase)this).ColumnURIs + "Group; ";
		((DataResultBase)this).ColumnURIs = ((DataResultBase)this).ColumnURIs + "Edit; ";
		((DataResultBase)this).LocIdForNoResults = (LocStringId)1973;
		((DataResultBase)this).ColumnNumberForEachItem = 4;
		((DataResultBase)this).IconColumnWidth = "13px";
		base.OnInit(sender, e);
	}

	protected override void GenerateHtmlForRowColumn(DataRow oneDataRow, StringBuilder strbColumnHtml, int iColumn)
	{
		switch (iColumn)
		{
		case 1:
			GenerateHtmlForPrivacyEdit(oneDataRow, strbColumnHtml);
			break;
		case 2:
			GenerateHtmlForWorkGroup(oneDataRow, strbColumnHtml);
			break;
		case 3:
			GenerateHtmlForEditButton(oneDataRow, strbColumnHtml, "Person");
			break;
		default:
			base.GenerateHtmlForRowColumn(oneDataRow, strbColumnHtml, iColumn);
			break;
		}
	}

	protected void GenerateHtmlForWorkGroup(DataRow oneDataRow, StringBuilder strbColumnHtml)
	{
		int num = (int)oneDataRow["LinkID"];
		string text = "editWkgrp_" + num.ToString(NumberFormatInfo.CurrentInfo);
		bool flag = (bool)oneDataRow["LinkUserIdIsWorkgroup"];
		if (SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, text, (SPRequestParameterSource)1) != null)
		{
			try
			{
				flag = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, text, (SPRequestParameterSource)1) == "1";
			}
			catch
			{
			}
		}
		strbColumnHtml.Append("<div id='t_");
		strbColumnHtml.Append(HttpEncodingUtility.HtmlAttributeEncode("editWkgrp_" + num.ToString(NumberFormatInfo.CurrentInfo)));
		strbColumnHtml.Append("'>");
		strbColumnHtml.Append(flag ? StringResourceManager.GetString((LocStringId)2650) : StringResourceManager.GetString((LocStringId)2651));
		strbColumnHtml.Append("</div>");
		strbColumnHtml.Append("<select name='");
		strbColumnHtml.Append(HttpEncodingUtility.HtmlAttributeEncode(text));
		strbColumnHtml.Append("' id='");
		strbColumnHtml.Append(HttpEncodingUtility.HtmlAttributeEncode(text));
		strbColumnHtml.Append("' style='display:none'>");
		strbColumnHtml.Append("<option value='1'");
		strbColumnHtml.Append(flag ? " selected" : "");
		strbColumnHtml.Append(">");
		strbColumnHtml.Append(StringResourceManager.GetString((LocStringId)2650));
		strbColumnHtml.Append("</option>");
		strbColumnHtml.Append("<option value='0'");
		strbColumnHtml.Append((!flag) ? " selected" : "");
		strbColumnHtml.Append(">");
		strbColumnHtml.Append(StringResourceManager.GetString((LocStringId)2651));
		strbColumnHtml.Append("</option>");
		strbColumnHtml.Append("</select>");
	}
}
