using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Search;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SpecialTermsList : QueryResultBase, INamingContainer
{
	private const int cTotalEntries = 50;

	private const int MAX_CHARS_IN_COLUMN = 88;

	private const string m_csTextBoxEnterScriptName = "OTBEK";

	private static char[] s_split = new char[1] { '?' };

	private Keywords specialTermManager;

	private string m_OnInitError;

	private DropDownList m_ddl;

	private TextBox m_tb;

	private Button m_btn;

	private int m_iStartAt = 1;

	private int m_iNextStartAt = -1;

	private int m_iRows;

	private KeywordView m_iView;

	private KeywordFilter m_iFilter;

	private string m_keyword;

	private HtmlMenuLoc m_menu;

	public SpecialTermsList()
	{
		try
		{
			((Part)(object)this).ChromeType = PartChromeType.None;
			base.HasOwnQueryContext = true;
			base.SupportSortBy = false;
			base.SupportActionsMenu = true;
			base.SupportItemIcon = false;
			base.ColumnDisplayNames = StringResourceManager.GetString(LocStringId.SpecialTermList_KeywordColumn_Text) + "; " + StringResourceManager.GetString(LocStringId.SpecialTermList_BestBetsColumn_Text) + "; " + StringResourceManager.GetString(LocStringId.SpecialTermList_SynonymsColumn_Text) + "; " + StringResourceManager.GetString(LocStringId.SpecialTermList_ContactColumn_Text) + "; " + StringResourceManager.GetString(LocStringId.SpecialTermList_EndDateColumn_Text) + "; ";
			base.ColumnURIs = "Keyword;BestBets;Synonyms;Contact;Date";
			base.ColumnWidths = "20%, 30%, 30%, 10%, 10%";
			base.FixLayout = false;
			RowNumberForEachItem = 1;
			base.ColumnNumberForEachItem = 5;
			base.OpenNewWindowForMatchingItems = false;
			base.TextForNoResults = StringResourceManager.GetString(LocStringId.SpecialTermList_NoResults_Text);
			base.AdvancedPagingControlMode = 3;
			((Part)(object)this).ChromeType = PartChromeType.None;
			base.ResultListID = "SpecialTermList";
			base.IncludeManagementControls = true;
			base.SupportItemIcon = false;
			base.IsItemIconClickable = false;
			m_iView = KeywordView.AllKeywords;
			m_iFilter = KeywordFilter.Keyword;
		}
		catch (UnauthorizedAccessException ex)
		{
			SPUtility.HandleAccessDenied((Exception)ex);
		}
	}

	protected override void OnInit(object sender, EventArgs e)
	{
		try
		{
			string uriString = null;
			SPWeb web = SPContext.Current.Web;
			if (web != null)
			{
				uriString = web.Url;
			}
			specialTermManager = new Keywords((SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current), new Uri(uriString));
		}
		catch (UnauthorizedAccessException ex)
		{
			SPUtility.HandleAccessDenied((Exception)ex);
			return;
		}
		string text = null;
		try
		{
			text = "ft";
			if (((Control)(object)this).Page.Request.QueryString[text] != null)
			{
				int num = Convert.ToInt32(((Control)(object)this).Page.Request.QueryString[text], NumberFormatInfo.CurrentInfo);
				if (num < 0 || num >= 5)
				{
					throw new ArgumentException(StringResourceManager.GetString(LocStringId.SpecialTermList_ViewNotValid_Text));
				}
				m_iFilter = (KeywordFilter)num;
			}
			text = "k";
			if (((Control)(object)this).Page.Request.QueryString[text] != null)
			{
				m_keyword = ((Control)(object)this).Page.Request.QueryString[text];
			}
			text = "v";
			if (((Control)(object)this).Page.Request.QueryString[text] != null)
			{
				int num2 = Convert.ToInt32(((Control)(object)this).Page.Request.QueryString[text], NumberFormatInfo.CurrentInfo);
				if (num2 < 0 || num2 >= 3)
				{
					throw new ArgumentException(StringResourceManager.GetString(LocStringId.SpecialTermList_ViewNotValid_Text));
				}
				m_iView = (KeywordView)num2;
				switch (m_iView)
				{
				case KeywordView.ExpiredKeywords:
					base.TextForNoResults = StringResourceManager.GetString(LocStringId.SpecialTermList_ExpiredNoResults_Text);
					break;
				case KeywordView.ReviewKeywords:
					base.TextForNoResults = StringResourceManager.GetString(LocStringId.SpecialTermList_ReviewNoResults_Text);
					break;
				}
			}
			text = "start";
			if (((Control)(object)this).Page.Request.QueryString[text] != null)
			{
				int num3 = Convert.ToInt32(((Control)(object)this).Page.Request.QueryString[text], NumberFormatInfo.CurrentInfo);
				if (num3 < 0)
				{
					throw new ArgumentException(StringResourceManager.GetString(LocStringId.SpecialTermList_StartAtNotValid_Text));
				}
				m_iStartAt = num3;
			}
		}
		catch
		{
			m_OnInitError = string.Format(CultureInfo.CurrentCulture, "Invalid value in URL for \"{0}\" parameter.", new object[1] { text });
		}
		base.OnInit(sender, e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Expected O, but got Unknown
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Expected O, but got Unknown
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f0: Expected O, but got Unknown
		Table table = new Table();
		((Control)(object)this).Controls.Add(table);
		table.Attributes.Add("class", "ms-sbtablealt ms-sbtable-ex");
		TableRow tableRow = new TableRow();
		tableRow.Attributes.Add("class", "ms-sbrow");
		table.Rows.Add(tableRow);
		TableCell tableCell = new TableCell();
		tableCell.Attributes.Add("class", "ms-sbcellnoborder ms-sbplainwithborder");
		LabelLoc val = new LabelLoc();
		((Label)(object)val).Text = StringResourceManager.GetString(LocStringId.SpecialTermList_FilterHeading_Text);
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add((Control)(object)val);
		((Control)(object)val).EnableViewState = false;
		((WebControl)(object)val).BorderWidth = 0;
		tableRow = new TableRow();
		tableRow.Attributes.Add("class", "ms-sbrow");
		table.Rows.Add(tableRow);
		m_ddl = new DropDownList();
		tableCell = new TableCell();
		tableCell.Attributes.Add("class", "ms-sbcellnoborder ms-sbtext");
		tableRow.Cells.Add(tableCell);
		m_ddl.AutoPostBack = false;
		m_ddl.Attributes.Add("class", "ms-sbplainwithborder");
		m_ddl.EnableViewState = false;
		m_ddl.ID = PrefixPartSpecificID("FilterDD");
		m_ddl.ToolTip = StringResourceManager.GetString(LocStringId.SpecialTermList_DD_ToolTip);
		tableCell.Controls.Add(m_ddl);
		tableCell.Width = Unit.Percentage(5.0);
		AddItemsToDropDown();
		tableCell = new TableCell();
		tableCell.Attributes.Add("class", "ms-sbcellnoborder ms-sbplainwithborder");
		LabelLoc val2 = new LabelLoc();
		((Label)(object)val2).Text = StringResourceManager.GetString(LocStringId.SpecialTermList_Contains_Text);
		tableRow.Cells.Add(tableCell);
		tableCell.Width = Unit.Percentage(5.0);
		tableCell.Style.Add("white-space", "nowrap");
		tableCell.Controls.Add((Control)(object)val2);
		((Control)(object)val2).EnableViewState = false;
		((WebControl)(object)val2).BorderWidth = 0;
		tableCell = new TableCell();
		tableCell.Attributes.Add("class", "ms-sbcellnoborder");
		tableCell.VerticalAlign = VerticalAlign.Top;
		tableRow.Cells.Add(tableCell);
		m_tb = new TextBox();
		m_tb.Width = Unit.Percentage(100.0);
		m_tb.MaxLength = 2048;
		m_tb.Attributes.Add("class", "ms-sbplainwithborder");
		m_tb.ToolTip = Microsoft.Office.Server.Search.StringResourceManager.GetString(Microsoft.Office.Server.Search.LocStringId.SearchBox_KeywordTextBoxToolTip_Text);
		tableCell.Controls.Add(m_tb);
		tableCell.Width = Unit.Percentage(60.0);
		m_tb.ID = PrefixPartSpecificID("InputText");
		m_tb.Attributes.Add("onkeypress", string.Format(CultureInfo.CurrentCulture, "javascript:return {0}(event);", new object[1] { PrefixPartSpecificID("OTBEK") }));
		m_tb.EnableViewState = false;
		if (m_keyword != null && m_keyword.Length != 0)
		{
			m_tb.Text = m_keyword;
		}
		tableCell = new TableCell();
		m_btn = new Button();
		m_btn.CausesValidation = false;
		m_btn.Text = "  " + StringResourceManager.GetString(LocStringId.SpecialTermList_Search_Text) + "  ";
		m_btn.ToolTip = StringResourceManager.GetString(LocStringId.SpecialTermList_Search_Text);
		m_btn.AccessKey = Microsoft.Office.Server.Search.StringResourceManager.GetString(Microsoft.Office.Server.Search.LocStringId.SearchBox_SearchButton_AccessKey);
		CURLBuilder val3 = new CURLBuilder(GetCurrentPageUrl().ToString().Split(s_split)[0]);
		val3.SetParam("v", Convert.ToString((int)m_iView, NumberFormatInfo.CurrentInfo));
		m_btn.Attributes.Add("onclick", string.Format(CultureInfo.CurrentCulture, "return SetSpecialTermFilters('{0}','{1}','{2}');", new object[3] { m_tb.ClientID, m_ddl.ClientID, val3.URL }));
		tableCell.Controls.Add(m_btn);
		tableCell.Width = Unit.Percentage(5.0);
		tableRow.Cells.Add(tableCell);
		tableCell = new TableCell();
		tableCell.Controls.Add(m_btn);
		tableCell.Width = Unit.Percentage(20.0);
		tableRow.Cells.Add(tableCell);
		tableRow = new TableRow();
		tableRow.Attributes.Add("class", "ms-sbrow");
		table.Rows.Add(tableRow);
		tableCell = new TableCell();
		ImageLoc val4 = new ImageLoc();
		((Image)(object)val4).ImageUrl = ResourceFilePath.GetResourceFileUrl((ResourceFileContext)3, "blank.gif");
		tableCell.Controls.Add((Control)(object)val4);
		tableRow.Cells.Add(tableCell);
		base.CreateChildControls();
	}

	protected override void RenderOneColumnTitle(int iColumn, StringBuilder sbReturn)
	{
		if (iColumn == 4)
		{
			if (m_iView != KeywordView.ReviewKeywords)
			{
				sbReturn.Append(SPHttpUtility.HtmlEncode(m_rgColumnDisplayNames[iColumn]));
			}
			else
			{
				sbReturn.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.SpecialTermList_ReviewDateColumn_Text)));
			}
			sbReturn.Append(" <img border=\"0\"  alt=\"Ascending\" src=\"");
			sbReturn.Append(SearchCommon.EncodeTrustedAttributeValueUrl(SafeGetResourceFileUrl((ResourceFileContext)3, "sortdown.gif")));
			sbReturn.Append("\">");
		}
		else
		{
			base.RenderOneColumnTitle(iColumn, sbReturn);
		}
	}

	protected override void CreateActionMenusTemplates()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		SpecialTermActionHandler specialTermActionHandler = new SpecialTermActionHandler();
		specialTermActionHandler.ID = "SpecialTermActionHandler";
		((Control)(object)this).Controls.Add(specialTermActionHandler);
		m_menu = new HtmlMenuLoc();
		((Control)(object)this).Controls.Add((Control)(object)m_menu);
		((Control)(object)m_menu).ID = "mnuSpecialTerm";
		HtmlMenuItemLoc val = new HtmlMenuItemLoc();
		((Control)(object)val).ID = "itmSpecialTermProperties";
		((HtmlMenuItem)val).ImageURL = ResourceFilePath.SharedImageUrl("EditItem.gif");
		specialTermActionHandler.HookupMenuItemToAction((HtmlMenuItem)(object)val, "edit");
		((HtmlMenuItem)val).Text = StringResourceManager.GetString(LocStringId.SearchAdminAction_Edit_Label);
		((HtmlMenu)m_menu).MenuItems.Add((HtmlMenuItem)(object)val);
		val = new HtmlMenuItemLoc();
		((Control)(object)val).ID = "itmDelete";
		((HtmlMenuItem)val).ImageURL = ResourceFilePath.SharedImageUrl("delete.gif");
		specialTermActionHandler.HookupMenuItemToAction((HtmlMenuItem)(object)val, "delete");
		((HtmlMenuItem)val).Text = StringResourceManager.GetString(LocStringId.SearchAdminAction_Delete_Label);
		((HtmlMenu)m_menu).MenuItems.Add((HtmlMenuItem)(object)val);
	}

	protected override string GenerateMenuButtonHtmlForItem(DataRow oneDataRow, int iRow, string strHtmlInECB)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		HtmlMenuButtonLoc val = new HtmlMenuButtonLoc();
		((Control)(object)val).ID = "ecb" + iRow;
		((HtmlMenuButton)val).MenuID = ((Control)(object)m_menu).ClientID;
		((HtmlMenuButton)val).ClickThruURL = "Keyword.aspx?k=" + SPHttpUtility.UrlKeyValueEncode((string)oneDataRow["Keyword"]);
		((HtmlMenuButton)val).Text = (string)oneDataRow["Keyword"];
		((HtmlMenuButton)val).Parameters.Add("Mode", "properties");
		((HtmlMenuButton)val).Parameters.Add("SpecialTermKeyword", HttpUtility.UrlEncode((string)oneDataRow["Keyword"]));
		return ((HtmlMenuButton)val).RenderAsHtml();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		string key = PrefixPartSpecificID("SpecialTermScripts");
		if (!((Control)(object)this).Page.ClientScript.IsClientScriptBlockRegistered(key))
		{
			StringBuilder stringBuilder = new StringBuilder(1024);
			stringBuilder.Append("\r\n<script language=\"javascript\">\r\nfunction ");
			stringBuilder.Append(PrefixPartSpecificID("OTBEK"));
			stringBuilder.Append("(event1) { \r\n  \r\n    ");
			stringBuilder.Append(IsIE5Plus ? "var kCode = String.fromCharCode(event1.keyCode);\r\n    if(kCode == \"\\n\" || kCode == \"\\r\")" : "if((event1.which == 10) || (event1.which == 13))");
			stringBuilder.Append("{   \r\n                var goButton =  document.getElementById('");
			stringBuilder.Append(m_btn.ClientID);
			stringBuilder.Append("');\r\n                goButton.click();\r\n                return false;\r\n    }                    \r\n    }   \r\n     function _spBodyOnLoad()\r\n     {\r\n          document.forms[0].elements['" + m_tb.ClientID + "'].focus();\r\n     }\r\n\r\n</script>");
			((Control)(object)this).Page.ClientScript.RegisterClientScriptBlock(((object)this).GetType(), key, stringBuilder.ToString());
		}
		((WebPart)this).OnPreRender(e);
	}

	internal override void PreRenderManagementControl()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected O, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected O, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected O, but got Unknown
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected O, but got Unknown
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Expected O, but got Unknown
		ToolBarButton val = new ToolBarButton();
		val.ImageUrl = ResourceFilePath.GetResourceFileUrl((ResourceFileContext)3, "newitem.gif");
		val.NavigateUrl = "Keyword.aspx";
		val.Text = StringResourceManager.GetString(LocStringId.SpecialTermList_Add_Text);
		val.ToolTip = StringResourceManager.GetString(LocStringId.SpecialTermList_Add_Text);
		ToolBarButton val2 = new ToolBarButton();
		val2.ImageUrl = ResourceFilePath.GetResourceFileUrl((ResourceFileContext)3, "refresh.gif");
		val2.AllowScriptInUrl = true;
		val2.NavigateUrl = "javascript:location.reload(true);";
		val2.Text = StringResourceManager.GetString(LocStringId.OWAWebPart_Refresh_Text);
		val2.ToolTip = StringResourceManager.GetString(LocStringId.OWAWebPart_Refresh_Text);
		m_ctrlManagementToolBar.Controls.Add((Control)(object)val);
		m_ctrlManagementToolBar.Controls.Add((Control)new ToolBarSeparator());
		m_ctrlManagementToolBar.Controls.Add((Control)(object)val2);
		ToolBarCenterSpace child = new ToolBarCenterSpace();
		m_ctrlManagementToolBar.Controls.Add((Control)(object)child);
		bool isUICultureRTL = SiteInfo.IsUICultureRTL;
		CURLBuilder val3 = new CURLBuilder(GetCurrentPageUrl().Split(s_split)[0]);
		val3.CopyAllParams();
		if (m_iStartAt > 1)
		{
			string iD = GenerateHtmlElementID("_pprev");
			ToolBarButton val4 = new ToolBarButton();
			val4.ImageAlignment = (ToolBarButtonImageAlignment)0;
			((Control)(object)val4).ID = iD;
			val4.ToolTipLocId = LocStringId.QueryBase_PeviousPage_Tooltip;
			int num = ((m_iStartAt <= 50) ? 1 : (m_iStartAt - 50));
			val4.ImageUrl = SafeGetResourceFileUrl((ResourceFileContext)3, isUICultureRTL ? "pnexton.gif" : "pprevon.gif");
			val4.AllowScriptInUrl = false;
			val3.SetParam("start", Convert.ToString(num, CultureInfo.CurrentCulture));
			val4.NavigateUrl = val3.URL;
			m_ctrlManagementToolBar.Controls.Add((Control)(object)val4);
		}
		if (m_iRows > 0)
		{
			ToolBarLabel val5 = new ToolBarLabel();
			val5.Text = Convert.ToString(m_iStartAt, NumberFormatInfo.CurrentInfo) + " - " + Convert.ToString(m_iStartAt + m_iRows - 1, NumberFormatInfo.CurrentInfo);
			m_ctrlManagementToolBar.Controls.Add((Control)(object)val5);
		}
		if (m_iNextStartAt > 0)
		{
			string iD2 = GenerateHtmlElementID("_pnext");
			ToolBarButton val6 = new ToolBarButton();
			((Control)(object)val6).ID = iD2;
			val6.ImageAlignment = (ToolBarButtonImageAlignment)1;
			val6.ToolTipLocId = LocStringId.QueryBase_NextPage_Tooltip;
			val6.ImageUrl = SafeGetResourceFileUrl((ResourceFileContext)3, isUICultureRTL ? "pprevon.gif" : "pnexton.gif");
			val6.AllowScriptInUrl = false;
			val3.SetParam("start", Convert.ToString(m_iNextStartAt, NumberFormatInfo.CurrentInfo));
			val6.NavigateUrl = val3.URL;
			m_ctrlManagementToolBar.Controls.Add((Control)(object)val6);
		}
	}

	protected override object IssueQuery(string strQuery, int startRowIndex, int endRowIndex)
	{
		if (m_OnInitError != null)
		{
			m_error.AddMessage(QueryUIError.ErrorLevel.Fatal, m_OnInitError);
			throw new ArgumentException(m_OnInitError);
		}
		try
		{
			KeywordCollection filteredKeywords = specialTermManager.GetFilteredKeywords(m_iView, m_iFilter, m_keyword);
			DataSet dataSet = ConvertSpecialTermCollectionToDataSet(filteredKeywords);
			m_iRows = dataSet.Tables[0].Rows.Count;
			return dataSet;
		}
		catch (Exception ex)
		{
			m_error.AddMessage(QueryUIError.ErrorLevel.Fatal, ex.Message);
			throw;
		}
	}

	private static string GetCurrentPageUrl()
	{
		return StringUtils.ConcatUrls(SPContext.Current.Web.ServerRelativeUrl, "/_layouts/listkeywords.aspx");
	}

	private DataSet ConvertSpecialTermCollectionToDataSet(KeywordCollection stc)
	{
		DataSet dataSet = new DataSet();
		DataTable dataTable = new DataTable();
		dataSet.Tables.Add(dataTable);
		DataColumn column = new DataColumn("Keyword");
		dataTable.Columns.Add(column);
		column = new DataColumn("BestBets");
		dataTable.Columns.Add(column);
		column = new DataColumn("Synonyms");
		dataTable.Columns.Add(column);
		column = new DataColumn("Contact");
		dataTable.Columns.Add(column);
		column = new DataColumn("Date");
		dataTable.Columns.Add(column);
		int num = 0;
		m_iRows = 0;
		SPWeb web = SPContext.GetContext(HttpContext.Current).Web;
		foreach (Keyword item in stc)
		{
			num++;
			if (num < m_iStartAt)
			{
				continue;
			}
			if (m_iRows + 1 > 50)
			{
				m_iNextStartAt = num;
				break;
			}
			m_iRows++;
			DataRow dataRow = dataTable.NewRow();
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			bool flag = true;
			bool flag2 = true;
			foreach (BestBet bestBet in item.BestBets)
			{
				if (!flag)
				{
					stringBuilder.Append(";");
				}
				else
				{
					flag = false;
				}
				if (bestBet.Title != null)
				{
					stringBuilder.Append(bestBet.Title);
				}
				else
				{
					stringBuilder.Append("[null]");
				}
				if (stringBuilder.Length > 88)
				{
					stringBuilder.Length = 88;
					stringBuilder.Append("...");
					break;
				}
			}
			foreach (Synonym synonym in item.Synonyms)
			{
				if (!flag2)
				{
					stringBuilder2.Append(";");
				}
				else
				{
					flag2 = false;
				}
				stringBuilder2.Append(synonym.Term);
				if (stringBuilder2.Length > 88)
				{
					stringBuilder2.Length = 88;
					stringBuilder2.Append("...");
					break;
				}
			}
			dataRow["Keyword"] = item.Term;
			dataRow["BestBets"] = stringBuilder.ToString();
			dataRow["Synonyms"] = stringBuilder2.ToString();
			dataRow["Contact"] = item.Contact;
			if (m_iView != KeywordView.ReviewKeywords)
			{
				if (item.EndDate.Date != DateTime.MaxValue.Date)
				{
					dataRow["Date"] = SPUtility.FormatDate(web, item.EndDate, (SPDateFormat)0);
				}
				else
				{
					dataRow["Date"] = StringResourceManager.GetString(LocStringId.SpecialTermList_NeverExpires_Text);
				}
			}
			else
			{
				dataRow["Date"] = SPUtility.FormatDate(web, item.ReviewDate, (SPDateFormat)0);
			}
			dataTable.Rows.Add(dataRow);
		}
		return dataSet;
	}

	private void AddItemsToDropDown()
	{
		ListItem item = new ListItem(StringResourceManager.GetString(LocStringId.SpecialTermList_FilterKeyword_Text), Convert.ToString(0, NumberFormatInfo.CurrentInfo));
		ListItem item2 = new ListItem(StringResourceManager.GetString(LocStringId.SpecialTermList_FilterSynonyms_Text), Convert.ToString(1, NumberFormatInfo.CurrentInfo));
		ListItem item3 = new ListItem(StringResourceManager.GetString(LocStringId.SpecialTermList_FilterBBTitle_Text), Convert.ToString(2, NumberFormatInfo.CurrentInfo));
		ListItem item4 = new ListItem(StringResourceManager.GetString(LocStringId.SpecialTermList_FilterBBUrl_Text), Convert.ToString(3, NumberFormatInfo.CurrentInfo));
		ListItem item5 = new ListItem(StringResourceManager.GetString(LocStringId.SpecialTermList_FilterContact_Text), Convert.ToString(4, NumberFormatInfo.CurrentInfo));
		m_ddl.Items.Add(item);
		m_ddl.Items.Add(item2);
		m_ddl.Items.Add(item3);
		m_ddl.Items.Add(item4);
		m_ddl.Items.Add(item5);
		m_ddl.SelectedIndex = (int)m_iFilter;
	}
}
