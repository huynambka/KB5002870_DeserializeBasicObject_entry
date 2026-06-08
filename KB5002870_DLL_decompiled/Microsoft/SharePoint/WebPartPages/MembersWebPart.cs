using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SupportsAttributeMarkup(true)]
[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/Members")]
public sealed class MembersWebPart : WebPart, IDesignTimeHtmlProvider
{
	private const string ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"Title\"/><FieldRef Name=\"SipAddress\"/><FieldRef Name=\"Name\"/><FieldRef Name=\"ContentTypeId\"/>";

	private const string WebUsersQuery = "\r\n            <Where>\r\n                <And>\r\n                    <And>\r\n                        <And>\r\n                            <Eq>\r\n                                <FieldRef Name=\"IsActive\"></FieldRef>\r\n                                <Value Type=\"Boolean\">1</Value>\r\n                            </Eq>\r\n                            <Eq>\r\n                               <FieldRef Name=\"ContentType\"></FieldRef>\r\n                               <Value Type=\"Text\">Person</Value>\r\n                            </Eq>\r\n                        </And>\r\n                        <Or>\r\n                            <Eq>\r\n                                <FieldRef Name=\"UserInfoHidden\"></FieldRef>\r\n                                <Value Type=\"Boolean\">0</Value>\r\n                            </Eq>\r\n                            <IsNull>\r\n                                <FieldRef Name=\"UserInfoHidden\"></FieldRef>\r\n                            </IsNull>\r\n                        </Or>\r\n                    </And>\r\n                    <Membership Type=\"SPWeb.Users\">\r\n                        <FieldRef Name=\"ID\"/>\r\n                    </Membership>\r\n                </And>\r\n            </Where>\r\n            <OrderBy>\r\n                <FieldRef Name=\"Title\"/>\r\n            </OrderBy>";

	private const string WebGroupsQuery = "\r\n            <Where>\r\n                <Or>\r\n                    <And>\r\n                        <Eq>\r\n                           <FieldRef Name=\"ContentType\"></FieldRef>\r\n                           <Value Type=\"Text\">DomainGroup</Value>                                   \r\n                        </Eq>\r\n                        <Membership Type=\"SPWeb.Users\">\r\n                            <FieldRef Name=\"ID\"/>\r\n                        </Membership>                                \r\n                    </And>    \r\n                    <And>\r\n                        <And>\r\n                            <Membership Type=\"SPWeb.Groups\">\r\n                                <FieldRef Name=\"ID\"/>\r\n                            </Membership>\r\n                            <Eq>\r\n                               <FieldRef Name=\"ContentType\"></FieldRef>\r\n                               <Value Type=\"Text\">SharePointGroup</Value>\r\n                            </Eq>\r\n                        </And>\r\n                        <Or>\r\n                            <Eq>\r\n                                <FieldRef Name=\"UserInfoHidden\"></FieldRef>\r\n                                <Value Type=\"Boolean\">0</Value>\r\n                            </Eq>\r\n                            <IsNull>\r\n                                <FieldRef Name=\"UserInfoHidden\"></FieldRef>\r\n                            </IsNull>\r\n                        </Or>\r\n                    </And>\r\n                </Or>\r\n            </Where>\r\n            <OrderBy>\r\n                <FieldRef Name=\"Title\"/>\r\n            </OrderBy>";

	private const string GroupMembershipQuery = "\r\n            <Where>\r\n                <And>\r\n                    <And>\r\n                        <Membership Type=\"SPGroup\" ID=\"{0}\">\r\n                            <FieldRef Name=\"ID\"/>\r\n                        </Membership>\r\n                        <Eq>\r\n                            <FieldRef Name=\"IsActive\"></FieldRef>\r\n                            <Value Type=\"Boolean\">1</Value>\r\n                        </Eq>\r\n                    </And>\r\n                    <Or>\r\n                        <Eq>\r\n                            <FieldRef Name=\"UserInfoHidden\"></FieldRef>\r\n                            <Value Type=\"Boolean\">0</Value>\r\n                        </Eq>\r\n                        <IsNull>\r\n                            <FieldRef Name=\"UserInfoHidden\"></FieldRef>\r\n                        </IsNull>\r\n                    </Or>\r\n                </And>\r\n            </Where>\r\n            <OrderBy>\r\n                <FieldRef Name=\"Title\"/>\r\n            </OrderBy>";

	private int _numberLimit = 99;

	private bool _fToolbar = true;

	private MembersWebPartDisplayType _displayType;

	private int _membershipGroupId;

	[DefaultValue(MembersWebPartDisplayType.WebUserGroups)]
	[WebPartStorage(Storage.Personal)]
	[XmlElement("DisplayType", IsNullable = false)]
	public MembersWebPartDisplayType DisplayType
	{
		get
		{
			return _displayType;
		}
		set
		{
			_displayType = value;
		}
	}

	[DefaultValue(0)]
	[WebPartStorage(Storage.Personal)]
	[XmlElement("MembershipGroupId", IsNullable = false)]
	public int MembershipGroupId
	{
		get
		{
			return _membershipGroupId;
		}
		set
		{
			_membershipGroupId = value;
		}
	}

	[DefaultValue(99)]
	[Resources("NumberLimitLiteral", "Layout", "NumberLimit")]
	[WebPartStorage(Storage.Personal)]
	[XmlElement("NumberLimit", IsNullable = false)]
	public int NumberLimit
	{
		get
		{
			return _numberLimit;
		}
		set
		{
			if (value > 1000 || value <= 0)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("NumberLimitException"));
			}
			_numberLimit = value;
		}
	}

	[DefaultValue(true)]
	[Resources("ToolbarSelectorLabel", "Layout", "ToolbarSelectorLabel")]
	[WebPartStorage(Storage.Personal)]
	[XmlElement("Toolbar", IsNullable = false)]
	public bool Toolbar
	{
		get
		{
			return _fToolbar;
		}
		set
		{
			_fToolbar = value;
		}
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public MembersWebPart()
	{
		base.UseDefaultStyles = false;
		ExportMode = WebPartExportMode.None;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected internal override bool RequiresWebPartClientScript()
	{
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string LoadResource(string id)
	{
		return WebPartPageResource.GetString(id);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetDesignTimeHtml()
	{
		return RenderWebPartForDesign();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ToolPart[] GetToolParts()
	{
		return new ToolPart[2]
		{
			new MembersToolPart(),
			new WebPartToolPart()
		};
	}

	private void RenderAnonymousAccess(HtmlTextWriter output)
	{
		output.Write("<tr> <td class=\"ms-vb\" style=\"padding-left: 3px;\">" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MembersAnonymousAccess")) + "</td></tr>");
	}

	private void RenderLimitExceeded(HtmlTextWriter output, bool fInherited, int groupId)
	{
		output.Write("<tr> <td class=\"ms-vb\" style=\"padding-left: 3px;\">" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("TooManyMembers")) + "</td></tr>");
		output.Write("<tr> <td class=\"ms-vb\" style=\"padding-left: 3px;\">" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MembersBrowseToUserInfo")) + "</td></tr>");
		output.Write("<tr> <td class=\"ms-addnew\" style=\"padding-left: 3px;\"><a class=\"ms-addnew\" href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("people.aspx"), allowHashParameter: true)) + "?MembershipGroupId=" + groupId.ToString(CultureInfo.InvariantCulture) + "\">" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MembersLinkToUserInfo")) + "</a></td></tr>");
		SPWeb web = SPContext.Current.Web;
		if (!fInherited && web.DoesUserHavePermissions(SPBasePermissions.EnumeratePermissions))
		{
			output.Write("<tr> <td class=\"ms-vb\" style=\"padding-left: 3px;\">" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MembersBrowseToManageUsers")) + "</td></tr>");
			output.Write("<tr> <td class=\"ms-addnew\" style=\"padding-left: 3px;\"><a class=\"ms-addnew\" href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("user.aspx"), allowHashParameter: true)) + "\">" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MembersLinkToManageUsers")) + "</a></td></tr>");
		}
	}

	private void RenderTableBegin(HtmlTextWriter output, bool fScroll)
	{
		output.Write("<div");
		if (fScroll)
		{
			output.Write(" style=\"height:275px;overflow:auto\"");
		}
		output.Write(">");
		output.Write("\t\t<table width=\"100%\" border=\"0\">");
	}

	private void RenderTableEnd(HtmlTextWriter output)
	{
		output.Write("\t\t</table>");
		output.Write("</div>");
	}

	private void RenderGroupsHeading(HtmlTextWriter output)
	{
		output.Write("<tr id=\"Groups\"> <td class=\"ms-vb ms-bold\"> " + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("GroupsHeading")) + "</td></tr>");
	}

	private void RenderMember(SPWeb web, SPListItem item, HtmlTextWriter output)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		int iD = item.ID;
		SPContentTypeId id = (SPContentTypeId)item["ContentTypeId"];
		string valueToEncode;
		object obj;
		if (SPBuiltInContentTypeId.SharePointGroup.IsParentOf(id))
		{
			flag = true;
			obj = item["Name"];
			valueToEncode = ((obj == null) ? string.Empty : ((string)obj));
		}
		else if (SPBuiltInContentTypeId.DomainGroup.IsParentOf(id))
		{
			flag2 = true;
			obj = item["Title"];
			valueToEncode = ((obj == null) ? string.Empty : ((string)obj));
		}
		else
		{
			flag3 = true;
			obj = item["Title"];
			valueToEncode = (string)obj;
		}
		obj = item["SipAddress"];
		string text = ((obj == null) ? string.Empty : ((string)obj));
		output.Write("\t\t\t<tr sortable=\"1\">");
		if (web.EffectivePresenceEnabled && base.RenderMode == RenderMode.Browse && flag3)
		{
			output.Write("\t\t\t\t<td class=\"ms-vb-user\" style=\"border-top: 0px; padding-left: 3px;\">\n");
			output.Write("<table cellpadding=\"0\" cellspacing=\"0\"><tr><td style=\"padding-right: 3px;\">");
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				output.Write(string.Format(CultureInfo.InvariantCulture, "<span class='ms-imnSpan'><a href='#' onclick='IMNImageOnClick(event);return false;' class='ms-imnlink'><span class='ms-spimn-presenceWrapper ms-imnImg ms-spimn-imgSize-10x10'><img title='' alt='' name='imnmark' class='ms-spimn-img ms-spimn-presence-disconnected-10x10x32' src='/{0}/images/spimn.png' showofflinepawn='1' sip='{1}' id='imn_{2},type=sip' onload=\"var _This = this; IMNRC('{3}',_This);\" /></span></a></span>", SPUtility.ContextLayoutsFolder, SPHttpUtility.HtmlEncode(text), Guid.NewGuid().ToString(), SPHttpUtility.EcmaScriptStringLiteralEncode(text)));
				output.Write("</td>\n");
			}
			else
			{
				output.Write("<img name=\"imnmark\" border=\"0\" valign=\"middle\" height=\"12\" width=\"12\"");
				output.Write("\t\talt=\"\" src=\"" + SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/blank.gif")) + "\"");
				output.Write("\t\tonload=\"IMNRC('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "');\"");
				output.Write("\t\tid=\"{" + Guid.NewGuid().ToString() + "}\" sortable=\"1\" /></td>\n");
			}
			output.Write("<td style=\"padding-top: 1px;\" class=\"ms-vb\">");
		}
		else
		{
			output.Write("\t\t\t\t<td class=\"ms-vb\" style=\"padding-left: 15px;\">\n");
		}
		if (flag)
		{
			output.Write("\t\t\t\t\t<a href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("people.aspx"), allowHashParameter: true)) + "?MembershipGroupId=" + SPHttpUtility.UrlKeyValueEncode(iD.ToString(CultureInfo.InvariantCulture)) + "\">");
			output.Write(SPHttpUtility.HtmlEncode(valueToEncode));
			output.Write("\t\t\t\t\t</a>");
		}
		else
		{
			output.Write("\t\t\t\t\t<a href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("userdisp.aspx"), allowHashParameter: true)) + "?id=" + iD.ToString(CultureInfo.InvariantCulture));
			if (flag2)
			{
				output.Write("&Force=True");
			}
			output.Write("\">");
			output.Write(SPHttpUtility.HtmlEncode(valueToEncode));
			output.Write("\t\t\t\t\t</a>");
		}
		if (web.EffectivePresenceEnabled && base.RenderMode == RenderMode.Browse && flag3)
		{
			output.Write("</td></tr></table>");
		}
		output.Write("\t\t\t\t</td>\n");
		output.Write("\t\t\t</tr>\n");
	}

	private void RenderUsers(SPWeb web, SPListItemCollection users, HtmlTextWriter output)
	{
		foreach (SPListItem user in users)
		{
			RenderMember(web, user, output);
		}
	}

	private void RenderGroups(SPWeb web, SPListItemCollection groups, HtmlTextWriter output)
	{
		RenderGroupsHeading(output);
		foreach (SPListItem group in groups)
		{
			RenderMember(web, group, output);
		}
	}

	private void RenderAddNew(SPWeb web, HtmlTextWriter output, int groupId)
	{
		string text = null;
		string text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncodeEx(web.ServerRelativeUrl, allowHashParameter: true));
		string text3 = "function (dialogResult) { if (dialogResult == 1/*SP.UI.DialogResult.OK*/ && Boolean(RefreshPage)) {RefreshPage(dialogResult); } }";
		text = "EnsureScriptFunc('sharing.js', 'RenderSharingDialogByUrl', function() { RenderSharingDialogByUrl('" + text2 + "', '" + text2 + "', " + text3 + ", null/*dialogArgs*/, 0/*tabId*/, null/*contextWebUrl*/, false/*useSimplifiedRoles*/); }); return false;";
		string text4 = "aclinv.aspx";
		if (groupId > 0)
		{
			text4 = text4 + "?GroupId=" + groupId.ToString(CultureInfo.InvariantCulture);
		}
		output.Write("<table width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" border=\"0\" >\n");
		output.Write("\t<tr>\n");
		output.Write("\t\t<td colspan=\"2\" class=\"ms-partline\">\n");
		output.Write("\t\t\t<img src=\"" + SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/blank.gif")) + "\" alt=\"\" width=\"1px\" height=\"1px\" /></td></tr>\n");
		output.Write("\t<tr>\n");
		output.Write("\t\t<td class=\"ms-addnew\" style=\"padding-bottom: 3px;\">\n");
		output.Write("\t\t\t<img alt=\"\" src=\"" + SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/rect.gif")) + "\" />&#160;");
		output.Write("\t\t\t<a class=\"ms-addnew\" id=\"addnew\" href=\"javascript:;\" onclick=\"" + text + "\" target=\"_self\">");
		output.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("AddNewMember")));
		output.Write("\t\t\t</a></td></tr>\n");
		output.Write("\t<tr>\n");
		output.Write("\t\t<td><img src=\"" + SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/blank.gif")) + "\" alt=\"\" width=\"1\" height=\"5\" /></td></tr>\n");
		output.Write("</table>\n");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter output)
	{
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		bool flag = !contextWeb.HasUniqueRoleAssignments;
		int numberLimit = NumberLimit;
		int num = 0;
		bool flag2 = false;
		using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
		{
			Utility.SetThreadCulture(contextWeb);
			SPListItemCollection sPListItemCollection = null;
			SPListItemCollection sPListItemCollection2 = null;
			string text = null;
			string text2 = null;
			int result = 0;
			try
			{
				if (DisplayType == MembersWebPartDisplayType.WebUserGroups)
				{
					text = "\r\n            <Where>\r\n                <And>\r\n                    <And>\r\n                        <And>\r\n                            <Eq>\r\n                                <FieldRef Name=\"IsActive\"></FieldRef>\r\n                                <Value Type=\"Boolean\">1</Value>\r\n                            </Eq>\r\n                            <Eq>\r\n                               <FieldRef Name=\"ContentType\"></FieldRef>\r\n                               <Value Type=\"Text\">Person</Value>\r\n                            </Eq>\r\n                        </And>\r\n                        <Or>\r\n                            <Eq>\r\n                                <FieldRef Name=\"UserInfoHidden\"></FieldRef>\r\n                                <Value Type=\"Boolean\">0</Value>\r\n                            </Eq>\r\n                            <IsNull>\r\n                                <FieldRef Name=\"UserInfoHidden\"></FieldRef>\r\n                            </IsNull>\r\n                        </Or>\r\n                    </And>\r\n                    <Membership Type=\"SPWeb.Users\">\r\n                        <FieldRef Name=\"ID\"/>\r\n                    </Membership>\r\n                </And>\r\n            </Where>\r\n            <OrderBy>\r\n                <FieldRef Name=\"Title\"/>\r\n            </OrderBy>";
					text2 = "\r\n            <Where>\r\n                <Or>\r\n                    <And>\r\n                        <Eq>\r\n                           <FieldRef Name=\"ContentType\"></FieldRef>\r\n                           <Value Type=\"Text\">DomainGroup</Value>                                   \r\n                        </Eq>\r\n                        <Membership Type=\"SPWeb.Users\">\r\n                            <FieldRef Name=\"ID\"/>\r\n                        </Membership>                                \r\n                    </And>    \r\n                    <And>\r\n                        <And>\r\n                            <Membership Type=\"SPWeb.Groups\">\r\n                                <FieldRef Name=\"ID\"/>\r\n                            </Membership>\r\n                            <Eq>\r\n                               <FieldRef Name=\"ContentType\"></FieldRef>\r\n                               <Value Type=\"Text\">SharePointGroup</Value>\r\n                            </Eq>\r\n                        </And>\r\n                        <Or>\r\n                            <Eq>\r\n                                <FieldRef Name=\"UserInfoHidden\"></FieldRef>\r\n                                <Value Type=\"Boolean\">0</Value>\r\n                            </Eq>\r\n                            <IsNull>\r\n                                <FieldRef Name=\"UserInfoHidden\"></FieldRef>\r\n                            </IsNull>\r\n                        </Or>\r\n                    </And>\r\n                </Or>\r\n            </Where>\r\n            <OrderBy>\r\n                <FieldRef Name=\"Title\"/>\r\n            </OrderBy>";
				}
				else
				{
					if (DisplayType == MembersWebPartDisplayType.WebMemberGroup)
					{
						string text3 = contextWeb.AllProperties["vti_associatemembergroup"] as string;
						if (!string.IsNullOrEmpty(text3) && !int.TryParse(text3, out result))
						{
							result = 0;
						}
					}
					else
					{
						result = MembershipGroupId;
					}
					if (result > 0)
					{
						text = string.Format(CultureInfo.InvariantCulture, "\r\n            <Where>\r\n                <And>\r\n                    <And>\r\n                        <Membership Type=\"SPGroup\" ID=\"{0}\">\r\n                            <FieldRef Name=\"ID\"/>\r\n                        </Membership>\r\n                        <Eq>\r\n                            <FieldRef Name=\"IsActive\"></FieldRef>\r\n                            <Value Type=\"Boolean\">1</Value>\r\n                        </Eq>\r\n                    </And>\r\n                    <Or>\r\n                        <Eq>\r\n                            <FieldRef Name=\"UserInfoHidden\"></FieldRef>\r\n                            <Value Type=\"Boolean\">0</Value>\r\n                        </Eq>\r\n                        <IsNull>\r\n                            <FieldRef Name=\"UserInfoHidden\"></FieldRef>\r\n                        </IsNull>\r\n                    </Or>\r\n                </And>\r\n            </Where>\r\n            <OrderBy>\r\n                <FieldRef Name=\"Title\"/>\r\n            </OrderBy>", new object[1] { result });
					}
				}
				if (text != null)
				{
					SPQuery sPQuery = new SPQuery();
					sPQuery.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"Title\"/><FieldRef Name=\"SipAddress\"/><FieldRef Name=\"Name\"/><FieldRef Name=\"ContentTypeId\"/>";
					if (NumberLimit > 0)
					{
						sPQuery.RowLimit = (uint)NumberLimit;
					}
					sPQuery.Query = text;
					sPListItemCollection = contextWeb.SiteUserInfoList.GetItems(sPQuery);
				}
				if (text2 != null)
				{
					SPQuery sPQuery2 = new SPQuery();
					sPQuery2.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"Title\"/><FieldRef Name=\"SipAddress\"/><FieldRef Name=\"Name\"/><FieldRef Name=\"ContentTypeId\"/>";
					if (NumberLimit > 0)
					{
						sPQuery2.RowLimit = (uint)NumberLimit;
					}
					sPQuery2.Query = text2;
					sPListItemCollection2 = contextWeb.SiteUserInfoList.GetItems(sPQuery2);
				}
				if (sPListItemCollection != null)
				{
					num += sPListItemCollection.Count;
				}
				if (sPListItemCollection2 != null)
				{
					num += sPListItemCollection2.Count;
				}
			}
			catch (Exception ex)
			{
				if (ex is UnauthorizedAccessException)
				{
					flag2 = true;
				}
			}
			bool fScroll = num > 12 && num < numberLimit && (base.Height == null || base.Height == "");
			RenderTableBegin(output, fScroll);
			if (flag2 && contextWeb.AllowAnonymousAccess)
			{
				RenderAnonymousAccess(output);
			}
			else if (num > numberLimit)
			{
				RenderLimitExceeded(output, flag, result);
			}
			else if (num == 0)
			{
				output.Write("<tr> <td class=\"ms-vb\" style=\"padding-left: 3px;\">" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MembersNoMembers")) + "</td></tr>");
			}
			else
			{
				if (contextWeb.EffectivePresenceEnabled && base.RenderMode == RenderMode.Browse)
				{
					output.Write("<tr style=\"display:none\"><td >&#160;</td></tr>");
					output.Write("<tr style=\"display:none\" id=\"Online\"> <td class=\"ms-vb ms-bold\" style=\"padding-left: 3px;\"> " + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("OnlineMembersTitle")) + "</td></tr>");
					output.Write("<tr style=\"display:none\"> <td class=\"ms-formdescription\" style=\"padding-left: 3px;\"> " + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("NoOnlineMembers")) + "</td></tr>");
					output.Write("<tr style=\"display:none\" id=\"Offline\"> <td class=\"ms-vb ms-bold\" style=\"padding-left: 3px;\"> " + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("OfflineMembersTitle")) + "</td></tr>");
					output.Write("<tr style=\"display:none\"> <td class=\"ms-formdescription\" style=\"padding-left: 3px;\"> " + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("NoOfflineMembers")) + "</td></tr>");
				}
				try
				{
					if (sPListItemCollection != null)
					{
						RenderUsers(contextWeb, sPListItemCollection, output);
					}
				}
				catch
				{
				}
				try
				{
					if (sPListItemCollection2 != null)
					{
						RenderGroups(contextWeb, sPListItemCollection2, output);
					}
				}
				catch
				{
				}
			}
			RenderTableEnd(output);
			if (num < numberLimit && !flag && Toolbar && !flag2)
			{
				RenderAddNew(contextWeb, output, result);
			}
		}
	}
}
