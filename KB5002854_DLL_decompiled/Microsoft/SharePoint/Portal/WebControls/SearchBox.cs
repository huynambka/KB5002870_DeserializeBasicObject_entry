using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml.Serialization;
using Microsoft.Office.Server.Search;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:sharepoint:portal:SearchBox")]
public class SearchBox : CacheableWebPart, IDesignTimeHtmlProvider
{
	private static readonly string m_strGoBCCSScriptName = "OGBCLS";

	private static readonly string m_strSearchAdvancedScriptName = "OSA";

	private static readonly string m_strTransImage = ResourceFilePath.GetResourceFileUrl((ResourceFileContext)3, "trans.gif");

	private static readonly string m_strTransImageEncoded = SearchCommon.EncodeTrustedAttributeValueUrl(m_strTransImage);

	private HtmlInputHidden m_searchWithInContextHidden;

	private string m_strAdditionalScopeHiddenName;

	private string m_strAdditionalScopeHiddenValue;

	private string m_strAdditionalScopeName;

	private bool HasAdditionalScope;

	private string m_strHiddenContextSensitiveScopeRealName;

	private string m_strContextSensitiveScopeRealName;

	private bool IsIE5Plus;

	private bool IsIE;

	private bool IsNS7Plus;

	private bool m_bShowAdvancedControl;

	private bool HasSearchRight;

	private TextBox m_searchKeyWordTextBox;

	private DropDownList m_ddlScopes;

	private SearchCommon.SearchScopeDescriptor[] m_rgScopeDescriptors;

	internal string m_strUniqueNamePrefix;

	internal QueryUIError m_error;

	private string m_strKSFromPostOrGetOverride;

	private string m_strScopeFromGetOverride;

	private bool _EnableCache;

	private string _SearchResultPageURL = "";

	private bool _CompactMode;

	private bool _SupportThemes;

	private int _ContextSensitiveScopeType;

	private string _PromptText = "";

	private string _SearchBoxTableClass = "ms-sbtable ms-searchform";

	private bool NothingShouldBeRendered
	{
		get
		{
			if (HasSearchRight && ((WebPartLoc)this).UnderPortalSite)
			{
				if (CompactMode)
				{
					return ContextSensitiveScopeType != 0;
				}
				return false;
			}
			return true;
		}
	}

	[Browsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool EnableCache
	{
		get
		{
			return _EnableCache;
		}
		set
		{
			_EnableCache = value;
		}
	}

	[Browsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string SearchResultPageURL
	{
		get
		{
			return _SearchResultPageURL;
		}
		set
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected O, but got Unknown
			if ("SEARCH_HOME" == value)
			{
				CURLBuilder val = new CURLBuilder((ResourceFileContext)24, (EPage)9);
				val.RemoveParam((EURLParam)0);
				_SearchResultPageURL = val.URL;
			}
			else
			{
				_SearchResultPageURL = value;
			}
			if (!SPUrlUtility.IsProtocolAllowed(_SearchResultPageURL))
			{
				_SearchResultPageURL = "";
				throw new ArgumentException(StringResourceManager.GetString(LocStringId.Exception_SearchBox_cs0));
			}
		}
	}

	private string SiteName
	{
		get
		{
			if (((Control)(object)this).ViewState["_SiteName"] == null)
			{
				return string.Empty;
			}
			return ((Control)(object)this).ViewState["_SiteName"].ToString();
		}
		set
		{
			((Control)(object)this).ViewState["_SiteName"] = value;
		}
	}

	protected override string CacheKey
	{
		get
		{
			if (IsIE5Plus)
			{
				return "__SPS_Page_Output_Cache_ForIE5Up__";
			}
			if (IsIE)
			{
				return "__SPS_Page_Output_Cache_ForIE4__";
			}
			if (IsNS7Plus)
			{
				return "__SPS_Page_Output_Cache_ForNS7Up__";
			}
			return "__SPS_Page_Output_Cache_ForNS__";
		}
	}

	[Browsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string SearchScopes
	{
		get
		{
			return string.Empty;
		}
		set
		{
		}
	}

	[Browsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string DefaultScopes
	{
		get
		{
			return string.Empty;
		}
		set
		{
		}
	}

	[Browsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool CompactMode
	{
		get
		{
			return _CompactMode;
		}
		set
		{
			_CompactMode = value;
		}
	}

	[Browsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool SupportThemes
	{
		get
		{
			return _SupportThemes;
		}
		set
		{
			_SupportThemes = value;
		}
	}

	[Browsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public int ContextSensitiveScopeType
	{
		get
		{
			return _ContextSensitiveScopeType;
		}
		set
		{
			_ContextSensitiveScopeType = value;
		}
	}

	protected bool SupportContextSensitiveScope => false;

	[Browsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string PromptText
	{
		get
		{
			return _PromptText;
		}
		set
		{
			_PromptText = value;
		}
	}

	[Browsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public LocStringId PromptTextLocId
	{
		get
		{
			return LocStringId.ResultMgmt_HideAdvControls_Label;
		}
		set
		{
			PromptText = SearchCommon.GetLocResourceString(value);
		}
	}

	[Browsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string SearchBoxTableClass
	{
		get
		{
			return _SearchBoxTableClass;
		}
		set
		{
			_SearchBoxTableClass = value;
		}
	}

	private string PrefixPartSpecificID(string str)
	{
		return m_strUniqueNamePrefix + str;
	}

	public SearchBox()
	{
		((WebPart)this).UseDefaultStyles = false;
		m_error = new QueryUIError();
		HasSearchRight = true;
	}

	protected void DetermineTemplateMode()
	{
		PageInfo pageInfo = PageInfo.GetPageInfo();
		pageInfo.GetEffectiveCategoryId(Guid.Empty);
		((WebPartLoc)this).TemplateMode = false;
	}

	protected override void OnInit(object sender, EventArgs e)
	{
		((WebPartLoc)this).StopProcessingRequestIfNotNeeded();
		if (NothingShouldBeRendered)
		{
			return;
		}
		try
		{
			DetermineTemplateMode();
			if (((WebPartLoc)this).TemplateMode)
			{
				return;
			}
			IsIE5Plus = SearchCommon.IsIE5Plus(((Control)(object)this).Page.Request.Browser);
			IsIE = SearchCommon.IsBrowserIE(((Control)(object)this).Page.Request.Browser);
			IsNS7Plus = SearchCommon.IsBrowserNS7Plus(((Control)(object)this).Page.Request.Browser);
			m_bShowAdvancedControl = SearchCommon.ShouldShowAdvancedSearchControl(((Control)(object)this).Page);
			m_strUniqueNamePrefix = "S" + SearchCommon.HashString(((Control)(object)this).UniqueID) + "_";
			m_strHiddenContextSensitiveScopeRealName = PrefixPartSpecificID("SPSCSSRNHC");
			m_strAdditionalScopeHiddenName = PrefixPartSpecificID("SPSSBASHC");
			string text = ((Control)(object)this).Page.Request.Form["MSSPSKeywordScopeFrom"];
			if (text != null && text != "None")
			{
				char[] array = new char[1];
				char[] array2 = new char[1];
				char[] array3 = new char[1];
				array[0] = '=';
				array2[0] = ',';
				array3[0] = ';';
				string[] array4 = text.Split(array3);
				for (int i = 0; i < array4.Length; i++)
				{
					string text2 = array4[i].Trim();
					if (!(string.Empty != text2))
					{
						continue;
					}
					string[] array5 = text2.Split(array);
					if (array5.Length > 1)
					{
						switch (array5[0])
						{
						case "SiteName":
							SiteName = SearchCommon.DecodeForHtmlStringArray(array5[1]);
							break;
						case "SearchScopes":
							SearchScopes = SearchCommon.DecodeForHtmlStringArray(array5[1]);
							break;
						case "DefaultScopes":
							DefaultScopes = SearchCommon.DecodeForHtmlStringArray(array5[1]);
							break;
						case "SBoxId":
							m_strKSFromPostOrGetOverride = ((Control)(object)this).Page.Request.Form[array5[1]];
							break;
						}
					}
				}
				m_strAdditionalScopeHiddenValue = ((Control)(object)this).Page.Request.Form[m_strAdditionalScopeHiddenName];
			}
			else if (((Control)(object)this).Page.Request.HttpMethod.ToUpper(CultureInfo.InvariantCulture) == "GET")
			{
				if (((Control)(object)this).Page.Request.QueryString["sn"] != null)
				{
					SiteName = ((Control)(object)this).Page.Request.QueryString["sn"];
				}
				if (((Control)(object)this).Page.Request.QueryString["k"] != null)
				{
					m_strKSFromPostOrGetOverride = ((Control)(object)this).Page.Request.QueryString["k"];
				}
				if (((Control)(object)this).Page.Request.QueryString["s"] != null)
				{
					m_strScopeFromGetOverride = ((Control)(object)this).Page.Request.QueryString["s"];
					if (m_strScopeFromGetOverride == null)
					{
						m_strScopeFromGetOverride = string.Empty;
					}
				}
				if (((Control)(object)this).Page.Request.QueryString["ct"] != null)
				{
					m_strAdditionalScopeHiddenValue = ((Control)(object)this).Page.Request.Url.Query;
				}
			}
			HasAdditionalScope = false;
			if ("" == SearchResultPageURL && m_strAdditionalScopeHiddenValue != null && string.Empty != m_strAdditionalScopeHiddenValue)
			{
				Hashtable hashtable = SearchCommon.SplitDecodeUrlParamString(m_strAdditionalScopeHiddenValue);
				if (hashtable.Contains("ct"))
				{
					HasAdditionalScope = false;
					m_strAdditionalScopeName = string.Empty;
				}
			}
		}
		catch (Exception ex)
		{
			m_error.AddMessage(QueryUIError.ErrorLevel.Info, ex.ToString());
		}
	}

	protected override void OnLoad(object sender, EventArgs e)
	{
		((WebPartLoc)this).StopProcessingRequestIfNotNeeded();
		((WebPartLoc)this).OnLoad(sender, e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Expected O, but got Unknown
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Expected O, but got Unknown
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Expected O, but got Unknown
		//IL_0825: Unknown result type (might be due to invalid IL or missing references)
		//IL_082b: Expected O, but got Unknown
		//IL_086a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0871: Expected O, but got Unknown
		((WebPartLoc)this).StopProcessingRequestIfNotNeeded();
		if (NothingShouldBeRendered)
		{
			return;
		}
		try
		{
			bool isUICultureRTL = SiteInfo.IsUICultureRTL;
			if (((WebPartLoc)this).TemplateMode)
			{
				return;
			}
			m_rgScopeDescriptors = SearchCommon.GetScopeCatalogs(SiteName, SearchScopes, DefaultScopes, bNeedQPCatalogScopes: false, null, HttpContext.Current.Cache);
			Table table = new Table();
			((Control)(object)this).Controls.Add(table);
			table.Attributes.Add("width", "100%");
			table.Attributes.Add("cellspacing", "0");
			table.Attributes.Add("cellpadding", "0");
			TableRow tableRow = new TableRow();
			tableRow.Attributes.Add("class", "ms-sbrow");
			if (CompactMode)
			{
				tableRow.VerticalAlign = VerticalAlign.Bottom;
			}
			table.Rows.Add(tableRow);
			ListItem listItem = null;
			if (HasAdditionalScope)
			{
				listItem = new ListItem(m_strAdditionalScopeName, " SPECIALSCOPE_ ");
			}
			HyperLinkLoc val;
			TableCell tableCell;
			if (!CompactMode)
			{
				tableCell = new TableCell();
				tableCell.Attributes.Add("class", SearchBoxTableClass + " ms-sbcellwhite100");
				tableRow.Cells.Add(tableCell);
				tableCell = new TableCell();
				if (SupportThemes)
				{
					if (StringSupport.StringCompareInvariantCulture(HttpContext.Current.Request.Browser.Type, "Netscape6", ignoreCase: true) == 0)
					{
						tableCell.Attributes.Add("class", SearchBoxTableClass);
						tableCell.Controls.Add(new LiteralControl("<img src=\"" + m_strTransImageEncoded + "\" height=1 width=1>"));
					}
					else
					{
						tableCell.Controls.Add(new LiteralControl("\r\n<table border=0 cellspacing=0 cellpadding=0 height=\"100%\" width=10>\r\n<tr height=1><td class=\"" + HttpEncodingUtility.HtmlAttributeEncode(SearchBoxTableClass) + "\" colspan=3 width=10><img src=\"" + m_strTransImageEncoded + "\" height=1 width=10></td></tr>\r\n<tr height=2><td width=2></td><td colspan=2 width=8 class=\"" + HttpEncodingUtility.HtmlAttributeEncode(SearchBoxTableClass) + "\"><img src=\"" + m_strTransImageEncoded + "\" height=2 width=8></td></tr>\r\n<tr height=\"100%\"><td width=2></td><td width=1></td><td width=7 class=\"" + HttpEncodingUtility.HtmlAttributeEncode(SearchBoxTableClass) + "\"><img src=\"" + m_strTransImageEncoded + "\" height=\"100%\" width=7></td></tr>\r\n</table>\r\n"));
					}
				}
				else
				{
					tableCell.Attributes.Add("class", isUICultureRTL ? "ms-sbtopcornerRTL" : "ms-sbtopcorner");
					tableRow.Cells.Add(tableCell);
					Image image = new Image();
					image.ImageUrl = m_strTransImage;
					image.Width = 12;
					image.Attributes.Add("alt", "");
					tableCell.Controls.Add(image);
				}
				tableRow.Cells.Add(tableCell);
				string locResourceString = SearchCommon.GetLocResourceString(m_bShowAdvancedControl ? LocStringId.ResultMgmt_HideAdvControls_Label : LocStringId.ResultMgmt_ShowAdvControls_Label);
				tableCell = new TableCell();
				tableCell.Attributes.Add("class", SearchBoxTableClass);
				tableCell.Attributes.Add("nowrap", "");
				val = new HyperLinkLoc();
				val.AllowScriptInUrl = true;
				val.NavigateUrl = "javascript:" + PrefixPartSpecificID(m_strSearchAdvancedScriptName) + "()";
				((WebControl)(object)val).AccessKey = SearchCommon.GetLocResourceString(LocStringId.ResultMgmt_ToggleAdvControls_AccessKey);
				((WebControl)(object)val).ToolTip = locResourceString;
				ImageLoc val2 = new ImageLoc();
				((WebControl)(object)val2).ToolTip = locResourceString;
				((Image)(object)val2).ImageUrl = ResourceFilePath.GetResourceFileUrl((ResourceFileContext)3, "SPSSearch2.gif");
				((WebControl)(object)val2).Style.Add("cursor", "hand");
				((WebControl)(object)val2).Style.Add("align", "bottom");
				((WebControl)(object)val2).Attributes.Add("alt", locResourceString);
				((Control)(object)val).Controls.Add((Control)(object)val2);
				tableCell.Controls.Add((Control)(object)val);
				tableRow.Cells.Add(tableCell);
				if (!m_bShowAdvancedControl)
				{
					tableCell = new TableCell();
					tableCell.Attributes.Add("class", SearchBoxTableClass);
					tableCell.Attributes.Add("style", "padding-left:\t4px");
					tableRow.Cells.Add(tableCell);
					m_ddlScopes = new DropDownList();
					m_ddlScopes.AutoPostBack = false;
					m_ddlScopes.ID = "SBScopesDDL";
					if (!_SupportThemes)
					{
						m_ddlScopes.Attributes.Add("class", "ms-sbdropdown ms-descriptiontext");
					}
					else
					{
						m_ddlScopes.Attributes.Add("class", "ms-sbdropdown");
					}
					string locResourceString2 = SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_SearchScopeDropDownToolTip_Text);
					m_ddlScopes.ToolTip = locResourceString2;
					m_ddlScopes.Attributes.Add("Title", locResourceString2);
					m_ddlScopes.EnableViewState = false;
					if (m_rgScopeDescriptors != null)
					{
						for (int i = 0; i < m_rgScopeDescriptors.Length; i++)
						{
							ListItem item = new ListItem(m_rgScopeDescriptors[i].strScopeName, m_rgScopeDescriptors[i].strScopeID);
							m_ddlScopes.Items.Add(item);
						}
					}
					if (listItem != null)
					{
						m_ddlScopes.Items.Add(listItem);
					}
					tableCell.Controls.Add(m_ddlScopes);
				}
			}
			tableCell = new TableCell();
			tableCell.Attributes.Add("style", "padding-left:\t4px");
			if (SupportThemes)
			{
				tableCell.Attributes.Add("class", SearchBoxTableClass);
			}
			else
			{
				tableCell.Attributes.Add("class", SearchBoxTableClass + " ms-descriptiontext");
			}
			tableRow.Cells.Add(tableCell);
			if (CompactMode && PromptText != null && PromptText.Length > 0)
			{
				tableCell.Wrap = false;
				LabelLoc val3 = new LabelLoc();
				((Label)(object)val3).Text = SPHttpUtility.NoEncode(PromptText);
				tableCell.Controls.Add((Control)(object)val3);
				((Control)(object)val3).EnableViewState = false;
				((WebControl)(object)val3).BorderWidth = 0;
			}
			m_searchKeyWordTextBox = new TextBox();
			if (!SupportThemes)
			{
				m_searchKeyWordTextBox.Attributes.Add("class", "ms-sbkeyword ms-descriptiontext");
			}
			m_searchKeyWordTextBox.Style.Add("width", m_bShowAdvancedControl ? "302px" : "170px");
			m_searchKeyWordTextBox.AccessKey = SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_SearchButton_AccessKey);
			m_searchKeyWordTextBox.MaxLength = 300;
			tableCell.Controls.Add(m_searchKeyWordTextBox);
			m_searchKeyWordTextBox.ID = PrefixPartSpecificID("InputKeywords");
			string locResourceString3 = SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_KeywordTextBoxToolTip_Text);
			m_searchKeyWordTextBox.Attributes.Add("alt", locResourceString3);
			m_searchKeyWordTextBox.ToolTip = locResourceString3;
			m_searchKeyWordTextBox.EnableViewState = false;
			m_searchKeyWordTextBox.Attributes.Add("onkeypress", "javascript:OSBKDCS(event, '" + m_strUniqueNamePrefix + "');");
			if (!DesignTimeHtmlProviderHelper.IsRenderingDesignTime)
			{
				if (!string.IsNullOrEmpty(m_strKSFromPostOrGetOverride))
				{
					m_searchKeyWordTextBox.Text = SearchCommon.TrimAndChopStringBySize(m_strKSFromPostOrGetOverride, 300);
				}
				else if ("POST" == ((Control)(object)this).Page.Request.HttpMethod.ToUpper(CultureInfo.InvariantCulture) && ((Control)(object)this).Page.Request.Form[m_searchKeyWordTextBox.UniqueID] != null)
				{
					m_searchKeyWordTextBox.Text = SearchCommon.TrimAndChopStringBySize(((Control)(object)this).Page.Request.Form[m_searchKeyWordTextBox.UniqueID], 300);
				}
			}
			tableCell = new TableCell();
			tableCell.Attributes.Add("nowrap", "");
			tableCell.Attributes.Add("class", SearchBoxTableClass + " ms-sbgo");
			tableRow.Cells.Add(tableCell);
			string locResourceString4 = SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_SearchButtonToolTip_Text);
			val = new HyperLinkLoc();
			((WebControl)(object)val).AccessKey = SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_SearchButton_AccessKey);
			val.AllowScriptInUrl = true;
			val.NavigateUrl = "javascript:" + PrefixPartSpecificID(m_strGoBCCSScriptName) + "(true)";
			((WebControl)(object)val).ToolTip = locResourceString4;
			ImageLoc val4 = new ImageLoc();
			((Image)(object)val4).ImageUrl = ResourceFilePath.GetResourceFileUrl((ResourceFileContext)3, isUICultureRTL ? "icongo01RTL.gif" : "icongo01.gif");
			((WebControl)(object)val4).Attributes.Add("alt", locResourceString4);
			((WebControl)(object)val4).ToolTip = locResourceString4;
			((Control)(object)val4).ID = PrefixPartSpecificID("go");
			((WebControl)(object)val4).Attributes.Add("border", "0");
			((WebControl)(object)val4).Style.Add("cursor", "hand");
			((WebControl)(object)val4).Attributes.Add("ONMOUSEOVER", "changeImages(this, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(ResourceFilePath.GetResourceFileUrl((ResourceFileContext)3, isUICultureRTL ? "icongo02RTL.gif" : "icongo02.gif")) + "'); return true;");
			((WebControl)(object)val4).Attributes.Add("ONMOUSEOUT", "changeImages(this,\t'" + SPHttpUtility.EcmaScriptStringLiteralEncode(ResourceFilePath.GetResourceFileUrl((ResourceFileContext)3, isUICultureRTL ? "icongo01RTL.gif" : "icongo01.gif")) + "'); return\ttrue;");
			((WebControl)(object)val4).Attributes.Add("ONMOUSEDOWN", "changeImages(this, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(ResourceFilePath.GetResourceFileUrl((ResourceFileContext)3, isUICultureRTL ? "icongo03RTL.gif" : "icongo03.gif")) + "'); return true;");
			((WebControl)(object)val4).Attributes.Add("ONMOUSEUP", "changeImages(this, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(ResourceFilePath.GetResourceFileUrl((ResourceFileContext)3, isUICultureRTL ? "icongo02RTL.gif" : "icongo02.gif")) + "');\treturn true;");
			((Control)(object)val).Controls.Add((Control)(object)val4);
			tableCell.Controls.Add((Control)(object)val);
			if (!IsIE && !DesignTimeHtmlProviderHelper.IsRenderingDesignTime)
			{
				TextBox textBox = new TextBox();
				textBox.Style.Add("visibility", "hidden");
				textBox.Style.Add("width", "0");
				tableCell.Controls.Add(textBox);
			}
			if (CompactMode)
			{
				tableCell = new TableCell();
				tableCell.Attributes.Add("class", SearchBoxTableClass + " ms-sbcellwhite100");
				tableRow.Cells.Add(tableCell);
			}
			tableRow = new TableRow();
			table.Rows.Add(tableRow);
			if (!CompactMode)
			{
				tableCell = new TableCell();
				tableCell.Attributes.Add("class", SearchBoxTableClass + " ms-sbcellwhite");
				tableRow.Cells.Add(tableCell);
				tableCell = new TableCell();
				tableRow.Cells.Add(tableCell);
				if (SupportThemes)
				{
					string text;
					string text2;
					if (StringSupport.StringCompareInvariantCulture(HttpContext.Current.Request.Browser.Type, "Netscape6", ignoreCase: true) == 0)
					{
						text = "<td width=1><img src=\"" + m_strTransImageEncoded + "\" height=1 width=1></td>";
						text2 = "8";
					}
					else
					{
						text = "<td width=3><img src=\"" + m_strTransImageEncoded + "\" height=1 width=3></td>";
						text2 = "10";
					}
					tableCell.Controls.Add(new LiteralControl("\r\n<table border=0 width=" + text2 + " height=6 cellspacing=0 cellpadding=0>\r\n<tr height=3>" + text + "<td class=\"" + HttpEncodingUtility.HtmlAttributeEncode(SearchBoxTableClass) + "\" width=7 colspan=3><img src=\"" + m_strTransImageEncoded + "\" height=3 width=7></td></tr>\r\n<tr height=2><td></td><td width=1><img src=\"" + m_strTransImageEncoded + "\" height=1 width=1></td><td class=\"" + HttpEncodingUtility.HtmlAttributeEncode(SearchBoxTableClass) + "\" width=6 colspan=2><img src=\"" + m_strTransImageEncoded + "\" height=2 width=6></td></tr>\r\n<tr height=1><td></td><td width=1></td><td width=2><img src=\"" + m_strTransImageEncoded + "\" height=1 width=2></td><td class=\"" + HttpEncodingUtility.HtmlAttributeEncode(SearchBoxTableClass) + "\" width=4><img src=\"" + m_strTransImageEncoded + "\" height=1 width=4></td></tr>\r\n</table>\r\n"));
				}
				else
				{
					tableCell.Attributes.Add("class", isUICultureRTL ? "ms-sblbcornerRTL" : "ms-sblbcorner");
					Image image2 = new Image();
					image2.ImageUrl = m_strTransImage;
					image2.Attributes.Add("alt", "");
					tableCell.Controls.Add(image2);
				}
			}
			tableCell = new TableCell();
			Image image3 = new Image();
			image3.ImageUrl = m_strTransImage;
			image3.Attributes.Add("alt", "");
			tableCell.Controls.Add(image3);
			tableCell.Attributes.Add("class", SearchBoxTableClass);
			tableCell.ColumnSpan = (m_bShowAdvancedControl ? 3 : (CompactMode ? 2 : 4));
			tableRow.Cells.Add(tableCell);
			if (CompactMode)
			{
				tableCell = new TableCell();
				tableCell.Attributes.Add("class", SearchBoxTableClass + " ms-sbcellwhite");
				tableRow.Cells.Add(tableCell);
			}
		}
		catch (Exception ex)
		{
			m_error.AddMessage(QueryUIError.ErrorLevel.Info, ex.ToString());
		}
	}

	protected override void OnPreRender(object sender, EventArgs e)
	{
		((WebPartLoc)this).StopProcessingRequestIfNotNeeded();
		if (NothingShouldBeRendered || ((WebPartLoc)this).TemplateMode)
		{
			return;
		}
		try
		{
			if (!((Control)(object)this).Page.ClientScript.IsClientScriptBlockRegistered("SPS_SEARCH_CLIENT_SCRIPTS"))
			{
				try
				{
					ScriptLink.Register(((Control)(object)this).Page, "search.js", false);
				}
				catch
				{
				}
			}
			bool isUICultureRTL = SiteInfo.IsUICultureRTL;
			if (m_ddlScopes != null && !SearchCommon.ViewStateBindForDropDownList(m_ddlScopes, ((Control)(object)this).Page))
			{
				int i = m_ddlScopes.Items.Count;
				string text = m_strScopeFromGetOverride;
				if (!string.IsNullOrEmpty(text))
				{
					for (i = 0; i < m_ddlScopes.Items.Count; i++)
					{
						if (text == m_ddlScopes.Items[i].Text)
						{
							m_ddlScopes.SelectedIndex = i;
							break;
						}
					}
				}
				if (i >= m_ddlScopes.Items.Count)
				{
					for (int j = 0; j < m_rgScopeDescriptors.Length; j++)
					{
						if (m_rgScopeDescriptors[j].bIsDefault)
						{
							text = m_rgScopeDescriptors[j].strScopeName;
							break;
						}
					}
					if (text == null || string.Empty == text)
					{
						text = SearchCommon.GetLocResourceString(LocStringId.SearchScopes_AllContentName_Text);
					}
					for (int j = 0; j < m_ddlScopes.Items.Count; j++)
					{
						if (text == m_ddlScopes.Items[j].Text)
						{
							m_ddlScopes.SelectedIndex = j;
							break;
						}
					}
				}
			}
			((Control)(object)this).Page.ClientScript.RegisterHiddenField("SPSHASOO", m_bShowAdvancedControl ? "On" : "Off");
			if (HasAdditionalScope)
			{
				((Control)(object)this).Page.ClientScript.RegisterHiddenField(m_strAdditionalScopeHiddenName, m_strAdditionalScopeHiddenValue);
			}
			((Control)(object)this).Page.ClientScript.RegisterHiddenField("MSSPSKeywordScopeFrom", "None");
			((Control)(object)this).Page.ClientScript.RegisterHiddenField("SPSSBWFEHC", "None");
			string key = PrefixPartSpecificID("sbScripts");
			if (!((Control)(object)this).Page.ClientScript.IsClientScriptBlockRegistered(key))
			{
				StringBuilder stringBuilder = new StringBuilder(1024);
				stringBuilder.Append("<script language=\"JavaScript\" defer>");
				stringBuilder.Append("\r\nfunction ");
				stringBuilder.Append("OSBKDCS");
				stringBuilder.Append("(event1, lid) {\r\n\tif('' == event1 && '' == lid){\r\n\t\t");
				stringBuilder.Append(PrefixPartSpecificID(m_strGoBCCSScriptName));
				stringBuilder.Append("(true);\r\n\t}\r\n\telse\r\n\t{\r\n\t\t");
				stringBuilder.Append(IsIE5Plus ? "var kCode = String.fromCharCode(event1.keyCode);\r\n\t\tif(kCode == \"\\n\" || kCode == \"\\r\")" : "if((event1.which == 10) || (event1.which == 13))");
				stringBuilder.Append("{\r\n\t\t\t");
				stringBuilder.Append((SearchResultPageURL == null || string.Empty == SearchResultPageURL) ? string.Empty : "event1.returnValue = false;\r\n\t\t\t");
				stringBuilder.Append("\r\n\t\t\tif(lid == ''){\r\n\t\t\t");
				stringBuilder.Append(PrefixPartSpecificID(m_strGoBCCSScriptName));
				stringBuilder.Append("(false);\r\n\t\t\t}else{\r\n\t\t\t\tvar f = new Function('javascript:' + _ppsi(lid, '");
				stringBuilder.Append(m_strGoBCCSScriptName);
				stringBuilder.Append("') + '(");
				stringBuilder.Append(IsIE ? "false" : "true");
				stringBuilder.Append(");');\r\n\t\t\t\tf();\r\n\t\t\t}\r\n\t\t}\r\n\t}\r\n}\r\n");
				stringBuilder.Append("\r\nfunction ");
				stringBuilder.Append(PrefixPartSpecificID(m_strGoBCCSScriptName));
				stringBuilder.Append("(bsubmit)\r\n{\r\n\tvar\tf =\tdocument.forms[0];\r\n");
				if (!m_bShowAdvancedControl)
				{
					stringBuilder.Append("\r\n\tif(f.elements['");
					stringBuilder.Append(m_searchKeyWordTextBox.UniqueID);
					stringBuilder.Append("'].value == '')\r\n\t{\r\n\t\talert('");
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_SearchBoxAlertUserInput_Label)));
					stringBuilder.Append("');\r\n\t\tif(null\t!= event){\r\n\t\t\tevent.returnValue =\tfalse;\r\n\t\t\treturn false;\r\n\t\t}\r\n\t\telse return;\r\n\t}\r\n");
				}
				if (SearchResultPageURL == null || string.Empty == SearchResultPageURL)
				{
					if (HasAdditionalScope && !m_bShowAdvancedControl && m_ddlScopes != null && m_ddlScopes.Items.Count > 0)
					{
						stringBuilder.Append("\tif(f.elements['");
						stringBuilder.Append(m_ddlScopes.UniqueID);
						stringBuilder.Append("'].value == '");
						stringBuilder.Append(" SPECIALSCOPE_ ");
						stringBuilder.Append("'){\r\n\t\tvar opos = '");
						stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)this).Page.Request.Url.GetLeftPart(UriPartial.Path) + m_strAdditionalScopeHiddenValue));
						stringBuilder.Append("';\r\n\t\tvar iS = opos.indexOf('");
						stringBuilder.Append("k");
						stringBuilder.Append("=');\r\n\t\tvar iE = opos.indexOf('&', iE);\r\n\t\twindow.top.window.location = opos.substr(0, iS+");
						stringBuilder.Append(("k".Length + 1).ToString());
						stringBuilder.Append(") + canonicalizedUtf8FromUnicode(f.elements['");
						stringBuilder.Append(m_searchKeyWordTextBox.UniqueID);
						stringBuilder.Append("'].value) + opos.substr(iE);\r\n\t\tif(null\t!= event) event.returnValue = false;\r\n\t\treturn;\r\n\t}");
					}
					if (((Control)(object)this).Page.Request.Url.ToString().IndexOf("?") > 0)
					{
						stringBuilder.Append("\tf.action='");
						stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)this).Page.Request.Url.GetLeftPart(UriPartial.Path)));
						stringBuilder.Append("';\r\n");
					}
					stringBuilder.Append("\tf.elements['");
					stringBuilder.Append("SPSSBWFEHC");
					stringBuilder.Append("'].value=\"Go\";\r\n\tvar\th=\"\";\r\n");
					if (SiteName != null && string.Empty != SiteName)
					{
						stringBuilder.Append("\th+=\"");
						stringBuilder.Append("SiteName");
						stringBuilder.Append('=');
						stringBuilder.Append(SPHttpUtility.HtmlEncode(SearchCommon.EncodeForHtmlStringArray(SiteName)));
						stringBuilder.Append(';');
						stringBuilder.Append("\";\n");
					}
					if (SearchScopes != null && string.Empty != SearchScopes)
					{
						stringBuilder.Append("\th+=\"");
						stringBuilder.Append("SearchScopes");
						stringBuilder.Append('=');
						stringBuilder.Append(SPHttpUtility.HtmlEncode(SearchCommon.EncodeForHtmlStringArray(SearchScopes)));
						stringBuilder.Append(';');
						stringBuilder.Append("\";\n");
					}
					if (DefaultScopes != null && string.Empty != DefaultScopes)
					{
						stringBuilder.Append("\th+=\"");
						stringBuilder.Append("DefaultScopes");
						stringBuilder.Append('=');
						stringBuilder.Append(SPHttpUtility.HtmlEncode(SearchCommon.EncodeForHtmlStringArray(DefaultScopes)));
						stringBuilder.Append(';');
						stringBuilder.Append("\";\n");
					}
					stringBuilder.Append("\th += \"");
					stringBuilder.Append("SBoxId");
					stringBuilder.Append('=');
					stringBuilder.Append("\"+(''!=document.forms[0].elements['");
					stringBuilder.Append(m_searchKeyWordTextBox.UniqueID);
					stringBuilder.Append("'].value?'");
					stringBuilder.Append(m_searchKeyWordTextBox.UniqueID);
					stringBuilder.Append("':'')+\"");
					stringBuilder.Append(';');
					stringBuilder.Append("\";\n");
					if (m_ddlScopes != null && m_ddlScopes.Items.Count > 0)
					{
						stringBuilder.Append("\th+=\"");
						stringBuilder.Append("SSDDLId");
						stringBuilder.Append('=');
						stringBuilder.Append(m_ddlScopes.UniqueID);
						stringBuilder.Append(';');
						stringBuilder.Append("\";\n");
					}
					if (m_bShowAdvancedControl)
					{
						stringBuilder.Append("\th += ");
						stringBuilder.Append("SPSOASCCS");
						stringBuilder.Append("();\n");
					}
					stringBuilder.Append("\r\n\tf.elements['");
					stringBuilder.Append("MSSPSKeywordScopeFrom");
					stringBuilder.Append("'].value=h;");
					stringBuilder.Append(m_bShowAdvancedControl ? string.Empty : "if(bsubmit)");
					stringBuilder.Append("f.submit();\r\n}");
				}
				else
				{
					stringBuilder.Append("\r\n\tvar\tsk = document.forms[0].elements['");
					stringBuilder.Append(m_searchKeyWordTextBox.UniqueID);
					stringBuilder.Append("'].value;\r\n\tvar\tsch\t= '");
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SearchResultPageURL));
					stringBuilder.Append("?");
					stringBuilder.Append("k");
					stringBuilder.Append("=' + canonicalizedUtf8FromUnicode(sk);\r\n");
					if (m_ddlScopes != null && m_ddlScopes.Items.Count > 0)
					{
						stringBuilder.Append("\r\n\tvar\td =\tdocument.forms[0].elements['");
						stringBuilder.Append(m_ddlScopes.UniqueID);
						stringBuilder.Append("'];\r\n\tvar\tsv = d.options[d.selectedIndex].value;\r\n\tif('' != sv)\r\n\t{\r\n\t\tvar s = d.options[d.selectedIndex].text;\r\n\t\tif(null\t!= s){\r\n\t\t\ts =\ts.replace(/%/g,\t\"%25\").replace(/,/g, \"%2c\").replace(/;/g, \"%3b\");\r\n\t\t}\r\n\t\tsch\t+= \"&");
						stringBuilder.Append("s");
						stringBuilder.Append("=\" + canonicalizedUtf8FromUnicode(s);\r\n\t}");
					}
					stringBuilder.Append("\r\n\tvar\tctx\t= '';");
					stringBuilder.Append((m_searchWithInContextHidden == null) ? string.Empty : ("ctx =\tdocument.forms[0].elements['" + m_searchWithInContextHidden.UniqueID + "'].value;"));
					stringBuilder.Append("\r\n\tif (ctx\t!= ''");
					stringBuilder.Append((m_ddlScopes == null) ? string.Empty : " && sv == '$$$csScope$$$'");
					stringBuilder.Append(")\r\n\t{\r\n\t\tsch\t+= '&");
					stringBuilder.Append("w");
					stringBuilder.Append("=' + canonicalizedUtf8FromUnicode(ctx);");
					stringBuilder.Append("\r\n\t\tsch += '&");
					stringBuilder.Append("ct");
					stringBuilder.Append("=");
					stringBuilder.Append(0);
					stringBuilder.Append("';\r\n\t}\r\n\r\n\tvar orn = document.getElementById('");
					stringBuilder.Append(m_strHiddenContextSensitiveScopeRealName);
					stringBuilder.Append("');\r\n\tif(null != orn){\r\n\t\tsch += '");
					stringBuilder.Append("&");
					stringBuilder.Append("rs");
					stringBuilder.Append("=");
					stringBuilder.Append("' + canonicalizedUtf8FromUnicode(orn.value);\r\n\t}\r\n");
					stringBuilder.Append("\r\n\twindow.top.window.location = sch;\r\n\tif(null\t!= event) event.returnValue = false;\r\n\treturn;\r\n}\r\n");
				}
				stringBuilder.Append("function ");
				stringBuilder.Append(PrefixPartSpecificID(m_strSearchAdvancedScriptName));
				stringBuilder.Append("(){\r\n\tvar f = document.forms[0];\r\n\tvar\th =\tf.elements['");
				stringBuilder.Append("SPSHASOO");
				stringBuilder.Append("'];\r\n\tif(null\t!= h){\r\n\t\tif(h.value==\"On\"){\r\n\t\t\th.value=\"Off\";\r\n\t\t\tf.elements['");
				stringBuilder.Append("MSSPSKeywordScopeFrom");
				stringBuilder.Append("'].value=\"");
				stringBuilder.Append("SBoxId");
				stringBuilder.Append('=');
				stringBuilder.Append(m_searchKeyWordTextBox.UniqueID);
				stringBuilder.Append(';');
				stringBuilder.Append("\";\r\n\t\t} \r\n\t\t\t\telse \r\n\t\t\t\t{\r\n\t\t\th.value=\"On\";\r\n\t\t}\r\n\t}\r\n\tf.elements['");
				stringBuilder.Append("SPSSBWFEHC");
				stringBuilder.Append("'].value=\"Advanced\";\r\n\tif(null\t!= f.elements['__VIEWSTATE'])\r\n\t\tf.elements['__VIEWSTATE'].parentNode.removeChild(f.elements['__VIEWSTATE']);\r\n\tif(null\t!= f.elements['MSO_PageHashCode'])\r\n\t\tf.elements['MSO_PageHashCode'].parentNode.removeChild(f.elements['MSO_PageHashCode']);\r\n");
				if (SearchResultPageURL != null && string.Empty != SearchResultPageURL)
				{
					stringBuilder.Append("\r\n\tf.elements['");
					stringBuilder.Append("MSSPSKeywordScopeFrom");
					stringBuilder.Append("'].value=\"");
					stringBuilder.Append("SBoxId");
					stringBuilder.Append('=');
					stringBuilder.Append("\"+(''!=f.elements['");
					stringBuilder.Append(m_searchKeyWordTextBox.UniqueID);
					stringBuilder.Append("'].value?'");
					stringBuilder.Append(m_searchKeyWordTextBox.UniqueID);
					stringBuilder.Append("':'')+\"");
					stringBuilder.Append(';');
					stringBuilder.Append("\";\n");
					stringBuilder.Append("\tf.action=\"");
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SearchResultPageURL));
					stringBuilder.Append("\";\r\n");
				}
				stringBuilder.Append("\tf.target = '_top';\r\n\tf.submit();\r\n}");
				stringBuilder.Append("// -->\r\n\t\t\t\t\t\t</script>");
				((Control)(object)this).Page.ClientScript.RegisterClientScriptBlock(((object)this).GetType(), key, stringBuilder.ToString());
			}
			if (!((Control)(object)this).Page.ClientScript.IsClientScriptBlockRegistered("SPSSearchGoIcon"))
			{
				((Control)(object)this).Page.ClientScript.RegisterClientScriptBlock(((object)this).GetType(), "SPSSearchGoIcon", "\r\n<SCRIPT\tLANGUAGE=\"JavaScript\">\r\n<!--\r\nfunction newImage(arg) {\r\n\tvar\trslt = new Image();\r\n\trslt.src = arg;\r\n\treturn rslt;\r\n}\r\n\r\nfunction changeImages(a, b)\t{\r\n\ta.src =\tb;\r\n}\r\n\r\nnewImage(\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(ResourceFilePath.GetResourceFileUrl((ResourceFileContext)3, isUICultureRTL ? "icongo02RTL.gif" : "icongo02.gif")) + "\");\r\nnewImage(\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(ResourceFilePath.GetResourceFileUrl((ResourceFileContext)3, isUICultureRTL ? "icongo03RTL.gif" : "icongo03.gif")) + "\");\r\n// -->\r\n</SCRIPT>\r\n");
			}
			((WebPartLoc)this).OnPreRender(sender, e);
		}
		catch (Exception ex)
		{
			m_error.AddMessage(QueryUIError.ErrorLevel.Info, ex.ToString());
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		((WebPartLoc)this).StopProcessingRequestIfNotNeeded();
		if (NothingShouldBeRendered)
		{
			return;
		}
		try
		{
			if (EnableCache && ((CacheableWebPart)this).RenderCachedOutput(ref writer))
			{
				return;
			}
			if (((WebPartLoc)this).TemplateMode)
			{
				((WebPartLoc)this).RenderTemplateMode(writer);
				return;
			}
			if (m_searchKeyWordTextBox != null)
			{
				m_searchKeyWordTextBox.Text = SearchCommon.TrimAndChopStringBySize(m_searchKeyWordTextBox.Text, 300);
			}
			if (!string.IsNullOrEmpty(m_strContextSensitiveScopeRealName))
			{
				writer.Write("<input type=\"hidden\" name=\"");
				writer.Write(m_strHiddenContextSensitiveScopeRealName);
				writer.Write("\" value=\"");
				writer.Write(HttpEncodingUtility.HtmlAttributeEncode(m_strContextSensitiveScopeRealName));
				writer.Write("\">");
			}
			((WebPartLoc)this).RenderWebPart(writer);
			if (m_error.IsFatal)
			{
				writer.Write(m_error.ToHtmlString());
			}
			if (EnableCache)
			{
				((CacheableWebPart)this).StoreCachedOutput(ref writer);
			}
		}
		catch (Exception ex)
		{
			m_error.AddMessage(QueryUIError.ErrorLevel.Info, ex.ToString());
			writer.Write(m_error.ToHtmlString());
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Dispose()
	{
		((WebPart)this).Dispose();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		((Control)(object)this).CreateChildControls();
		StringWriter stringWriter = new StringWriter();
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
		((WebPart)this).RenderWebPart(htmlTextWriter);
		return stringWriter.ToString();
	}
}
