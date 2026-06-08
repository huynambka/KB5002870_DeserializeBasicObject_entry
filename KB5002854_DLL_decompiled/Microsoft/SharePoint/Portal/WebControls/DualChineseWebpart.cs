using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:SearchBoxEx")]
public class DualChineseWebpart : SearchBoxEx, IDesignTimeHtmlProvider, INamingContainer
{
	private CheckBox m_checkboxConvert;

	private DualChineseDropDownModes m_dcScope;

	private bool m_dcConvert = true;

	private bool _bChs;

	private readonly string _strScopeBoth = SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.DualChinese_SearchWP_DDScope_Both);

	private readonly string _strScopeTC = SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.DualChinese_SearchWP_DDScope_TC);

	private readonly string _strScopeSC = SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.DualChinese_SearchWP_DDSCope_SC);

	private QueryLanguage _queryLanguage;

	[Browsable(true)]
	[DefaultValue(DualChineseDropDownModes.BothChinese)]
	[Resources("SearchBox_DDMode", "SearchBox_ScopeDD", "SearchBox_DDMode_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public DualChineseDropDownModes dualChineseDropDownMode
	{
		get
		{
			return m_dcScope;
		}
		set
		{
			m_dcScope = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(QueryLanguage.ByBrowser)]
	[Resources("DualChineseSearch_NAME_TEXT", "DualChineseSearch_CATE_TEXT", "DualChineseSearch_DESC_TEXT")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public QueryLanguage CurrentQueryLanguage
	{
		get
		{
			return _queryLanguage;
		}
		set
		{
			_queryLanguage = value;
		}
	}

	[Browsable(false)]
	public new bool ShowQuerySuggestions
	{
		get
		{
			return base.ShowQuerySuggestions;
		}
		set
		{
			base.ShowQuerySuggestions = value;
		}
	}

	[Browsable(false)]
	public new int QuerySuggestionsMinimumPrefixLength
	{
		get
		{
			return base.QuerySuggestionsMinimumPrefixLength;
		}
		set
		{
			base.QuerySuggestionsMinimumPrefixLength = value;
		}
	}

	[Browsable(false)]
	public new int QuerySuggestionsCompletionInterval
	{
		get
		{
			return base.QuerySuggestionsCompletionInterval;
		}
		set
		{
			base.QuerySuggestionsCompletionInterval = value;
		}
	}

	[Browsable(false)]
	public new int QuerySuggestionsCompletionSetCount
	{
		get
		{
			return base.QuerySuggestionsCompletionSetCount;
		}
		set
		{
			base.QuerySuggestionsCompletionSetCount = value;
		}
	}

	[Browsable(false)]
	public new string TextBeforeTextBox
	{
		get
		{
			return base.TextBeforeTextBox;
		}
		set
		{
			base.TextBeforeTextBox = value;
		}
	}

	[Browsable(false)]
	public new string AppQueryTerms
	{
		get
		{
			return base.AppQueryTerms;
		}
		set
		{
			base.AppQueryTerms = value;
		}
	}

	[Browsable(false)]
	public new string AppQueryTermsLabel
	{
		get
		{
			return base.AppQueryTermsLabel;
		}
		set
		{
			base.AppQueryTermsLabel = value;
		}
	}

	[Browsable(false)]
	public new string QueryPromptString
	{
		get
		{
			return base.QueryPromptString;
		}
		set
		{
			base.QueryPromptString = value;
		}
	}

	[Browsable(false)]
	public new bool AppendToQuery
	{
		get
		{
			return base.AppendToQuery;
		}
		set
		{
			base.AppendToQuery = value;
		}
	}

	[Browsable(false)]
	public new DropDownModesEx DropDownModeEx
	{
		get
		{
			return base.DropDownModeEx;
		}
		set
		{
			base.DropDownModeEx = value;
		}
	}

	[Browsable(false)]
	public new string TextBeforeDropDown
	{
		get
		{
			return base.TextBeforeDropDown;
		}
		set
		{
			base.TextBeforeDropDown = value;
		}
	}

	protected override void OnLoad(object sender, EventArgs e)
	{
		string text = ((Control)(object)this).Page.Request.QueryString["dcs"];
		if (!string.IsNullOrEmpty(text))
		{
			m_dcScope = (DualChineseDropDownModes)int.Parse(text);
		}
		m_dcConvert = true;
		text = ((Control)(object)this).Page.Request.QueryString["dcc"];
		if (!string.IsNullOrEmpty(text))
		{
			m_dcConvert = false;
		}
		_bChs = IsChs();
		text = ((Control)(object)this).Page.Request.QueryString["dcq"];
		if (!string.IsNullOrEmpty(text))
		{
			_bChs = true;
		}
		base.OnLoad(sender, e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f0: Expected O, but got Unknown
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Expected O, but got Unknown
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Expected O, but got Unknown
		((WebPartLoc)this).StopProcessingRequestIfNotNeeded();
		if (base.NothingShouldBeRendered)
		{
			return;
		}
		try
		{
			bool flag = SiteInfo.IsUICultureRTL;
			if (((Panel)(object)this).Direction == ContentDirection.RightToLeft)
			{
				flag = true;
			}
			string value = SearchCommon.TrimAndChopStringBySize(m_strKSFromPostOrGetOverride, 200);
			Table table = new Table();
			table.Attributes.Add("class", base.SearchBoxTableClass + " ms-sbtable-ex s4-search");
			table.Attributes.Add("cellpadding", "0");
			table.Attributes.Add("cellspacing", "0");
			((Control)(object)this).Controls.Add(table);
			TableRow tableRow = new TableRow();
			tableRow.Attributes.Add("class", "ms-sbrow");
			table.Rows.Add(tableRow);
			TableCell tableCell = new TableCell();
			tableCell.Attributes.Add("class", "ms-sbscopes ms-sbcell");
			tableRow.Cells.Add(tableCell);
			m_ddlScopes = new DropDownList();
			m_ddlScopes.AutoPostBack = false;
			m_ddlScopes.ID = "TCSCSBScopesDDL";
			m_ddlScopes.Attributes.Add("class", "ms-sbscopes");
			m_ddlScopes.ToolTip = SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_SearchScopeDropDownToolTip_Text);
			m_ddlScopes.EnableViewState = false;
			if (base.DropDownWidth != 0)
			{
				m_ddlScopes.Style.Add("width", base.DropDownWidth + "px");
			}
			m_ddlScopes.Items.Add(new ListItem(_strScopeBoth));
			m_ddlScopes.Items.Add(new ListItem(_strScopeTC));
			m_ddlScopes.Items.Add(new ListItem(_strScopeSC));
			tableCell.Controls.Add(m_ddlScopes);
			tableCell = new TableCell();
			tableCell.Attributes.Add("class", "ms-sbcell");
			tableRow.Cells.Add(tableCell);
			m_searchKeyWordTextBox = new TextBox();
			m_searchKeyWordTextBox.Style.Add("width", base.TextBoxWidth + "px");
			m_searchKeyWordTextBox.MaxLength = 200;
			m_searchKeyWordTextBox.Attributes.Add("class", "ms-sbplain");
			tableCell.Controls.Add(m_searchKeyWordTextBox);
			m_searchKeyWordTextBox.ID = PrefixPartSpecificID("InputKeywords");
			string locResourceString = SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_KeywordTextBoxToolTip_Text);
			m_searchKeyWordTextBox.Attributes.Add("alt", locResourceString);
			m_searchKeyWordTextBox.ToolTip = locResourceString;
			m_searchKeyWordTextBox.EnableViewState = false;
			m_searchKeyWordTextBox.Attributes.Add("onkeypress", string.Format(CultureInfo.CurrentCulture, "javascript:return {0}(event);", new object[1] { PrefixPartSpecificID("OSBEK") }));
			m_searchKeyWordTextBox.AccessKey = SearchCommon.GetLocResourceString(LocStringId.ResultMgmt_ToggleAdvControls_AccessKey);
			if (base.ShouldTakeFocusIfEmpty && string.IsNullOrEmpty(value) && SPContext.Current != null && !SPContext.Current.IsDesignTime)
			{
				m_searchKeyWordTextBox.Focus();
			}
			ImageLoc val = null;
			if (flag)
			{
				if (base.GoImageUrlRTL != null && base.GoImageUrlRTL.Length > 0)
				{
					val = new ImageLoc();
					((Image)(object)val).ImageUrl = base.GoImageUrlRTL;
					if (base.GoImageActiveUrlRTL != null && base.GoImageActiveUrlRTL.Length != 0)
					{
						((WebControl)(object)val).Attributes.Add("onmouseover", "this.src='" + base.GoImageActiveUrlRTL + "'");
						((WebControl)(object)val).Attributes.Add("onmouseout", "this.src='" + base.GoImageUrlRTL + "'");
						((WebControl)(object)val).Attributes.Add("class", "srch-gosearchimg");
					}
				}
			}
			else if (base.GoImageUrl != null && base.GoImageUrl.Length > 0)
			{
				val = new ImageLoc();
				((Image)(object)val).ImageUrl = base.GoImageUrl;
				if (base.GoImageActiveUrl != null && base.GoImageActiveUrl.Length != 0)
				{
					((WebControl)(object)val).Attributes.Add("onmouseover", "this.src='" + base.GoImageActiveUrl + "'");
					((WebControl)(object)val).Attributes.Add("onmouseout", "this.src='" + base.GoImageUrl + "'");
					((WebControl)(object)val).Attributes.Add("class", "srch-gosearchimg");
				}
			}
			if (val != null)
			{
				tableCell = new TableCell();
				tableCell.Attributes.Add("class", "ms-sbgo ms-sbcell");
				tableRow.Cells.Add(tableCell);
				string locResourceString2 = SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_SearchButtonToolTip_Text);
				m_hlink = new HyperLinkLoc();
				m_hlink.AllowScriptInUrl = true;
				((WebControl)(object)m_hlink).ToolTip = locResourceString2;
				((Control)(object)m_hlink).ID = PrefixPartSpecificID("go");
				((Control)(object)m_hlink).EnableViewState = false;
				((WebControl)(object)val).Attributes.Add("alt", locResourceString2);
				((WebControl)(object)val).ToolTip = locResourceString2;
				((Control)(object)m_hlink).Controls.Add((Control)(object)val);
				tableCell.Controls.Add((Control)(object)m_hlink);
			}
			tableCell = new TableCell();
			tableCell.Attributes.Add("class", "ms-sbLastcell");
			tableRow.Cells.Add(tableCell);
			tableRow = new TableRow();
			tableRow.Attributes.Add("class", "ms-sbrow");
			table.Rows.Add(tableRow);
			tableCell = new TableCell();
			tableCell.Attributes.Add("class", "ms-descriptiontext ms-sbcell");
			tableCell.Attributes.Add("colspan", "3");
			tableRow.Cells.Add(tableCell);
			m_checkboxConvert = new CheckBox();
			m_checkboxConvert.AutoPostBack = false;
			m_checkboxConvert.ID = "TCSCSBCCB";
			m_checkboxConvert.EnableViewState = false;
			m_checkboxConvert.InputAttributes.Add("style", "width: auto !important;");
			tableCell.Controls.Add(m_checkboxConvert);
			if (_bChs)
			{
				m_checkboxConvert.Text = SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.DualChineseSearch_TC_TO_SC);
			}
			else
			{
				m_checkboxConvert.Text = SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.DualChineseSearch_SC_TO_TC);
			}
			tableCell = new TableCell();
			tableCell.Attributes.Add("class", "ms-sbLastcell");
			tableRow.Cells.Add(tableCell);
			SetControlState();
		}
		catch (Exception ex)
		{
			m_error.AddMessage(QueryUIError.ErrorLevel.Fatal, "");
			m_error.AddMessage(QueryUIError.ErrorLevel.Info, ex.ToString());
			ULS.SendTraceTag(1684943973u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception in DualChineseWebpart::CreateChildControls:" + ex.GetType());
		}
	}

	protected override void OnPreRender(object sender, EventArgs e)
	{
		((WebPartLoc)this).StopProcessingRequestIfNotNeeded();
		if (base.NothingShouldBeRendered || m_error.IsFatal)
		{
			return;
		}
		try
		{
			string format = "'{0}'";
			string text = PrefixPartSpecificID("Submit");
			if (!((Control)(object)this).Page.ClientScript.IsStartupScriptRegistered(text))
			{
				StringBuilder stringBuilder = new StringBuilder(1024);
				stringBuilder.Append("<script type=\"text/javascript\" language=\"JavaScript\" defer>\r\n<!--\r\n");
				stringBuilder.Append("function ");
				stringBuilder.Append(text);
				stringBuilder.Append("(){var k = document.forms[0].elements[");
				stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, format, new object[1] { m_searchKeyWordTextBox.ClientID }));
				stringBuilder.Append("].value;k = k.replace(/\\s*$/,'');if(k == ''){alert('");
				stringBuilder.Append(SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.Search_Missing_Keywords));
				stringBuilder.Append("');if(null != event){event.returnValue=false;return false;}else return;}var sch = '?");
				stringBuilder.Append("k");
				stringBuilder.Append("=' + encodeURIComponent(k);var d = document.forms[0].elements[");
				stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, format, new object[1] { m_ddlScopes.ClientID }));
				stringBuilder.Append("];if(d != null){sch += '&");
				stringBuilder.Append("dcs");
				stringBuilder.Append("=' + d.selectedIndex.toString();}var r = document.forms[0].elements[");
				stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, format, new object[1] { m_checkboxConvert.ClientID }));
				stringBuilder.Append("];if(r != null && !r.checked){sch += '&");
				stringBuilder.Append("dcc");
				stringBuilder.Append("=1';}");
				if (_bChs)
				{
					stringBuilder.Append("sch += '&");
					stringBuilder.Append("dcq");
					stringBuilder.Append("=1';");
				}
				stringBuilder.Append("var F = document.forms[0];try{external.AutoCompleteSaveForm(F);}catch(err){}window.location = '");
				SPWeb web = SPContext.Current.Web;
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode((web != null) ? StringUtils.ConcatUrls(web.ServerRelativeUrl, base.SearchResultPageURL) : base.SearchResultPageURL));
				stringBuilder.Append("' + sch;try{if(null != event)event.returnValue=false;}catch(err){}return;");
				stringBuilder.Append("}\r\n// -->\r\n</script>");
				((Control)(object)this).Page.ClientScript.RegisterStartupScript(((object)this).GetType(), text, stringBuilder.ToString());
			}
			base.OnPreRender(sender, e);
		}
		catch (Exception ex)
		{
			m_error.AddMessage(QueryUIError.ErrorLevel.Fatal, "");
			m_error.AddMessage(QueryUIError.ErrorLevel.Info, ex.ToString());
			ULS.SendTraceTag(1684943974u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception in DualChineseWebpart::OnPreRender:" + ex.GetType());
		}
	}

	protected void SetControlState()
	{
		if (m_ddlScopes != null)
		{
			m_ddlScopes.SelectedIndex = (int)m_dcScope;
		}
		if (m_checkboxConvert != null)
		{
			m_checkboxConvert.Checked = m_dcConvert;
		}
	}

	private bool IsChs()
	{
		string text = HttpContext.Current.Request.ServerVariables["HTTP_ACCEPT_LANGUAGE"];
		string[] array = text.ToLower().Split(',', ';');
		bool result = false;
		string text2 = "";
		string[] array2 = array;
		foreach (string text3 in array2)
		{
			switch (text3)
			{
			case "zh-tw":
			case "zh-cn":
			case "zh-hk":
			case "zh-sg":
			case "zh-mo":
			case "zh-zh":
				break;
			default:
				continue;
			}
			text2 = text3;
			break;
		}
		switch (_queryLanguage)
		{
		case QueryLanguage.ByBrowser:
			result = text2.Equals("zh-cn") || text2.Equals("zh-sg");
			break;
		case QueryLanguage.TraditionalChinese:
			result = false;
			break;
		case QueryLanguage.SimplifiedChinese:
			result = true;
			break;
		}
		return result;
	}
}
