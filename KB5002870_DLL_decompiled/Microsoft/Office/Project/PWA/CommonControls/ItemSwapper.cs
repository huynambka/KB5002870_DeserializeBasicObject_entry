using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ItemSwapper : Control
{
	private const string LIST_NAME_ALPHA = "Alpha";

	private const string LIST_NAME_BETA = "Beta";

	internal const int RECOMMENDED_FILTER_COUNT = 1000;

	private ItemSwapperSelect _alphaSelect;

	private ItemSwapperSelect _betaSelect;

	private string _listWidth;

	private bool _enableFiltering;

	private string _filterPSIMethod;

	private string _filterWebService;

	private bool _filterPSICallIsPwaWebMethod;

	private int _alphaListRowCount;

	private int _betaListRowCount;

	private bool _showAlphaUpDownButtons;

	private bool _showBetaUpDownButtons;

	private bool _showRemoveAllButton;

	private bool _showRestoreAllButton;

	private bool _showAlphaList;

	private bool _showBetaList;

	private bool _visibleAtStart;

	private bool _displayAtStart;

	private bool _trackAlphaListChanges;

	private bool _trackBetaListChanges;

	private bool _alphaItemsAreRequired;

	private bool _betaItemsAreRequired;

	private bool _addItemsToTopOfList;

	private int _alphaListMaxItems;

	private int _betaListMaxItems;

	private bool _displaySelectedItemText;

	private ItemSwapperLabel _lblAlphaList;

	private ItemSwapperLabel _lblBetaList;

	private HtmlGenericControl _btnMoveAlphaItemUp;

	private HtmlGenericControl _btnMoveAlphaItemDown;

	private HtmlGenericControl _btnMoveBetaItemUp;

	private HtmlGenericControl _btnMoveBetaItemDown;

	private HtmlGenericControl _btnRemoveAll;

	private HtmlGenericControl _btnRemoveItem;

	private HtmlGenericControl _btnRestoreAll;

	private HtmlGenericControl _btnRestoreItem;

	public string AlphaListID
	{
		get
		{
			return _alphaSelect.ID;
		}
		set
		{
			_alphaSelect.ID = value;
		}
	}

	public string BetaListID
	{
		get
		{
			return _betaSelect.ID;
		}
		set
		{
			_betaSelect.ID = value;
		}
	}

	public bool EnableFiltering
	{
		get
		{
			return _enableFiltering;
		}
		set
		{
			_enableFiltering = value;
		}
	}

	public string FilterPSIMethod
	{
		get
		{
			return _filterPSIMethod;
		}
		set
		{
			_filterPSIMethod = value;
		}
	}

	public bool FilterPSICallIsPwaWebMethod
	{
		get
		{
			return _filterPSICallIsPwaWebMethod;
		}
		set
		{
			_filterPSICallIsPwaWebMethod = value;
		}
	}

	public string FilterWebService
	{
		get
		{
			return _filterWebService;
		}
		set
		{
			_filterWebService = value;
		}
	}

	public ItemSwapperSelect AlphaSelect
	{
		get
		{
			return _alphaSelect;
		}
		set
		{
			_alphaSelect = value;
		}
	}

	public ItemSwapperSelect BetaSelect
	{
		get
		{
			return _betaSelect;
		}
		set
		{
			_betaSelect = value;
		}
	}

	public bool ShowAlphaUpDownButtons
	{
		get
		{
			return _showAlphaUpDownButtons;
		}
		set
		{
			_showAlphaUpDownButtons = value;
		}
	}

	public bool ShowBetaUpDownButtons
	{
		get
		{
			return _showBetaUpDownButtons;
		}
		set
		{
			_showBetaUpDownButtons = value;
		}
	}

	public bool ShowRemoveAllButton
	{
		get
		{
			return _showRemoveAllButton;
		}
		set
		{
			_showRemoveAllButton = value;
		}
	}

	public bool ShowRestoreAllButton
	{
		get
		{
			return _showRestoreAllButton;
		}
		set
		{
			_showRestoreAllButton = value;
		}
	}

	public bool ShowAlphaList
	{
		get
		{
			return _showAlphaList;
		}
		set
		{
			_showAlphaList = value;
		}
	}

	public bool ShowBetaList
	{
		get
		{
			return _showBetaList;
		}
		set
		{
			_showBetaList = value;
		}
	}

	public bool VisibleAtStart
	{
		get
		{
			return _visibleAtStart;
		}
		set
		{
			_visibleAtStart = value;
		}
	}

	public bool DisplayAtStart
	{
		get
		{
			return _displayAtStart;
		}
		set
		{
			_displayAtStart = value;
		}
	}

	public bool DisplaySelectedItemText
	{
		get
		{
			return _displaySelectedItemText;
		}
		set
		{
			_displaySelectedItemText = value;
		}
	}

	public bool TrackAlphaListChanges
	{
		get
		{
			return _trackAlphaListChanges;
		}
		set
		{
			_trackAlphaListChanges = value;
		}
	}

	public bool TrackBetaListChanges
	{
		get
		{
			return _trackBetaListChanges;
		}
		set
		{
			_trackBetaListChanges = value;
		}
	}

	public bool AlphaItemsAreRequired
	{
		get
		{
			return _alphaItemsAreRequired;
		}
		set
		{
			_alphaItemsAreRequired = value;
		}
	}

	public bool BetaItemsAreRequired
	{
		get
		{
			return _betaItemsAreRequired;
		}
		set
		{
			_betaItemsAreRequired = value;
		}
	}

	public bool AddItemsToTopOfList
	{
		get
		{
			return _addItemsToTopOfList;
		}
		set
		{
			_addItemsToTopOfList = value;
		}
	}

	public int AlphaListMaxItems
	{
		get
		{
			return _alphaListMaxItems;
		}
		set
		{
			_alphaListMaxItems = value;
		}
	}

	public int BetaListMaxItems
	{
		get
		{
			return _betaListMaxItems;
		}
		set
		{
			_betaListMaxItems = value;
		}
	}

	public ItemSwapperLabel LblAlphaList
	{
		get
		{
			return _lblAlphaList;
		}
		set
		{
			_lblAlphaList = value;
		}
	}

	public ItemSwapperLabel LblBetaList
	{
		get
		{
			return _lblBetaList;
		}
		set
		{
			_lblBetaList = value;
		}
	}

	public HtmlGenericControl BtnMoveAlphaItemUp
	{
		get
		{
			return _btnMoveAlphaItemUp;
		}
		set
		{
			_btnMoveAlphaItemUp = value;
		}
	}

	public HtmlGenericControl BtnMoveAlphaItemDown
	{
		get
		{
			return _btnMoveAlphaItemDown;
		}
		set
		{
			_btnMoveAlphaItemDown = value;
		}
	}

	public HtmlGenericControl BtnMoveBetaItemUp
	{
		get
		{
			return _btnMoveBetaItemUp;
		}
		set
		{
			_btnMoveBetaItemUp = value;
		}
	}

	public HtmlGenericControl BtnMoveBetaItemDown
	{
		get
		{
			return _btnMoveBetaItemDown;
		}
		set
		{
			_btnMoveBetaItemDown = value;
		}
	}

	public HtmlGenericControl BtnRemoveAll
	{
		get
		{
			return _btnRemoveAll;
		}
		set
		{
			_btnRemoveAll = value;
		}
	}

	public HtmlGenericControl BtnRemoveItem
	{
		get
		{
			return _btnRemoveItem;
		}
		set
		{
			_btnRemoveItem = value;
		}
	}

	public HtmlGenericControl BtnRestoreAll
	{
		get
		{
			return _btnRestoreAll;
		}
		set
		{
			_btnRestoreAll = value;
		}
	}

	public HtmlGenericControl BtnRestoreItem
	{
		get
		{
			return _btnRestoreItem;
		}
		set
		{
			_btnRestoreItem = value;
		}
	}

	public string ListWidth
	{
		get
		{
			return _listWidth;
		}
		set
		{
			_listWidth = value;
		}
	}

	public ItemSwapper()
		: this("idItemSwapper", "idAlphaList", "idBetaList")
	{
	}

	public ItemSwapper(string itemSwapperID, string alphaListID, string betaListID)
	{
		ID = itemSwapperID;
		int size = 7;
		_listWidth = "15em";
		_enableFiltering = false;
		_filterPSIMethod = "";
		_filterWebService = "";
		_filterPSICallIsPwaWebMethod = false;
		_showAlphaList = true;
		_alphaSelect = new ItemSwapperSelect();
		_alphaSelect.ID = alphaListID;
		_alphaSelect.Size = size;
		_alphaSelect.Multiple = true;
		_showBetaList = true;
		_betaSelect = new ItemSwapperSelect();
		_betaSelect.ID = betaListID;
		_betaSelect.Size = size;
		_betaSelect.Multiple = true;
		_showAlphaUpDownButtons = false;
		_showBetaUpDownButtons = false;
		_showRemoveAllButton = true;
		_showRestoreAllButton = true;
		_visibleAtStart = true;
		_displayAtStart = true;
		_trackAlphaListChanges = false;
		_trackBetaListChanges = false;
		_addItemsToTopOfList = false;
		_displaySelectedItemText = true;
		_alphaListMaxItems = -1;
		_betaListMaxItems = -1;
		_lblAlphaList = new ItemSwapperLabel();
		_lblBetaList = new ItemSwapperLabel();
		_btnMoveAlphaItemUp = new HtmlGenericControl("button");
		_btnMoveAlphaItemDown = new HtmlGenericControl("button");
		_btnMoveBetaItemUp = new HtmlGenericControl("button");
		_btnMoveBetaItemDown = new HtmlGenericControl("button");
		_btnRemoveAll = new HtmlGenericControl("button");
		_btnRemoveItem = new HtmlGenericControl("button");
		_btnRestoreAll = new HtmlGenericControl("button");
		_btnRestoreItem = new HtmlGenericControl("button");
		_lblAlphaList.AccessKey = "";
		_lblAlphaList.ToolTip = "";
		_lblAlphaList.Text = "Alpha List:";
		_lblBetaList.AccessKey = "";
		_lblBetaList.ToolTip = "";
		_lblBetaList.Text = "Beta List:";
		_btnMoveAlphaItemUp.Attributes.Add("accesskey", "+");
		_btnMoveAlphaItemUp.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_ALPHA_UP_BTN_TOOLTIP"));
		_btnMoveAlphaItemUp.Attributes.Add("disabled", "true");
		_btnMoveAlphaItemUp.InnerHtml = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_ALPHA_UP_BTN_LABEL");
		_btnMoveAlphaItemDown.Attributes.Add("accesskey", "-");
		_btnMoveAlphaItemDown.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_ALPHA_DOWN_BTN_TOOLTIP"));
		_btnMoveAlphaItemDown.Attributes.Add("disabled", "true");
		_btnMoveAlphaItemDown.InnerHtml = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_ALPHA_DOWN_BTN_LABEL");
		_btnMoveBetaItemUp.Attributes.Add("accesskey", "+");
		_btnMoveBetaItemUp.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BETA_UP_BTN_TOOLTIP"));
		_btnMoveBetaItemUp.Attributes.Add("disabled", "true");
		_btnMoveBetaItemUp.InnerHtml = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BETA_UP_BTN_LABEL");
		_btnMoveBetaItemDown.Attributes.Add("accesskey", "-");
		_btnMoveBetaItemDown.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BETA_DOWN_BTN_TOOLTIP"));
		_btnMoveBetaItemDown.Attributes.Add("disabled", "true");
		_btnMoveBetaItemDown.InnerHtml = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BETA_DOWN_BTN_LABEL");
		_btnRemoveAll.Attributes.Add("accesskey", "W");
		_btnRemoveAll.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_ADD_ALL_TOOLTIP"));
		_btnRemoveAll.Attributes.Add("aria-label", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_ADD_ALL_LABEL"));
		_btnRemoveAll.Attributes.Add("disabled", "true");
		_btnRemoveAll.InnerHtml = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_ADD_ALL_TEXT");
		_btnRemoveItem.Attributes.Add("accesskey", "A");
		_btnRemoveItem.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_ADD_TOOLTIP"));
		_btnRemoveItem.Attributes.Add("aria-label", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_ADD_SELECTED_LABEL"));
		_btnRemoveItem.Attributes.Add("disabled", "true");
		_btnRemoveItem.InnerHtml = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_ADD_TEXT");
		_btnRestoreAll.Attributes.Add("accesskey", "X");
		_btnRestoreAll.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_REMOVE_ALL_TOOLTIP"));
		_btnRestoreAll.Attributes.Add("aria-label", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_RESTORE_ALL_LABEL"));
		_btnRestoreAll.Attributes.Add("disabled", "true");
		_btnRestoreAll.InnerHtml = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_REMOVE_ALL_TEXT");
		_btnRestoreItem.Attributes.Add("accesskey", "O");
		_btnRestoreItem.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_REMOVE_TOOLTIP"));
		_btnRestoreItem.Attributes.Add("aria-label", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_RESTORE_SELECTED_LABEL"));
		_btnRestoreItem.Attributes.Add("disabled", "true");
		_btnRestoreItem.InnerHtml = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_REMOVE_TEXT");
	}

	protected override void OnDataBinding(EventArgs e)
	{
		_alphaSelect.DataBind();
		_betaSelect.DataBind();
	}

	protected override void OnPreRender(EventArgs e)
	{
		ScriptLink.RegisterScriptAfterUI(Page, PJUtility.PWALibraryPath("shell.js"), false);
		ScriptLink.RegisterScriptAfterUI(Page, PJUtility.PWALibraryPath("ItemSwapper.js"), false);
		SetItemSwapperAttributes();
		SetAlphaListIdAttributes();
		SetBetaListIdAttributes();
		DataBind();
		base.OnPreRender(e);
	}

	internal string BuildJScriptFixedItemArray(string listName)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(PJUtility.FormatString("\r\n   <script type=\"text/javascript\">\r\n      g_a_Fixed['{0}']['{1}'] = {{}};\r\n            ", ClientID, listName));
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		string dataFixedField;
		switch (listName)
		{
		case "Beta":
		{
			DataTable dataSourceAsDataTable = GetDataSourceAsDataTable(_betaSelect.DataSource);
			if (dataSourceAsDataTable == null)
			{
				return string.Empty;
			}
			dataTable = dataSourceAsDataTable;
			_betaListRowCount = dataTable.Rows.Count;
			dataFixedField = _betaSelect.DataFixedField;
			_ = _betaSelect.DataValueField;
			break;
		}
		default:
		{
			DataTable dataSourceAsDataTable = GetDataSourceAsDataTable(_alphaSelect.DataSource);
			if (dataSourceAsDataTable == null)
			{
				return string.Empty;
			}
			dataTable = dataSourceAsDataTable;
			_alphaListRowCount = dataTable.Rows.Count;
			dataFixedField = _alphaSelect.DataFixedField;
			_ = _alphaSelect.DataValueField;
			break;
		}
		}
		try
		{
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				if (dataTable.Columns.Contains(dataFixedField) && dataTable.Rows[i][dataFixedField].ToString() != "" && (bool)dataTable.Rows[i][dataFixedField])
				{
					stringBuilder.Append(PJUtility.FormatString("\r\n         g_a_Fixed['{0}']['{1}'][{2}] = 1;", ClientID, listName, GetRowValue(dataTable.Rows[i])));
				}
			}
		}
		catch
		{
		}
		stringBuilder.Append("\r\n   </script>");
		return stringBuilder.ToString();
	}

	private static string GetRowValue(DataRow row)
	{
		string[] array = row["value"].ToString().Split(',');
		return PJUtility.Quoted(array[0]);
	}

	public DataTable GetDataSourceAsDataTable(object ds)
	{
		if (!(ds is DataView))
		{
			if (!(ds is DataTable))
			{
				return null;
			}
			return (DataTable)ds;
		}
		return ((DataView)ds).Table;
	}

	public static void SetSortedSource(DataTable source, string namecol, ItemSwapperSelect swapper)
	{
		if (source != null)
		{
			source.DefaultView.Sort = namecol;
			swapper.DataSource = source.DefaultView;
		}
		else
		{
			swapper.DataSource = source;
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		if (!_showAlphaList)
		{
			if (_betaListRowCount > 0 && _betaListRowCount < _betaSelect.Size)
			{
				_betaSelect.Size = _betaListRowCount;
			}
		}
		else if (!_showBetaList && _alphaListRowCount > 0 && _alphaListRowCount < _alphaSelect.Size)
		{
			_alphaSelect.Size = _alphaListRowCount;
		}
		_alphaSelect.Style.Add("width", _listWidth);
		_betaSelect.Style.Add("width", _listWidth);
		writer.Write("\r\n  <div id=\"{0}\" style=\"display: {2}; visibility: {3};\">\r\n    <table cellpadding=\"{1}\" cellspacing=\"{1}\" border=\"0\" role=\"presentation\">", ClientID, (!_showAlphaList || !_showBetaList) ? "0" : "1", _displayAtStart ? "" : "none", _visibleAtStart ? "" : "hidden");
		if (EnableFiltering)
		{
			writer.Write("\r\n      <tr>\r\n         <td style=\"display: {4};\">&nbsp;</td>\r\n         <td style=\"display: {4};\">&nbsp;</td>\r\n         <td colspan=\"5\">\r\n            <div id=\"{0}_idDivFilter_Container\" style=\"border: 1px solid red; padding: 5px; margin-bottom: 5px;\">\r\n               <table id=\"{0}_idDivFilter_Table\" cellpadding=\"4\" role=\"presentation\">\r\n                  <tr>\r\n                     <td>\r\n                        {2}\r\n                     </td>\r\n                  </tr>\r\n                  <tr>\r\n                     <td nowrap>\r\n                        {3}\r\n                        &nbsp;\r\n                        <input id=\"{0}_idTxtUserFilter\" type=\"text\" value=\"\" size=\"30\" />\r\n                        &nbsp;\r\n                        <button id=\"{0}_idApplyUserFilter\" onclick=\"{6}.ReadFilteredAlphaList($get('{0}_idTxtUserFilter').value);return false;\" />{1}</button>\r\n                     </td>\r\n                  </tr>\r\n               </table>\r\n            </div>\r\n         </td>\r\n         <td style=\"display: {5};\">&nbsp;</td>\r\n         <td style=\"display: {5};\">&nbsp;</td>\r\n      </tr>\r\n", ClientID, PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_FILTER_BUTTON_TEXT"), PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_FILTER_TITLE_TEXT"), PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_FILTER_NAME_LBL_TEXT"), (_showAlphaUpDownButtons && _showAlphaList) ? "" : "none", (_showBetaUpDownButtons && _showBetaList) ? "" : "none", ID);
		}
		if (AlphaItemsAreRequired)
		{
			_lblAlphaList.Text = PJUtility.GetLocalizedString("SHARED_REQUIRED_FIELD_INDICATOR") + _lblAlphaList.Text;
		}
		if (BetaItemsAreRequired)
		{
			_lblBetaList.Text = PJUtility.GetLocalizedString("SHARED_REQUIRED_FIELD_INDICATOR") + _lblBetaList.Text;
		}
		writer.Write("\r\n      <tr style=\"display: {5};\">\r\n        <td style=\"display: {6};\">&nbsp;</td>\r\n        <td style=\"display: {6};\">&nbsp;</td>\r\n        <td style=\"vertical-align: bottom; display: {8};\">{1}</td>\r\n        <td style=\"display: {8};\">&nbsp;</td>\r\n        <td style=\"display: {10};\">&nbsp;</td>\r\n        <td style=\"display: {9};\">&nbsp;</td>\r\n        <td style=\"vertical-align: bottom; display: {9};\">{2}</td>\r\n        <td style=\"display: {7};\">&nbsp;</td>\r\n        <td style=\"display: {7};\">&nbsp;</td>\r\n      </tr>\r\n      <tr>\r\n        <td id=\"{0}_ShowAlphaUpDownBtn_Container\" style=\"vertical-align: middle; display: {6};\">\r\n        \r\n          <table cellpadding=\"1\" cellspacing=\"1\" role=\"presentation\">\r\n            <tr>\r\n              <td>{3}</td>\r\n            </tr>\r\n            <tr>\r\n              <td>{4}</td>\r\n            </tr>\r\n          </table>\r\n        \r\n        </td>\r\n        <td style=\"display: {6};\">&nbsp;</td>\r\n        <td id=\"{0}_AlphaList_Container\" style=\"display: {8};\">\r\n        ", ClientID, GetControlHtml(_lblAlphaList), GetControlHtml(_lblBetaList), GetControlHtml(_btnMoveAlphaItemUp), GetControlHtml(_btnMoveAlphaItemDown), (!_showAlphaList || !_showBetaList) ? "none" : "", (_showAlphaUpDownButtons && _showAlphaList) ? "" : "none", (_showBetaUpDownButtons && _showBetaList) ? "" : "none", _showAlphaList ? "" : "none", _showBetaList ? "" : "none", (_showAlphaList && _showBetaList) ? "" : "none");
		_alphaSelect.RenderControl(writer);
		writer.Write("\r\n        </td>\r\n        <td>&nbsp;</td>\r\n    \r\n        <td id=\"{0}_AddRemove_Container\" style=\"display: {7};\">        \r\n          <table cellpadding=\"1\" cellspacing=\"1\" role=\"presentation\">\r\n            <tr id=\"{0}_BtnRemoveItem_Container\">\r\n              <td>{2}</td>\r\n            </tr>\r\n            <tr id=\"{0}_BtnRemoveAll_Container\" style=\"display: {5};\">\r\n              <td>{1}</td>\r\n            </tr>\r\n            <tr id=\"{0}_BtnRestoreAll_Container\" style=\"display: {6};\">\r\n              <td>{4}</td>\r\n            </tr>\r\n            <tr id=\"{0}_BtnRestoreItem_Container\">\r\n              <td>{3}</td>\r\n            </tr>\r\n          </table>\r\n        </td>\r\n    \r\n        <td>&nbsp;</td>\r\n        <td id=\"{0}_BetaList_Container\" style=\"display: {8};\">\r\n        ", ClientID, GetControlHtml(_btnRemoveAll), GetControlHtml(_btnRemoveItem), GetControlHtml(_btnRestoreItem), GetControlHtml(_btnRestoreAll), _showRemoveAllButton ? "" : "none", _showRestoreAllButton ? "" : "none", (_showAlphaList && _showBetaList) ? "" : "none", _showBetaList ? "" : "none");
		_betaSelect.RenderControl(writer);
		writer.Write("\r\n        </td>\r\n        \r\n        <td style=\"display: {3};\">&nbsp;</td>\r\n        \r\n        <td id=\"{0}_ShowBetaUpDown_Container\" style=\"vertical-align: middle; display: {3};\">\r\n          <table cellpadding=\"1\" cellspacing=\"1\" role=\"presentation\">\r\n            <tr>\r\n              <td>{1}</td>\r\n            </tr>\r\n            <tr>\r\n              <td>{2}</td>\r\n            </tr>\r\n          </table>        \r\n        </td>\r\n        \r\n      </tr>\r\n    </table>\r\n", ClientID, GetControlHtml(_btnMoveBetaItemUp), GetControlHtml(_btnMoveBetaItemDown), (_showBetaUpDownButtons && _showBetaList) ? "" : "none");
		if (_displaySelectedItemText)
		{
			writer.Write("\r\n  <table border=\"0\" cellpadding=\"1\" cellspacing=\"1\" style=\"margin-top: 3px;\" role=\"presentation\">\r\n    <tr>\r\n      <td id=\"{0}_LblSelectedItem\">&nbsp;</td>\r\n    </tr>\r\n  </table>\r\n", ClientID);
		}
		writer.Write("\r\n  \r\n  </div>\r\n");
		ArrayList arrayList = new ArrayList();
		arrayList.Add("Alpha");
		arrayList.Add("Beta");
		Page.ClientScript.RegisterStartupScript(GetType(), PJUtility.FormatString("{0}_Fixed_Key", ClientID), PJUtility.FormatString("\r\n   <script type=\"text/javascript\">\r\n        var g_a_Fixed;\r\n\r\n        if (g_a_Fixed == null || typeof(g_a_Fixed) == \"undefined\")\r\n            g_a_Fixed = {{}};\r\n\r\n        g_a_Fixed['{0}'] = {{}};\r\n    </script>\r\n", ClientID));
		foreach (string item in arrayList)
		{
			Page.ClientScript.RegisterStartupScript(GetType(), PJUtility.FormatString("{0}_{1}_Fixed_Key", ClientID, item), BuildJScriptFixedItemArray(item));
		}
		InitItemSwapperJSObject();
	}

	private void InitItemSwapperJSObject()
	{
		StringBuilder stringBuilder = new StringBuilder();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("disableDoubleClick", !_showAlphaList || !_showBetaList);
		dictionary.Add("filterPSIMethod", _filterPSIMethod);
		dictionary.Add("filterWebService", _filterWebService);
		dictionary.Add("filterPSICallIsPwaWebMethod", _filterPSICallIsPwaWebMethod);
		dictionary.Add("trackAlphaListChanges", _trackAlphaListChanges);
		dictionary.Add("trackBetaListChanges", _trackBetaListChanges);
		dictionary.Add("addItemsToTopOfList", _addItemsToTopOfList);
		dictionary.Add("displaySelectedItemText", _displaySelectedItemText);
		dictionary.Add("selectedItemLabel", (!_displaySelectedItemText) ? string.Empty : SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("WEBCONTROLS_ITEMSWAP_SELECTED_ITEM_LABEL")));
		dictionary.Add("multipleItemsLabel", (!_displaySelectedItemText) ? string.Empty : SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("WEBCONTROLS_ITEMSWAP_MULTIPLE_ITEMS_LABEL")));
		dictionary.Add("alphaListMaxItems", _alphaListMaxItems);
		dictionary.Add("betaListMaxItems", _betaListMaxItems);
		Dictionary<string, object> obj = dictionary;
		stringBuilder.AppendFormat("var {0} = new ItemSwapper('{1}', {2});", ID, ClientID, new JavaScriptSerializer().Serialize(obj));
		Page.ClientScript.RegisterStartupScript(typeof(Page), ClientID, stringBuilder.ToString(), addScriptTags: true);
	}

	private void SetItemSwapperAttributes()
	{
		_btnMoveAlphaItemUp.Attributes.Add("id", ClientID + "_BtnAlphaUp");
		_btnMoveAlphaItemDown.Attributes.Add("id", ClientID + "_BtnAlphaDown");
		_btnMoveBetaItemUp.Attributes.Add("id", ClientID + "_BtnBetaUp");
		_btnMoveBetaItemDown.Attributes.Add("id", ClientID + "_BtnBetaDown");
		_btnRemoveAll.Attributes.Add("id", ClientID + "_BtnRemoveAll");
		_btnRemoveItem.Attributes.Add("id", ClientID + "_BtnRemoveItem");
		_btnRestoreAll.Attributes.Add("id", ClientID + "_BtnRestoreAll");
		_btnRestoreItem.Attributes.Add("id", ClientID + "_BtnRestoreItem");
	}

	private void SetAlphaListIdAttributes()
	{
		_lblAlphaList.Attributes.Add("id", "idLbl_" + _alphaSelect.ID);
		_lblAlphaList.Attributes.Add("for", _alphaSelect.ID);
	}

	private void SetBetaListIdAttributes()
	{
		_lblBetaList.Attributes.Add("ID", "idLbl_" + _betaSelect.ID);
		_lblBetaList.Attributes.Add("for", _betaSelect.ID);
	}

	private string GetControlHtml(Control control)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringWriter writer = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
		HtmlTextWriter writer2 = new HtmlTextWriter(writer);
		control.RenderControl(writer2);
		return stringBuilder.ToString();
	}
}
