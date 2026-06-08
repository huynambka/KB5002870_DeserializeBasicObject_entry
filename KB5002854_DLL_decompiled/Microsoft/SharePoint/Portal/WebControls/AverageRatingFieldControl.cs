using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class AverageRatingFieldControl : BaseFieldControl
{
	private PortalWebSiteMapNode rootWebSiteMapNode;

	private SPListItem cachedItem;

	private string m_UrlForScript;

	private string m_TitleForScript;

	private string ratingsControlDivId;

	private string Ratings_ImageStripUrl => GetRootWebProperty("Ratings_ImageStripUrl");

	private string Ratings_ImageStripRtlUrl => GetRootWebProperty("Ratings_ImageStripRtlUrl");

	private string Ratings_NewRatingIconUrl => GetRootWebProperty("Ratings_NewRatingIconUrl");

	private string Ratings_EmptyIconUrl => GetRootWebProperty("Ratings_EmptyIconUrl");

	private string Ratings_FeatureActivated => GetRootWebProperty("Ratings_FeatureActivated");

	private static string Ratings_PopupWaitMessage => "<img src=\\'/_layouts/images/loading16.gif\\'> " + HttpContext.GetGlobalResourceObject("sps", "Ratings_PopupWaitMessage", Thread.CurrentThread.CurrentUICulture);

	private static string Ratings_PopupSubmitMessage => HttpContext.GetGlobalResourceObject("sps", "Ratings_PopupSubmitMessage", Thread.CurrentThread.CurrentUICulture) as string;

	private static string Ratings_PopupAverageRatingLabel => HttpContext.GetGlobalResourceObject("sps", "Ratings_PopupAverageRatingLabel", Thread.CurrentThread.CurrentUICulture) as string;

	private static string Ratings_PopupRatingCountLabel => HttpContext.GetGlobalResourceObject("sps", "Ratings_PopupRatingCountLabel", Thread.CurrentThread.CurrentUICulture) as string;

	private static string Ratings_PopupUserRatingLabel => HttpContext.GetGlobalResourceObject("sps", "Ratings_PopupUserRatingLabel", Thread.CurrentThread.CurrentUICulture) as string;

	private static string Ratings_PopupDataNotAvailableMessage => HttpContext.GetGlobalResourceObject("sps", "Ratings_PopupDataNotAvailableMessage", Thread.CurrentThread.CurrentUICulture) as string;

	private static string Ratings_PopupDataNotRatedMessage => (string)HttpContext.GetGlobalResourceObject("sps", "Ratings_PopupDataNotRatedMessage", Thread.CurrentThread.CurrentUICulture);

	private static string Ratings_ClickToRateMessage => HttpContext.GetGlobalResourceObject("sps", "Ratings_ClickToRateMessage", Thread.CurrentThread.CurrentUICulture) as string;

	private static string Ratings_RatingNotSupported => HttpContext.GetGlobalResourceObject("sps", "Ratings_RatingNotSupported", Thread.CurrentThread.CurrentUICulture) as string;

	private static string Ratings_CurrentAverageUnrated => HttpContext.GetGlobalResourceObject("sps", "Ratings_CurrentAverageUnrated", Thread.CurrentThread.CurrentUICulture) as string;

	private static string Ratings_CurrentAverageRating0_5Stars => HttpContext.GetGlobalResourceObject("sps", "Ratings_CurrentAverageRating0_5Stars", Thread.CurrentThread.CurrentUICulture) as string;

	private static string Ratings_CurrentAverageRating1_0Stars => HttpContext.GetGlobalResourceObject("sps", "Ratings_CurrentAverageRating1_0Stars", Thread.CurrentThread.CurrentUICulture) as string;

	private static string Ratings_CurrentAverageRating1_5Stars => HttpContext.GetGlobalResourceObject("sps", "Ratings_CurrentAverageRating1_5Stars", Thread.CurrentThread.CurrentUICulture) as string;

	private static string Ratings_CurrentAverageRating2_0Stars => HttpContext.GetGlobalResourceObject("sps", "Ratings_CurrentAverageRating2_0Stars", Thread.CurrentThread.CurrentUICulture) as string;

	private static string Ratings_CurrentAverageRating2_5Stars => HttpContext.GetGlobalResourceObject("sps", "Ratings_CurrentAverageRating2_5Stars", Thread.CurrentThread.CurrentUICulture) as string;

	private static string Ratings_CurrentAverageRating3_0Stars => HttpContext.GetGlobalResourceObject("sps", "Ratings_CurrentAverageRating3_0Stars", Thread.CurrentThread.CurrentUICulture) as string;

	private static string Ratings_CurrentAverageRating3_5Stars => HttpContext.GetGlobalResourceObject("sps", "Ratings_CurrentAverageRating3_5Stars", Thread.CurrentThread.CurrentUICulture) as string;

	private static string Ratings_CurrentAverageRating4_0Stars => HttpContext.GetGlobalResourceObject("sps", "Ratings_CurrentAverageRating4_0Stars", Thread.CurrentThread.CurrentUICulture) as string;

	private static string Ratings_CurrentAverageRating4_5Stars => HttpContext.GetGlobalResourceObject("sps", "Ratings_CurrentAverageRating4_5Stars", Thread.CurrentThread.CurrentUICulture) as string;

	private static string Ratings_CurrentAverageRating5_0Stars => HttpContext.GetGlobalResourceObject("sps", "Ratings_CurrentAverageRating5_0Stars", Thread.CurrentThread.CurrentUICulture) as string;

	private static string Ratings_SubmitNewRatingOpenerMessage => HttpContext.GetGlobalResourceObject("sps", "Ratings_SubmitNewRatingOpenerMessage", Thread.CurrentThread.CurrentUICulture) as string;

	private static string Ratings_Rate1StarMessage => HttpContext.GetGlobalResourceObject("sps", "Ratings_Rate1StarMessage", Thread.CurrentThread.CurrentUICulture) as string;

	private static string Ratings_Rate2StarMessage => HttpContext.GetGlobalResourceObject("sps", "Ratings_Rate2StarMessage", Thread.CurrentThread.CurrentUICulture) as string;

	private static string Ratings_Rate3StarMessage => HttpContext.GetGlobalResourceObject("sps", "Ratings_Rate3StarMessage", Thread.CurrentThread.CurrentUICulture) as string;

	private static string Ratings_Rate4StarMessage => HttpContext.GetGlobalResourceObject("sps", "Ratings_Rate4StarMessage", Thread.CurrentThread.CurrentUICulture) as string;

	private static string Ratings_Rate5StarMessage => HttpContext.GetGlobalResourceObject("sps", "Ratings_Rate5StarMessage", Thread.CurrentThread.CurrentUICulture) as string;

	private static string Ratings_SubmitInstruction => HttpContext.GetGlobalResourceObject("sps", "Ratings_SubmitInstruction", Thread.CurrentThread.CurrentUICulture) as string;

	private static string Ratings_IncreaseRatingInstruction => HttpContext.GetGlobalResourceObject("sps", "Ratings_IncreaseRatingInstruction", Thread.CurrentThread.CurrentUICulture) as string;

	private static string Ratings_DecreaseRatingInstruction => HttpContext.GetGlobalResourceObject("sps", "Ratings_DecreaseRatingInstruction", Thread.CurrentThread.CurrentUICulture) as string;

	private static string Ratings_EscapeInstruction => HttpContext.GetGlobalResourceObject("sps", "Ratings_EscapeInstruction", Thread.CurrentThread.CurrentUICulture) as string;

	private bool RenderScript
	{
		get
		{
			if (((TemplateBasedControl)this).Web.UIVersion >= 15)
			{
				return SPContext.Current.Site.Features[RatingsFeatureConstants.RatingsFieldGuid_FeatureId] != null;
			}
			string ratings_FeatureActivated = Ratings_FeatureActivated;
			if (!string.IsNullOrEmpty(ratings_FeatureActivated))
			{
				return Convert.ToBoolean(ratings_FeatureActivated, CultureInfo.InvariantCulture);
			}
			return false;
		}
	}

	public override object Value
	{
		get
		{
			((Control)(object)this).EnsureChildControls();
			return ((BaseFieldControl)this).ItemFieldValue;
		}
		set
		{
			((Control)(object)this).EnsureChildControls();
			((BaseFieldControl)this).ItemFieldValue = value;
		}
	}

	private string UrlForScript
	{
		get
		{
			if (string.IsNullOrEmpty(m_UrlForScript) && ((FormComponent)this).ItemContext != null)
			{
				string listItemServerRelativeUrl = ((FormComponent)this).ItemContext.ListItemServerRelativeUrl;
				if (!string.IsNullOrEmpty(listItemServerRelativeUrl))
				{
					if (listItemServerRelativeUrl.EndsWith(".000", StringComparison.OrdinalIgnoreCase))
					{
						SPWeb web = SPContext.Current.Web;
						string text = "/_layouts/";
						string text2 = ((FormComponent)this).ListId.ToString("B").ToUpper(CultureInfo.InvariantCulture);
						string text3 = web.Url + text + "listform.aspx?PageType=";
						string text4 = text3 + "4&ListId=" + text2;
						text4 = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(text4, true));
						listItemServerRelativeUrl = text4 + "&amp;ID=" + ((FormComponent)this).ItemId;
					}
					else
					{
						listItemServerRelativeUrl = SPContext.Current.Web.Site.MakeFullUrl(listItemServerRelativeUrl);
					}
					m_UrlForScript = SPHttpUtility.EcmaScriptStringLiteralEncode(listItemServerRelativeUrl);
				}
			}
			return m_UrlForScript;
		}
	}

	private string TitleForScript
	{
		get
		{
			if (string.IsNullOrEmpty(m_TitleForScript))
			{
				SPItem item = ((FormComponent)this).Item;
				SPListItem val = (SPListItem)(object)((item is SPListItem) ? item : null);
				if (val != null)
				{
					m_TitleForScript = SPHttpUtility.EcmaScriptStringLiteralEncode(val.DisplayName);
				}
			}
			return m_TitleForScript;
		}
	}

	private string RatingsControlDivId
	{
		get
		{
			if (string.IsNullOrEmpty(ratingsControlDivId))
			{
				ratingsControlDivId = "RatingsCtrl_" + ((Control)(object)this).ClientID;
			}
			return ratingsControlDivId;
		}
	}

	internal static bool IsUserAuthenticated
	{
		get
		{
			if (SPContext.Current.Web.CurrentUser == null)
			{
				return false;
			}
			return true;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		((BaseFieldControl)this).OnLoad(e);
		foreach (NGenKeyValuePair<string, string> ratingImage in RatingsFeatureConstants.ratingImages)
		{
			Control control = ((Control)(object)this).Page.LoadControl(typeof(ThemedForegroundImage), new object[0]);
			ThemedForegroundImage val = (ThemedForegroundImage)(object)((control is ThemedForegroundImage) ? control : null);
			((Control)(object)val).ClientIDMode = ClientIDMode.Static;
			((Control)(object)val).ID = ratingImage.Key + ".png";
			val.ThemeKey = ratingImage.Key;
			((Image)(object)val).ImageUrl = ratingImage.Value;
			((Control)(object)this).Controls.Add((Control)(object)val);
		}
		cachedItem = (SPListItem)((SPContext.Current.Item is SPListItem) ? ((object)/*isinst with value type is only supported in some contexts*/) : ((object)((FormComponent)this).ListItem));
		if (RenderScript)
		{
			if (((TemplateBasedControl)this).Web.UIVersion >= 15)
			{
				ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.UI.Ratings.js", false);
				ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "reputation.js", false);
				CssRegistration.Register("Themable/communities.css");
			}
			else
			{
				ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "Ratings.js", false, true);
				SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "RatingsInitialization_" + ((Control)(object)this).ClientID, BuildJavascript());
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RenderControl(HtmlTextWriter output)
	{
		if (((Control)(object)this).Controls != null && ((Control)(object)this).Controls.Count == RatingsFeatureConstants.ratingImages.Count)
		{
			output.WriteLine("<div style=\"display:none;\">");
			foreach (Control control in ((Control)(object)this).Controls)
			{
				((control is ThemedForegroundImage) ? control : null)?.RenderControl(output);
			}
			output.WriteLine("</div>");
		}
		if (((TemplateBasedControl)this).Web.UIVersion >= 15)
		{
			InternalRender_15(output);
		}
		else
		{
			InternalRender(output);
		}
	}

	private void InternalRender(HtmlTextWriter output)
	{
		if (output != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			object itemFieldValue = ((BaseFieldControl)this).ItemFieldValue;
			double num = ((itemFieldValue != null && itemFieldValue.GetType() == typeof(double)) ? ((double)itemFieldValue) : 0.0);
			if (num >= 0.0)
			{
				stringBuilder.Append(BuildHtml(num));
			}
			else
			{
				stringBuilder.Append("<span id='" + RatingsControlDivId + "'>" + Ratings_RatingNotSupported + "</span>");
			}
			output.Write(stringBuilder.ToString());
		}
	}

	private void InternalRender_15(HtmlTextWriter output)
	{
		if (output != null && cachedItem != null)
		{
			bool flag = cachedItem.ParentList.Fields.Contains(RatingsFeatureConstants.RatingsFieldGuid_AverageRating);
			bool flag2 = cachedItem.ParentList.Fields.Contains(RatingsFeatureConstants.RatingsFieldGuid_RatingCount);
			double num = -1.0;
			double num2 = -1.0;
			string ratings = string.Empty;
			SPFieldUserValueCollection ratedBy = null;
			if (flag && flag2)
			{
				object itemFieldValue = ((BaseFieldControl)this).ItemFieldValue;
				object obj = (flag2 ? cachedItem[RatingsFeatureConstants.RatingsFieldGuid_RatingCount] : null);
				object obj2 = (((SPItem)cachedItem).Fields.Contains(RatingsFeatureConstants.RatingsFieldGuid_Ratings) ? cachedItem[RatingsFeatureConstants.RatingsFieldGuid_Ratings] : null);
				object obj3 = (((SPItem)cachedItem).Fields.Contains(RatingsFeatureConstants.RatingsFieldGuid_RatedBy) ? cachedItem[RatingsFeatureConstants.RatingsFieldGuid_RatedBy] : null);
				num = ((itemFieldValue != null && itemFieldValue.GetType() == typeof(double)) ? ((double)itemFieldValue) : 0.0);
				num2 = ((obj != null && obj.GetType() == typeof(double)) ? ((double)obj) : 0.0);
				ratings = ((obj2 != null && obj2.GetType() == typeof(string)) ? ((string)obj2) : string.Empty);
				ratedBy = (SPFieldUserValueCollection)((obj3 != null && obj3.GetType() == typeof(SPFieldUserValueCollection)) ? ((obj3 is SPFieldUserValueCollection) ? obj3 : null) : null);
			}
			if (num >= 0.0 && num2 >= 0.0)
			{
				output.Write($"<span id=\"{RatingsControlDivId}\"></span>");
				output.Write($"<script type=\"text/javascript\">{BuildHtml_15(num, checked((int)num2), ratings, ratedBy)}</script>");
			}
			else
			{
				output.Write($"<span id='{RatingsControlDivId}'>{Ratings_RatingNotSupported}</span>");
			}
		}
	}

	private string GetRootWebProperty(string propertyName)
	{
		bool flag = false;
		string result = string.Empty;
		if (string.IsNullOrEmpty(propertyName))
		{
			throw new ArgumentNullException("propertyName");
		}
		if (rootWebSiteMapNode == null)
		{
			PortalSiteMapProvider webSiteMapProvider = PortalSiteMapProvider.WebSiteMapProvider;
			if (webSiteMapProvider != null)
			{
				ref PortalWebSiteMapNode reference = ref rootWebSiteMapNode;
				PortalSiteMapNode tryGetRootNode = webSiteMapProvider.TryGetRootNode;
				reference = (PortalWebSiteMapNode)(object)((tryGetRootNode is PortalWebSiteMapNode) ? tryGetRootNode : null);
			}
		}
		object obj = default(object);
		if (rootWebSiteMapNode != null && rootWebSiteMapNode.TryGetProperty((object)propertyName.ToLower(CultureInfo.InvariantCulture), ref obj))
		{
			result = Convert.ToString(obj, CultureInfo.InvariantCulture);
		}
		else
		{
			SPPropertyBag properties = SPContext.Current.Site.RootWeb.Properties;
			if (((StringDictionary)(object)properties).ContainsKey(propertyName))
			{
				result = ((StringDictionary)(object)properties)[propertyName];
			}
			else
			{
				flag = true;
			}
		}
		if (flag)
		{
			result = GetRootWebPropertyFallback(propertyName);
		}
		return result;
	}

	private static string GetRootWebPropertyFallback(string propertyName)
	{
		ULS.SendTraceTag(1718843449u, ULSCat.msoulscat_MOSS_SocialData, ULSTraceLevel.Medium, "AverageRatingFieldControl: Unable to access to the custom property {0} of the web {1}; using default values for ratings properties", propertyName, SPContext.Current.Site.RootWeb.Url);
		return propertyName switch
		{
			"Ratings_ImageStripUrl" => "/_layouts/Images/Ratings.png", 
			"Ratings_ImageStripRtlUrl" => "/_layouts/Images/Ratingsrtl.png", 
			"Ratings_NewRatingIconUrl" => "/_layouts/Images/RatingsNew.png", 
			"Ratings_EmptyIconUrl" => "/_layouts/Images/RatingsEmpty.png", 
			"Ratings_FeatureActivated" => "false", 
			_ => string.Empty, 
		};
	}

	private static string GetClassNameForRating(double rating)
	{
		if (rating < 0.25)
		{
			return "ms-rating_0";
		}
		if (rating < 0.75)
		{
			return "ms-rating_0_5";
		}
		if (rating < 1.25)
		{
			return "ms-rating_1";
		}
		if (rating < 1.75)
		{
			return "ms-rating_1_5";
		}
		if (rating < 2.25)
		{
			return "ms-rating_2";
		}
		if (rating < 2.75)
		{
			return "ms-rating_2_5";
		}
		if (rating < 3.25)
		{
			return "ms-rating_3";
		}
		if (rating < 3.75)
		{
			return "ms-rating_3_5";
		}
		if (rating < 4.25)
		{
			return "ms-rating_4";
		}
		if (rating < 4.75)
		{
			return "ms-rating_4_5";
		}
		return "ms-rating_5";
	}

	private static string GetAltMessageForClassName(string className)
	{
		return className switch
		{
			"ms-rating_0" => Ratings_CurrentAverageUnrated, 
			"ms-rating_0_5" => Ratings_CurrentAverageRating0_5Stars, 
			"ms-rating_1" => Ratings_CurrentAverageRating1_0Stars, 
			"ms-rating_1_5" => Ratings_CurrentAverageRating1_5Stars, 
			"ms-rating_2" => Ratings_CurrentAverageRating2_0Stars, 
			"ms-rating_2_5" => Ratings_CurrentAverageRating2_5Stars, 
			"ms-rating_3" => Ratings_CurrentAverageRating3_0Stars, 
			"ms-rating_3_5" => Ratings_CurrentAverageRating3_5Stars, 
			"ms-rating_4" => Ratings_CurrentAverageRating4_0Stars, 
			"ms-rating_4_5" => Ratings_CurrentAverageRating4_5Stars, 
			"ms-rating_5" => Ratings_CurrentAverageRating5_0Stars, 
			_ => string.Empty, 
		};
	}

	private string BuildHtml(double ratingValue)
	{
		string classNameForRating = GetClassNameForRating(ratingValue);
		string text = GetAltMessageForClassName(classNameForRating);
		if (RenderScript)
		{
			text = text + " " + Ratings_SubmitNewRatingOpenerMessage;
		}
		StringBuilder stringBuilder = new StringBuilder(1500);
		stringBuilder.Append("<span id='");
		stringBuilder.Append(RatingsControlDivId);
		stringBuilder.Append("'><a class='ms-currentRating' href='javascript:;'>");
		stringBuilder.Append("<img class='");
		stringBuilder.Append(classNameForRating);
		stringBuilder.Append("' src='");
		if (!Thread.CurrentThread.CurrentUICulture.TextInfo.IsRightToLeft)
		{
			stringBuilder.Append(Ratings_ImageStripUrl);
		}
		else
		{
			stringBuilder.Append(Ratings_ImageStripRtlUrl);
		}
		stringBuilder.Append("' alt='");
		stringBuilder.Append(text);
		stringBuilder.Append("'/></a>");
		if (RenderScript)
		{
			stringBuilder.Append("<span class='ms-submitRating'>");
			stringBuilder.Append("<img tabindex='0' class='ms-rate1star' alt='");
			stringBuilder.Append(Ratings_Rate1StarMessage);
			stringBuilder.Append(" ");
			stringBuilder.Append(Ratings_SubmitInstruction);
			stringBuilder.Append(" ");
			stringBuilder.Append(Ratings_IncreaseRatingInstruction);
			stringBuilder.Append(" ");
			stringBuilder.Append(Ratings_EscapeInstruction);
			stringBuilder.Append("'/><img tabindex='0' class='ms-rate2stars' alt='");
			stringBuilder.Append(Ratings_Rate2StarMessage);
			stringBuilder.Append(" ");
			stringBuilder.Append(Ratings_SubmitInstruction);
			stringBuilder.Append(" ");
			stringBuilder.Append(Ratings_IncreaseRatingInstruction);
			stringBuilder.Append(" ");
			stringBuilder.Append(Ratings_DecreaseRatingInstruction);
			stringBuilder.Append(" ");
			stringBuilder.Append(Ratings_EscapeInstruction);
			stringBuilder.Append("'/><img tabindex='0' class='ms-rate3stars' alt='");
			stringBuilder.Append(Ratings_Rate3StarMessage);
			stringBuilder.Append(" ");
			stringBuilder.Append(Ratings_SubmitInstruction);
			stringBuilder.Append(" ");
			stringBuilder.Append(Ratings_IncreaseRatingInstruction);
			stringBuilder.Append(" ");
			stringBuilder.Append(Ratings_DecreaseRatingInstruction);
			stringBuilder.Append(" ");
			stringBuilder.Append(Ratings_EscapeInstruction);
			stringBuilder.Append("'/><img tabindex='0' class='ms-rate4stars' alt='");
			stringBuilder.Append(Ratings_Rate4StarMessage);
			stringBuilder.Append(" ");
			stringBuilder.Append(Ratings_SubmitInstruction);
			stringBuilder.Append(" ");
			stringBuilder.Append(Ratings_IncreaseRatingInstruction);
			stringBuilder.Append(" ");
			stringBuilder.Append(Ratings_DecreaseRatingInstruction);
			stringBuilder.Append(" ");
			stringBuilder.Append(Ratings_EscapeInstruction);
			stringBuilder.Append("'/><img tabindex='0' class='ms-rate5stars' alt='");
			stringBuilder.Append(Ratings_Rate5StarMessage);
			stringBuilder.Append(" ");
			stringBuilder.Append(Ratings_SubmitInstruction);
			stringBuilder.Append(" ");
			stringBuilder.Append(Ratings_DecreaseRatingInstruction);
			stringBuilder.Append(" ");
			stringBuilder.Append(Ratings_EscapeInstruction);
			stringBuilder.Append("'/></span>");
		}
		stringBuilder.Append("</span>");
		return stringBuilder.ToString();
	}

	private string BuildHtml_15(double averageRating, int ratingCount, string ratings, SPFieldUserValueCollection ratedBy)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = ((TemplateBasedControl)this).Web.CurrentUser == null;
		string arg = ((!flag) ? ((SPMember)((TemplateBasedControl)this).Web.CurrentUser).ID.ToString(CultureInfo.InvariantCulture) : "null");
		stringBuilder.AppendLine("EnsureScript('SP.UI.Ratings.js', typeof(SP.UI.Reputation), function () {");
		stringBuilder.AppendFormat("var avgRating = {0};", averageRating.ToString(CultureInfo.InvariantCulture));
		stringBuilder.AppendFormat("var ratingCount = '{0}';", ratingCount);
		stringBuilder.AppendFormat("var ratings = '{0}';", ratings);
		stringBuilder.AppendFormat("var ratedBy = '{0}';", (ratedBy != null) ? SPHttpUtility.EcmaScriptStringLiteralEncode(((object)ratedBy).ToString()) : string.Empty);
		stringBuilder.AppendFormat("var itemId = {0};", ((SPItem)((FormComponent)this).ListItem).ID);
		stringBuilder.AppendFormat("var userId = {0};", arg);
		stringBuilder.AppendFormat("var listId = '{0}';", ((FormComponent)this).List.ID);
		stringBuilder.AppendFormat("var listTemplate = '{0}';", ((FormComponent)this).List.BaseTemplate);
		stringBuilder.AppendLine("var elmCtrl = $get('" + RatingsControlDivId + "');");
		stringBuilder.AppendLine("if(typeof(elmCtrl) != 'undefined' && elmCtrl != null) {");
		stringBuilder.AppendLine("var averageRatingRenderer = new SP.UI.Reputation.AverageRatingRenderer(itemId, userId, avgRating, ratingCount, ratedBy, ratings, listId, listTemplate, false, null);");
		stringBuilder.AppendFormat("SP.UI.Reputation.AverageRatingRenderer.isAnonymous = '{0}';", flag);
		stringBuilder.AppendLine("if(typeof(averageRatingRenderer) != 'undefined' && averageRatingRenderer != null) {");
		stringBuilder.AppendLine("elmCtrl.innerHTML = averageRatingRenderer.render();");
		stringBuilder.AppendLine("var elmRatingStars = document.getElementById(averageRatingRenderer.elementId);");
		stringBuilder.AppendLine("if(typeof(elmRatingStars) != 'undefined' && elmRatingStars != null) {");
		stringBuilder.AppendLine("for (var k = 0, _length = elmRatingStars.childNodes.length; k < _length; k++) {");
		stringBuilder.AppendLine("var elmStar = elmRatingStars.childNodes[k];");
		if (flag)
		{
			stringBuilder.AppendLine("$addHandler(elmStar, 'click', averageRatingRenderer.onClickStopPropagationHandler);");
		}
		else
		{
			stringBuilder.AppendLine("$addHandler(elmStar, 'click', averageRatingRenderer.onClickHandler);");
			stringBuilder.AppendLine("$addHandler(elmStar, 'mouseover', averageRatingRenderer.onMouseOverHandler);");
			stringBuilder.AppendLine("$addHandler(elmStar, 'mouseout', averageRatingRenderer.onMouseOutHandler);");
		}
		stringBuilder.AppendLine("}");
		stringBuilder.AppendLine("}");
		stringBuilder.AppendLine("var elmRatingCount = document.getElementById(averageRatingRenderer.elementId + '-count');");
		stringBuilder.AppendLine("if(typeof(elmRatingCount) != 'undefined' && elmRatingCount != null) {");
		stringBuilder.AppendLine("$addHandler(elmRatingCount, 'click', averageRatingRenderer.onClickStopPropagationHandler);");
		stringBuilder.AppendLine("}");
		stringBuilder.AppendLine("}");
		stringBuilder.AppendLine("}");
		stringBuilder.AppendLine("});");
		return stringBuilder.ToString();
	}

	private string BuildJavascript()
	{
		string value = string.Empty;
		string value2 = string.Empty;
		string text = string.Empty;
		string value3 = string.Empty;
		if (HttpContext.Current != null && HttpContext.Current.Session != null)
		{
			value = HttpContext.Current.Session.SessionID;
		}
		if (SPContext.Current != null && SPContext.Current.Web != null)
		{
			value2 = SPContext.Current.Web.ID.ToString();
			text = SPContext.Current.Web.Url;
		}
		if (SPContext.Current != null && SPContext.Current.Site != null)
		{
			value3 = SPContext.Current.Site.ID.ToString();
		}
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "RatingsLoader_" + ((Control)(object)this).ClientID;
		stringBuilder.Append("function " + text2 + "(){");
		stringBuilder.Append("var ratingsData = new RatingsCommonData('");
		stringBuilder.Append(Ratings_PopupWaitMessage);
		stringBuilder.Append("','");
		stringBuilder.Append(Ratings_PopupAverageRatingLabel);
		stringBuilder.Append("','");
		stringBuilder.Append(Ratings_PopupRatingCountLabel);
		stringBuilder.Append("','");
		stringBuilder.Append(Ratings_PopupUserRatingLabel);
		stringBuilder.Append("','");
		stringBuilder.Append(Ratings_PopupSubmitMessage);
		stringBuilder.Append("','");
		stringBuilder.Append(Ratings_PopupDataNotAvailableMessage);
		stringBuilder.Append("','");
		stringBuilder.Append(Ratings_PopupDataNotRatedMessage);
		stringBuilder.Append("','");
		stringBuilder.Append(Ratings_ClickToRateMessage);
		stringBuilder.Append("','");
		stringBuilder.Append(value);
		stringBuilder.Append("','");
		stringBuilder.Append(value2);
		stringBuilder.Append("','");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(text, true, true)));
		stringBuilder.Append("','");
		stringBuilder.Append(value3);
		stringBuilder.Append("','");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Ratings_NewRatingIconUrl));
		stringBuilder.Append("','");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Ratings_EmptyIconUrl));
		stringBuilder.Append("');");
		stringBuilder.Append("var ratingsControl = new RatingsControl('");
		stringBuilder.Append(UrlForScript);
		stringBuilder.Append("','" + TitleForScript);
		stringBuilder.Append("','" + RatingsControlDivId + "', ratingsData);");
		stringBuilder.Append("}");
		stringBuilder.Append("ExecuteOrDelayUntilScriptLoaded(" + text2 + ", 'ratings.js');");
		return stringBuilder.ToString();
	}
}
