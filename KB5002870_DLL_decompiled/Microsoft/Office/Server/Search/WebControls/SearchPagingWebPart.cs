using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ComVisible(false)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:SearchPagingWebPart")]
public sealed class SearchPagingWebPart : WebPart, IDesignTimeHtmlProvider
{
	private QueryManager m_qdra;

	private IQueryUIError m_error;

	private bool m_bForceOnInit = true;

	private bool m_bIsSrhdcError;

	private bool m_isrtl;

	private int uiVersion = 4;

	private short _MaxBeforeCurrent = 4;

	private short _MaxAfterCurrent = 3;

	private string _PreviousLabel;

	private string _PreviousLinkUrl = "/_layouts/images/prev.png";

	private string _PreviousLinkRTL = "/_layouts/images/next.png";

	private string _NextLabel;

	private string _NextLinkUrl = "/_layouts/images/next.png";

	private string _NextLinkRTL = "/_layouts/images/prev.png";

	private bool _showMessages;

	private QueryId _qryId;

	[Resources("SearchResults_PGMaxBeforeCurrent", "SearchResults_PG", "SearchResults_PGMaxBeforeCurrent_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public short MaxBeforeCurrent
	{
		get
		{
			return _MaxBeforeCurrent;
		}
		set
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			WebPartPlatform.Current.DemandPermission();
			if (value < 0)
			{
				throw new WebPartPageUserException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBox_NumericMinValueError));
			}
			if (_MaxBeforeCurrent != value)
			{
				_MaxBeforeCurrent = value;
				m_bForceOnInit = true;
			}
		}
	}

	[Resources("SearchResults_PGMaxAfterCurrent", "SearchResults_PG", "SearchResults_PGMaxAfterCurrent_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public short MaxAfterCurrent
	{
		get
		{
			return _MaxAfterCurrent;
		}
		set
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			WebPartPlatform.Current.DemandPermission();
			if (value < 0)
			{
				throw new WebPartPageUserException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBox_NumericMinValueError));
			}
			if (_MaxAfterCurrent != value)
			{
				_MaxAfterCurrent = value;
				m_bForceOnInit = true;
			}
		}
	}

	[Resources("SearchResults_PGPreviousText", "SearchResults_PG", "SearchResults_PGPreviousText_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string PreviousLabel
	{
		get
		{
			return _PreviousLabel;
		}
		set
		{
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			WebPartPlatform.Current.DemandPermission();
			if (value != null && value.Length > 300)
			{
				throw new WebPartPageUserException(string.Format(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBox_ErrorChars), value.Length, (ushort)300));
			}
			if (value != _PreviousLabel)
			{
				if (value != null && value.Length != 0)
				{
					_PreviousLabel = value;
				}
				else
				{
					_PreviousLabel = null;
				}
				m_bForceOnInit = true;
			}
		}
	}

	[Resources("SearchResults_PGPreviousLink", "SearchResults_PG", "SearchResults_PGPreviousLink_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string PreviousLinkUrl
	{
		get
		{
			return _PreviousLinkUrl;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			if (value != null && value.Length != 0)
			{
				_PreviousLinkUrl = value;
			}
			else
			{
				_PreviousLinkUrl = null;
			}
			m_bForceOnInit = true;
		}
	}

	[Resources("SearchResults_PGPreviousRTLLink", "SearchResults_PG", "SearchResults_PGPreviousRTLLink_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string PreviousLinkRTL
	{
		get
		{
			return _PreviousLinkRTL;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			if (value != null && value.Length != 0)
			{
				_PreviousLinkRTL = value;
			}
			else
			{
				_PreviousLinkRTL = null;
			}
			m_bForceOnInit = true;
		}
	}

	[Resources("SearchResults_PGNextText", "SearchResults_PG", "SearchResults_PGNextText_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string NextLabel
	{
		get
		{
			return _NextLabel;
		}
		set
		{
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			WebPartPlatform.Current.DemandPermission();
			if (value != null && value.Length >= 300)
			{
				throw new WebPartPageUserException(string.Format(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBox_ErrorChars), value.Length, (ushort)500));
			}
			if (value != _NextLabel)
			{
				if (value != null && value.Length != 0)
				{
					_NextLabel = value;
				}
				else
				{
					_NextLabel = null;
				}
				m_bForceOnInit = true;
			}
		}
	}

	[Resources("SearchResults_PGNextLink", "SearchResults_PG", "SearchResults_PGNextLink_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string NextLinkUrl
	{
		get
		{
			return _NextLinkUrl;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			if (value != null && value.Length != 0)
			{
				_NextLinkUrl = value;
			}
			else
			{
				_NextLinkUrl = null;
			}
			m_bForceOnInit = true;
		}
	}

	[Resources("SearchResults_PGNextRTLLink", "SearchResults_PG", "SearchResults_PGNextRTLLink_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string NextLinkRTL
	{
		get
		{
			return _NextLinkRTL;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			if (value != null && value.Length != 0)
			{
				_NextLinkRTL = value;
			}
			else
			{
				_NextLinkRTL = null;
			}
			m_bForceOnInit = true;
		}
	}

	[Browsable(false)]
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
			if (_qryId != value)
			{
				_qryId = value;
				m_bForceOnInit = true;
			}
		}
	}

	public SearchPagingWebPart()
	{
		if (WebPartPlatform.Current.NeedCAS)
		{
			WebPartPlatform.Current.DemandPermission();
			WebPartPlatform.Current.FullTrustPermissionSet.Assert();
		}
		m_error = WebPartPlatform.Current.CreateQueryUIErrorObject();
		m_isrtl = SiteInfo.IsUICultureRTL;
		if (SPContext.Current != null)
		{
			uiVersion = SPContext.Current.Web.UIVersion;
		}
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
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		string text = ((Part)(object)this).Title + " OnInit";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			DateTime now = DateTime.Now;
			try
			{
				m_qdra = SharedQueryManager.GetInstance(((Control)(object)this).Page, QueryID).QueryManager;
				KeywordQueryReader.GetInstance(((Control)(object)this).Page, QueryID).ForwardPages = _MaxAfterCurrent;
				m_bForceOnInit = false;
				((WebPart)this).OnInit(e);
			}
			catch (SrhdcException ex)
			{
				m_error.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex, ShowMessages));
				m_bIsSrhdcError = true;
			}
			catch (Exception ex2)
			{
				m_error.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex2, ShowMessages));
			}
			if (m_qdra != null)
			{
				m_qdra.TraceLog.Report((WebPart)(object)this, "Paging::OnInit", DateTime.Now - now);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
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

	protected override void OnLoad(EventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		string text = ((Part)(object)this).Title + " OnLoad";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			DateTime now = DateTime.Now;
			if (!m_bIsSrhdcError && m_qdra != null)
			{
				m_qdra.TraceLog.Report((WebPart)(object)this, "Paging::OnLoad", DateTime.Now - now);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		string text = ((Part)(object)this).Title + " OnPreRender";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			DateTime now = DateTime.Now;
			if (!m_bIsSrhdcError)
			{
				CssRegistration.Register("Themable/search.css");
				((WebPart)this).OnPreRender(e);
				if (m_qdra != null)
				{
					m_qdra.TraceLog.Report((WebPart)(object)this, "Paging::OnPreRender", DateTime.Now - now);
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void RenderWebPart(HtmlTextWriter output)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		string text = _PreviousLinkUrl;
		string text2 = _NextLinkUrl;
		if (m_isrtl)
		{
			text = _PreviousLinkRTL;
			text2 = _NextLinkRTL;
		}
		string text3 = ((Part)(object)this).Title + " RenderWebPart";
		SPMonitoredScope val = new SPMonitoredScope(text3);
		try
		{
			DateTime now = DateTime.Now;
			if (SPContext.Current != null && SPContext.Current.IsDesignTime)
			{
				output.Write(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchPaging_StaticString_Text));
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
					output.Write("<div id=\"SRP\" class=\"srch-WPBody \"> ");
					int num = 10;
					int num2 = 0;
					long num3 = 0L;
					int num4 = 0;
					FullResultLocationList fullResultLocationList = null;
					foreach (LocationList item in m_qdra)
					{
						if (item is FullResultLocationList)
						{
							fullResultLocationList = (FullResultLocationList)item;
							break;
						}
					}
					if (fullResultLocationList == null)
					{
						output.Write("</div>");
						return;
					}
					num = fullResultLocationList.ItemsPerPage;
					num2 = fullResultLocationList.StartItem;
					num4 = fullResultLocationList.ReturnedResults;
					num3 = ((fullResultLocationList.TotalResults != 0) ? fullResultLocationList.TotalResults : (num2 + num4 + ((num4 < num) ? (-1) : 0)));
					if (num4 < 1)
					{
						output.Write("</div>");
						return;
					}
					StringBuilder stringBuilder = new StringBuilder(1028);
					int num5 = 0;
					int num6 = num2 / num + 1;
					m_error.AddMessage(ErrorLevel.Info, "currentPageNumber: " + num6);
					int num7 = ((num6 <= _MaxBeforeCurrent) ? 1 : (num6 - _MaxBeforeCurrent));
					m_error.AddMessage(ErrorLevel.Info, "pageNumber: " + num7);
					if (num2 > 1)
					{
						int startAt = ((num2 <= num) ? 1 : (num2 - num));
						string urlWithStartAt = GetUrlWithStartAt(startAt);
						string locResourceString = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_PGPrevPage_ToolTip);
						if (text != null && string.IsNullOrEmpty(_PreviousLabel))
						{
							stringBuilder.Append("<span class=\"srch-Page-img\"> <a id =\"SRP_PrevImg\" href =");
							stringBuilder.Append(SPHttpUtility.HtmlUrlAttributeEncode(urlWithStartAt));
							stringBuilder.Append("> <img border=\"0\" src = '");
							stringBuilder.Append(WebPartPlatform.Current.HtmlUrlAttributeEncode(text));
							stringBuilder.Append("' title=\"");
							stringBuilder.Append(locResourceString);
							stringBuilder.Append("\"/> </a> </span>");
							if (uiVersion == 3)
							{
								stringBuilder.Append("&nbsp;");
							}
						}
						if (!string.IsNullOrEmpty(_PreviousLabel))
						{
							stringBuilder.Append("<span class=\"srch-Page-img\"> <a id =\"SRP_Prev\" href =\"");
							stringBuilder.Append(urlWithStartAt);
							stringBuilder.Append("\" title=\"");
							stringBuilder.Append(locResourceString);
							stringBuilder.Append("\">");
							stringBuilder.Append(WebPartPlatform.Current.HtmlEncode(_PreviousLabel));
							stringBuilder.Append("</a> </span>");
							if (uiVersion == 3)
							{
								stringBuilder.Append("&nbsp;");
							}
						}
						startAt = (num7 - 1) * num + 1;
						while (num5 < _MaxBeforeCurrent && startAt < num2)
						{
							string value = string.Format(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_PGPage_ToolTip), num7);
							urlWithStartAt = GetUrlWithStartAt(startAt);
							num5++;
							stringBuilder.Append("<a id=\"SRP_P");
							stringBuilder.Append(Convert.ToString(num7));
							stringBuilder.Append("\" href =\"");
							stringBuilder.Append(SPHttpUtility.HtmlUrlAttributeEncode(urlWithStartAt));
							stringBuilder.Append("\" title=\"");
							stringBuilder.Append(value);
							stringBuilder.Append("\">");
							stringBuilder.Append(Convert.ToString(num7));
							stringBuilder.Append("</a>");
							if (uiVersion == 3)
							{
								stringBuilder.Append("&nbsp;");
							}
							startAt += num;
							num7++;
						}
					}
					if (num5 > 0)
					{
						num5++;
						stringBuilder.Append("<strong>");
						stringBuilder.Append(Convert.ToString(num7));
						stringBuilder.Append("</strong>");
						if (uiVersion == 3)
						{
							stringBuilder.Append("&nbsp;");
						}
						num7++;
					}
					int num8 = ((num4 > num) ? num : num4);
					m_error.AddMessage(ErrorLevel.Info, "resultCountForPaging: " + num8);
					m_error.AddMessage(ErrorLevel.Info, "TotalResults: " + num3);
					m_error.AddMessage(ErrorLevel.Info, "ResultsReturned: " + num4);
					m_error.AddMessage(ErrorLevel.Info, "ResultsRequested: " + num);
					if (num3 > num2 + num8 - 1)
					{
						if (_MaxAfterCurrent > 0 && num5 == 0)
						{
							num5++;
							stringBuilder.Append("<strong>");
							stringBuilder.Append(Convert.ToString(num7++));
							stringBuilder.Append("</strong>");
							if (uiVersion == 3)
							{
								stringBuilder.Append("&nbsp;");
							}
						}
						int num9 = (num7 - 1) * num + 1;
						m_error.AddMessage(ErrorLevel.Info, "nextStartAt: " + num9);
						string text4 = null;
						int num10 = 0;
						while (num10 < _MaxAfterCurrent && num9 <= num3)
						{
							string value2 = string.Format(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_PGPage_ToolTip), num7);
							text4 = GetUrlWithStartAt(num9);
							num10++;
							stringBuilder.Append("<a id=\"SRP_P");
							stringBuilder.Append(Convert.ToString(num7));
							stringBuilder.Append("\" href =\"");
							stringBuilder.Append(SPHttpUtility.HtmlUrlAttributeEncode(text4));
							stringBuilder.Append("\" title=\"");
							stringBuilder.Append(value2);
							stringBuilder.Append("\">");
							stringBuilder.Append(Convert.ToString(num7++));
							stringBuilder.Append("</a>");
							if (uiVersion == 3)
							{
								stringBuilder.Append("&nbsp;");
							}
							num9 += num;
						}
						string locResourceString2 = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_PGNextPage_ToolTip);
						num9 = num2 + num;
						text4 = GetUrlWithStartAt(num9);
						if (!string.IsNullOrEmpty(_NextLabel))
						{
							stringBuilder.Append("<span class=\"srch-Page-img\"> <a id=\"SRP_Next\" href =\"");
							stringBuilder.Append(SPHttpUtility.HtmlUrlAttributeEncode(text4));
							stringBuilder.Append("\" title=\"");
							stringBuilder.Append(locResourceString2);
							stringBuilder.Append("\">");
							stringBuilder.Append(WebPartPlatform.Current.HtmlEncode(_NextLabel));
							stringBuilder.Append("</a> </span>");
							if (uiVersion == 3)
							{
								stringBuilder.Append("&nbsp;");
							}
						}
						else if (text2 != null)
						{
							stringBuilder.Append("<span class=\"srch-Page-img\"> <a id=\"SRP_NextImg\" href =");
							stringBuilder.Append(text4);
							stringBuilder.Append("> <img border=\"0\" src = '");
							stringBuilder.Append(WebPartPlatform.Current.HtmlUrlAttributeEncode(text2));
							stringBuilder.Append("' title=\"");
							stringBuilder.Append(locResourceString2);
							stringBuilder.Append("\"/> </a> </span>");
							if (uiVersion == 3)
							{
								stringBuilder.Append("&nbsp;");
							}
						}
					}
					if (stringBuilder.Length > 0)
					{
						output.Write("<div class=\"srch-Page srch-Page-bg\" accesskey=\"W\" >");
						output.Write(stringBuilder.ToString());
						output.Write("</div>");
					}
					output.Write("</div>");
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
					return;
				}
				catch (Exception ex3)
				{
					m_error.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex3, ShowMessages));
					output.Write(m_error.ToHtmlString());
					return;
				}
				output.Write(m_error.ToHtmlString());
				if (m_qdra != null)
				{
					m_qdra.TraceLog.Report((WebPart)(object)this, "Paging::Render", DateTime.Now - now);
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private string GetUrlWithStartAt(int startAt)
	{
		string rawUrl = ((Control)(object)this).Page.Request.RawUrl;
		IUrlBuilder urlBuilder = WebPartPlatform.Current.CreateUrlBuilder(rawUrl.Split('?')[0]);
		urlBuilder.CopyAllParams();
		urlBuilder.RemoveParam(SearchWPCommon.m_csQIStartAtArr[(int)_qryId]);
		if (_qryId == QueryId.Query1)
		{
			urlBuilder.RemoveParam("start");
		}
		urlBuilder.SetParam(SearchWPCommon.m_csQIStartAtArr[(int)_qryId], Convert.ToString(startAt));
		return urlBuilder.URL;
	}

	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}
}
