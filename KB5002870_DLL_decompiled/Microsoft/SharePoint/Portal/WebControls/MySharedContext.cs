using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class MySharedContext : PrivacyItemViewer, IDesignTimeHtmlProvider
{
	private const string c_shouldHighlight = "__ShouldHighlight__";

	private Dictionary<long, object> m_highlightedMemberships;

	private PeopleRenderer m_PeopleRenderer = new PeopleRenderer();

	private int m_CompatibilityLevel = 14;

	private UserProfile CommonManager { get; set; }

	private UserProfile[] CommonColleagues { get; set; }

	private int CompatibilityLevel
	{
		get
		{
			return m_CompatibilityLevel;
		}
		set
		{
			m_CompatibilityLevel = value;
		}
	}

	internal bool RenderTitleInBody { get; set; }

	public override int DisplayColumns => 1;

	public MySharedContext()
	{
		_ExpandGroupString = StringResourceManager.GetString((LocStringId)4386);
		_CollapseGroupString = StringResourceManager.GetString((LocStringId)4387);
	}

	private bool RenderMembership(MemberGroup group, bool bHidden, HtmlTextWriter writer)
	{
		if (bHidden)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "groupHide");
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Id, "3" + _ID);
		writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		writer.AddAttribute(HtmlTextWriterAttribute.Style, "padding: 0px 5px 0px 5px;");
		writer.AddAttribute(HtmlTextWriterAttribute.Colspan, "2");
		writer.RenderBeginTag(HtmlTextWriterTag.Td);
		bool flag = m_highlightedMemberships != null && m_highlightedMemberships.ContainsKey(group.Id);
		if (flag)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-diffchange");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
		}
		string strDescription = string.Empty;
		string iconUrlFromSource = MembershipLinkProvider.GetIconUrlFromSource(group.SourceInternal, out strDescription);
		writer.AddAttribute(HtmlTextWriterAttribute.Alt, strDescription);
		writer.AddAttribute(HtmlTextWriterAttribute.Title, strDescription);
		writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
		writer.AddAttribute(HtmlTextWriterAttribute.Src, iconUrlFromSource);
		writer.RenderBeginTag(HtmlTextWriterTag.Img);
		writer.RenderEndTag();
		writer.Write("&nbsp;");
		string value = "mailto:" + group.MailNickName;
		if (group.Source == MembershipSource.SharePointSite)
		{
			value = group.Url;
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Href, value);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-vb");
		writer.RenderBeginTag(HtmlTextWriterTag.A);
		writer.WriteEncodedText(group.DisplayName);
		writer.RenderEndTag();
		if (flag)
		{
			writer.RenderEndTag();
		}
		writer.RenderEndTag();
		writer.RenderEndTag();
		return flag;
	}

	private string GenerateColleagueJavascript(UserProfile user)
	{
		string text = (string)user["PictureURL"].Value;
		if (!string.IsNullOrEmpty(text))
		{
			text = UserProfileGlobal.GetSmallThumbnailUrl(text);
		}
		string resourceFileUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, UserProfileGlobal.PROFILEIMAGE_DEFAULT_SMALL);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("new MySite_Person('");
		stringBuilder.Append(WCUtil.EcmaText(user.DisplayName));
		stringBuilder.Append("', '");
		stringBuilder.Append(WCUtil.EcmaText(user.PublicUrl.ToString()));
		stringBuilder.Append("', '");
		stringBuilder.Append(string.IsNullOrEmpty(text) ? WCUtil.EcmaText(resourceFileUrl) : WCUtil.EcmaText(text));
		stringBuilder.Append("', null, '");
		stringBuilder.Append(WCUtil.EcmaText((string)user["WorkEmail"].Value));
		stringBuilder.Append("', '");
		stringBuilder.Append(WCUtil.EcmaText((string)user["SPS-SipAddress"].Value));
		stringBuilder.Append("', '");
		stringBuilder.Append(WCUtil.EcmaText(((Control)(object)this).ClientID));
		stringBuilder.Append("')");
		return stringBuilder.ToString();
	}

	private void RenderProperty(string propertyName, string propertyHtml, bool bHidden, HtmlTextWriter writer)
	{
		if (bHidden)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "groupHide");
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Id, "4" + _ID);
		writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-alignleft");
		writer.AddAttribute(HtmlTextWriterAttribute.Style, "padding:5px 1px;");
		writer.RenderBeginTag(HtmlTextWriterTag.Td);
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-wpsubheading");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.WriteEncodedText(propertyName);
		writer.RenderEndTag();
		writer.Write(propertyHtml);
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.RenderEndTag();
	}

	protected bool RenderCommonManager(HtmlTextWriter output)
	{
		if (CompatibilityLevel < 15)
		{
			RenderGroupRow(StringResourceManager.GetString((LocStringId)4486), output);
			output.Write("<tr><td colspan=\"2\">");
		}
		else
		{
			string text = StringResourceManager.GetString((LocStringId)4489);
			output.Write("<tr><td colspan=\"2\"><div class=\"ms-profile-inCommonHeader ms-textSmall\">" + text + "</div>");
		}
		string text2 = ((Control)(object)this).ClientID + "_manager";
		output.Write("<tr><td colspan=\"2\"><div class=\"ms-my-people ms-profile-inCommonManager\" id=\"" + HttpEncodingUtility.HtmlAttributeEncode(text2) + "\"></div></td></tr>");
		if (CompatibilityLevel < 15)
		{
			string text3 = (string)CommonManager["Title"].Value;
			string text4 = (string)CommonManager["Department"].Value;
			string text5 = "\r\n                        SP.SOD.executeFunc('portal.js', 'MySite_RenderInCommonManager', function () {MySite_RenderInCommonManager('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text2) + "', " + GenerateColleagueJavascript(CommonManager) + ", '" + (string.IsNullOrEmpty(text3) ? string.Empty : SPHttpUtility.EcmaScriptStringLiteralEncode(text3)) + "', '" + (string.IsNullOrEmpty(text4) ? string.Empty : SPHttpUtility.EcmaScriptStringLiteralEncode(text4)) + "',  true);})";
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "RenderCommonManager_" + ((Control)(object)this).ClientID, text5);
		}
		else
		{
			UserProfile pageProfile = ProfilePropertyLoader.GetPageProfile(((Control)(object)this).Page);
			if (pageProfile != null)
			{
				string personaJSON = GetPersonaJSON(CommonManager, "CommonManager");
				string text6 = "\r\n                            var CommonManagerSchema = {\r\n                                'Field': [\r\n                                    {\r\n                                    'Name': 'CommonManager',\r\n                                    'FieldType': 'User',\r\n                                    'HasUserLink': '1',\r\n                                    'Type': 'User',\r\n                                    'WithPictureDetail': '1',\r\n                                    'PictureSize': 'Size_48px',\r\n                                    'MaxWidth': 250\r\n                                    }\r\n                                ],\r\n                                'EffectivePresenceEnabled': '1',\r\n                                'UserDispUrl': '" + WCUtil.EcmaText(UserProfileGlobal.GetMySitePortalUrl(pageProfile, UserProfileGlobal.GetProfilePage(), layouts: false)) + "',\r\n                                'UserDispParam': '" + WCUtil.EcmaText("AccountName") + "'\r\n                            };\r\n                            var CommonManagerData = " + personaJSON + ";\r\n\r\n                            SP.SOD.executeFunc('portal.js', 'MySite_RenderInCommonManager', function () {\r\n                                MySiteProfile_RenderCommonManager(inCommonRenderCtx, 'CommonManager', CommonManagerSchema, CommonManagerData, '" + text2 + "');});";
				SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "RenderCommonManager_" + ((Control)(object)this).ClientID, text6);
			}
		}
		return true;
	}

	protected bool RenderCommonColleagues(HtmlTextWriter output)
	{
		if (CompatibilityLevel < 15)
		{
			RenderGroupRow(StringResourceManager.GetString((LocStringId)4487), output);
			output.Write("<tr><td colspan=\"2\">");
		}
		else
		{
			string empty = string.Empty;
			int num = CommonColleagues.Length;
			empty = ((num != 1) ? string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)4491), new object[1] { num.ToString(CultureInfo.InvariantCulture) }) : StringResourceManager.GetString((LocStringId)4490));
			output.Write("<tr><td colspan=\"2\"><div class=\"ms-profile-inCommonHeader ms-textSmall\">" + empty + "</div>");
		}
		string text = ((Control)(object)this).ClientID + "_div";
		output.Write("<div class=\"ms-my-people\" id=\"" + HttpEncodingUtility.HtmlAttributeEncode(text) + "\"></div>");
		if (CompatibilityLevel < 15)
		{
			output.Write("<div class=\"ms-my-people\" style=\"display:none\"></div>");
			output.Write("<div class=\"ms-alignright\" style=\"display:none\"><a href=\"#\">");
			output.Write("<img align=\"absmiddle\" src=\"/_layouts/images/downarrow.png\"/>");
			output.Write(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(WCUtil.Text((LocStringId)4388)));
			output.Write("</a></div>");
			output.Write("<div class=\"ms-alignright\" style=\"display:none\"><a href=\"#\">");
			output.Write("<img align=\"absmiddle\" src=\"/_layouts/images/uparrow.png\"/>");
			output.Write(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(WCUtil.Text((LocStringId)4389)));
			output.Write("</a></div>");
			m_PeopleRenderer.DisplayStyle.MaxRows = 1;
			m_PeopleRenderer.DisplayStyle.ShowCaption = true;
			m_PeopleRenderer.AttachDataSource(CommonColleagues);
			m_PeopleRenderer.RenderPeople(((Control)(object)this).ClientID, "MySite_RenderInCommonColleagues");
		}
		else
		{
			UserProfile pageProfile = ProfilePropertyLoader.GetPageProfile(((Control)(object)this).Page);
			if (pageProfile != null)
			{
				int num2 = 0;
				List<string> list = new List<string>();
				UserProfile[] commonColleagues = CommonColleagues;
				foreach (UserProfile user in commonColleagues)
				{
					if (num2 >= 5)
					{
						break;
					}
					list.Add(GetPersonaJSON(user, "CommonColleague"));
					num2 = checked(num2 + 1);
				}
				string text2 = "\r\n                            var CommonColleagueSchema = {\r\n                                'Field': [\r\n                                    {\r\n                                    'Name': 'CommonColleague',\r\n                                    'FieldType': 'User',\r\n                                    'HasUserLink': '1',\r\n                                    'Type': 'User',\r\n                                    'PictureOnly': '1',\r\n                                    'PictureSize': 'Size_36px'\r\n                                    }\r\n                                ],\r\n                                'EffectivePresenceEnabled': '1',\r\n                                'UserDispUrl': '" + WCUtil.EcmaText(UserProfileGlobal.GetMySitePortalUrl(pageProfile, UserProfileGlobal.GetProfilePage(), layouts: false)) + "',\r\n                                'UserDispParam': '" + WCUtil.EcmaText("AccountName") + "'\r\n                            };\r\n                            var CommonColleagueData = [" + string.Join(",\n", list) + "];\r\n\r\n                            SP.SOD.executeFunc('portal.js', 'MySite_RenderInCommonManager', function () {\r\n                                MySiteProfile_RenderCommonColleagues(inCommonRenderCtx, 'CommonColleague', CommonColleagueSchema, CommonColleagueData, '" + text + "');});";
				SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "RenderCommonColleagues_" + ((Control)(object)this).ClientID, text2);
				if (CommonColleagues.Length > 5)
				{
					string strValue = (string)pageProfile["AccountName"].Value;
					string mySitePortalUrl = UserProfileGlobal.GetMySitePortalUrl(pageProfile, "MyPeople.aspx", layouts: false);
					mySitePortalUrl = UrlUtility.SafeAppendQueryStringParameter(mySitePortalUrl, "AccountName", strValue);
					mySitePortalUrl = UrlUtility.SafeAppendQueryStringParameter(mySitePortalUrl, "initialview", "incommon");
					output.Write("<div>");
					output.Write("<a class=\"ms-commandLink\" href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(HttpEncodingUtility.UrlPathEncode(mySitePortalUrl)) + "\">");
					output.WriteEncodedText(StringResourceManager.GetString((LocStringId)4492));
					output.Write("</a>");
					output.Write("</div>");
				}
			}
		}
		output.Write("</td></tr>");
		return true;
	}

	private static string GetPersonaJSON(UserProfile user, string fieldName)
	{
		string text = (string)user["PictureURL"].Value;
		if (!string.IsNullOrEmpty(text))
		{
			text = UserProfileGlobal.GetSmallThumbnailUrl(text);
		}
		string text2 = "{";
		text2 = text2 + "'" + fieldName + "': [";
		text2 += "{";
		text2 = text2 + "'AccountName': '" + WCUtil.EcmaText((string)user["AccountName"].Value) + "',";
		text2 = text2 + "'title': '" + WCUtil.EcmaText(user.DisplayName) + "',";
		text2 = text2 + "'email': '" + WCUtil.EcmaText((string)user["WorkEmail"].Value) + "',";
		text2 = text2 + "'picture': '" + WCUtil.EcmaText(text) + "',";
		text2 = text2 + "'sip': '" + WCUtil.EcmaText((string)user["SPS-SipAddress"].Value) + "',";
		text2 = text2 + "'jobTitle': '" + WCUtil.EcmaText((string)user["Title"].Value) + "',";
		text2 = text2 + "'department': '" + WCUtil.EcmaText((string)user["Department"].Value) + "',";
		text2 += "}";
		text2 += "]";
		return text2 + "}";
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		bool flag = false;
		bool flag2 = CommonManager != null;
		bool flag3 = CommonColleagues != null && CommonColleagues.Length > 0;
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "incommonBody");
		if (flag2 || flag3)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, "0");
			writer.AddAttribute("role", "region");
			writer.AddAttribute("aria-label", HttpEncodingUtility.HtmlAttributeEncode(((Part)(object)this).Title));
		}
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		string value = _ResultListID + "SRCHRES";
		writer.AddAttribute(HtmlTextWriterAttribute.Id, value);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-qrblinks");
		writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
		writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
		writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
		writer.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
		writer.RenderBeginTag(HtmlTextWriterTag.Table);
		checked
		{
			if (!(((Control)(object)this).Page is IPersonalPage { ProfilePropertyLoader: not null } personalPage) || personalPage.ProfilePropertyLoader.IsSelf)
			{
				RenderNoItems(writer);
			}
			else
			{
				bool flag4 = false;
				if (CompatibilityLevel >= 15 && (flag2 || flag3))
				{
					string text = "\r\n                            var inCommonRenderCtx = new ContextInfo();\r\n                            inCommonRenderCtx.Templates = {};\r\n                            inCommonRenderCtx.Templates['Fields'] = {};";
					SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "InCommonContextInfo", text);
				}
				if (RenderTitleInBody && (flag2 || flag3))
				{
					flag = true;
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-webpart-chrome-title");
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-webpart-titleText");
					writer.RenderBeginTag(HtmlTextWriterTag.H2);
					writer.Write(HttpUtility.HtmlEncode(((Part)(object)this).Title));
					writer.RenderEndTag();
					writer.RenderEndTag();
				}
				if (flag2)
				{
					flag4 = RenderCommonManager(writer);
				}
				if (flag2 && flag3)
				{
					writer.Write("<div class=\"ms-profile-inCommonSpacer\"></div>");
				}
				if (flag3)
				{
					flag4 = RenderCommonColleagues(writer);
				}
				if (CompatibilityLevel < 15)
				{
					bool flag5 = false;
					MemberGroup[] commonMemberships = personalPage.ProfilePropertyLoader.CommonMemberships;
					if (commonMemberships != null && commonMemberships.Length > 0)
					{
						int num = 0;
						bool flag6 = true;
						Hashtable hashtable = null;
						if (personalPage.ProfilePropertyLoader != null)
						{
							hashtable = personalPage.ProfilePropertyLoader.DisplayMemberships;
						}
						MemberGroup[] array = commonMemberships;
						foreach (MemberGroup memberGroup in array)
						{
							if (hashtable == null || hashtable[memberGroup.Id] == null)
							{
								flag4 = true;
								if (flag6)
								{
									RenderGroupRow(StringResourceManager.GetString((LocStringId)4488), writer);
									flag6 = false;
								}
								bool flag7 = num >= base.DisplayRows;
								if (RenderMembership(memberGroup, flag7, writer) && flag7)
								{
									flag5 = true;
								}
								num++;
							}
						}
						if (num > base.DisplayRows)
						{
							RenderShowMoreLink(3, num, writer);
						}
						if (flag5)
						{
							string text2 = "3" + _ID + "_Link";
							string text3 = string.Format(CultureInfo.CurrentCulture, "<script>setTimeout('AutoExpand(\"{0}\")', 0);</script>", new object[1] { text2 });
							SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "__AutoExpand__" + text2, text3);
						}
					}
					Dictionary<string, UserProfileValueCollection> dictionary = LoadProperties(personalPage.MyProfile);
					Dictionary<string, UserProfileValueCollection> dictionary2 = LoadProperties(personalPage.Profile);
					if (dictionary.Count != 0 && dictionary2.Count != 0)
					{
						int num2 = 0;
						foreach (KeyValuePair<string, UserProfileValueCollection> item in dictionary)
						{
							if (dictionary2.TryGetValue(item.Key, out var value2))
							{
								string commonValues = GetCommonValues(personalPage, item.Value, value2);
								if (!string.IsNullOrEmpty(commonValues))
								{
									flag4 = true;
									RenderProperty(item.Value.Property.DisplayName, commonValues, num2 >= base.DisplayRows, writer);
									num2++;
								}
							}
						}
						if (num2 > base.DisplayRows)
						{
							RenderShowMoreLink(4, num2, writer);
						}
					}
				}
				if (!flag4)
				{
					RenderNoItems(writer);
				}
			}
			writer.RenderEndTag();
			writer.RenderEndTag();
			if (flag)
			{
				writer.Write("<div class=\"ms-profileImmersive-inCommonSpacer\"></div>");
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		_ResultListID = "SharedContext";
		_ID = _ResultListID + "SRCHRES";
		((WebPart)this).OnInit(e);
		SPSite site = SPContext.Current.Site;
		if (site != null)
		{
			CompatibilityLevel = site.CompatibilityLevel;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (!(((Control)(object)this).Page is IPersonalPage personalPage))
		{
			if (DesignTimeHtmlProviderHelper.IsRenderingDesignTime)
			{
				_TextForNoResults = RetrieveSelfMessage();
			}
			else
			{
				_TextForNoResults = StringResourceManager.GetString((LocStringId)4499);
			}
			return;
		}
		if (personalPage != null && personalPage.IsProfileError)
		{
			((WebPart)(object)this).Hidden = true;
			_TextForNoResults = RetrieveSelfMessage();
		}
		else if (personalPage != null)
		{
			personalPage.ProfilePropertyLoader.MySiteHostCompatibilityVersion = CompatibilityLevel;
			CommonManager = personalPage.ProfilePropertyLoader.CommonManager;
			CommonColleagues = personalPage.ProfilePropertyLoader.CommonColleagues;
			if (CompatibilityLevel < 15)
			{
				if (SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "Highlight") != null)
				{
					ProfilePropertyLoader profilePropertyLoader = ProfilePropertyLoader.FindLoader(((Control)(object)this).Page);
					if (profilePropertyLoader != null && !profilePropertyLoader.IsError)
					{
						m_highlightedMemberships = profilePropertyLoader.HighlightedMemberships;
					}
				}
				if (personalPage.Profile.IsSelf)
				{
					_TextForNoResults = RetrieveSelfMessage();
				}
				else
				{
					_TextForNoResults = StringResourceManager.GetString((LocStringId)4494);
				}
			}
			else if ((((WebPart)(object)this).WebPartManager == null || (((WebPart)(object)this).WebPartManager.DisplayMode != WebPartManager.DesignDisplayMode && !((Control)(object)this).DesignMode && ((WebPart)(object)this).WebPartManager.DisplayMode != WebPartManager.EditDisplayMode)) && (personalPage.ProfilePropertyLoader.IsSelf || (CommonManager == null && CommonColleagues.Length <= 0)))
			{
				((WebPart)(object)this).Hidden = true;
			}
		}
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "portal.js", false);
		if (CompatibilityLevel < 15)
		{
			m_PeopleRenderer.Initialize(((Control)(object)this).Page);
		}
		else
		{
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "clienttemplates.js", false);
			WebPartTitleTranslator.TranslateTitle((WebPart)(object)this);
		}
		((WebPart)this).OnPreRender(e);
	}

	private static string GetCommonValues(IPersonalPage page, UserProfileValueCollection myValue, UserProfileValueCollection theirValue)
	{
		string outputSeparator = Property.GetOutputSeparator(myValue.Property.Separator);
		StringBuilder stringBuilder = null;
		if (myValue.Property.IsTaxonomic)
		{
			List<Guid?> taxonomyTermIds = myValue.GetTaxonomyTermIds();
			List<Guid?> taxonomyTermIds2 = theirValue.GetTaxonomyTermIds();
			List<Guid> list = new List<Guid>();
			foreach (Guid? item in taxonomyTermIds)
			{
				if (item.HasValue && item.HasValue && taxonomyTermIds2.Contains(item))
				{
					list.Add(item.Value);
				}
			}
			if (list.Count == 0)
			{
				return null;
			}
			TermSet termSet = myValue.ProfileSubtypeProperty.CoreProperty.TermSet;
			TermCollection termCollection = null;
			if (termSet != null)
			{
				termCollection = termSet.TermStore.GetTerms(list.ToArray());
			}
			else
			{
				UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(SPServiceContext.Current);
				TaxonomySession taxonomySession = proxy.GetTaxonomySession(SPServiceContext.Current);
				termCollection = taxonomySession.GetTerms(list.ToArray());
			}
			if (termCollection.Count == 0)
			{
				return null;
			}
			stringBuilder = new StringBuilder();
			foreach (Term item2 in termCollection)
			{
				if (stringBuilder.Length != 0)
				{
					stringBuilder.Append(outputSeparator);
				}
				stringBuilder.Append(item2.Name);
			}
			return stringBuilder.ToString();
		}
		string[] stringRepresentations = GetStringRepresentations(page.MyProfile, myValue);
		string[] stringRepresentations2 = GetStringRepresentations(page.Profile, theirValue);
		Array.Sort(stringRepresentations, StringComparer.CurrentCultureIgnoreCase);
		Array.Sort(stringRepresentations2, StringComparer.CurrentCultureIgnoreCase);
		int num = 0;
		int num2 = 0;
		object[] array = new object[1];
		checked
		{
			while (num != stringRepresentations.Length && num2 != stringRepresentations2.Length)
			{
				int num3 = string.Compare(stringRepresentations[num], stringRepresentations2[num2], StringComparison.OrdinalIgnoreCase);
				if (num3 < 0)
				{
					num++;
					continue;
				}
				if (num3 > 0)
				{
					num2++;
					continue;
				}
				if (string.IsNullOrEmpty(stringRepresentations[num]))
				{
					num++;
					num2++;
					continue;
				}
				if (stringBuilder == null)
				{
					stringBuilder = new StringBuilder();
				}
				else if (stringBuilder.Length != 0)
				{
					stringBuilder.Append(outputSeparator);
				}
				array[0] = stringRepresentations[num];
				stringBuilder.Append(ProfilePropertyLoader.ApplyFormattingEx(page.MyProfile.ProfileManager, page.ProfilePropertyLoader.HighlightedProfileProperties, new Property(myValue.ProfileSubtypeProperty), array, ignoreFormat: false, allowLinkToSearch: true));
				num++;
				num2++;
			}
			return stringBuilder?.ToString();
		}
	}

	private static string[] GetStringRepresentations(UserProfile profile, UserProfileValueCollection vc)
	{
		return ProfilePropertyLoader.GetValueCollectionStringRepresentation(vc);
	}

	private Dictionary<string, UserProfileValueCollection> LoadProperties(UserProfile profile)
	{
		Dictionary<string, UserProfileValueCollection> dictionary = new Dictionary<string, UserProfileValueCollection>();
		Privacy effectivePrivacy = MySitePublicWebPartPage.GetEffectivePrivacy(((Control)(object)this).Page);
		foreach (ProfileSubtypeProperty property in profile.Properties)
		{
			if (property.TypeProperty.IsVisibleOnViewer && profile[property.Name].PrivacyCheck(effectivePrivacy))
			{
				UserProfileValueCollection userProfileValueCollection = profile[property.Name];
				if (userProfileValueCollection.Count != 0)
				{
					dictionary[property.Name] = userProfileValueCollection;
				}
			}
		}
		return dictionary;
	}

	private static string RetrieveSelfMessage()
	{
		string text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(StringResourceManager.GetString((LocStringId)4495));
		string text2 = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(StringResourceManager.GetString((LocStringId)4496));
		string text3 = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(StringResourceManager.GetString((LocStringId)4497));
		string text4 = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(StringResourceManager.GetString((LocStringId)4498));
		return string.Format(CultureInfo.CurrentCulture, "{0}<ul style='margin-top:4px;margin-bottom:2px;'><li>{1}</li><li>{2}</li><li>{3}</li></ul>", text, text2, text3, text4);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string GetDesignTimeHtml()
	{
		return "<div class='incommonBody'>\r\n\t\t\t\t\t<table class='ms-qrblinks' border='0' cellpadding='2' cellspacing='2' width='100%'>\r\n\t\t\t\t\t\t<tr>\r\n\t\t\t\t\t\t\t<td colspan='1' style='padding:5px 5px 5px 5px;'><span class='ms-descriptiontext'>" + RetrieveSelfMessage() + "</span></td>\r\n\t\t\t\t\t\t</tr>\r\n\t\t\t\t\t</table>\r\n\t\t\t\t</div>";
	}
}
