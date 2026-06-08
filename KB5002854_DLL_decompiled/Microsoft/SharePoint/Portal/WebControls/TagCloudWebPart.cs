using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.SocialData;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[CLSCompliant(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:sharepoint:TagCloudWebPart")]
public class TagCloudWebPart : TagCloudBaseWebPart
{
	private const int DefaultMaxTerms = 50;

	private TagCloudUserScope m_userScope;

	private TagCloudDateRange m_dateRange;

	private int m_nMaxTerms;

	private bool m_fAsync;

	private SocialTerm[] m_rgTerms;

	private Uri m_AllTagsUrl;

	private bool m_AllTagsUrlInitialized;

	[DefaultValue(TagCloudUserScope.CurrentUser)]
	[Personalizable(PersonalizationScope.Shared)]
	public TagCloudUserScope UserScope
	{
		get
		{
			return m_userScope;
		}
		set
		{
			m_userScope = value;
		}
	}

	[DefaultValue(TagCloudDateRange.OneMonth)]
	[Personalizable(PersonalizationScope.Shared)]
	public TagCloudDateRange DateRange
	{
		get
		{
			return m_dateRange;
		}
		set
		{
			m_dateRange = value;
		}
	}

	[DefaultValue(50)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("TagCloudWebPart_Property_MaxItems_Text", "TagCloudWebPart_ToolPart_Group", "TagCloudWebPart_Property_MaxItems_Description")]
	[WebBrowsable(true)]
	public int MaxTerms
	{
		get
		{
			return m_nMaxTerms;
		}
		set
		{
			m_nMaxTerms = ((value >= 0) ? value : 0);
		}
	}

	[DefaultValue(true)]
	[WebBrowsable(false)]
	public bool IsAsync
	{
		get
		{
			return m_fAsync;
		}
		set
		{
			m_fAsync = value;
		}
	}

	internal SocialTerm[] Terms
	{
		get
		{
			return m_rgTerms;
		}
		set
		{
			m_rgTerms = value;
		}
	}

	internal string TagCloudBodyID => "tagCloudBody" + ((Control)(object)this).ClientID;

	internal string TagCloudViewAllTagID => "tagCloudViewAllTag" + ((Control)(object)this).ClientID;

	internal string TagCloudViewAllLinkTagID => "tagCloudViewAllLink" + ((Control)(object)this).ClientID;

	private Uri AllTagsUrl
	{
		get
		{
			if (!m_AllTagsUrlInitialized)
			{
				m_AllTagsUrl = SocialDataGlobal.GetThoughtsUrl(HttpContext.Current);
				m_AllTagsUrlInitialized = true;
			}
			return m_AllTagsUrl;
		}
	}

	private bool IsDeprecateTagsAndNotesUIFlightingOn
	{
		get
		{
			if (SPContext.Current != null)
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DeprecateTagsAndNotesUI);
			}
			return false;
		}
	}

	public TagCloudWebPart()
	{
		UserScope = TagCloudUserScope.CurrentUser;
		DateRange = TagCloudDateRange.OneMonth;
		MaxTerms = 50;
		IsAsync = true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		checked
		{
			try
			{
				CssRegistration.Register("Themable/portal.css");
				CssRegistration.Register("Themable/SocialData.css");
				if (!Is15UpAndOnProfilePage())
				{
					if (!IsAsync)
					{
						EnsureDataAvailable();
					}
					RegisterJavascript();
				}
				else if (AllTagsUrl == null)
				{
					((WebPart)(object)this).Hidden = true;
				}
				else
				{
					if (!string.IsNullOrEmpty(((Part)(object)this).Title))
					{
						string localizedString = SPUtility.GetLocalizedString("$Resources:spscore,TagCloudWebPart_Title;", "spscore", (uint)CultureInfo.CurrentUICulture.LCID);
						if (string.CompareOrdinal(((Part)(object)this).Title, "$Resources:spscore,TagCloudWebPart_Title;") == 0 || string.CompareOrdinal(((Part)(object)this).Title, localizedString) == 0)
						{
							((Part)(object)this).Title = SPUtility.GetLocalizedString("$Resources:spscore,TagCloudWebPart_Title15;", "spscore", (uint)CultureInfo.CurrentUICulture.LCID);
							((Part)(object)this).Description = SPUtility.GetLocalizedString("$Resources:spscore,TagCloudWebPart_Description15;", "spscore", (uint)CultureInfo.CurrentUICulture.LCID);
						}
						else if (((Part)(object)this).Title.StartsWith("$Resources:", StringComparison.Ordinal))
						{
							((Part)(object)this).Title = SPUtility.GetLocalizedString(((Part)(object)this).Title, (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
						}
					}
					if (!string.IsNullOrEmpty(((Part)(object)this).Description) && ((Part)(object)this).Description.StartsWith("$Resources:", StringComparison.Ordinal))
					{
						((Part)(object)this).Description = SPUtility.GetLocalizedString(((Part)(object)this).Description, (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2002936679u, ULSCat.msoulscat_MOSS_SocialData, ULSTraceLevel.High, "TagCloudWebPart: Error on prerender: {0}.", ex);
				if (((WebPart)(object)this).IsStandalone)
				{
					((Control)(object)this).Visible = false;
				}
			}
			base.OnPreRender(e);
		}
	}

	internal void SortTerms()
	{
		if (Terms != null && Terms.Length > 0)
		{
			Array.Sort(Terms, SocialTerm.CompareByTermAscending);
		}
	}

	internal virtual void EnsureDataAvailable()
	{
		SocialTagManager socialTagManager = new SocialTagManager(SPServiceContext.Current);
		switch (UserScope)
		{
		case TagCloudUserScope.CurrentUser:
			Terms = socialTagManager.GetTerms(MaxTerms);
			break;
		case TagCloudUserScope.Everyone:
			Terms = socialTagManager.GetAllTerms(MaxTerms);
			break;
		case TagCloudUserScope.UnderUrlEveryone:
			Terms = socialTagManager.GetAllTerms(GetPageUri(((Control)(object)this).Context), MaxTerms);
			break;
		}
		SortTerms();
	}

	protected internal virtual void RegisterJavascript()
	{
		if (IsAsync)
		{
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SocialData.js", false);
			ScriptManager.GetCurrent(((Control)(object)this).Page)?.Services.Add(new ServiceReference("~/_vti_bin/SocialDataService.asmx"));
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "__CallbackHandler__" + ((Control)(object)this).ClientID, GenerateScriptForWebServiceHandler());
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "__Callback__" + ((Control)(object)this).ClientID, GenerateScriptToInvokeCallback());
		}
	}

	private static Uri GetPageUri(HttpContext context)
	{
		string text = null;
		Uri uri = SocialItemUrlNormalizer.GetPageUri(context);
		if (uri != null)
		{
			text = uri.AbsoluteUri;
		}
		int length;
		if (SPContext.Current != null && !string.IsNullOrEmpty(text) && 0 < (length = uri.AbsoluteUri.LastIndexOf("/forms/", StringComparison.OrdinalIgnoreCase)))
		{
			SPList val = null;
			try
			{
				val = SPContext.Current.Web.GetList(uri.AbsoluteUri);
			}
			catch (SPException)
			{
			}
			catch (FileNotFoundException)
			{
			}
			if (val != null)
			{
				uri = new Uri(text.Substring(0, length));
			}
		}
		return uri;
	}

	private string GenerateScriptForWebServiceHandler()
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
		GetWebPartHtml(htmlTextWriter);
		htmlTextWriter.Close();
		string text = stringWriter.ToString();
		string text2 = null;
		Uri tagProfileUrl = SocialDataGlobal.GetTagProfileUrl(SPServiceContext.Current);
		if (tagProfileUrl != null)
		{
			text2 = SPHttpUtility.NoEncode(((Control)(object)this).ResolveClientUrl(tagProfileUrl.AbsoluteUri + "?" + SPHttpUtility.UrlKeyValueEncode(SocialTagUtility.TermIDQueryString) + "="));
		}
		string text3 = SPHttpUtility.HtmlEncode(StringResourceManager.GetString("SocialTag_QuickTag_ILikeIt"));
		DebugStringBuilder debugStringBuilder = new DebugStringBuilder(2048);
		debugStringBuilder.AppendLine("");
		debugStringBuilder.AppendLine("function TagCloudItemsCallbackOnSuccess_" + ((Control)(object)this).ClientID + "(socialTermDetailArray)");
		debugStringBuilder.AppendLine("{");
		debugStringBuilder.AppendLine("    var msgNoItems    = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "';");
		debugStringBuilder.AppendLine("    var linkBase      = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text2) + "';");
		debugStringBuilder.AppendLine("    var placeholderID = '" + TagCloudBodyID + "';");
		debugStringBuilder.AppendLine("    var clientID      = '" + ((Control)(object)this).ClientID + "';");
		debugStringBuilder.AppendLine("    var showCount     = " + (base.ShowCount ? "true" : "false") + ";");
		debugStringBuilder.AppendLine("    var quickTags     = ['" + text3 + "'];");
		debugStringBuilder.AppendLine("    TagCloudItemsRender(socialTermDetailArray, msgNoItems, linkBase, placeholderID, clientID, showCount, quickTags);");
		debugStringBuilder.AppendLine("}");
		debugStringBuilder.AppendLine("function TagCloudItemsCallbackOnFailure_" + ((Control)(object)this).ClientID + "()");
		debugStringBuilder.AppendLine("{");
		debugStringBuilder.AppendLine("    var placeholderID = '" + TagCloudBodyID + "';");
		debugStringBuilder.AppendLine("    var errorMessage  = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7584))) + "';");
		debugStringBuilder.AppendLine("    TagCloudErrorRender(placeholderID, errorMessage);");
		debugStringBuilder.AppendLine("}");
		debugStringBuilder.AppendLine("");
		return debugStringBuilder.ToString();
	}

	private string GenerateScriptToInvokeCallback()
	{
		string empty = string.Empty;
		empty = UserScope switch
		{
			TagCloudUserScope.CurrentUser => "GetTagTermsOfUser", 
			TagCloudUserScope.Everyone => "GetAllTagTerms", 
			TagCloudUserScope.UnderUrlEveryone => "GetAllTagTermsForUrlFolder", 
			_ => string.Empty, 
		};
		string text = "StartCallback_" + ((Control)(object)this).ClientID;
		string text2 = "Microsoft.Office.Server.SocialData.SocialDataService." + empty;
		string text3 = SPHttpUtility.EcmaScriptStringLiteralEncode(MaxTerms.ToString(CultureInfo.InvariantCulture));
		string text4 = "TagCloudItemsCallbackOnSuccess_" + ((Control)(object)this).ClientID;
		string text5 = "TagCloudItemsCallbackOnFailure_" + ((Control)(object)this).ClientID;
		SocialScriptSafeFunctionRunnerRegister.RegisterSafeFunctionRunner(((Control)(object)this).Page);
		string value = SocialScriptSafeFunctionRunnerRegister.BuildClientFunctionScript(text, "SocialData.js", "TagCloudItemRank");
		DebugStringBuilder debugStringBuilder = new DebugStringBuilder(1024);
		debugStringBuilder.AppendLine("function " + text + "()");
		debugStringBuilder.AppendLine("{");
		if (string.IsNullOrEmpty(empty))
		{
			debugStringBuilder.AppendLine("    TagCloudItemsCallbackOnFailure_" + ((Control)(object)this).ClientID + "();");
		}
		else if (UserScope == TagCloudUserScope.UnderUrlEveryone)
		{
			string text6 = SPHttpUtility.EcmaScriptStringLiteralEncode(GetPageUri(((Control)(object)this).Context).AbsoluteUri);
			debugStringBuilder.AppendLine("    " + text2 + "('" + text6 + "', ");
			debugStringBuilder.AppendLine("        " + text3 + ", ");
			debugStringBuilder.AppendLine("        " + text4 + ", ");
			debugStringBuilder.AppendLine("        " + text5 + ");");
		}
		else if (UserScope == TagCloudUserScope.CurrentUser)
		{
			UserProfile userProfileNotPersonalPage = PersonalSpaceGlobal2.GetUserProfileNotPersonalPage(((Control)(object)this).Page);
			string text7 = "";
			if (userProfileNotPersonalPage != null && userProfileNotPersonalPage.ProfileType == ProfileType.User)
			{
				text7 = SPHttpUtility.EcmaScriptStringLiteralEncode(userProfileNotPersonalPage["AccountName"].Value.ToString());
			}
			debugStringBuilder.AppendLine("    " + text2 + "('" + text7 + "', ");
			debugStringBuilder.AppendLine("        " + text3 + ", ");
			debugStringBuilder.AppendLine("        " + text4 + ", ");
			debugStringBuilder.AppendLine("        " + text5 + ");");
		}
		else
		{
			debugStringBuilder.AppendLine("    " + text2 + "(" + text3 + ", ");
			debugStringBuilder.AppendLine("        " + text4 + ", ");
			debugStringBuilder.AppendLine("        " + text5 + ");");
		}
		debugStringBuilder.AppendLine("}");
		debugStringBuilder.AppendLine(value);
		debugStringBuilder.AppendLine("");
		return debugStringBuilder.ToString();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ToolPart[] GetToolParts()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		return (ToolPart[])(object)new ToolPart[3]
		{
			new TagCloudWebPartToolPart(),
			(ToolPart)new CustomPropertyToolPart(),
			(ToolPart)new WebPartToolPart()
		};
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		if (IsDeprecateTagsAndNotesUIFlightingOn)
		{
			ULS.SendTraceTag(6354141u, ULSCat.msoulscat_MOSS_SocialData, ULSTraceLevel.Medium, "Deprecating the Tags and Notes UI is ON.");
			((Part)(object)this).ChromeType = PartChromeType.None;
		}
	}

	internal virtual string CreateLinkUrl(SocialTerm term)
	{
		Uri tagProfileUrl = SocialDataGlobal.GetTagProfileUrl(SPServiceContext.Current);
		if (null == tagProfileUrl)
		{
			return null;
		}
		return SPHttpUtility.NoEncode(((Control)(object)this).ResolveClientUrl(tagProfileUrl.AbsoluteUri + "?" + SPHttpUtility.UrlKeyValueEncode(SocialTagUtility.TermIDQueryString, term.Term.Id.ToString())));
	}

	protected virtual TagCloudItem GetTagCloudItemFromSocialTerm(SocialTerm term)
	{
		return new TagCloudItem(term.Term.Name, term.Count, CreateLinkUrl(term));
	}

	protected virtual TagCloudItem[] GetTagCloudItemsFromSocialTerms(SocialTerm[] terms)
	{
		List<TagCloudItem> list = new List<TagCloudItem>();
		if (terms == null)
		{
			return list.ToArray();
		}
		foreach (SocialTerm term in terms)
		{
			list.Add(GetTagCloudItemFromSocialTerm(term));
		}
		return list.ToArray();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter htw)
	{
		if (IsDeprecateTagsAndNotesUIFlightingOn)
		{
			return;
		}
		if (!Is15UpAndOnProfilePage())
		{
			htw.Write("<div id=\"" + TagCloudBodyID + "\">");
			if (IsAsync)
			{
				htw.Write("<center><img src=\"" + ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "hig_progcircle_loading24.gif") + "\" alt=\"" + StringResourceManager.GetString((LocStringId)6000) + "\" style=\"border-width:0px;margin-top:5px;\" /></center>");
			}
			else
			{
				GetWebPartHtml(htw);
			}
			htw.Write("</div>");
		}
		else if (!((WebPart)(object)this).Hidden)
		{
			UserProfile userProfileNotPersonalPage = PersonalSpaceGlobal2.GetUserProfileNotPersonalPage(((Control)(object)this).Page);
			if (userProfileNotPersonalPage != null && userProfileNotPersonalPage.ProfileType == ProfileType.User)
			{
				string s = StringResourceManager.GetString((LocStringId)7091);
				string text = AllTagsUrl.AbsoluteUri + "?" + SPHttpUtility.UrlKeyValueEncode("AccountName", userProfileNotPersonalPage["AccountName"].ToString());
				htw.Write("<div id=\"" + TagCloudViewAllTagID + "\">");
				htw.Write("<a id=\"" + TagCloudViewAllLinkTagID + "\" class=\"ms-commandLink\" href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(text) + "\">" + HttpUtility.HtmlEncode(s) + "</a>");
				htw.Write("</div>");
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}

	private void GetWebPartHtml(HtmlTextWriter htw)
	{
		if (Terms == null || Terms.Length == 0)
		{
			if (!Is15UpAndOnProfilePage())
			{
				htw.Write("<div id=\"tagCloudEmpty" + ((Control)(object)this).ClientID + "\">");
				htw.Write("<span style=\"height:20px;width:20px;position:relative;display:inline-block;overflow:hidden;\"><img src=\"/_layouts/15/images/mossfgimg.png?rev=43\" alt=\"\" style=\"left:-0px !important;top:-280px !important;position:absolute;\"  /></span>");
				htw.Write("&nbsp;<span style=\"font-size:150%\">");
				htw.Write(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7583)));
				htw.Write("</span><br/><br/>");
				htw.Write(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7585)));
				htw.Write("<br/><br/>");
				htw.Write(SocialUIHelper.GetBookmarkletLink());
				htw.Write("</div>");
			}
		}
		else
		{
			GetHtml(htw, GetTagCloudItemsFromSocialTerms(Terms));
		}
	}

	private static bool Is15UpAndOnProfilePage()
	{
		string text = HttpUtility.UrlDecode(SPAlternateUrl.ContextUri.AbsolutePath);
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			return text.IndexOf("Person.aspx", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return false;
	}
}
