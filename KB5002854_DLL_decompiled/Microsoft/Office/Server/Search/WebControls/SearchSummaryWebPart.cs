using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ComVisible(false)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:SearchSummaryWebPart")]
public sealed class SearchSummaryWebPart : WebPart, IDesignTimeHtmlProvider
{
	private string m_strContextualScope;

	private string m_strScopeToolTip;

	private string m_strContextualScopeUrl;

	private QueryManager m_qdra;

	private FullResultLocationList m_frll;

	private IQueryUIError m_error;

	private bool m_bIsSrhdcError;

	private bool m_bForceOnInit = true;

	private static string s_suggestionBegin = "<suggestion>";

	private static string s_suggestionEnd = "</suggestion>";

	private static string s_highlightBegin = "<b>";

	private static string s_highlightEnd = "</b>";

	private static char[] s_split = new char[1] { '?' };

	private bool _showMessages;

	private QueryId _qryId;

	[Resources("SearchResults_ShowMessages", "", "SearchResults_ShowMessages_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShowMessages
	{
		get
		{
			return _showMessages;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			_showMessages = value;
			m_bForceOnInit = true;
		}
	}

	[Resources("SearchResults_QueryId", "", "SearchResults_QueryId_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public QueryId QueryID
	{
		get
		{
			return _qryId;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			_qryId = value;
			m_bForceOnInit = true;
		}
	}

	private SPFarm Farm => SPFarm.Local;

	public SearchSummaryWebPart()
	{
		((WebPart)(object)this).AllowConnect = false;
		m_error = WebPartPlatform.Current.CreateQueryUIErrorObject();
	}

	public override string LoadResource(string strId)
	{
		string stringByStringId = StringResourceManager.GetStringByStringId(strId);
		if (stringByStringId != null)
		{
			return stringByStringId;
		}
		return ((WebPart)this).LoadResource(strId);
	}

	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		((Control)(object)this).EnsureChildControls();
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
		((WebPart)this).RenderWebPart(htmlTextWriter);
		return stringWriter.ToString();
	}

	protected override void OnInit(EventArgs e)
	{
		DateTime now = DateTime.Now;
		if (!((Control)this).DesignMode)
		{
			try
			{
				if (((Control)(object)this).Page.Request.QueryString[SearchWPCommon.m_csQIContextualScopeArr[(int)_qryId]] != null)
				{
					m_strContextualScope = ((Control)(object)this).Page.Request.QueryString[SearchWPCommon.m_csQIContextualScopeArr[(int)_qryId]];
				}
				else if (_qryId == QueryId.Query1 && ((Control)(object)this).Page.Request.QueryString["cs"] != null)
				{
					m_strContextualScope = ((Control)(object)this).Page.Request.QueryString["cs"];
				}
				if (((Control)(object)this).Page.Request.QueryString[SearchWPCommon.m_csQIRealScopeNameArr[(int)_qryId]] != null)
				{
					m_strScopeToolTip = ((Control)(object)this).Page.Request.QueryString[SearchWPCommon.m_csQIRealScopeNameArr[(int)_qryId]];
				}
				else if (_qryId == QueryId.Query1 && ((Control)(object)this).Page.Request.QueryString["rs"] != null)
				{
					m_strScopeToolTip = ((Control)(object)this).Page.Request.QueryString["rs"];
				}
				if (((Control)(object)this).Page.Request.QueryString[SearchWPCommon.m_csQIContextualScopeUrlArr[(int)_qryId]] != null)
				{
					m_strContextualScopeUrl = ((Control)(object)this).Page.Request.QueryString[SearchWPCommon.m_csQIContextualScopeUrlArr[(int)_qryId]];
				}
				else if (_qryId == QueryId.Query1 && ((Control)(object)this).Page.Request.QueryString["u"] != null)
				{
					m_strContextualScopeUrl = ((Control)(object)this).Page.Request.QueryString["u"];
				}
				m_qdra = SharedQueryManager.GetInstance(((Control)(object)this).Page, QueryID).QueryManager;
				m_bForceOnInit = false;
			}
			catch (SrhdcException ex)
			{
				m_error.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex, ShowMessages));
				m_bIsSrhdcError = true;
			}
		}
		((WebPart)this).OnInit(e);
		if (m_qdra != null)
		{
			m_qdra.TraceLog.Report((WebPart)(object)this, "Summary::OnInit", DateTime.Now - now);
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

	protected override void OnPreRender(EventArgs e)
	{
		DateTime now = DateTime.Now;
		if (!m_bIsSrhdcError)
		{
			m_bForceOnInit = false;
			CssRegistration.Register("Themable/search.css");
			((WebPart)this).OnPreRender(e);
			if (m_qdra != null)
			{
				m_qdra.TraceLog.Report((WebPart)(object)this, "Summary::OnPreRender", DateTime.Now - now);
			}
		}
	}

	protected override void RenderWebPart(HtmlTextWriter output)
	{
		DateTime now = DateTime.Now;
		if (SPContext.Current != null && SPContext.Current.IsDesignTime)
		{
			output.Write(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchSummary_StaticString_Text));
		}
		else
		{
			if (m_bIsSrhdcError && !_showMessages)
			{
				return;
			}
			if (m_error.IsFatal)
			{
				output.Write(m_error.ToHtmlString());
				return;
			}
			if (m_bForceOnInit)
			{
				output.Write("<span class=ms-descriptiontext>" + WebPartPlatform.Current.HtmlEncode(StringResourceManager.GetString(LocStringId.SearchResults_RefreshPageToSeeChanges_Text)) + "</span>");
				return;
			}
			try
			{
				output.Write("<div id=\"SRSUM\" class=\"srch-WPBody \" > <div class=\"srch-Summary\">");
				foreach (LocationList item in m_qdra)
				{
					if (item is FullResultLocationList && ((item != null && item.Count >= 1 && item[0].Config.Type == LocationType.LocalSharepoint) || item[0].Config.Type == LocationType.FASTSearch))
					{
						m_frll = (FullResultLocationList)item;
						break;
					}
				}
				if (m_frll == null)
				{
					output.Write("</div> </div>");
					return;
				}
				StringBuilder stringBuilder = null;
				bool flag = false;
				stringBuilder = new StringBuilder(128);
				flag = GetSuggestion(stringBuilder);
				if (m_frll != null && m_frll[0].Config.Type == LocationType.FASTSearch && !flag)
				{
					stringBuilder = new StringBuilder(1024);
					GetQueryModification(stringBuilder);
				}
				if (stringBuilder != null && stringBuilder.Length > 0)
				{
					output.Write(stringBuilder.ToString());
				}
				output.Write("</div></div>");
			}
			catch (SrhdcNoKeywordException)
			{
			}
			catch (SrhdcException ex2)
			{
				m_error.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex2, ShowMessages));
				m_bIsSrhdcError = true;
				if (_showMessages)
				{
					output.Write(m_error.ToHtmlString());
				}
			}
			catch (Exception ex3)
			{
				m_error.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex3, ShowMessages));
				output.Write(m_error.ToHtmlString());
			}
			if (m_qdra != null)
			{
				m_qdra.TraceLog.Report((WebPart)(object)this, "Summary::Render", DateTime.Now - now);
			}
		}
	}

	private bool GetQueryModification(StringBuilder sb)
	{
		string text = null;
		text = m_frll[0].QueryModification;
		if (!string.IsNullOrEmpty(text))
		{
			new StringBuilder();
			string arg = "<b>" + text + "</b><br/>";
			sb.Append(string.Format(SPHttpUtility.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_QueryMod)), arg));
			return true;
		}
		return true;
	}

	private bool GetSuggestion(StringBuilder sb)
	{
		string value = ((Control)(object)this).Page.Request.QueryString["sq"];
		if (!string.IsNullOrEmpty(value))
		{
			ULS.SendTraceTag(1714778226u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "DYM turned off for current query.");
			return false;
		}
		string text = null;
		text = m_frll[0].SpellingSuggestion;
		StringBuilder stringBuilder = new StringBuilder();
		if (!string.IsNullOrEmpty(text))
		{
			stringBuilder.Append("<a id=\"SRSUM_DYM_1\" href=");
			IUrlBuilder urlBuilder = WebPartPlatform.Current.CreateUrlBuilder(((Control)(object)this).Page.Request.RawUrl.Split(s_split)[0]);
			urlBuilder.CopyAllParams();
			urlBuilder.RemoveParam("k");
			string text2 = text.Replace(s_suggestionBegin, string.Empty);
			text2 = text2.Replace(s_suggestionEnd, string.Empty);
			urlBuilder.SetParam("k", text2);
			stringBuilder.Append(urlBuilder.URL);
			stringBuilder.Append(" title=\"");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(string.Format(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_QSDidYouMeanToolTip), text2)));
			stringBuilder.Append("\" >");
			text2 = text.Replace(s_suggestionBegin, s_highlightBegin);
			text2 = text2.Replace(s_suggestionEnd, s_highlightEnd);
			stringBuilder.Append(SPHttpUtility.HtmlEncode(text2));
			stringBuilder.Append("</a>");
			sb.Append(string.Format(SPHttpUtility.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_QSDidYouMean)), stringBuilder.ToString()));
			return true;
		}
		return false;
	}

	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}
}
