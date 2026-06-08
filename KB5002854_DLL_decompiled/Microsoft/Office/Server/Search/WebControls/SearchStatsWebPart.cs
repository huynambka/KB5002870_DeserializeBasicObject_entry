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
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ComVisible(false)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:SearchStatsWebPart")]
public sealed class SearchStatsWebPart : WebPart, IDesignTimeHtmlProvider
{
	private QueryManager m_qdra;

	private IQueryUIError m_error;

	private bool m_bForceOnInit = true;

	private bool m_bIsSrhdcError;

	private DateTime m_dtTimeStart;

	private bool m_isrtl;

	private bool isFastLocation;

	private StatsMode _mode;

	private bool _displayNumberOfPages = true;

	private bool _displayTotalResults = true;

	private bool _displayTime;

	private bool _displayDeepLatencyStats;

	private bool _showMessages;

	private QueryId _qryId;

	[Resources("SearchResults_STDisplayMode", "SearchResults_ST", "SearchResults_STDisplayMode_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public StatsMode Mode
	{
		get
		{
			return _mode;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			_mode = value;
			m_bForceOnInit = true;
		}
	}

	[Resources("SearchResults_STNumberPages", "SearchResults_ST", "SearchResults_STNumberPages_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool DisplayNumberOfPages
	{
		get
		{
			return _displayNumberOfPages;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			_displayNumberOfPages = value;
			m_bForceOnInit = true;
		}
	}

	[Resources("SearchResults_STNumberResults", "SearchResults_ST", "SearchResults_STNumberResults_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool DisplayTotalResults
	{
		get
		{
			return _displayTotalResults;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			_displayTotalResults = value;
			m_bForceOnInit = true;
		}
	}

	[Resources("SearchResults_STResponseTime", "SearchResults_ST", "SearchResults_STResponseTime_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool DisplayResponseTime
	{
		get
		{
			return _displayTime;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			_displayTime = value;
			m_bForceOnInit = true;
		}
	}

	[Resources("SearchResults_STEngineResponseTime", "SearchResults_ST", "SearchResults_STEngineResponseTime_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool DisplayDeepLatencyStats
	{
		get
		{
			return _displayDeepLatencyStats;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			_displayDeepLatencyStats = value;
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
			_qryId = value;
			m_bForceOnInit = true;
		}
	}

	public SearchStatsWebPart()
	{
		((WebPart)(object)this).AllowConnect = false;
		m_error = WebPartPlatform.Current.CreateQueryUIErrorObject();
		m_dtTimeStart = DateTime.Now;
		m_isrtl = SiteInfo.IsUICultureRTL;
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
		try
		{
			m_bForceOnInit = false;
			m_qdra = SharedQueryManager.GetInstance(((Control)(object)this).Page, QueryID).QueryManager;
			if (m_qdra != null)
			{
				SearchStatsControl searchStatsControl = new SearchStatsControl(m_qdra, m_dtTimeStart);
				searchStatsControl.RenderInUI = _displayDeepLatencyStats;
				if (((WebPart)this).StorageKey != Guid.Empty)
				{
					((Control)(object)this).Page.Controls.AddAt(((Control)(object)this).Page.Controls.Count, searchStatsControl);
				}
				else
				{
					((Control)(object)this).Controls.AddAt(((Control)(object)this).Controls.Count, searchStatsControl);
				}
			}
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
		((WebPart)this).OnInit(e);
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
		if (!m_bIsSrhdcError)
		{
			if (SPContext.Current.Web.UIVersion == 4)
			{
				CssRegistration.Register("Themable/search.css");
			}
			else
			{
				CssRegistration.Register("Themable/portal.css");
			}
			((WebPart)this).OnPreRender(e);
		}
	}

	protected override void RenderWebPart(HtmlTextWriter output)
	{
		if (SPContext.Current != null && SPContext.Current.IsDesignTime)
		{
			output.Write(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchStats_StaticString_Text));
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
			if (!m_bForceOnInit)
			{
				try
				{
					output.Write("<div id=\"SRST\" class=\"srch-WPBody\"> ");
					int num = 10;
					int num2 = 0;
					long num3 = 0L;
					int num4 = 0;
					short num5 = 0;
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
					}
					else
					{
						num = fullResultLocationList.ItemsPerPage;
						num4 = fullResultLocationList.ReturnedResults;
						num3 = ((fullResultLocationList.TotalResults != 0) ? fullResultLocationList.TotalResults : (num2 + num4 + ((num4 < num) ? (-1) : 0)));
						num2 = ((num3 > 0) ? fullResultLocationList.StartItem : 0);
						if (num4 == 0)
						{
							output.Write("</div>");
						}
						else
						{
							if (fullResultLocationList.Count > 1)
							{
								for (int i = 0; i < fullResultLocationList.Count - 1; i++)
								{
									if (fullResultLocationList[i].Config.Type != fullResultLocationList[i + 1].Config.Type)
									{
										output.Write("</div>");
										return;
									}
								}
							}
							if (fullResultLocationList[0].Config.Type != LocationType.LocalSharepoint && LocationType.FASTSearch != fullResultLocationList[0].Config.Type)
							{
								DisplayTotalResults = false;
							}
							num5 = KeywordQueryReader.GetInstance(((Control)(object)this).Page, QueryID).ForwardPages;
							long num6 = 0L;
							long num7 = 0L;
							if (LocationType.FASTSearch == fullResultLocationList[0].Config.Type)
							{
								isFastLocation = true;
								num6 = num3;
								num7 = fullResultLocationList.TotalResultsIncludingDuplicates;
								if (num7 > num6)
								{
									num3 = num7;
								}
							}
							string arg = null;
							string text = null;
							long num8 = num2 + num * num5;
							int num9 = ((num4 > num) ? num : num4);
							int num10 = num2 + num9 - 1;
							if (num10 < 0)
							{
								num10 = 0;
							}
							if (DisplayNumberOfPages)
							{
								arg = ((!m_isrtl) ? ("<b>" + WebPartPlatform.Current.HtmlEncode(num2 + "-" + num10) + "</b>") : ("<b>" + WebPartPlatform.Current.HtmlEncode(num10 + "-" + num2) + "</b>"));
							}
							if (DisplayTotalResults)
							{
								CultureInfo cultureInfo = (CultureInfo)WebPartPlatform.Current.SiteCulture.Clone();
								cultureInfo.NumberFormat.NumberDecimalDigits = 0;
								text = WebPartPlatform.Current.HtmlEncode(string.Format(cultureInfo, "{0:N}", new object[1] { num3 }));
							}
							StringBuilder stringBuilder = new StringBuilder(1028);
							if (DisplayNumberOfPages && DisplayTotalResults)
							{
								if (num3 > num8 && !isFastLocation)
								{
									if (num2 == num10)
									{
										stringBuilder.Append(string.Format(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_STDefault1), arg, text));
									}
									else
									{
										stringBuilder.Append(string.Format(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_STDefault), arg, text));
									}
								}
								else
								{
									if (num2 == num10)
									{
										stringBuilder.Append(string.Format(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_STDefaultExact1), arg, text));
									}
									else
									{
										stringBuilder.Append(string.Format(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_STDefaultExact), arg, text));
									}
									if (num10 == num6 && num6 < num7)
									{
										stringBuilder.Append(" ");
										stringBuilder.Append(string.Format(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_STDuplicates), num7 - num6));
									}
								}
							}
							else if (DisplayNumberOfPages)
							{
								if (num2 == num10)
								{
									stringBuilder.Append(string.Format(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_STResults1), arg));
								}
								else
								{
									stringBuilder.Append(string.Format(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_STResults), arg));
								}
							}
							else if (DisplayNumberOfPages)
							{
								stringBuilder.Append(string.Format(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_STResults), arg));
							}
							else if (DisplayTotalResults)
							{
								stringBuilder.Append(string.Format(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_STTotal), text));
							}
							if (DisplayResponseTime)
							{
								if (Mode == StatsMode.TwoLine && (DisplayNumberOfPages || DisplayTotalResults))
								{
									stringBuilder.Append("<br>");
								}
								else if (Mode == StatsMode.OneLine && (DisplayNumberOfPages || DisplayTotalResults))
								{
									stringBuilder.Append("&nbsp;");
								}
								DateTime now = DateTime.Now;
								TimeSpan timeSpan = now - m_dtTimeStart;
								string arg2 = WebPartPlatform.Current.HtmlEncode($"{timeSpan.TotalSeconds:0.00}");
								stringBuilder.Append(string.Format(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_STTime), arg2));
							}
							if (stringBuilder.Length > 0)
							{
								output.Write("<div class=\"srch-stats\" accesskey=\"W\">");
								output.Write(stringBuilder.ToString());
								output.Write("</div>");
							}
							output.Write("</div>");
							((WebPart)this).RenderWebPart(output);
						}
					}
					return;
				}
				catch (SrhdcNoKeywordException)
				{
					return;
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
			}
			output.Write("<span class=ms-descriptiontext>" + WebPartPlatform.Current.HtmlEncode(StringResourceManager.GetString(LocStringId.SearchResults_RefreshPageToSeeChanges_Text)) + "</span>");
		}
	}

	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}
}
