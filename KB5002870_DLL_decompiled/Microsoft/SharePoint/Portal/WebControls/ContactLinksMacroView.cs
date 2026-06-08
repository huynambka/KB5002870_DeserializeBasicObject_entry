using System;
using System.Data;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Xml.Serialization;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Portal.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:sharepoint:portal:contactlinksmacro")]
public class ContactLinksMacroView : QuickLinksMacroView
{
	public ContactLinksMacroView()
		: base(new ContactLinkProvider())
	{
		base.ShowItemIcon = false;
		base.ShowItemMenu = false;
		base.ShowCopyToTagButton = false;
	}

	protected override void OnInit(object sender, EventArgs e)
	{
		bool flag = false;
		UserProfile userProfile = GetUserProfile();
		if (userProfile != null)
		{
			flag = userProfile.IsSelf;
		}
		if (flag)
		{
			((DataResultBase)this).ColumnWidths = "50%;";
			((DataResultBase)this).ColumnWidths = ((DataResultBase)this).ColumnWidths + "25%;";
			((DataResultBase)this).ColumnWidths = ((DataResultBase)this).ColumnWidths + "25%;";
		}
		else
		{
			((DataResultBase)this).ColumnWidths = "100%;";
		}
		((DataResultBase)this).ColumnDisplayNames = StringResourceManager.GetString((LocStringId)4317) + "; ";
		((DataResultBase)this).ColumnDisplayNames = ((DataResultBase)this).ColumnDisplayNames + (flag ? (StringResourceManager.GetString((LocStringId)4342) + "; ") : string.Empty);
		((DataResultBase)this).ColumnDisplayNames = ((DataResultBase)this).ColumnDisplayNames + (flag ? (StringResourceManager.GetString((LocStringId)4477) + "; ") : string.Empty);
		((DataResultBase)this).ColumnURIs = "PreferredName; ";
		((DataResultBase)this).ColumnURIs = ((DataResultBase)this).ColumnURIs + (flag ? "Privacy; " : string.Empty);
		((DataResultBase)this).ColumnURIs = ((DataResultBase)this).ColumnURIs + (flag ? "LinkUserIdIsWorkgroup; " : string.Empty);
		((DataResultBase)this).ColumnNumberForEachItem = ((!flag) ? 1 : 3);
		((DataResultBase)this).IconColumnWidth = "13px";
		((DataResultBase)this).MaxGroupPreviewNum = -1;
		((DataResultBase)this).SupportPaging = false;
		((DataResultBase)this).SupportRowSeparator = false;
		if (!flag)
		{
			base.ShowNewButton = false;
			base.ShowEditButton = false;
			base.ShowDeleteButton = false;
		}
		else
		{
			base.ShowSuggestButton = true;
		}
		base.OnInit(sender, e);
		((DataResultBase)this).LocIdForNoResults = (LocStringId)1972;
	}

	internal override string GetSpacing(SpacingStyle spacingKey)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		if ((int)spacingKey != 8)
		{
			return ((DataResultBase)this).GetSpacing(spacingKey);
		}
		return "12px";
	}

	protected override void GenerateHtmlForRowColumn(DataRow oneDataRow, StringBuilder strbColumnHtml, int iColumn)
	{
		if (((DataResultBase)this).m_rgColumnURIs[iColumn] == "LinkUserIdIsWorkgroup")
		{
			object objData = oneDataRow[((DataResultBase)this).m_rgColumnURIs[iColumn]];
			bool safeBool = UserProfileGlobal.GetSafeBool(objData);
			strbColumnHtml.Append(safeBool ? StringResourceManager.GetString((LocStringId)2650) : StringResourceManager.GetString((LocStringId)2651));
		}
		else
		{
			GenerateColleagueHtmlForRowColumn(oneDataRow, strbColumnHtml, iColumn);
		}
	}

	private void GenerateColleagueHtmlForRowColumn(DataRow oneDataRow, StringBuilder strbColumnHtml, int iColumn)
	{
		if (iColumn == 0)
		{
			string strPrefName = oneDataRow["PreferredName"].ToString();
			string strPublicUrl = oneDataRow["DAV:href"].ToString();
			string strEmail = oneDataRow["Email"].ToString();
			string strTitle = oneDataRow["Title"].ToString();
			string strDept = oneDataRow["Department"].ToString();
			string text = oneDataRow["PictureURL"].ToString();
			text = (string.IsNullOrEmpty(text) ? ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, UserProfileGlobal.PROFILEIMAGE_DEFAULT_SMALL) : UserProfileGlobal.GetSmallThumbnailUrl(text));
			string value = GenerateUserDisplayString(strPrefName, strPublicUrl, text, strEmail, strTitle, strDept, bRenderIMPawn: false);
			strbColumnHtml.Append(value);
		}
		else
		{
			base.GenerateHtmlForRowColumn(oneDataRow, strbColumnHtml, iColumn);
		}
	}

	internal static string GenerateUserDisplayString(string strPrefName, string strPublicUrl, string imageUrl, string strEmail, string strTitle, string strDept)
	{
		return GenerateUserDisplayString(strPrefName, strPublicUrl, imageUrl, strEmail, strTitle, strDept, bRenderIMPawn: true);
	}

	internal static string GenerateUserDisplayString(string strPrefName, string strPublicUrl, string imageUrl, string strEmail, string strTitle, string strDept, bool bRenderIMPawn)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<div><div class=\"ms-profilepicture ms-smallthumbnailimage\" style=\"float:left;\">");
		stringBuilder.Append("<a title=\"" + HttpEncodingUtility.HtmlAttributeEncode(strPrefName) + "\" href=\"#\" onclick=\"window.open('" + SPHttpUtility.EcmaScriptStringLiteralEncode(strPublicUrl) + "')\">");
		stringBuilder.Append("<img src=\"" + imageUrl + "\" alt=\"" + HttpEncodingUtility.HtmlAttributeEncode(strPrefName) + "\" /> ");
		stringBuilder.Append("</a></div>");
		string text = "12px";
		if (bRenderIMPawn)
		{
			string value = AdminUIGlobal.RenderIMPawn(HttpEncodingUtility.HtmlAttributeEncode(strPrefName) + "_pawn", strEmail, null, fShowOfflinePawn: true);
			stringBuilder.Append("<span style=\"float:left;padding-left:5px;\">");
			stringBuilder.Append(value);
			stringBuilder.Append("</span>");
			text = "5px";
		}
		stringBuilder.Append("<div style=\"float:left;padding-left:" + text + ";\">");
		stringBuilder.Append("<a id=\"_t\" title=\"" + HttpEncodingUtility.HtmlAttributeEncode(strPrefName) + "\" href=\"#\" onclick=\"window.open('" + SPHttpUtility.EcmaScriptStringLiteralEncode(strPublicUrl) + "')\" accesskey=\"" + SearchCommon.GetLocResourceString((LocStringId)195) + "\">");
		stringBuilder.Append(SPHttpUtility.HtmlEncode(strPrefName));
		stringBuilder.Append("</a>");
		stringBuilder.Append("<div>");
		stringBuilder.Append(SPHttpUtility.HtmlEncode(strTitle));
		stringBuilder.Append("</div>");
		stringBuilder.Append("<div>");
		stringBuilder.Append(SPHttpUtility.HtmlEncode(strDept));
		stringBuilder.Append("</div></div>");
		stringBuilder.Append("</div>");
		return stringBuilder.ToString();
	}

	internal override string GenerateHtmlGroupTitle(DataRow objectDataRow, string strGroupByWhichColumnName, GroupKeyInfo gki, int iGroupIndex)
	{
		if (strGroupByWhichColumnName == "LinkUserIdIsWorkgroup")
		{
			object objData = objectDataRow["LinkUserIdIsWorkgroup"];
			bool safeBool = UserProfileGlobal.GetSafeBool(objData);
			gki.strGroupKey = (safeBool ? StringResourceManager.GetString((LocStringId)4477) : StringResourceManager.GetString((LocStringId)4478));
		}
		return base.GenerateHtmlGroupTitle(objectDataRow, strGroupByWhichColumnName, gki, iGroupIndex);
	}
}
