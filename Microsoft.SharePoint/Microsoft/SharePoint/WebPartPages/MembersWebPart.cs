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

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E92 RID: 11922
	[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/Members")]
	[SupportsAttributeMarkup(true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class MembersWebPart : WebPart, IDesignTimeHtmlProvider
	{
		// Token: 0x0601CD50 RID: 118096 RVA: 0x009D7214 File Offset: 0x009D5414
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		public MembersWebPart()
		{
			base.UseDefaultStyles = false;
			this.ExportMode = WebPartExportMode.None;
		}

		// Token: 0x1700958F RID: 38287
		// (get) Token: 0x0601CD51 RID: 118097 RVA: 0x009D7239 File Offset: 0x009D5439
		// (set) Token: 0x0601CD52 RID: 118098 RVA: 0x009D7241 File Offset: 0x009D5441
		[WebPartStorage(Storage.Personal)]
		[DefaultValue(MembersWebPartDisplayType.WebUserGroups)]
		[XmlElement("DisplayType", IsNullable = false)]
		public MembersWebPartDisplayType DisplayType
		{
			get
			{
				return this._displayType;
			}
			set
			{
				this._displayType = value;
			}
		}

		// Token: 0x17009590 RID: 38288
		// (get) Token: 0x0601CD53 RID: 118099 RVA: 0x009D724A File Offset: 0x009D544A
		// (set) Token: 0x0601CD54 RID: 118100 RVA: 0x009D7252 File Offset: 0x009D5452
		[WebPartStorage(Storage.Personal)]
		[DefaultValue(0)]
		[XmlElement("MembershipGroupId", IsNullable = false)]
		public int MembershipGroupId
		{
			get
			{
				return this._membershipGroupId;
			}
			set
			{
				this._membershipGroupId = value;
			}
		}

		// Token: 0x17009591 RID: 38289
		// (get) Token: 0x0601CD56 RID: 118102 RVA: 0x009D7280 File Offset: 0x009D5480
		// (set) Token: 0x0601CD55 RID: 118101 RVA: 0x009D725B File Offset: 0x009D545B
		[XmlElement("NumberLimit", IsNullable = false)]
		[WebPartStorage(Storage.Personal)]
		[Resources("NumberLimitLiteral", "Layout", "NumberLimit")]
		[DefaultValue(99)]
		public int NumberLimit
		{
			get
			{
				return this._numberLimit;
			}
			set
			{
				if (value > 1000 || value <= 0)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("NumberLimitException"));
				}
				this._numberLimit = value;
			}
		}

		// Token: 0x17009592 RID: 38290
		// (get) Token: 0x0601CD58 RID: 118104 RVA: 0x009D7291 File Offset: 0x009D5491
		// (set) Token: 0x0601CD57 RID: 118103 RVA: 0x009D7288 File Offset: 0x009D5488
		[DefaultValue(true)]
		[Resources("ToolbarSelectorLabel", "Layout", "ToolbarSelectorLabel")]
		[XmlElement("Toolbar", IsNullable = false)]
		[WebPartStorage(Storage.Personal)]
		public bool Toolbar
		{
			get
			{
				return this._fToolbar;
			}
			set
			{
				this._fToolbar = value;
			}
		}

		// Token: 0x0601CD59 RID: 118105 RVA: 0x009D7299 File Offset: 0x009D5499
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected internal override bool RequiresWebPartClientScript()
		{
			return false;
		}

		// Token: 0x0601CD5A RID: 118106 RVA: 0x009D729C File Offset: 0x009D549C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string LoadResource(string id)
		{
			return WebPartPageResource.GetString(id);
		}

		// Token: 0x0601CD5B RID: 118107 RVA: 0x009D72A4 File Offset: 0x009D54A4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public string GetDesignTimeHtml()
		{
			return base.RenderWebPartForDesign();
		}

		// Token: 0x0601CD5C RID: 118108 RVA: 0x009D72AC File Offset: 0x009D54AC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override ToolPart[] GetToolParts()
		{
			return new ToolPart[]
			{
				new MembersToolPart(),
				new WebPartToolPart()
			};
		}

		// Token: 0x0601CD5D RID: 118109 RVA: 0x009D72D1 File Offset: 0x009D54D1
		private void RenderAnonymousAccess(HtmlTextWriter output)
		{
			output.Write("<tr> <td class=\"ms-vb\" style=\"padding-left: 3px;\">" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MembersAnonymousAccess")) + "</td></tr>");
		}

		// Token: 0x0601CD5E RID: 118110 RVA: 0x009D72F8 File Offset: 0x009D54F8
		private void RenderLimitExceeded(HtmlTextWriter output, bool fInherited, int groupId)
		{
			output.Write("<tr> <td class=\"ms-vb\" style=\"padding-left: 3px;\">" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("TooManyMembers")) + "</td></tr>");
			output.Write("<tr> <td class=\"ms-vb\" style=\"padding-left: 3px;\">" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MembersBrowseToUserInfo")) + "</td></tr>");
			output.Write(string.Concat(new string[]
			{
				"<tr> <td class=\"ms-addnew\" style=\"padding-left: 3px;\"><a class=\"ms-addnew\" href=\"",
				SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("people.aspx"), true)),
				"?MembershipGroupId=",
				groupId.ToString(CultureInfo.InvariantCulture),
				"\">",
				SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MembersLinkToUserInfo")),
				"</a></td></tr>"
			}));
			SPWeb web = SPContext.Current.Web;
			if (!fInherited && web.DoesUserHavePermissions(SPBasePermissions.EnumeratePermissions))
			{
				output.Write("<tr> <td class=\"ms-vb\" style=\"padding-left: 3px;\">" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MembersBrowseToManageUsers")) + "</td></tr>");
				output.Write(string.Concat(new string[]
				{
					"<tr> <td class=\"ms-addnew\" style=\"padding-left: 3px;\"><a class=\"ms-addnew\" href=\"",
					SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("user.aspx"), true)),
					"\">",
					SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MembersLinkToManageUsers")),
					"</a></td></tr>"
				}));
			}
		}

		// Token: 0x0601CD5F RID: 118111 RVA: 0x009D7454 File Offset: 0x009D5654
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

		// Token: 0x0601CD60 RID: 118112 RVA: 0x009D7485 File Offset: 0x009D5685
		private void RenderTableEnd(HtmlTextWriter output)
		{
			output.Write("\t\t</table>");
			output.Write("</div>");
		}

		// Token: 0x0601CD61 RID: 118113 RVA: 0x009D749D File Offset: 0x009D569D
		private void RenderGroupsHeading(HtmlTextWriter output)
		{
			output.Write("<tr id=\"Groups\"> <td class=\"ms-vb ms-bold\"> " + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("GroupsHeading")) + "</td></tr>");
		}

		// Token: 0x0601CD62 RID: 118114 RVA: 0x009D74C4 File Offset: 0x009D56C4
		private void RenderMember(SPWeb web, SPListItem item, HtmlTextWriter output)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			int id = item.ID;
			SPContentTypeId spcontentTypeId = (SPContentTypeId)item["ContentTypeId"];
			object obj;
			string text;
			if (SPBuiltInContentTypeId.SharePointGroup.IsParentOf(spcontentTypeId))
			{
				flag = true;
				obj = item["Name"];
				text = ((obj == null) ? string.Empty : ((string)obj));
			}
			else if (SPBuiltInContentTypeId.DomainGroup.IsParentOf(spcontentTypeId))
			{
				flag2 = true;
				obj = item["Title"];
				text = ((obj == null) ? string.Empty : ((string)obj));
			}
			else
			{
				flag3 = true;
				obj = item["Title"];
				text = (string)obj;
			}
			obj = item["SipAddress"];
			string text2 = ((obj == null) ? string.Empty : ((string)obj));
			output.Write("\t\t\t<tr sortable=\"1\">");
			if (web.EffectivePresenceEnabled && base.RenderMode == RenderMode.Browse && flag3)
			{
				output.Write("\t\t\t\t<td class=\"ms-vb-user\" style=\"border-top: 0px; padding-left: 3px;\">\n");
				output.Write("<table cellpadding=\"0\" cellspacing=\"0\"><tr><td style=\"padding-right: 3px;\">");
				if (SPUtility.IsCompatibilityLevel15Up)
				{
					output.Write(string.Format(CultureInfo.InvariantCulture, "<span class='ms-imnSpan'><a href='#' onclick='IMNImageOnClick(event);return false;' class='ms-imnlink'><span class='ms-spimn-presenceWrapper ms-imnImg ms-spimn-imgSize-10x10'><img title='' alt='' name='imnmark' class='ms-spimn-img ms-spimn-presence-disconnected-10x10x32' src='/{0}/images/spimn.png' showofflinepawn='1' sip='{1}' id='imn_{2},type=sip' onload=\"var _This = this; IMNRC('{3}',_This);\" /></span></a></span>", new object[]
					{
						SPUtility.ContextLayoutsFolder,
						SPHttpUtility.HtmlEncode(text2),
						Guid.NewGuid().ToString(),
						SPHttpUtility.EcmaScriptStringLiteralEncode(text2)
					}));
					output.Write("</td>\n");
				}
				else
				{
					output.Write("<img name=\"imnmark\" border=\"0\" valign=\"middle\" height=\"12\" width=\"12\"");
					output.Write("\t\talt=\"\" src=\"" + SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/blank.gif")) + "\"");
					output.Write("\t\tonload=\"IMNRC('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text2) + "');\"");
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
				output.Write(string.Concat(new string[]
				{
					"\t\t\t\t\t<a href=\"",
					SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("people.aspx"), true)),
					"?MembershipGroupId=",
					SPHttpUtility.UrlKeyValueEncode(id.ToString(CultureInfo.InvariantCulture)),
					"\">"
				}));
				output.Write(SPHttpUtility.HtmlEncode(text));
				output.Write("\t\t\t\t\t</a>");
			}
			else
			{
				output.Write("\t\t\t\t\t<a href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("userdisp.aspx"), true)) + "?id=" + id.ToString(CultureInfo.InvariantCulture));
				if (flag2)
				{
					output.Write("&Force=True");
				}
				output.Write("\">");
				output.Write(SPHttpUtility.HtmlEncode(text));
				output.Write("\t\t\t\t\t</a>");
			}
			if (web.EffectivePresenceEnabled && base.RenderMode == RenderMode.Browse && flag3)
			{
				output.Write("</td></tr></table>");
			}
			output.Write("\t\t\t\t</td>\n");
			output.Write("\t\t\t</tr>\n");
		}

		// Token: 0x0601CD63 RID: 118115 RVA: 0x009D77E0 File Offset: 0x009D59E0
		private void RenderUsers(SPWeb web, SPListItemCollection users, HtmlTextWriter output)
		{
			foreach (object obj in users)
			{
				SPListItem splistItem = (SPListItem)obj;
				this.RenderMember(web, splistItem, output);
			}
		}

		// Token: 0x0601CD64 RID: 118116 RVA: 0x009D7838 File Offset: 0x009D5A38
		private void RenderGroups(SPWeb web, SPListItemCollection groups, HtmlTextWriter output)
		{
			this.RenderGroupsHeading(output);
			foreach (object obj in groups)
			{
				SPListItem splistItem = (SPListItem)obj;
				this.RenderMember(web, splistItem, output);
			}
		}

		// Token: 0x0601CD65 RID: 118117 RVA: 0x009D7898 File Offset: 0x009D5A98
		private void RenderAddNew(SPWeb web, HtmlTextWriter output, int groupId)
		{
			string text = SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncodeEx(web.ServerRelativeUrl, true));
			string text2 = "function (dialogResult) { if (dialogResult == 1/*SP.UI.DialogResult.OK*/ && Boolean(RefreshPage)) {RefreshPage(dialogResult); } }";
			string text3 = string.Concat(new string[] { "EnsureScriptFunc('sharing.js', 'RenderSharingDialogByUrl', function() { RenderSharingDialogByUrl('", text, "', '", text, "', ", text2, ", null/*dialogArgs*/, 0/*tabId*/, null/*contextWebUrl*/, false/*useSimplifiedRoles*/); }); return false;" });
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
			output.Write("\t\t\t<a class=\"ms-addnew\" id=\"addnew\" href=\"javascript:;\" onclick=\"" + text3 + "\" target=\"_self\">");
			output.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("AddNewMember")));
			output.Write("\t\t\t</a></td></tr>\n");
			output.Write("\t<tr>\n");
			output.Write("\t\t<td><img src=\"" + SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/blank.gif")) + "\" alt=\"\" width=\"1\" height=\"5\" /></td></tr>\n");
			output.Write("</table>\n");
		}

		// Token: 0x0601CD66 RID: 118118 RVA: 0x009D7A14 File Offset: 0x009D5C14
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderWebPart(HtmlTextWriter output)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
			bool flag = !contextWeb.HasUniqueRoleAssignments;
			int numberLimit = this.NumberLimit;
			int num = 0;
			bool flag2 = false;
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				Utility.SetThreadCulture(contextWeb);
				SPListItemCollection splistItemCollection = null;
				SPListItemCollection splistItemCollection2 = null;
				string text = null;
				string text2 = null;
				int num2 = 0;
				try
				{
					if (this.DisplayType == MembersWebPartDisplayType.WebUserGroups)
					{
						text = "\r\n            <Where>\r\n                <And>\r\n                    <And>\r\n                        <And>\r\n                            <Eq>\r\n                                <FieldRef Name=\"IsActive\"></FieldRef>\r\n                                <Value Type=\"Boolean\">1</Value>\r\n                            </Eq>\r\n                            <Eq>\r\n                               <FieldRef Name=\"ContentType\"></FieldRef>\r\n                               <Value Type=\"Text\">Person</Value>\r\n                            </Eq>\r\n                        </And>\r\n                        <Or>\r\n                            <Eq>\r\n                                <FieldRef Name=\"UserInfoHidden\"></FieldRef>\r\n                                <Value Type=\"Boolean\">0</Value>\r\n                            </Eq>\r\n                            <IsNull>\r\n                                <FieldRef Name=\"UserInfoHidden\"></FieldRef>\r\n                            </IsNull>\r\n                        </Or>\r\n                    </And>\r\n                    <Membership Type=\"SPWeb.Users\">\r\n                        <FieldRef Name=\"ID\"/>\r\n                    </Membership>\r\n                </And>\r\n            </Where>\r\n            <OrderBy>\r\n                <FieldRef Name=\"Title\"/>\r\n            </OrderBy>";
						text2 = "\r\n            <Where>\r\n                <Or>\r\n                    <And>\r\n                        <Eq>\r\n                           <FieldRef Name=\"ContentType\"></FieldRef>\r\n                           <Value Type=\"Text\">DomainGroup</Value>                                   \r\n                        </Eq>\r\n                        <Membership Type=\"SPWeb.Users\">\r\n                            <FieldRef Name=\"ID\"/>\r\n                        </Membership>                                \r\n                    </And>    \r\n                    <And>\r\n                        <And>\r\n                            <Membership Type=\"SPWeb.Groups\">\r\n                                <FieldRef Name=\"ID\"/>\r\n                            </Membership>\r\n                            <Eq>\r\n                               <FieldRef Name=\"ContentType\"></FieldRef>\r\n                               <Value Type=\"Text\">SharePointGroup</Value>\r\n                            </Eq>\r\n                        </And>\r\n                        <Or>\r\n                            <Eq>\r\n                                <FieldRef Name=\"UserInfoHidden\"></FieldRef>\r\n                                <Value Type=\"Boolean\">0</Value>\r\n                            </Eq>\r\n                            <IsNull>\r\n                                <FieldRef Name=\"UserInfoHidden\"></FieldRef>\r\n                            </IsNull>\r\n                        </Or>\r\n                    </And>\r\n                </Or>\r\n            </Where>\r\n            <OrderBy>\r\n                <FieldRef Name=\"Title\"/>\r\n            </OrderBy>";
					}
					else
					{
						if (this.DisplayType == MembersWebPartDisplayType.WebMemberGroup)
						{
							string text3 = contextWeb.AllProperties["vti_associatemembergroup"] as string;
							if (!string.IsNullOrEmpty(text3) && !int.TryParse(text3, out num2))
							{
								num2 = 0;
							}
						}
						else
						{
							num2 = this.MembershipGroupId;
						}
						if (num2 > 0)
						{
							text = string.Format(CultureInfo.InvariantCulture, "\r\n            <Where>\r\n                <And>\r\n                    <And>\r\n                        <Membership Type=\"SPGroup\" ID=\"{0}\">\r\n                            <FieldRef Name=\"ID\"/>\r\n                        </Membership>\r\n                        <Eq>\r\n                            <FieldRef Name=\"IsActive\"></FieldRef>\r\n                            <Value Type=\"Boolean\">1</Value>\r\n                        </Eq>\r\n                    </And>\r\n                    <Or>\r\n                        <Eq>\r\n                            <FieldRef Name=\"UserInfoHidden\"></FieldRef>\r\n                            <Value Type=\"Boolean\">0</Value>\r\n                        </Eq>\r\n                        <IsNull>\r\n                            <FieldRef Name=\"UserInfoHidden\"></FieldRef>\r\n                        </IsNull>\r\n                    </Or>\r\n                </And>\r\n            </Where>\r\n            <OrderBy>\r\n                <FieldRef Name=\"Title\"/>\r\n            </OrderBy>", new object[] { num2 });
						}
					}
					if (text != null)
					{
						SPQuery spquery = new SPQuery();
						spquery.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"Title\"/><FieldRef Name=\"SipAddress\"/><FieldRef Name=\"Name\"/><FieldRef Name=\"ContentTypeId\"/>";
						if (this.NumberLimit > 0)
						{
							spquery.RowLimit = (uint)this.NumberLimit;
						}
						spquery.Query = text;
						splistItemCollection = contextWeb.SiteUserInfoList.GetItems(spquery);
					}
					if (text2 != null)
					{
						SPQuery spquery2 = new SPQuery();
						spquery2.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"Title\"/><FieldRef Name=\"SipAddress\"/><FieldRef Name=\"Name\"/><FieldRef Name=\"ContentTypeId\"/>";
						if (this.NumberLimit > 0)
						{
							spquery2.RowLimit = (uint)this.NumberLimit;
						}
						spquery2.Query = text2;
						splistItemCollection2 = contextWeb.SiteUserInfoList.GetItems(spquery2);
					}
					if (splistItemCollection != null)
					{
						num += splistItemCollection.Count;
					}
					if (splistItemCollection2 != null)
					{
						num += splistItemCollection2.Count;
					}
				}
				catch (Exception ex)
				{
					if (ex is UnauthorizedAccessException)
					{
						flag2 = true;
					}
				}
				bool flag3 = num > 12 && num < numberLimit && (base.Height == null || base.Height == "");
				this.RenderTableBegin(output, flag3);
				if (flag2 && contextWeb.AllowAnonymousAccess)
				{
					this.RenderAnonymousAccess(output);
				}
				else if (num > numberLimit)
				{
					this.RenderLimitExceeded(output, flag, num2);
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
						if (splistItemCollection != null)
						{
							this.RenderUsers(contextWeb, splistItemCollection, output);
						}
					}
					catch
					{
					}
					try
					{
						if (splistItemCollection2 != null)
						{
							this.RenderGroups(contextWeb, splistItemCollection2, output);
						}
					}
					catch
					{
					}
				}
				this.RenderTableEnd(output);
				if (num < numberLimit && !flag && this.Toolbar && !flag2)
				{
					this.RenderAddNew(contextWeb, output, num2);
				}
			}
		}

		// Token: 0x04018036 RID: 98358
		private const string ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"Title\"/><FieldRef Name=\"SipAddress\"/><FieldRef Name=\"Name\"/><FieldRef Name=\"ContentTypeId\"/>";

		// Token: 0x04018037 RID: 98359
		private const string WebUsersQuery = "\r\n            <Where>\r\n                <And>\r\n                    <And>\r\n                        <And>\r\n                            <Eq>\r\n                                <FieldRef Name=\"IsActive\"></FieldRef>\r\n                                <Value Type=\"Boolean\">1</Value>\r\n                            </Eq>\r\n                            <Eq>\r\n                               <FieldRef Name=\"ContentType\"></FieldRef>\r\n                               <Value Type=\"Text\">Person</Value>\r\n                            </Eq>\r\n                        </And>\r\n                        <Or>\r\n                            <Eq>\r\n                                <FieldRef Name=\"UserInfoHidden\"></FieldRef>\r\n                                <Value Type=\"Boolean\">0</Value>\r\n                            </Eq>\r\n                            <IsNull>\r\n                                <FieldRef Name=\"UserInfoHidden\"></FieldRef>\r\n                            </IsNull>\r\n                        </Or>\r\n                    </And>\r\n                    <Membership Type=\"SPWeb.Users\">\r\n                        <FieldRef Name=\"ID\"/>\r\n                    </Membership>\r\n                </And>\r\n            </Where>\r\n            <OrderBy>\r\n                <FieldRef Name=\"Title\"/>\r\n            </OrderBy>";

		// Token: 0x04018038 RID: 98360
		private const string WebGroupsQuery = "\r\n            <Where>\r\n                <Or>\r\n                    <And>\r\n                        <Eq>\r\n                           <FieldRef Name=\"ContentType\"></FieldRef>\r\n                           <Value Type=\"Text\">DomainGroup</Value>                                   \r\n                        </Eq>\r\n                        <Membership Type=\"SPWeb.Users\">\r\n                            <FieldRef Name=\"ID\"/>\r\n                        </Membership>                                \r\n                    </And>    \r\n                    <And>\r\n                        <And>\r\n                            <Membership Type=\"SPWeb.Groups\">\r\n                                <FieldRef Name=\"ID\"/>\r\n                            </Membership>\r\n                            <Eq>\r\n                               <FieldRef Name=\"ContentType\"></FieldRef>\r\n                               <Value Type=\"Text\">SharePointGroup</Value>\r\n                            </Eq>\r\n                        </And>\r\n                        <Or>\r\n                            <Eq>\r\n                                <FieldRef Name=\"UserInfoHidden\"></FieldRef>\r\n                                <Value Type=\"Boolean\">0</Value>\r\n                            </Eq>\r\n                            <IsNull>\r\n                                <FieldRef Name=\"UserInfoHidden\"></FieldRef>\r\n                            </IsNull>\r\n                        </Or>\r\n                    </And>\r\n                </Or>\r\n            </Where>\r\n            <OrderBy>\r\n                <FieldRef Name=\"Title\"/>\r\n            </OrderBy>";

		// Token: 0x04018039 RID: 98361
		private const string GroupMembershipQuery = "\r\n            <Where>\r\n                <And>\r\n                    <And>\r\n                        <Membership Type=\"SPGroup\" ID=\"{0}\">\r\n                            <FieldRef Name=\"ID\"/>\r\n                        </Membership>\r\n                        <Eq>\r\n                            <FieldRef Name=\"IsActive\"></FieldRef>\r\n                            <Value Type=\"Boolean\">1</Value>\r\n                        </Eq>\r\n                    </And>\r\n                    <Or>\r\n                        <Eq>\r\n                            <FieldRef Name=\"UserInfoHidden\"></FieldRef>\r\n                            <Value Type=\"Boolean\">0</Value>\r\n                        </Eq>\r\n                        <IsNull>\r\n                            <FieldRef Name=\"UserInfoHidden\"></FieldRef>\r\n                        </IsNull>\r\n                    </Or>\r\n                </And>\r\n            </Where>\r\n            <OrderBy>\r\n                <FieldRef Name=\"Title\"/>\r\n            </OrderBy>";

		// Token: 0x0401803A RID: 98362
		private int _numberLimit = 99;

		// Token: 0x0401803B RID: 98363
		private bool _fToolbar = true;

		// Token: 0x0401803C RID: 98364
		private MembersWebPartDisplayType _displayType;

		// Token: 0x0401803D RID: 98365
		private int _membershipGroupId;
	}
}
