using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Social;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class AskMeAboutWebPart : WebPartLoc, IDesignTimeHtmlProvider
{
	private const int numDefaultDisplayCount = 15;

	private const int maxNumberOfCharacters = 650;

	private static readonly Guid AskMeAboutWebPartHangFixKillSwitch = new Guid("429AF724-E403-40BC-974D-F0C1F92F9FA4");

	private UserProfileValueCollection m_propertyCollection;

	private UserProfile m_OwnerProfile;

	private bool m_fShowEmptyText;

	private string strEllipsis = StringResourceManager.GetString((LocStringId)6619);

	private ProfilePropertyValue m_aboutMeValue;

	private EditProfileButton m_editButton;

	private FollowOrStopFollowingButton m_followButton;

	private ProfileDetailsViewer m_profileDetailsViewer;

	private int m_CompatibilityLevel = 14;

	private int m_maxCharactersInPropertyName = 20;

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

	[DefaultValue(20)]
	[Resources("AskMeAbout_MaxCharsInSkill_Text", "Webpart__Custome_Property_Text", "AskMeAbout_MaxCharsInSkill_Text")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public int MaxCharactersInPropertyName
	{
		get
		{
			return m_maxCharactersInPropertyName;
		}
		set
		{
			m_maxCharactersInPropertyName = ((value > strEllipsis.Length) ? value : checked(strEllipsis.Length + 1));
		}
	}

	public bool ShowAllKeywords
	{
		get
		{
			if (!((Control)(object)this).DesignMode)
			{
				string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ShowAllKeywords");
				if (!string.IsNullOrEmpty(value) && value.Equals("1", StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			return false;
		}
	}

	internal bool ShowTitle { get; set; }

	internal bool ShowAboutMeOnly { get; set; }

	private UserProfile OwnerProfile
	{
		get
		{
			if (m_OwnerProfile == null)
			{
				if (((Control)(object)this).Page is IPersonalPage)
				{
					m_OwnerProfile = (((Control)(object)this).Page as IPersonalPage).Profile;
				}
				else
				{
					ProfilePropertyLoader profilePropertyLoader = ProfilePropertyLoader.FindLoader(((Control)(object)this).Page);
					if (profilePropertyLoader != null)
					{
						m_OwnerProfile = profilePropertyLoader.ProfileLoaded;
					}
					else
					{
						m_OwnerProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
					}
				}
			}
			return m_OwnerProfile;
		}
	}

	public override ToolPart[] GetToolParts()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		return (ToolPart[])(object)new ToolPart[2]
		{
			(ToolPart)new CustomPropertyToolPart(),
			(ToolPart)new WebPartToolPart()
		};
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
		if (OwnerProfile != null)
		{
			m_propertyCollection = OwnerProfile["SPS-Responsibility"];
			((WebPart)this).RenderWebPart(htmlTextWriter);
			htmlTextWriter.Close();
		}
		return stringWriter.ToString();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}

	protected override void CreateChildControls()
	{
		if (CompatibilityLevel >= 15)
		{
			m_aboutMeValue = new ProfilePropertyValue();
			m_aboutMeValue.PropertyName = "AboutMe";
			m_aboutMeValue.PrefixBrIfNotEmpty = false;
			((Control)(object)this).Controls.Add(m_aboutMeValue);
			m_editButton = new EditProfileButton();
			m_editButton.ID = "ddlEditProfile";
			m_editButton.Page = ((Control)(object)this).Page;
			((Control)(object)this).Controls.Add(m_editButton);
			m_followButton = new FollowOrStopFollowingButton();
			m_followButton.ID = "TBBAddtoColleagues";
			m_followButton.CssClass = "ms-my-addcolleague";
			m_followButton.Page = ((Control)(object)this).Page;
			((Control)(object)this).Controls.Add(m_followButton);
			m_profileDetailsViewer = new ProfileDetailsViewer();
			m_profileDetailsViewer.ID = "ProfileDetailsViewer";
			m_profileDetailsViewer.Collapsible = true;
			m_profileDetailsViewer.Collapsed = true;
			m_profileDetailsViewer.UseMoreInformationStringForExpandButton = true;
			((Control)(object)this).Controls.Add(m_profileDetailsViewer);
		}
		base.CreateChildControls();
	}

	protected override void OnInit(object sender, EventArgs e)
	{
		SPSite site = SPContext.Current.Site;
		if (site != null)
		{
			CompatibilityLevel = site.CompatibilityLevel;
		}
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "portal.js", false);
		CssRegistration.Register("Themable/portal.css");
		base.OnInit(sender, e);
	}

	protected override void OnPreRender(object sender, EventArgs e)
	{
		if (OwnerProfile == null)
		{
			((WebPart)(object)this).Hidden = true;
		}
		else
		{
			m_propertyCollection = OwnerProfile["SPS-Responsibility"];
			Privacy effectivePrivacy = MySitePublicWebPartPage.GetEffectivePrivacy(((Control)(object)this).Page);
			if (!OwnerProfile["SPS-Responsibility"].PrivacyCheck(effectivePrivacy) || m_propertyCollection == null || m_propertyCollection.Count == 0)
			{
				m_fShowEmptyText = true;
			}
			if (m_propertyCollection.ProfileSubtypeProperty.CoreProperty.IsTaxonomic)
			{
				ProfilePropertyLoader.FindLoader(((Control)(object)this).Page)?.AddTaxonomyTermsToFetch(m_propertyCollection);
			}
		}
		if (CompatibilityLevel >= 15 && !ShowTitle)
		{
			((Part)(object)this).ChromeType = PartChromeType.None;
			WebPartTitleTranslator.TranslateTitle((WebPart)(object)this);
		}
		((WebPart)this).OnPreRender(e);
	}

	private void RenderValues(HtmlTextWriter writer, int startIndex, int endIndex)
	{
		int num = startIndex;
		checked
		{
			if (CompatibilityLevel < 15)
			{
				string text = null;
				if (OwnerProfile["WorkEmail"].Value != null)
				{
					text = OwnerProfile["WorkEmail"].Value.ToString();
				}
				string[] array = null;
				if (m_propertyCollection.ProfileSubtypeProperty.CoreProperty.IsTaxonomic)
				{
					ProfilePropertyLoader profilePropertyLoader = ProfilePropertyLoader.FindLoader(((Control)(object)this).Page);
					if (profilePropertyLoader != null)
					{
						array = profilePropertyLoader.GetTaxonomyTermValues(m_propertyCollection);
					}
				}
				if (array == null)
				{
					array = ProfilePropertyLoader.GetValueCollectionStringRepresentation(m_propertyCollection);
				}
				if (array == null)
				{
					return;
				}
				if (array.Length - 1 < num)
				{
					num = array.Length - 1;
				}
				while (num >= endIndex)
				{
					string text2 = array[num];
					if (!string.IsNullOrEmpty(text2))
					{
						string format = StringResourceManager.GetString((LocStringId)7694);
						format = string.Format(CultureInfo.CurrentCulture, format, new object[1] { text2 });
						writer.Write("<span>");
						writer.Write("<img src=\"/_layouts/IMAGES/hBulletLN.gif\" />");
						writer.Write("<a style=\"padding-left:5px;\" href=\"javascript:SP.SOD.executeFunc('portal.js', 'NavigateToNoteboard', function () {NavigateToNoteboard('" + SPHttpUtility.EcmaScriptStringLiteralEncode(format) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(HttpEncodingUtility.UrlPathEncode(format)) + "', " + ((text != null) ? ("'" + SPHttpUtility.EcmaScriptStringLiteralEncode(HttpEncodingUtility.UrlPathEncode(text)) + "'") : "null") + ");})\" title=\"" + SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(text2) + "\">");
						if (text2.Length > MaxCharactersInPropertyName)
						{
							string text3 = text2.Substring(0, MaxCharactersInPropertyName - strEllipsis.Length) + strEllipsis;
							writer.Write(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(text3));
						}
						else
						{
							writer.Write(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(text2));
						}
						writer.Write("</a>");
						writer.Write("</span>");
						num--;
					}
				}
				return;
			}
			string atMentionUrl = GetAtMentionUrl();
			Term[] array2 = null;
			if (m_propertyCollection.ProfileSubtypeProperty.CoreProperty.IsTaxonomic)
			{
				ProfilePropertyLoader profilePropertyLoader2 = ProfilePropertyLoader.FindLoader(((Control)(object)this).Page);
				if (profilePropertyLoader2 != null)
				{
					array2 = profilePropertyLoader2.GetTaxonomyTerms(m_propertyCollection);
				}
			}
			if (array2 == null)
			{
				return;
			}
			if (!SPKillSwitch.IsActivated(AskMeAboutWebPartHangFixKillSwitch, "8/15/2017", "Remove infinite loop"))
			{
				if (array2.Length <= num)
				{
					num = array2.Length - 1;
				}
				while (num >= endIndex)
				{
					Term term = null;
					string empty = string.Empty;
					term = array2[num];
					if (term != null)
					{
						empty = term.Name;
						if (!string.IsNullOrEmpty(empty))
						{
							writer.Write("<span class=\"ms-textSmall\">");
							writer.Write("<span class=\"ms-askMeAbout-bulletImage\"></span>");
							writer.Write(GetValueLink(term, atMentionUrl, num, fTrimName: true));
							writer.Write("</span>");
						}
					}
					num--;
				}
				return;
			}
			while (num >= endIndex)
			{
				Term term2 = null;
				string value = string.Empty;
				if (array2.Length >= num)
				{
					term2 = array2[num];
					value = term2.Name;
				}
				if (term2 != null && !string.IsNullOrEmpty(value))
				{
					writer.Write("<span class=\"ms-textSmall\">");
					writer.Write("<span class=\"ms-askMeAbout-bulletImage\"></span>");
					writer.Write(GetValueLink(term2, atMentionUrl, num, fTrimName: true));
					writer.Write("</span>");
					num--;
				}
			}
		}
	}

	private string GetHeadingText(int valueCount, Term[] taxonomyTerms)
	{
		string atMentionUrl = GetAtMentionUrl();
		string text = "<a href=\"" + atMentionUrl + "\" class=\"ms-link\" id=\"atMentionLink_" + ((Control)(object)this).ClientID + "\">" + StringResourceManager.GetString((LocStringId)7693) + "</a>";
		if (valueCount <= 5)
		{
			string empty = string.Empty;
			if (valueCount == 1 && taxonomyTerms.Length >= 1)
			{
				empty = StringResourceManager.GetString((LocStringId)(YammerSwitch.IsEnabled ? 7687 : 7681));
				empty = string.Format(CultureInfo.CurrentCulture, empty, new object[2]
				{
					text,
					GetValueLink(taxonomyTerms[0], atMentionUrl, 0)
				});
			}
			else if (valueCount == 2 && taxonomyTerms.Length >= 2)
			{
				empty = StringResourceManager.GetString((LocStringId)(YammerSwitch.IsEnabled ? 7688 : 7682));
				empty = string.Format(CultureInfo.CurrentCulture, empty, new object[3]
				{
					text,
					GetValueLink(taxonomyTerms[0], atMentionUrl, 0),
					GetValueLink(taxonomyTerms[1], atMentionUrl, 1)
				});
			}
			else if (valueCount == 3 && taxonomyTerms.Length >= 3)
			{
				empty = StringResourceManager.GetString((LocStringId)(YammerSwitch.IsEnabled ? 7689 : 7683));
				empty = string.Format(CultureInfo.CurrentCulture, empty, text, GetValueLink(taxonomyTerms[0], atMentionUrl, 0), GetValueLink(taxonomyTerms[1], atMentionUrl, 1), GetValueLink(taxonomyTerms[2], atMentionUrl, 2));
			}
			else if (valueCount == 4 && taxonomyTerms.Length >= 4)
			{
				empty = StringResourceManager.GetString((LocStringId)(YammerSwitch.IsEnabled ? 7689 : 7684));
				empty = string.Format(CultureInfo.CurrentCulture, empty, text, GetValueLink(taxonomyTerms[0], atMentionUrl, 0), GetValueLink(taxonomyTerms[1], atMentionUrl, 1), GetValueLink(taxonomyTerms[2], atMentionUrl, 2), GetValueLink(taxonomyTerms[3], atMentionUrl, 3));
			}
			else if (valueCount == 5 && taxonomyTerms.Length >= 5)
			{
				empty = StringResourceManager.GetString((LocStringId)(YammerSwitch.IsEnabled ? 7691 : 7685));
				empty = string.Format(CultureInfo.CurrentCulture, empty, text, GetValueLink(taxonomyTerms[0], atMentionUrl, 0), GetValueLink(taxonomyTerms[1], atMentionUrl, 1), GetValueLink(taxonomyTerms[2], atMentionUrl, 2), GetValueLink(taxonomyTerms[3], atMentionUrl, 3), GetValueLink(taxonomyTerms[4], atMentionUrl, 4));
			}
			else
			{
				if (YammerSwitch.IsEnabled)
				{
					return string.Empty;
				}
				empty = StringResourceManager.GetString((LocStringId)7680);
				empty = string.Format(CultureInfo.CurrentCulture, empty, new object[1] { text });
			}
			return "<div class=\"ms-askMeAbout-valuesFiveOrLess\">" + empty + "</div>";
		}
		string format = StringResourceManager.GetString((LocStringId)(YammerSwitch.IsEnabled ? 7692 : 7686));
		format = string.Format(CultureInfo.CurrentCulture, format, new object[1] { text });
		return "<div class=\"ms-askMeAbout-valuesMoreThanFive\">" + format + "</div>";
	}

	private string GetAtMentionUrl()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(SPServiceContext.Current);
		Guid rawPartitionID = UserProfileApplicationProxy.GetRawPartitionID(SPServiceContext.Current);
		string mySitePortalUrl = proxy.GetMySitePortalUrl(ServerApplication.CurrentUrlZone, rawPartitionID);
		string text = UrlUtility.EnsureTrailingSlash(mySitePortalUrl) + "default.aspx";
		text = text + "?" + SPHttpUtility.UrlKeyValueEncode("MentionPerson", OwnerProfile.AccountName);
		return text + "&" + SPHttpUtility.UrlKeyValueEncode("MentionPersonName", OwnerProfile.DisplayName);
	}

	private string GetValueLink(Term term, string atMentionUrl, int valueIndex, bool fTrimName = false)
	{
		string text = null;
		if (OwnerProfile["WorkEmail"].Value != null)
		{
			text = OwnerProfile["WorkEmail"].Value.ToString();
		}
		string text2 = "aboutMeLink_" + ((Control)(object)this).ClientID + "_" + valueIndex.ToString(CultureInfo.InvariantCulture);
		string text3 = term.Id.ToString("D");
		string name = term.Name;
		string text4 = name;
		if (fTrimName && name.Length > MaxCharactersInPropertyName)
		{
			text4 = name.Substring(0, checked(MaxCharactersInPropertyName - strEllipsis.Length)) + strEllipsis;
		}
		text4 = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(text4);
		IPersonalPage personalPage = ((Control)(object)this).Page as IPersonalPage;
		SPSite val = null;
		try
		{
			if (personalPage == null)
			{
				UserProfile userProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
				val = userProfile.PersonalSite;
			}
			else
			{
				val = personalPage.PersonalSite;
			}
			if (val != null && !YammerSwitch.IsEnabled)
			{
				string text5 = atMentionUrl + "&" + SPHttpUtility.UrlKeyValueEncode("TagID", text3) + "&" + SPHttpUtility.UrlKeyValueEncode("TagText", name);
				return "<a href=\"" + text5 + "\" id=\"" + text2 + "\">" + text4 + "</a>";
			}
			if (text != null)
			{
				string format = StringResourceManager.GetString((LocStringId)7694);
				format = string.Format(CultureInfo.CurrentCulture, format, new object[1] { name });
				return "<a href=\"mailto:" + text + "?subject=" + format + "\" id=\"" + text2 + "\">" + text4 + "</a>";
			}
			return "<span id=\"" + text2 + "\">" + text4 + "</span>";
		}
		finally
		{
			if (personalPage == null)
			{
				val.Close();
			}
		}
	}

	private static string GetEditProfileText(LocStringId stringId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		string format = StringResourceManager.GetString(stringId);
		string editProfileUrl = UserProfileGlobal.GetEditProfileUrl(SPServiceContext.Current);
		editProfileUrl = UrlUtility.SafeAppendQueryStringParameter(editProfileUrl, "keywords", "1");
		return string.Format(CultureInfo.CurrentCulture, format, new object[1] { SPHttpUtility.HtmlUrlAttributeEncode(HttpEncodingUtility.UrlPathEncode(editProfileUrl)) });
	}

	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		if (CompatibilityLevel < 15)
		{
			if (m_fShowEmptyText)
			{
				string empty = string.Empty;
				if (OwnerProfile.IsSelf)
				{
					empty = GetEditProfileText((LocStringId)8084);
				}
				else
				{
					empty = StringResourceManager.GetString((LocStringId)8083);
					empty = string.Format(CultureInfo.CurrentCulture, empty, new object[1] { SPHttpUtility.HtmlEncode((string)OwnerProfile["PreferredName"].Value) });
				}
				writer.Write("<div style=\"padding: 5px 0px\">" + empty + "</div>");
				return;
			}
		}
		else
		{
			writer.Write("<div class=\"ms-profile-aboutMe\" id=\"" + ((Control)(object)this).ClientID + "_AboutMe\" tabindex=\"0\" role=\"region\" aria-label=\"" + HttpUtility.HtmlAttributeEncode(((Part)(object)this).Title) + "\">");
			if (!ShowAboutMeOnly)
			{
				writer.WriteLine("<div class=\"ms-profile-editAndFollowLinks ms-soften\">");
				m_editButton.RenderControl(writer);
				m_followButton.RenderControl(writer);
				writer.WriteLine("</div>");
			}
			string text = OwnerProfile["AboutMe"].Value as string;
			if (ShowAboutMeOnly)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-profileImmersive-aboutMe");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				RenderAboutMeSection(writer, text);
				writer.AddAttribute(HtmlTextWriterAttribute.Id, m_profileDetailsViewer.ID + ((Control)(object)this).ClientID);
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				m_profileDetailsViewer.RenderControl(writer);
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
			else
			{
				if (OwnerProfile.IsSelf && m_fShowEmptyText && string.IsNullOrWhiteSpace(text))
				{
					writer.Write("<div id=\"emptyAboutMe_" + ((Control)(object)this).ClientID + "\" class=\"ms-askMeAbout-aboutMe\">" + GetEditProfileText((LocStringId)8086) + "</div></div>");
					return;
				}
				if (!string.IsNullOrWhiteSpace(text))
				{
					writer.Write("<div id=\"ProfileViewer_ValueAboutMe\" class=\"ms-askMeAbout-aboutMe\">");
					m_aboutMeValue.RenderControl(writer);
					writer.Write("</div>");
				}
			}
			writer.Write("</div>");
		}
		if (ShowAboutMeOnly)
		{
			return;
		}
		int num = ((m_propertyCollection.Count > 15) ? 15 : m_propertyCollection.Count);
		checked
		{
			int startIndex = m_propertyCollection.Count - 1;
			int num2 = m_propertyCollection.Count - num;
			if (CompatibilityLevel < 15)
			{
				string format = StringResourceManager.GetString((LocStringId)7679);
				format = string.Format(CultureInfo.CurrentCulture, format, new object[1] { OwnerProfile["PreferredName"].Value.ToString() });
				writer.Write("<div class=\"ms-askmeabout-header\">");
				writer.Write(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(format));
				writer.Write("</div>");
				writer.Write("<div class=\"ms-askmeabout\">");
				RenderValues(writer, startIndex, num2);
				writer.Write("</div>");
			}
			else if (m_propertyCollection.ProfileSubtypeProperty.CoreProperty.IsTaxonomic)
			{
				ProfilePropertyLoader profilePropertyLoader = ProfilePropertyLoader.FindLoader(((Control)(object)this).Page);
				if (profilePropertyLoader != null)
				{
					Term[] taxonomyTerms = profilePropertyLoader.GetTaxonomyTerms(m_propertyCollection);
					writer.Write(GetHeadingText(num, taxonomyTerms));
					if (num > 5 && num <= 15)
					{
						writer.Write("<div class=\"ms-askmeabout\">");
						RenderValues(writer, startIndex, num2);
						writer.Write("</div>");
					}
				}
			}
			if (num < m_propertyCollection.Count)
			{
				string attributeToEncode = "HiddenKeywordDiv_" + ((Control)(object)this).ClientID;
				writer.Write("<div id=\"");
				writer.Write(HttpEncodingUtility.HtmlAttributeEncode(attributeToEncode));
				writer.Write("\" class=\"ms-askmeabout\"");
				if (CompatibilityLevel < 15)
				{
					writer.Write(" style=\"display:none\">");
				}
				else
				{
					writer.Write(" style=\"height:0px; overflow:hidden\">");
				}
				startIndex = num2 - 1;
				RenderValues(writer, startIndex, 0);
				writer.Write("</div>");
				string text2 = HttpEncodingUtility.HtmlAttributeEncode("ShowLink_" + ((Control)(object)this).ClientID);
				string text3 = HttpEncodingUtility.HtmlAttributeEncode("HideLink_" + ((Control)(object)this).ClientID);
				if (CompatibilityLevel < 15)
				{
					string text4 = StringResourceManager.GetString((LocStringId)7675);
					string text5 = StringResourceManager.GetString((LocStringId)7676);
					writer.Write("<div class=\"ms-wpendline ms-askmeabout-footer\"></div>");
					writer.Write("<div class=\"ms-askmeabout-footer\">");
					writer.Write("<a style=\"padding-left:5px;\" id=\"" + text2 + "\" href=\"javascript:SP.SOD.executeFunc('portal.js', 'ShowHideKeywords', function () {ShowHideKeywords('" + HttpEncodingUtility.HtmlAttributeEncode(((Control)(object)this).ClientID) + "', true);})\">");
					writer.Write("<img alt=\"\" id=\"" + text2 + "_img\" src=\"/_layouts/images/dlmax.gif\"/>");
					writer.Write(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(text4));
					writer.Write("</a>");
					writer.Write("<a style=\"padding-left:5px;display:none;\" id=\"" + text3 + "\" href=\"javascript:SP.SOD.executeFunc('portal.js', 'ShowHideKeywords', function () {ShowHideKeywords('" + HttpEncodingUtility.HtmlAttributeEncode(((Control)(object)this).ClientID) + "', false);})\">");
					writer.Write("<img style=\"display:none;\" alt=\"\" id=\"" + text3 + "_img\" src=\"/_layouts/images/dlmin.gif\"/>");
					writer.Write(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(text5));
					writer.Write("</a>");
					writer.Write("</div>");
					if (ShowAllKeywords)
					{
						string text6 = "ShowHideKeywords('" + HttpEncodingUtility.HtmlAttributeEncode(((Control)(object)this).ClientID) + "', true);";
						SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "ShowAllKeywords" + ((Control)(object)this).ClientID, text6);
					}
				}
				else
				{
					string text7 = StringResourceManager.GetString((LocStringId)7677);
					string text8 = StringResourceManager.GetString((LocStringId)7678);
					writer.Write("<div class=\"ms-askMeAbout-valuesFooter\">");
					writer.Write("<a class=\"ms-commandLink\" id=\"" + text2 + "\" href=\"javascript:SP.SOD.executeFunc('portal.js', 'ShowHideAskMeAboutKeywords', function() {ShowHideAskMeAboutKeywords('" + HttpEncodingUtility.HtmlAttributeEncode(((Control)(object)this).ClientID) + "', true);})\">");
					writer.Write(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(text7));
					writer.Write("</a>");
					writer.Write("<a class=\"ms-commandLink\" style=\"display:none;\" id=\"" + text3 + "\" href=\"javascript:SP.SOD.executeFunc('portal.js', 'ShowHideAskMeAboutKeywords', function () {ShowHideAskMeAboutKeywords('" + HttpEncodingUtility.HtmlAttributeEncode(((Control)(object)this).ClientID) + "', false);})\">");
					writer.Write(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(text8));
					writer.Write("</a>");
					writer.Write("</div>");
					if (ShowAllKeywords)
					{
						string text9 = "ShowHideAskMeAboutKeywords('" + HttpEncodingUtility.HtmlAttributeEncode(((Control)(object)this).ClientID) + "', true)";
						SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "ShowHideAskMeAboutKeywords" + ((Control)(object)this).ClientID, text9);
					}
				}
			}
			if (CompatibilityLevel < 15)
			{
				writer.Write("</div>");
			}
		}
	}

	private void RenderAboutMeSection(HtmlTextWriter writer, string strAboutMe)
	{
		checked
		{
			if (string.IsNullOrWhiteSpace(strAboutMe))
			{
				string text = (m_OwnerProfile.IsSelf ? "SPImmersiveProfileEmptyAboutMeSelfWriteClick" : "SPImmersiveProfileEmptyAboutMePokeLinkClick");
				string attributeToEncode = string.Format(CultureInfo.InvariantCulture, "if (typeof(document.currentEmptyAboutMeAskLinkClickInstance) == 'undefined')\r\n{{\r\n    document.currentEmptyAboutMeAskLinkClickInstance = 0;\r\n}}\r\nLogRUMExtendedAction('{0}', document.currentEmptyAboutMeAskLinkClickInstance++, null, (new Date()).getTime(), null);\r\n", new object[1] { text });
				string text2 = string.Format(CultureInfo.InvariantCulture, " onclick=\"{0}\" ", new object[1] { HttpEncodingUtility.HtmlAttributeEncode(attributeToEncode) });
				if (m_OwnerProfile.IsSelf)
				{
					string text3 = string.Format(CultureInfo.CurrentCulture, SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:spscore,AboutMe_EmptyText_SelfProfile;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID)), new object[2]
					{
						string.Format(CultureInfo.InvariantCulture, "<a class='ms-italic ms-heroCommandLink' href='{0}' {1}>", new object[2]
						{
							UserProfileGlobal.GetEditProfileUrl(SPServiceContext.Current),
							text2
						}),
						"</a>"
					});
					writer.Write("<div id=\"emptyAboutMe_" + ((Control)(object)this).ClientID + "\" class=\"ms-askMeAbout-aboutMe\">" + text3 + "</div>");
					return;
				}
				string text4 = m_OwnerProfile["WorkEmail"].Value as string;
				SPUser currentUser = SPContext.Current.Web.CurrentUser;
				bool flag = !string.IsNullOrWhiteSpace(text4) && currentUser != null;
				string text5 = null;
				if (flag)
				{
					string text6 = string.Format(CultureInfo.CurrentCulture, SPUtility.GetLocalizedString("$Resources:spscore,AboutMe_Email_Body;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), new object[3]
					{
						m_OwnerProfile.DisplayName,
						((SPPrincipal)currentUser).Name,
						MySiteUserControlHelpers.GetPersonalPageUrl(m_OwnerProfile)
					});
					text6 = text6.Replace("<br/>", "%0D%0A");
					text6 = text6.Replace("?", "%3F");
					text5 = string.Format(CultureInfo.InvariantCulture, "<a class='ms-italic ms-heroCommandLink' href=\"mailto:{0}&subject={1}&body={2}\" {3}>", HttpEncodingUtility.HtmlAttributeEncode(text4), HttpEncodingUtility.HtmlAttributeEncode(SPUtility.GetLocalizedString("$Resources:spscore,AboutMe_Email_Subject;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID)), HttpEncodingUtility.HtmlAttributeEncode(text6), text2);
				}
				string text7 = string.Format(CultureInfo.CurrentCulture, SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:spscore,AboutMe_EmptyText_OtherProfile;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID)), new object[3]
				{
					SPHttpUtility.HtmlEncode(m_OwnerProfile.DisplayName),
					flag ? text5 : string.Empty,
					flag ? "</a>" : string.Empty
				});
				writer.Write("<div id=\"emptyAboutMe_" + ((Control)(object)this).ClientID + "\" class=\"ms-askMeAbout-aboutMe\">" + text7 + "</div>");
				return;
			}
			writer.Write("<div id=\"ProfileViewer_ValueAboutMe\" class=\"ms-askMeAbout-aboutMe\">");
			string text8 = ((Control)(object)this).ClientID + "_aboutMe";
			string text9 = text8 + "_showMore";
			string text10 = text8 + "_showLess";
			writer.AddAttribute(HtmlConstants.Id, text8);
			writer.RenderBeginTag(HtmlConstants.Span);
			string text11 = SPHttpUtility.ConvertSimpleHtmlToText(strAboutMe, -1);
			if (text11.Length > 650)
			{
				string text12 = text11.Substring(0, 650);
				writer.Write(SPHttpUtility.HtmlEncode(text12));
				writer.RenderEndTag();
				string value = "this.style.display = 'none';\r\n                                                var showLessElement = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text10) + "');\r\n                                                showLessElement.style.display = '';\r\n                                                var aboutMeElement = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text8) + "');\r\n                                                aboutMeElement.innerHTML = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(text11) + "\";";
				string value2 = "this.style.display = 'none';\r\n                                                var showMoreElement = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text9) + "');\r\n                                                showMoreElement.style.display = '';\r\n                                                var aboutMeElement = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text8) + "');\r\n                                                aboutMeElement.innerHTML = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(text12) + "\";";
				writer.AddAttribute(HtmlConstants.Id, text9);
				writer.AddAttribute(HtmlConstants.OnClick, value);
				writer.AddAttribute(HtmlConstants.HRef, "#");
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-aboutMe-expandCollapseButtons ms-heroCommandLink");
				writer.RenderBeginTag(HtmlConstants.A);
				writer.Write(SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:spscore,AboutMe_ExpandButton_Text;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID)));
				writer.RenderEndTag();
				writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
				writer.AddAttribute(HtmlConstants.Id, text10);
				writer.AddAttribute(HtmlConstants.OnClick, value2);
				writer.AddAttribute(HtmlConstants.HRef, "#");
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-aboutMe-expandCollapseButtons ms-heroCommandLink");
				writer.RenderBeginTag(HtmlConstants.A);
				writer.Write(SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:spscore,AboutMe_CollapseButton_Text;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID)));
				writer.RenderEndTag();
			}
			else
			{
				writer.Write(SPHttpUtility.HtmlEncode(text11));
				writer.RenderEndTag();
			}
			writer.Write("</div>");
		}
	}
}
