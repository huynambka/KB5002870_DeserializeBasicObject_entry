using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml;
using System.Xml.Serialization;
using System.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:MembersWebPart")]
public sealed class MembersWebPart : DataFormWebPart, INamingContainer
{
	private XmlDocument MembersXmlDocument;

	private long GroupID;

	private MembershipSortColumn SortBy;

	private MembershipSortDirection SortDir;

	private string NextSortColumnValue;

	private long NextRecordID;

	private string PreviousSortColumnValue;

	private long PreviousRecordID;

	private long LastStartAt;

	private long LastEndAt;

	private bool NextButtonClicked;

	private uint m_PageSize = 10u;

	public uint MembersPerPage
	{
		get
		{
			return m_PageSize;
		}
		set
		{
			m_PageSize = value;
		}
	}

	public MembersWebPart()
	{
		GroupID = long.MinValue;
	}

	protected override bool ConnectToDataSourceControl()
	{
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		string text = "\r\n                    function NextButtonClick()\r\n                    {\r\n                        document.getElementById('__NextButtonClick__').value = '1';\r\n                        document.forms(0).submit();\r\n                    }\r\n            ";
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "__NextButtonClick__", "");
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "__MembersWebpartScript__", text);
	}

	protected override XPathNavigator GetXPathNavigator(string viewPath)
	{
		FetchDataFromUrl();
		if (GroupID <= 0)
		{
			return null;
		}
		FetchDataFromViewState();
		CreateXmlDocument();
		WriteDataToViewState();
		return MembersXmlDocument.CreateNavigator();
	}

	protected override void ModifyXsltArgumentList(ArgumentClassWrapper argList)
	{
		string text = SPAlternateUrl.ContextUri.AbsolutePath.ToString();
		string text2;
		string text3;
		string text4;
		switch (SortBy)
		{
		case MembershipSortColumn.PreferredName:
			text2 = ((SortDir != MembershipSortDirection.DSC) ? (text + "?SortBy=7&SortDir=1&GroupID=" + GroupID) : (text + "?SortBy=7&SortDir=0&GroupID=" + GroupID));
			text3 = text + "?SortBy=13&SortDir=0&GroupID=" + GroupID;
			text4 = text + "?SortBy=14&SortDir=0&GroupID=" + GroupID;
			break;
		case MembershipSortColumn.Title:
			text3 = ((SortDir != MembershipSortDirection.DSC) ? (text + "?SortBy=13&SortDir=1&GroupID=" + GroupID) : (text + "?SortBy=13&SortDir=0&GroupID=" + GroupID));
			text2 = text + "?SortBy=7&SortDir=0&GroupID=" + GroupID;
			text4 = text + "?SortBy=14&SortDir=0&GroupID=" + GroupID;
			break;
		case MembershipSortColumn.Department:
			text4 = ((SortDir != MembershipSortDirection.DSC) ? (text + "?SortBy=14&SortDir=1&GroupID=" + GroupID) : (text + "?SortBy=14&SortDir=0&GroupID=" + GroupID));
			text3 = text + "?SortBy=13&SortDir=0&GroupID=" + GroupID;
			text2 = text + "?SortBy=7&SortDir=0&GroupID=" + GroupID;
			break;
		default:
			text2 = ((SortDir != MembershipSortDirection.DSC) ? (text + "?SortBy=7&SortDir=1&GroupID=" + GroupID) : (text + "?SortBy=7&SortDir=0&GroupID=" + GroupID));
			text3 = text + "?SortBy=13&SortDir=0&GroupID=" + GroupID;
			text4 = text + "?SortBy=14&SortDir=0&GroupID=" + GroupID;
			break;
		}
		argList.SetParameter("TitleHeaderLink", string.Empty, (object)text3);
		argList.SetParameter("NameHeaderLink", string.Empty, (object)text2);
		argList.SetParameter("DepartmentHeaderLink", string.Empty, (object)text4);
		if (!string.IsNullOrEmpty(NextSortColumnValue) && NextRecordID > 0)
		{
			argList.SetParameter("ShowNextButtonLink", string.Empty, (object)"1");
		}
		string text5 = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)6559), new object[2] { LastStartAt, LastEndAt });
		argList.SetParameter("MemberCountString", string.Empty, (object)text5);
		argList.SetParameter("NextButtonLabel", string.Empty, (object)StringResourceManager.GetString((LocStringId)6560));
		argList.SetParameter("NameLabel", string.Empty, (object)StringResourceManager.GetString((LocStringId)6561));
		argList.SetParameter("AboutMeLabel", string.Empty, (object)StringResourceManager.GetString((LocStringId)6562));
		argList.SetParameter("TitleLabel", string.Empty, (object)StringResourceManager.GetString((LocStringId)6563));
		argList.SetParameter("DepartmentLabel", string.Empty, (object)StringResourceManager.GetString((LocStringId)6564));
		((DataFormWebPart)this).ModifyXsltArgumentList(argList);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		string xsl = ((DataFormWebPart)this).Xsl;
		if (xsl == null)
		{
			((DataFormWebPart)this).Xsl = string.Format(CultureInfo.InvariantCulture, "<?xml version=\"1.0\" encoding=\"utf-8\" ?> \r\n<!DOCTYPE xsl:stylesheet [ <!ENTITY nbsp \"&#160;\">   <!-- white space in XSL -->]>     \r\n<xsl:stylesheet version=\"1.0\" xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\" >\r\n\r\n<xsl:param name=\"TitleHeaderLink\" />\r\n<xsl:param name=\"DepartmentHeaderLink\" />\r\n<xsl:param name=\"NameHeaderLink\" />\r\n<xsl:param name=\"ShowNextButtonLink\" />\r\n<xsl:param name=\"MemberCountString\" />\r\n<xsl:param name=\"NextButtonLabel\" />\r\n<xsl:param name=\"NameLabel\" />\r\n<xsl:param name=\"AboutMeLabel\" />\r\n<xsl:param name=\"TitleLabel\" />\r\n<xsl:param name=\"DepartmentLabel\" />\r\n\r\n<xsl:template match=\"Members/Member\"> \r\n  <xsl:variable name=\"prefix\">IMNRC('</xsl:variable>\r\n  <xsl:variable name=\"suffix\">')</xsl:variable>\r\n  <xsl:variable name=\"email\" select=\"WorkEmail\"/>\r\n  <xsl:variable name=\"id\" select=\"Id\"/>\r\n<tr valign=\"top\">\r\n<td class=\"ms-vb2\">\r\n<span>\r\n<xsl:choose>\r\n     <xsl:when test=\"PictureUrl[. != '']\">\r\n         <img src=\"{{PictureUrl}}\" border=\"0\" height=\"35\" width=\"35\"/>\r\n     </xsl:when>\r\n     <xsl:otherwise>\r\n        <img src=\"/_layouts/images/no_pic.gif\" border=\"0\" height=\"35\" width=\"35\"/>\r\n     </xsl:otherwise>\r\n</xsl:choose>\r\n</span>\r\n</td>\r\n\r\n<td class=\"ms-vb2\">\r\n<span>\r\n<img border=\"0\" height=\"12\" width=\"12\" src=\"/_layouts/images/imnhdr.gif\" onload=\"{{concat($prefix, $email, $suffix)}}\" ShowOfflinePawn=\"1\" id=\"{{concat('MWP_pawn_',$id)}}\"/>\r\n</span>\r\n<span>\r\n<a href=\"{{Url}}\" style=\"padding-left:4px;\">\r\n<xsl:value-of select=\"PreferredName\"/>\r\n</a>\r\n</span>\r\n</td><td class=\"ms-vb2\">\r\n<span>\r\n  <IMG SRC=\"/_layouts/images/blank.gif\" BORDER=\"0\" ALT=\"\" />\r\n  <xsl:value-of disable-output-escaping=\"yes\" select=\"AboutMe\"/>\r\n</span>\r\n</td>\r\n<td class=\"ms-vb2\">\r\n<span>\r\n<IMG SRC=\"/_layouts/images/blank.gif\" BORDER=\"0\" ALT=\"\" />\r\n<xsl:value-of select=\"Title\"/>\r\n</span>\r\n</td>\r\n<td class=\"ms-vb2\">\r\n<span>\r\n<IMG SRC=\"/_layouts/images/blank.gif\" BORDER=\"0\" ALT=\"\" />\r\n<xsl:value-of select=\"Department\"/>\r\n</span>\r\n</td>\r\n</tr>\r\n</xsl:template>\r\n\r\n<xsl:template name=\"dvt_1.empty\">\r\n  <span class=\"ms-sbplain\" id=\"MWP_NO_Members\">\r\n    {0}\r\n </span>\r\n</xsl:template>\r\n\r\n<!-- Main body template. -->\r\n<xsl:template name=\"dvt_1.body\">\r\n  <table cellspacing=\"0\" cellpadding=\"1\" width=\"100%\" class=\"ms-propertysheet\">\r\n  <xsl:call-template name=\"dvt_1.headerrow\" />\r\n  <xsl:apply-templates />\r\n  <tr>\r\n    <td class=\"ms-vb2\">\r\n      <IMG SRC=\"/_layouts/images/blank.gif\" BORDER=\"0\" ALT=\"\" />\r\n    </td>\r\n    <td class=\"ms-vb2\">\r\n      <IMG SRC=\"/_layouts/images/blank.gif\" BORDER=\"0\" ALT=\"\" />\r\n    </td>\r\n    <td class=\"ms-vb2\">\r\n      <IMG SRC=\"/_layouts/images/blank.gif\" BORDER=\"0\" ALT=\"\" />\r\n    </td>\r\n    <td class=\"ms-vb2\">\r\n      <IMG SRC=\"/_layouts/images/blank.gif\" BORDER=\"0\" ALT=\"\" />\r\n    </td>\r\n    <td class=\"ms-vb2\">\r\n      <xsl:call-template name=\"NextLink\" />\r\n    </td>\r\n  </tr>\r\n  </table>\r\n\r\n</xsl:template>\r\n<xsl:template name=\"NextLink\">\r\n  <span>\r\n    <xsl:value-of select=\"$MemberCountString\" />\r\n      <xsl:if test=\"$ShowNextButtonLink != ''\">\r\n       &nbsp;\r\n       <a  href=\"javascript:NextButtonClick();\">\r\n         <xsl:value-of select=\"$NextButtonLabel\" />\r\n       </a>\r\n      </xsl:if>\r\n  </span>\r\n</xsl:template>\r\n\r\n<xsl:template name=\"dvt_1.headerrow\">\r\n<tr>\r\n<th nowrap=\"true\" width=\"8%\" class=\"ms-vh2\"></th>\r\n<th nowrap=\"true\" width=\"20%\" class=\"ms-vh2\"><a href=\"{{$NameHeaderLink}}\"><xsl:value-of  select=\"$NameLabel\" /></a></th>\r\n<th nowrap=\"true\" width=\"30%\" class=\"ms-vh2\"><xsl:value-of  select=\"$AboutMeLabel\" /></th>\r\n<th nowrap=\"true\" width=\"21%\" class=\"ms-vh2\"><a href=\"{{$TitleHeaderLink}}\"><xsl:value-of  select=\"$TitleLabel\" /></a></th>\r\n<th nowrap=\"true\" width=\"21%\" class=\"ms-vh2\"><a href=\"{{$DepartmentHeaderLink}}\"><xsl:value-of  select=\"$DepartmentLabel\" /></a></th>\r\n</tr>\r\n\r\n</xsl:template>\r\n\r\n<!-- XSL transformation starts here -->\r\n<xsl:template match=\"/\">\r\n  <xsl:variable name=\"Rows\" select=\"/Members/Member\" />\r\n  <xsl:variable name=\"RowCount\" select=\"count($Rows)\" />\r\n  <xsl:variable name=\"IsEmpty\" select=\"$RowCount = 0\" />\r\n\r\n  <xsl:choose>\r\n   <xsl:when test=\"$IsEmpty\">\r\n     <xsl:call-template name=\"dvt_1.empty\" />\r\n   </xsl:when>\r\n   <xsl:otherwise>\r\n    <xsl:call-template name=\"dvt_1.body\"/>      \r\n   </xsl:otherwise>\r\n  </xsl:choose>\r\n</xsl:template> \r\n<!-- End of Stylesheet -->\r\n</xsl:stylesheet>", new object[1] { StringResourceManager.GetString((LocStringId)6565) });
		}
		((WebPart)this).OnInit(e);
	}

	private void FetchDataFromViewState()
	{
		if (((Control)(object)this).ViewState["__NEXTSORTVALUE__"] != null)
		{
			NextSortColumnValue = (string)((Control)(object)this).ViewState["__NEXTSORTVALUE__"];
		}
		if (!string.IsNullOrEmpty(((Control)(object)this).ViewState["__NEXTRECORDID__"] as string))
		{
			NextRecordID = Convert.ToInt64(((Control)(object)this).ViewState["__NEXTRECORDID__"], CultureInfo.InvariantCulture.NumberFormat);
		}
		if (((Control)(object)this).ViewState["__PREVIOUSSORTVALUE__"] != null)
		{
			PreviousSortColumnValue = (string)((Control)(object)this).ViewState["__PREVIOUSSORTVALUE__"];
		}
		if (!string.IsNullOrEmpty(((Control)(object)this).ViewState["__PREVIOUSRECORDID__"] as string))
		{
			PreviousRecordID = Convert.ToInt64(((Control)(object)this).ViewState["__PREVIOUSRECORDID__"], CultureInfo.InvariantCulture.NumberFormat);
		}
		if (!string.IsNullOrEmpty(((Control)(object)this).ViewState["__LastStartAt__"] as string))
		{
			LastStartAt = Convert.ToInt64(((Control)(object)this).ViewState["__LastStartAt__"], CultureInfo.InvariantCulture.NumberFormat);
		}
		else
		{
			LastStartAt = 0L;
		}
		if (!string.IsNullOrEmpty(((Control)(object)this).ViewState["__LastEndAt__"] as string))
		{
			LastEndAt = Convert.ToInt64(((Control)(object)this).ViewState["__LastEndAt__"], CultureInfo.InvariantCulture.NumberFormat);
		}
		else
		{
			LastEndAt = 0L;
		}
		if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "__NextButtonClick__", (SPRequestParameterSource)1)))
		{
			NextButtonClicked = true;
		}
	}

	private void WriteDataToViewState()
	{
		((Control)(object)this).ViewState["__NEXTSORTVALUE__"] = NextSortColumnValue;
		((Control)(object)this).ViewState["__NEXTRECORDID__"] = NextRecordID.ToString(CultureInfo.InvariantCulture.NumberFormat);
		((Control)(object)this).ViewState["__PREVIOUSSORTVALUE__"] = PreviousSortColumnValue;
		((Control)(object)this).ViewState["__PREVIOUSRECORDID__"] = PreviousRecordID.ToString(CultureInfo.InvariantCulture.NumberFormat);
		((Control)(object)this).ViewState["__LastStartAt__"] = LastStartAt.ToString(CultureInfo.InvariantCulture.NumberFormat);
		((Control)(object)this).ViewState["__LastEndAt__"] = LastEndAt.ToString(CultureInfo.InvariantCulture.NumberFormat);
	}

	private void FetchDataFromUrl()
	{
		try
		{
			if (SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "GroupID") != null)
			{
				GroupID = SPRequestParameterUtility.GetValue<long?>(((Control)(object)this).Page.Request, "GroupID", (IFormatProvider)CultureInfo.InvariantCulture.NumberFormat, (SPRequestParameterSource)0, 0).Value;
			}
			else
			{
				ULS.SendTraceTag(897086330u, ULSCat.msoulscat_memberswebpart_cs, ULSTraceLevel.Unexpected, "MembersResultsWebPart: The ID for the group was not in the URL");
			}
		}
		catch (FormatException ex)
		{
			ULS.SendTraceTag(897086512u, ULSCat.msoulscat_memberswebpart_cs, ULSTraceLevel.High, "MembersResultsWebPart: Could not convert the URL query string parameter to Int64 value {0}", ex.ToString());
		}
		if (SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "SortBy") != null)
		{
			int value = SPRequestParameterUtility.GetValue<int?>(((Control)(object)this).Page.Request, "SortBy", (IFormatProvider)CultureInfo.InvariantCulture.NumberFormat, (SPRequestParameterSource)0, 0).Value;
			if (value == 7 || value == 13 || value == 14)
			{
				SortBy = (MembershipSortColumn)value;
			}
			else
			{
				SortBy = MembershipSortColumn.PreferredName;
			}
		}
		else
		{
			SortBy = MembershipSortColumn.PreferredName;
		}
		if (SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "SortDir") != null)
		{
			int value2 = SPRequestParameterUtility.GetValue<int?>(((Control)(object)this).Page.Request, "SortDir", (IFormatProvider)CultureInfo.InvariantCulture.NumberFormat, (SPRequestParameterSource)0, 0).Value;
			if (value2 == 0 || value2 == 1)
			{
				SortDir = (MembershipSortDirection)value2;
			}
			else
			{
				SortDir = MembershipSortDirection.ASC;
			}
		}
		else
		{
			SortDir = MembershipSortDirection.ASC;
		}
	}

	private void CreateXmlDocument()
	{
		MembersXmlDocument = new XmlDocument();
		XmlElement xmlElement = MembersXmlDocument.CreateElement("Members");
		MemberGroup memberGroup = DiscussionHelper.GetMemberGroup(GroupID);
		MemberGroup.MembershipEnumerator membershipEnumerator = (MemberGroup.MembershipEnumerator)memberGroup.GetEnumerator();
		membershipEnumerator.SortBy = SortBy;
		membershipEnumerator.SortDirection = SortDir;
		if (!NextButtonClicked)
		{
			NextSortColumnValue = PreviousSortColumnValue;
			NextRecordID = PreviousRecordID;
		}
		membershipEnumerator.LastSortColumnValue = NextSortColumnValue;
		membershipEnumerator.LastRecordID = NextRecordID;
		checked
		{
			uint num;
			for (num = 0u; num < MembersPerPage; num++)
			{
				if (!membershipEnumerator.MoveNext())
				{
					break;
				}
				AddMemberToXML((Membership)membershipEnumerator.Current, xmlElement, num);
			}
			if (LastStartAt <= 0)
			{
				LastStartAt = 1L;
				LastEndAt = num;
			}
			else if (NextButtonClicked)
			{
				LastStartAt += LastEndAt - LastStartAt + 1;
				LastEndAt += num;
			}
			if (membershipEnumerator.HasMoreData())
			{
				PreviousSortColumnValue = NextSortColumnValue;
				PreviousRecordID = NextRecordID;
				NextSortColumnValue = membershipEnumerator.LastSortColumnValue;
				NextRecordID = membershipEnumerator.LastRecordID;
			}
			else
			{
				PreviousSortColumnValue = NextSortColumnValue;
				PreviousRecordID = NextRecordID;
				NextSortColumnValue = "";
				NextRecordID = 0L;
			}
			MembersXmlDocument.AppendChild(xmlElement);
		}
	}

	private static string EnsureAllowedUrlProtocol(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return string.Empty;
		}
		if (SPUrlUtility.IsProtocolAllowed(url))
		{
			return url;
		}
		return string.Empty;
	}

	private void AddMemberToXML(Membership member, XmlElement membersElement, uint id)
	{
		XmlElement xmlElement = MembersXmlDocument.CreateElement("Member");
		string text = member.ItemOwner["PreferredName"].Value as string;
		XmlElement xmlElement2 = MembersXmlDocument.CreateElement("PreferredName");
		if (text != null)
		{
			xmlElement2.InnerText = text;
		}
		xmlElement.AppendChild(xmlElement2);
		string text2 = member.ItemOwner["WorkEmail"].Value as string;
		XmlElement xmlElement3 = MembersXmlDocument.CreateElement("WorkEmail");
		if (text2 != null)
		{
			xmlElement3.InnerText = text2;
		}
		xmlElement.AppendChild(xmlElement3);
		string text3 = member.ItemOwner["AboutMe"].Value as string;
		XmlElement xmlElement4 = MembersXmlDocument.CreateElement("AboutMe");
		if (text3 != null)
		{
			text3 = text3.Replace("&lt;", "<").Replace("&gt;", ">");
			xmlElement4.InnerText = text3;
		}
		xmlElement.AppendChild(xmlElement4);
		string text4 = null;
		if (member.ItemOwner["PictureURL"].Value != null)
		{
			text4 = member.ItemOwner["PictureURL"].Value.ToString();
			text4 = EnsureAllowedUrlProtocol(text4);
		}
		XmlElement xmlElement5 = MembersXmlDocument.CreateElement("PictureURL");
		if (text4 != null)
		{
			xmlElement5.InnerText = text4;
		}
		xmlElement.AppendChild(xmlElement5);
		string text5 = member.ItemOwner["Department"].Value as string;
		XmlElement xmlElement6 = MembersXmlDocument.CreateElement("Department");
		if (text5 != null)
		{
			xmlElement6.InnerText = text5;
		}
		xmlElement.AppendChild(xmlElement6);
		string text6 = member.ItemOwner["Title"].Value as string;
		XmlElement xmlElement7 = MembersXmlDocument.CreateElement("Title");
		if (text6 != null)
		{
			xmlElement7.InnerText = text6;
		}
		xmlElement.AppendChild(xmlElement7);
		string userProfileURL = UserProfileGlobal.GetUserProfileURL("?accountname=", member.ItemOwner["AccountName"].Value.ToString());
		XmlElement xmlElement8 = MembersXmlDocument.CreateElement("Url");
		if (userProfileURL != null)
		{
			xmlElement8.InnerText = EnsureAllowedUrlProtocol(userProfileURL);
		}
		xmlElement.AppendChild(xmlElement8);
		XmlElement xmlElement9 = MembersXmlDocument.CreateElement("Id");
		xmlElement9.InnerText = id.ToString(CultureInfo.InvariantCulture.NumberFormat);
		xmlElement.AppendChild(xmlElement9);
		membersElement.AppendChild(xmlElement);
	}
}
