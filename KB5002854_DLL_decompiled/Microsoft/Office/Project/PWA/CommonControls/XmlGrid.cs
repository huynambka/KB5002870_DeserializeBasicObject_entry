using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class XmlGrid : DataGrid, IPostBackEventHandler
{
	public delegate void XmlGridEvent(XmlGrid sender, XmlGridEventArgs args);

	private sealed class XmlGridDataIsland : HtmlInputHidden
	{
		private XmlGrid _grid;

		public XmlGridDataIsland(XmlGrid owner)
		{
			_grid = owner;
			ID = "XML";
			Value = GetXml();
		}

		private string GetXml()
		{
			StringWriter stringWriter = new StringWriter();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
			xmlTextWriter.WriteStartElement("GridData");
			if (_grid.GridStructure.DropdownKeys.Count > 0)
			{
				xmlTextWriter.WriteStartElement("DropdownKeys");
				Dictionary<string, XmlGridDropdownKey>.Enumerator enumerator = _grid.GridStructure.DropdownKeys.GetEnumerator();
				while (enumerator.MoveNext())
				{
					xmlTextWriter.WriteStartElement(enumerator.Current.Key);
					XmlGridDropdownKey value = enumerator.Current.Value;
					for (int i = 0; i < value.Count; i++)
					{
						xmlTextWriter.WriteStartElement("option");
						xmlTextWriter.WriteAttributeString("value", value[i].value);
						xmlTextWriter.WriteString(value[i].text);
						xmlTextWriter.WriteEndElement();
					}
					xmlTextWriter.WriteEndElement();
				}
				xmlTextWriter.WriteEndElement();
			}
			if (_grid.GridStructure.AllowRowInsert)
			{
				xmlTextWriter.WriteStartElement("DefaultValues");
				for (int j = 0; j < _grid.GridStructure.Columns.Count; j++)
				{
					XmlGridColumn xmlGridColumn = _grid.GridStructure.Columns[j];
					if (xmlGridColumn.Visible)
					{
						xmlGridColumn.WriteDefaultValueXml(xmlTextWriter);
					}
				}
				xmlTextWriter.WriteEndElement();
			}
			if (_grid.GridStructure.ClientValidation)
			{
				xmlTextWriter.WriteStartElement("ValidationRules");
				for (int k = 0; k < _grid.GridStructure.Columns.Count; k++)
				{
					XmlGridColumn xmlGridColumn2 = _grid.GridStructure.Columns[k];
					string text = null;
					string value2 = null;
					string text2 = null;
					if (!xmlGridColumn2.ValidationRules.AllowNull && (xmlGridColumn2.ClientValidation & 1) != 0)
					{
						text = "AllowNull";
						value2 = xmlGridColumn2.ValidationRules.ErrMsgNullString;
						text2 = "None";
					}
					if (xmlGridColumn2.ValidationRules.MaxValue < int.MaxValue && (xmlGridColumn2.ClientValidation & 2) != 0)
					{
						text = "MaxValue";
						value2 = xmlGridColumn2.ValidationRules.ErrMsgMaxValue;
						text2 = xmlGridColumn2.ValidationRules.MaxValue.ToString(CultureInfo.InvariantCulture);
					}
					if (xmlGridColumn2.ValidationRules.MinValue > int.MinValue && (xmlGridColumn2.ClientValidation & 4) != 0)
					{
						text = "MinValue";
						value2 = xmlGridColumn2.ValidationRules.ErrMsgMinValue;
						text2 = xmlGridColumn2.ValidationRules.MinValue.ToString(CultureInfo.InvariantCulture);
					}
					if (xmlGridColumn2.ValidationRules.ValidationRegEx != null && (xmlGridColumn2.ClientValidation & 8) != 0)
					{
						text = "RegEx";
						value2 = xmlGridColumn2.ValidationRules.ErrMsgRegEx;
						text2 = xmlGridColumn2.ValidationRules.ValidationRegEx.ToString();
					}
					if (text != null)
					{
						xmlTextWriter.WriteStartElement(text);
						xmlTextWriter.WriteAttributeString("Col", k.ToString(CultureInfo.InvariantCulture));
						xmlTextWriter.WriteAttributeString("Type", xmlGridColumn2.Type);
						xmlTextWriter.WriteAttributeString("ErrMsg", value2);
						xmlTextWriter.WriteCData(text2);
						xmlTextWriter.WriteEndElement();
					}
				}
				xmlTextWriter.WriteEndElement();
			}
			if (_grid.GridStructure.ChangelistProps.Count > 0)
			{
				xmlTextWriter.WriteStartElement("ChangelistProperties");
				Dictionary<string, string>.Enumerator enumerator2 = _grid.GridStructure.ChangelistProps.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					xmlTextWriter.WriteElementString("Prop", enumerator2.Current.Key);
				}
				xmlTextWriter.WriteEndElement();
			}
			xmlTextWriter.WriteRaw(_grid.XmlChangeList.DocumentElement.OuterXml);
			xmlTextWriter.WriteEndElement();
			return stringWriter.ToString();
		}
	}

	public enum ClientEvents
	{
		OnAfterAddRow,
		OnBeforeAddRow,
		OnAfterClientValidate,
		OnClientValidate,
		OnCellSelect,
		OnDataChanged,
		OnDataDirtyChanged,
		OnPageDirtyChanged,
		OnDeleteRow,
		OnDropdownPopulate,
		OnInvalidCellValue,
		OnRowSelect,
		OnRowSelectedStateChange,
		OnSelectedStateChange,
		OnToggleGroupState,
		OnAfterUpdateChangeList,
		OnLoadCompleted,
		OnBeforeKeyDown,
		OnAfterCopyRow,
		OnAfterPasteRow,
		OnAfterSetRowIndentation,
		OnCustomPaste
	}

	public enum XmlGridPagingMode
	{
		PrevNext,
		PageDropdown
	}

	internal class ChildTable : Table
	{
		private string _parentID;

		internal ChildTable(string parentID)
		{
			_parentID = parentID;
		}

		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
			string parentID = _parentID;
			if (parentID != null)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Id, parentID);
			}
		}
	}

	private static readonly object _OnValidateChangeList = new object();

	private static readonly object _OnUpdated = new object();

	private static readonly object _OnPreValidation = new object();

	private static readonly object _OnPostValidation = new object();

	private static readonly object _OnAddRow = new object();

	private static readonly object _OnDeleteRow = new object();

	private static readonly object _OnInvalidInputError = new object();

	protected XmlDocument XmlChangeList;

	protected bool ChangesValidated;

	protected bool ColumnsBound;

	protected bool DrawSelector;

	protected bool IsDataBound;

	private XmlGridStructure _GridStructure;

	protected XmlGridBinding _DataSource;

	private string _SaveWarning;

	private PJContext _pjContext;

	private bool _IsDataCached;

	private XmlGridPagingMode _pagingmode;

	private string[] _selectedRowIDs;

	private XmlGridRowCollection _selectedRows;

	private XmlGridSelectorColumn _selectorColumn;

	public IXMLGridRendering GridRendering { get; set; }

	public XmlGridStructure GridStructure
	{
		get
		{
			return _GridStructure;
		}
		set
		{
			_GridStructure = value;
		}
	}

	public override object DataSource
	{
		get
		{
			return _DataSource;
		}
		set
		{
			if (value is DataSet)
			{
				if (((DataSet)value).Tables == null)
				{
					throw new ArgumentException();
				}
				_DataSource = new XmlGridBinding(((DataSet)value).Tables[0], _GridStructure);
			}
			if (value is DataTable)
			{
				_DataSource = new XmlGridBinding((DataTable)value, _GridStructure);
			}
			if (value is XmlGridBinding)
			{
				_DataSource = (XmlGridBinding)value;
			}
			if (_DataSource == null)
			{
				throw new Exception("DataSource property must be set to DataSet, DataTable or XmlGridBinding");
			}
		}
	}

	public string SaveWarning
	{
		get
		{
			return _SaveWarning;
		}
		set
		{
			_SaveWarning = value;
		}
	}

	public bool IsDirty => XmlChangeList.DocumentElement.ChildNodes.Count > 0;

	public string ChangeList
	{
		get
		{
			return XmlChangeList.OuterXml;
		}
		set
		{
			if (value == string.Empty)
			{
				ClearUpdates();
				return;
			}
			using XmlReader reader = XmlReader.Create(new StringReader(value));
			XmlChangeList.Load(reader);
		}
	}

	internal PJContext PjContext
	{
		get
		{
			bool found = false;
			if (_pjContext == null || _pjContext.IsDisposed)
			{
				PJContext pJContextForWebControl = WebControlPJContextHelper.GetPJContextForWebControl(this, out found);
				if (!found)
				{
					return pJContextForWebControl;
				}
				_pjContext = pJContextForWebControl;
			}
			return _pjContext;
		}
	}

	public bool IsDataCached
	{
		get
		{
			return _IsDataCached;
		}
		set
		{
			_IsDataCached = value;
		}
	}

	public XmlGridPagingMode PagingMode
	{
		get
		{
			return _pagingmode;
		}
		set
		{
			_pagingmode = value;
		}
	}

	public string[] SelectedRowIDs
	{
		get
		{
			return _selectedRowIDs;
		}
		set
		{
			_selectedRowIDs = value;
		}
	}

	public XmlGridRowCollection Rows => _DataSource.Rows;

	public XmlGridRowCollection SelectedRows => _selectedRows;

	public bool HasErrors
	{
		get
		{
			if (_DataSource != null)
			{
				return _DataSource.HasErrors;
			}
			return true;
		}
	}

	public XmlGridSelectorColumn SelectorColumn => _selectorColumn;

	private bool IsTableControlPresent
	{
		get
		{
			if (Controls.Count > 0)
			{
				return Controls[0] is Table;
			}
			return false;
		}
	}

	public event XmlGridEvent OnValidateChangeList
	{
		add
		{
			base.Events.AddHandler(_OnValidateChangeList, value);
		}
		remove
		{
			base.Events.RemoveHandler(_OnValidateChangeList, value);
		}
	}

	public event XmlGridEvent OnUpdated
	{
		add
		{
			base.Events.AddHandler(_OnUpdated, value);
		}
		remove
		{
			base.Events.RemoveHandler(_OnUpdated, value);
		}
	}

	public event XmlGridEvent OnPreValidation
	{
		add
		{
			base.Events.AddHandler(_OnPreValidation, value);
		}
		remove
		{
			base.Events.RemoveHandler(_OnPreValidation, value);
		}
	}

	public event XmlGridEvent OnPostValidation
	{
		add
		{
			base.Events.AddHandler(_OnPostValidation, value);
		}
		remove
		{
			base.Events.RemoveHandler(_OnPostValidation, value);
		}
	}

	public event XmlGridEvent OnAddRow
	{
		add
		{
			base.Events.AddHandler(_OnAddRow, value);
		}
		remove
		{
			base.Events.RemoveHandler(_OnAddRow, value);
		}
	}

	public event XmlGridEvent OnDeleteRow
	{
		add
		{
			base.Events.AddHandler(_OnDeleteRow, value);
		}
		remove
		{
			base.Events.RemoveHandler(_OnDeleteRow, value);
		}
	}

	public event XmlGridEvent OnInvalidInputError
	{
		add
		{
			base.Events.AddHandler(_OnInvalidInputError, value);
		}
		remove
		{
			base.Events.RemoveHandler(_OnInvalidInputError, value);
		}
	}

	public XmlGrid()
	{
		GridRendering = null;
		XmlChangeList = new XmlDocument();
		SelectedRowIDs = new string[0];
		AutoGenerateColumns = false;
		PageSize = 100;
		AllowPaging = true;
		UseAccessibleHeader = true;
		base.SortCommand += SortGrid;
		base.PageIndexChanged += ChangePage;
	}

	public XmlGrid(string sID)
		: this()
	{
		ID = sID;
		UseAccessibleHeader = true;
	}

	protected override void OnInit(EventArgs e)
	{
		ScriptLink.RegisterScriptAfterUI(Page, PJUtility.PWALibraryPath("shell.js"), false);
		if (Page is IPJWebPage)
		{
			((IPJWebPage)Page).AddClientIDReference(this);
		}
		if (Page.IsPostBack)
		{
			string text = Context.Request.Form[ClientID + "_Changes"];
			if (text != null && text.Length > 0)
			{
				XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
				xmlReaderSettings.DtdProcessing = DtdProcessing.Prohibit;
				XmlReaderSettings settings = xmlReaderSettings;
				using XmlReader reader = XmlReader.Create(new StringReader(text), settings);
				XmlChangeList.Load(reader);
			}
			else
			{
				ClearUpdates();
			}
			string text2 = Context.Request.Form[ClientID + "_Selections"];
			if (text2 != null)
			{
				_selectedRowIDs = text2.Split(',');
			}
		}
		else
		{
			ClearUpdates();
		}
	}

	public override void DataBind()
	{
		if (!ColumnsBound)
		{
			InitColumns();
			ColumnsBound = true;
		}
		if (_DataSource == null)
		{
			return;
		}
		if (XmlChangeList.ChildNodes.Count > 0 && !ChangesValidated)
		{
			ValidateChangeList();
		}
		ULS.SendTraceTag(1713442u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Enter XmlGrid.CreateGridRows");
		base.DataSource = _DataSource;
		_DataSource.CreateGridRows();
		ULS.SendTraceTag(1713443u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Leave XmlGrid.CreateGridRows");
		if (_selectedRowIDs.Length > 0)
		{
			_selectedRows = new XmlGridRowCollection();
			string[] selectedRowIDs = _selectedRowIDs;
			foreach (string key in selectedRowIDs)
			{
				if (_DataSource.Rows[key] != null)
				{
					_selectedRows.Add(_DataSource.Rows[key]);
					_DataSource.Rows[key].IsSelected = true;
				}
			}
		}
		IsDataBound = true;
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (DataSource != null)
		{
			Controls.Clear();
			ClearChildViewState();
			if (!IsDataBound)
			{
				DataBind();
			}
			if (GridRendering != null)
			{
				GridRendering.BuildResponse(this, _DataSource.Rows);
			}
			else
			{
				CreateControlHierarchy(useDataSource: true);
			}
			TrackViewState();
		}
		else
		{
			CreateControlHierarchy(useDataSource: false);
		}
		base.ChildControlsCreated = true;
		if (GridRendering == null || GridRendering.PreRenderGrid)
		{
			base.OnPreRender(e);
			Page.ClientScript.RegisterHiddenField(ClientID + "_Changes", string.Empty);
			Page.ClientScript.RegisterHiddenField(ClientID + "_Selections", string.Empty);
			Page.ClientScript.RegisterOnSubmitStatement(GetType(), "XmlGridViewstateHandler_" + ClientID, PJUtility.FormatString("if ({0} != null) {0}.PreparePostback();", ID));
			Controls.Add(new XmlGridDataIsland(this));
			foreach (ContextMenu value in GridStructure.ContextMenus.Values)
			{
				Controls.Add(value);
			}
		}
		ScriptLink.RegisterScriptAfterUI(Page, PJUtility.PWALibraryPath("XmlGrid.js"), false);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		ULS.SendTraceTag(1713472u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Enter XmlGrid.Render");
		if (GridRendering != null)
		{
			GridRendering.Render(writer);
		}
		else
		{
			writer.Write("<div class=\"XmlGridDiv\" id=\"{0}_GRIDDIV\"><div class=\"XmlGridTableBorder\">", ClientID);
			base.Render(writer);
			writer.Write("</div></div>", ClientID);
		}
		StringBuilder stringBuilder = new StringBuilder("<script type=\"text/javascript\">");
		AppendXmlGridJSObjectInit(stringBuilder);
		stringBuilder.Append("</script>");
		Page.ClientScript.RegisterStartupScript(typeof(Page), ClientID, stringBuilder.ToString());
		ULS.SendTraceTag(1713473u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Leave XmlGrid.Render");
	}

	private void AppendXmlGridJSObjectInit(StringBuilder scriptBuilder)
	{
		string format = (KillSwitch.XSSSingleQuoteDoubleQuoteKillSwitch_IsActivated ? "var {0} = new XmlGrid('{1}', '{2}', {3}, {4}, {5}, {6}, '{7}');" : "var {0} = new XmlGrid('{1}', '{2}', {3}, {4}, {5}, {6}, unescape(\"{7}\"));");
		string text = (KillSwitch.XSSSingleQuoteDoubleQuoteKillSwitch_IsActivated ? PjContext.SitePath : PJUtility.PJEscape(PjContext.SitePath));
		scriptBuilder.AppendFormat(format, ID, ClientID, _GridStructure.SelectionType.ToString(), _GridStructure.AllowRowDelete ? "true" : "false", _GridStructure.AllowRowInsert ? "true" : "false", _GridStructure.AllowMultiSelect ? "true" : "false", string.IsNullOrEmpty(_SaveWarning) ? "null" : ("'" + _SaveWarning + "'"), text);
	}

	public void InitColumns()
	{
		DrawSelector = _GridStructure.SelectionType == XmlGridSelection.RowCell || _GridStructure.SelectionType == XmlGridSelection.WebStyle;
		if (Columns.Count > 0)
		{
			Columns.Clear();
		}
		if (DrawSelector)
		{
			_selectorColumn = new XmlGridSelectorColumn(GridStructure.SelectionType == XmlGridSelection.WebStyle);
			Columns.Add(_selectorColumn);
		}
		for (int i = 0; i < _GridStructure.Columns.Count; i++)
		{
			XmlGridColumn column = _GridStructure.Columns[i];
			Columns.Add(column);
		}
	}

	protected override void InitializePager(DataGridItem item, int columnSpan, PagedDataSource pagedDataSource)
	{
		if (PageSize >= pagedDataSource.DataSourceCount)
		{
			return;
		}
		TableCell tableCell = new TableCell();
		tableCell.ColumnSpan = columnSpan;
		tableCell.HorizontalAlign = (PjContext.IsLanguageCultureRightToLeft ? HorizontalAlign.Left : HorizontalAlign.Right);
		item.Cells.Add(tableCell);
		if (_pagingmode == XmlGridPagingMode.PageDropdown)
		{
			XmlGridColumn xmlGridColumn = null;
			PWADropdown pWADropdown = new PWADropdown();
			string format = PJUtility.GetLocalizedString("WEBCONTROLS_XMLGRID_PAGEDROPDOWN_LBL");
			if (GridStructure.HasSortColumns)
			{
				xmlGridColumn = GridStructure.LookupColumnBySortExpression(GridStructure.SortColumns[0].datasrc);
				if (xmlGridColumn != null && xmlGridColumn.PageDropdownTemplate != null)
				{
					format = xmlGridColumn.PageDropdownTemplate;
				}
			}
			for (int i = 0; i < pagedDataSource.PageCount; i++)
			{
				string text = (i + 1).ToString(CultureInfo.InvariantCulture);
				string text2 = "";
				string text3 = "";
				if (xmlGridColumn != null)
				{
					XmlGridRow xmlGridRow = Rows[i * pagedDataSource.PageSize];
					XmlGridRow xmlGridRow2 = (((i + 1) * pagedDataSource.PageSize <= pagedDataSource.DataSourceCount) ? (xmlGridRow2 = Rows[(i + 1) * pagedDataSource.PageSize - 1]) : (xmlGridRow2 = Rows[pagedDataSource.DataSourceCount - 1]));
					text2 = (xmlGridRow.IsGroupHeader ? xmlGridRow.GroupData.ToString() : xmlGridColumn.GetRawText(xmlGridRow));
					text3 = (xmlGridRow2.IsGroupHeader ? xmlGridRow2.GroupData.ToString() : xmlGridColumn.GetRawText(xmlGridRow2));
				}
				pWADropdown.Items.Add(i.ToString(CultureInfo.InvariantCulture), PJUtility.FormatString(format, text, text2, text3));
			}
			pWADropdown.SelectedIndex = pagedDataSource.CurrentPageIndex;
			string value = PJUtility.FormatString("__doPostBack('{0}', 'Page ' + this.value);", NamingContainer.UniqueID + '$' + ID);
			pWADropdown.AutoPostBack = false;
			pWADropdown.Attributes.Add("onchange", value);
			tableCell.Controls.Add(pWADropdown);
			return;
		}
		if (!pagedDataSource.IsFirstPage)
		{
			Image image = new Image();
			HyperLink hyperLink = new HyperLink();
			image.ImageUrl = PJUtility.WSSImagePath("prev.gif");
			image.AlternateText = PJUtility.GetLocalizedString("WEBCONTROLS_XMLGRID_PREV_TEXT");
			image.BorderStyle = BorderStyle.None;
			image.Style.Add("vertical-align", "middle");
			hyperLink.Controls.Add(image);
			hyperLink.ID = ClientID + "_PrevGridPage";
			hyperLink.CssClass = "XmlGridPrevNextLink";
			hyperLink.Controls.Add(new LiteralControl(PJUtility.GetLocalizedString("WEBCONTROLS_XMLGRID_PREV_TEXT")));
			hyperLink.NavigateUrl = Page.ClientScript.GetPostBackClientHyperlink(this, "Page " + (pagedDataSource.CurrentPageIndex - 1).ToString(CultureInfo.InvariantCulture));
			tableCell.Controls.Add(hyperLink);
		}
		int num = pagedDataSource.FirstIndexInPage + 1;
		int num2 = pagedDataSource.FirstIndexInPage + pagedDataSource.PageSize;
		if (num2 > pagedDataSource.DataSourceCount)
		{
			num2 = pagedDataSource.DataSourceCount;
		}
		string localizedString = PJUtility.GetLocalizedString("WEBCONTROLS_XMLGRID_PAGER_LABEL", num.ToString(CultureInfo.InvariantCulture), num2.ToString(CultureInfo.InvariantCulture));
		tableCell.Controls.Add(new LiteralControl(localizedString));
		if (!pagedDataSource.IsLastPage)
		{
			Image image2 = new Image();
			HyperLink hyperLink2 = new HyperLink();
			image2.ImageUrl = PJUtility.WSSImagePath("next.gif");
			image2.AlternateText = PJUtility.GetLocalizedString("WEBCONTROLS_XMLGRID_NEXT_TEXT");
			image2.BorderStyle = BorderStyle.None;
			image2.Style.Add("vertical-align", "middle");
			hyperLink2.Controls.Add(new LiteralControl(PJUtility.GetLocalizedString("WEBCONTROLS_XMLGRID_NEXT_TEXT")));
			hyperLink2.Controls.Add(image2);
			hyperLink2.ID = ClientID + "_NextGridPage";
			hyperLink2.CssClass = "XmlGridPrevNextLink";
			hyperLink2.NavigateUrl = Page.ClientScript.GetPostBackClientHyperlink(this, "Page " + (pagedDataSource.CurrentPageIndex + 1).ToString(CultureInfo.InvariantCulture));
			tableCell.Controls.Add(hyperLink2);
		}
	}

	protected override Style CreateControlStyle()
	{
		TableStyle tableStyle = new TableStyle(ViewState);
		tableStyle.CssClass = "XmlGridTable";
		tableStyle.Height = Height;
		tableStyle.Width = Width;
		return tableStyle;
	}

	protected override void CreateControlHierarchy(bool useDataSource)
	{
		ULS.SendTraceTag(1713474u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Enter XmlGrid.CreateControlHierarchy");
		if (_DataSource != null)
		{
			if (GridStructure.GroupColumns.Count > 0 || GridStructure.SortColumns.Count > 0)
			{
				_DataSource.Rows.Sort(GridStructure.SortColumns.ToArray(), GridStructure.GroupColumns.ToArray());
			}
			if (GridStructure.GridFilter != null)
			{
				if (GridStructure.GridFilter.Criteria is Filter.LogicalOperator)
				{
					Filter.LogicalOperator logicalOperator = (Filter.LogicalOperator)GridStructure.GridFilter.Criteria;
					if (logicalOperator.Operands.Count > 0)
					{
						_DataSource.Rows.Filter(GridStructure.GridFilter);
					}
				}
				else if (GridStructure.GridFilter.Criteria is Filter.FieldOperator)
				{
					Filter.FieldOperator fieldOperator = (Filter.FieldOperator)GridStructure.GridFilter.Criteria;
					if (fieldOperator.Operands.Count > 0)
					{
						_DataSource.Rows.Filter(GridStructure.GridFilter);
					}
				}
			}
			int num = (int)Math.Ceiling((double)((XmlGridBinding)DataSource).Rows.Count / (double)PageSize);
			if (AllowPaging && base.CurrentPageIndex >= num)
			{
				base.CurrentPageIndex = ((num > 0) ? (num - 1) : 0);
			}
			if (PjContext.IsInAutomationTest)
			{
				AllowPaging = false;
			}
			if (GridStructure.CollapseGroups)
			{
				AllowPaging = false;
			}
			base.CreateControlHierarchy(useDataSource);
		}
		if (!IsTableControlPresent)
		{
			Controls.Add(new ChildTable(string.IsNullOrEmpty(ID) ? null : ClientID));
		}
		Table table = (Table)Controls[0];
		table.AccessKey = ".";
		if (_GridStructure.FixedLayout)
		{
			table.Style.Add("table-layout", "fixed");
		}
		ULS.SendTraceTag(1713475u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Leave XmlGrid.CreateControlHierarchy");
	}

	protected override void OnItemCreated(DataGridItemEventArgs e)
	{
		base.OnItemCreated(e);
		DataGridItem item = e.Item;
		switch (item.ItemType)
		{
		case ListItemType.Header:
			item.Attributes.Add("class", "XmlGridTitleRow");
			item.Height = HeaderStyle.Height;
			break;
		case ListItemType.Item:
		case ListItemType.AlternatingItem:
		{
			XmlGridRow xmlGridRow = (XmlGridRow)item.DataItem;
			if (GridStructure.KeyColumn != null)
			{
				string value = ((XmlGridRow)e.Item.DataItem).RowID.ToString();
				item.Attributes.Add("RowID", value);
			}
			if (GridStructure.ChangelistProps.Count > 0)
			{
				foreach (string key in GridStructure.ChangelistProps.Keys)
				{
					object obj = xmlGridRow[GridStructure.ChangelistProps[key]];
					if (obj != null)
					{
						bool flag = GridStructure.EncodeChangelistProps.ContainsKey(key) && GridStructure.EncodeChangelistProps[key];
						item.Attributes.Add(key, flag ? HttpUtility.HtmlEncode(obj.ToString()) : obj.ToString());
					}
				}
			}
			if (xmlGridRow.IsGroupHeader)
			{
				item.Attributes.Add("Group", xmlGridRow.GroupOffset.ToString(CultureInfo.InvariantCulture));
				item.Attributes.Add("State", GridStructure.CollapseGroups ? "0" : "1");
			}
			if ((!xmlGridRow.IsGroupHeader || xmlGridRow.GroupOffset > 0) && GridStructure.CollapseGroups && GridStructure.GroupColumns.Count > 0)
			{
				item.Style.Add("display", "none");
			}
			item.Attributes.Add("id", "GridDataRow");
			break;
		}
		case ListItemType.Pager:
			item.Attributes.Add("class", "XmlGridPageSelector");
			break;
		}
	}

	private void SortGrid(object sender, DataGridSortCommandEventArgs e)
	{
		XmlGridColumn column = _GridStructure.LookupColumnBySortExpression(e.SortExpression);
		XmlGridSortColumn sortcol = default(XmlGridSortColumn);
		bool flag = _GridStructure.IsSortedBy(column, ref sortcol);
		_GridStructure.SortColumns.Clear();
		if (flag)
		{
			sortcol.order = ((sortcol.order == ListSortDirection.Ascending) ? ListSortDirection.Descending : ListSortDirection.Ascending);
			_GridStructure.AddSortColumn(sortcol);
		}
		else
		{
			sortcol.datasrc = e.SortExpression;
			sortcol.order = ListSortDirection.Ascending;
			_GridStructure.AddSortColumn(sortcol);
		}
	}

	private void ChangePage(object source, DataGridPageChangedEventArgs e)
	{
		base.CurrentPageIndex = e.NewPageIndex;
		DataBind();
	}

	protected void MarkDataError(string rowid, XmlGridColumn col, InvalidGridInputValue err, XmlNode node)
	{
		_DataSource.SetDataError(rowid, col.DataSrc, err.BadValue, err.Message);
		XmlGridEvent xmlGridEvent = (XmlGridEvent)base.Events[_OnInvalidInputError];
		if (xmlGridEvent != null)
		{
			XmlGridEventArgs args = new XmlGridEventArgs(null, col, node);
			xmlGridEvent(this, args);
		}
	}

	public void ClearUpdates()
	{
		using XmlReader reader = XmlReader.Create(new StringReader("<ChangeList />"));
		XmlChangeList.Load(reader);
	}

	public void ClearSelection()
	{
		_selectedRowIDs = null;
		if (_selectedRows != null)
		{
			_selectedRows.Clear();
		}
		if (GridStructure.SelectionType != XmlGridSelection.WebStyle || _GridStructure == null || _DataSource == null || _DataSource.Rows == null)
		{
			return;
		}
		foreach (XmlGridRow row in _DataSource.Rows)
		{
			row.IsSelected = false;
		}
	}

	public bool ValidateChangeList()
	{
		bool result = false;
		if (XmlChangeList.ChildNodes[0].ChildNodes.Count > 0)
		{
			XmlGridEvent xmlGridEvent = (XmlGridEvent)base.Events[_OnValidateChangeList];
			XmlGridEvent xmlGridEvent2 = (XmlGridEvent)base.Events[_OnAddRow];
			XmlGridEvent xmlGridEvent3 = (XmlGridEvent)base.Events[_OnDeleteRow];
			XmlGridEvent xmlGridEvent4 = (XmlGridEvent)base.Events[_OnPreValidation];
			XmlGridEvent xmlGridEvent5 = (XmlGridEvent)base.Events[_OnPostValidation];
			XmlGridEvent xmlGridEvent6 = (XmlGridEvent)base.Events[_OnUpdated];
			if (xmlGridEvent != null)
			{
				XmlGridEventArgs e = new XmlGridEventArgs(XmlChangeList);
				xmlGridEvent(this, e);
				if (e.CancelEvent)
				{
					return true;
				}
			}
			string xpath = "/ChangeList/Add" + (_IsDataCached ? "[not(@InDS)]" : "");
			string xpath2 = "/ChangeList/Delete" + (_IsDataCached ? "[not(@InDS)]" : "");
			string xpath3 = "/ChangeList/Change" + (_IsDataCached ? "[not(@InDS)]" : "");
			XmlNodeList xmlNodeList = XmlChangeList.DocumentElement.SelectNodes(xpath);
			XmlNodeList xmlNodeList2 = XmlChangeList.DocumentElement.SelectNodes(xpath2);
			XmlNodeList xmlNodeList3 = XmlChangeList.DocumentElement.SelectNodes(xpath3);
			if (xmlNodeList.Count > 0)
			{
				foreach (XmlElement item in xmlNodeList)
				{
					if (xmlGridEvent2 != null)
					{
						XmlGridEventArgs args = new XmlGridEventArgs(xmlNodeList3, null, item);
						xmlGridEvent2(this, args);
					}
					else
					{
						string value = _DataSource.NewRow();
						string value2 = item.Attributes["Row"].Value;
						XmlNodeList xmlNodeList4 = XmlChangeList.DocumentElement.SelectNodes("/ChangeList/*[@Row = '" + value2 + "']");
						foreach (XmlElement item2 in xmlNodeList4)
						{
							item2.SetAttribute("Row", value);
						}
					}
					item.SetAttribute("InDS", "1");
				}
			}
			if (xmlNodeList2.Count > 0)
			{
				foreach (XmlElement item3 in xmlNodeList2)
				{
					if (xmlGridEvent3 != null)
					{
						XmlGridEventArgs args2 = new XmlGridEventArgs(xmlNodeList3, null, item3);
						xmlGridEvent3(this, args2);
					}
					else
					{
						string value3 = item3.Attributes["Row"].Value;
						_DataSource.DeleteRow(value3);
						XmlNode xmlNode = XmlChangeList.DocumentElement.SelectSingleNode("/ChangeList/Add[@Row = '" + value3 + "']");
						if (xmlNode != null)
						{
							XmlChangeList.ChildNodes[0].RemoveChild(xmlNode);
							XmlChangeList.ChildNodes[0].RemoveChild(item3);
						}
					}
					item3.SetAttribute("InDS", "1");
				}
			}
			if (xmlNodeList3.Count > 0)
			{
				foreach (XmlElement item4 in xmlNodeList3)
				{
					string value4 = item4.Attributes["Column"].Value;
					XmlGridColumn xmlGridColumn = GridStructure.Columns[value4];
					if (xmlGridColumn == null || xmlGridColumn.DataSrc == null)
					{
						continue;
					}
					if (!xmlGridColumn.Editable && !xmlGridColumn.Changeable)
					{
						throw new SecurityException("ChangeList contained change reference to non-editable column.");
					}
					object obj = null;
					string dataSrc = xmlGridColumn.DataSrc;
					string value5 = item4.Attributes["Row"].Value;
					try
					{
						bool flag = false;
						if (xmlGridEvent4 != null)
						{
							XmlGridEventArgs e2 = new XmlGridEventArgs(xmlNodeList3, xmlGridColumn, item4);
							xmlGridEvent4(this, e2);
							obj = e2.FinalValue;
							if (e2.CancelEvent)
							{
								flag = true;
							}
						}
						if (!flag)
						{
							if (obj == null)
							{
								obj = xmlGridColumn.ValidateInput(item4.Attributes["Value"].Value);
							}
							_DataSource.UpdateRow(value5, dataSrc, obj);
						}
						item4.SetAttribute("InDS", "1");
					}
					catch (InvalidGridInputValue err)
					{
						MarkDataError(value5, xmlGridColumn, err, item4);
					}
				}
				if (xmlGridEvent5 != null)
				{
					foreach (XmlNode item5 in xmlNodeList3)
					{
						string value6 = item5.Attributes["Column"].Value;
						XmlGridColumn xmlGridColumn2 = GridStructure.Columns[value6];
						string value7 = item5.Attributes["Row"].Value;
						string dataSrc2 = xmlGridColumn2.DataSrc;
						if (_DataSource.GetDataError(value7, dataSrc2) != null)
						{
							continue;
						}
						try
						{
							XmlGridEventArgs e3 = new XmlGridEventArgs(xmlNodeList3, xmlGridColumn2, item5, _DataSource.GetCell(value7, xmlGridColumn2.DataSrc).ToString());
							xmlGridEvent5(this, e3);
							if (e3.CancelEvent)
							{
								break;
							}
						}
						catch (InvalidGridInputValue err2)
						{
							MarkDataError(value7, xmlGridColumn2, err2, item5);
						}
					}
				}
				xmlGridEvent6?.Invoke(this, new XmlGridEventArgs(xmlNodeList3));
				result = true;
			}
		}
		ChangesValidated = true;
		return result;
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == null)
		{
			throw new ArgumentException();
		}
		string[] array = eventArgument.Split(' ');
		if (array.Length != 2)
		{
			return;
		}
		string text = array[0];
		string text2 = array[1];
		switch (text)
		{
		case "Sort":
			if (GridStructure.Columns[text2] != null)
			{
				string sortExpression = GridStructure.Columns[text2].SortExpression;
				DataGridCommandEventArgs dce = new DataGridCommandEventArgs(null, this, new CommandEventArgs(text, sortExpression));
				DataGridSortCommandEventArgs e = new DataGridSortCommandEventArgs(this, dce);
				OnSortCommand(e);
			}
			break;
		case "Page":
		{
			if (int.TryParse(text2, out var result))
			{
				base.CurrentPageIndex = result;
			}
			break;
		}
		}
	}

	protected override void LoadViewState(object savedState)
	{
		ULS.SendTraceTag(1713476u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Enter XmlGrid.LoadViewState");
		if (savedState != null)
		{
			object[] array = (object[])savedState;
			GridStructure = (XmlGridStructure)array[0];
			base.CurrentPageIndex = (int)array[1];
			((IStateManager)HeaderStyle).LoadViewState(array[2]);
			((IStateManager)PagerStyle).LoadViewState(array[3]);
			((IStateManager)FooterStyle).LoadViewState(array[4]);
		}
		ULS.SendTraceTag(1713477u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Leave XmlGrid.LoadViewState");
	}

	protected override object SaveViewState()
	{
		ULS.SendTraceTag(1713478u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Enter XmlGrid.SaveViewState");
		object[] result = new object[5]
		{
			GridStructure,
			base.CurrentPageIndex,
			((IStateManager)HeaderStyle).SaveViewState(),
			((IStateManager)PagerStyle).SaveViewState(),
			((IStateManager)FooterStyle).SaveViewState()
		};
		ULS.SendTraceTag(1713479u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Leave XmlGrid.SaveViewState");
		return result;
	}
}
