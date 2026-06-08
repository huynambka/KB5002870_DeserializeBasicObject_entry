using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.PerformancePoint.Scorecards.WebControls.Transforms;

internal sealed class TransformerGridView : CompositeControl
{
	public delegate bool FilterBeginPointDelegate(BIProviderParameter parameter, string beginPointName);

	public delegate bool FilterEndPointDelegate(BIConsumerParameter parameter);

	private readonly SPGridView _gridView = new SPGridView();

	private readonly TransformerGridViewDataSet _dataSet = new TransformerGridViewDataSet();

	private readonly MenuTemplate _sourceValueMenu = new MenuTemplate();

	private readonly MenuTemplate _connectToMenu = new MenuTemplate();

	private DataView _dataView;

	private ReadOnlyCollection<BIProviderParameter> _providerParameters;

	private ReadOnlyCollection<BIConsumerParameter> _consumerParameters;

	private TransformerGridViewPostBackEventHandlers _transformerGridViewPostBackEventHandlers;

	private bool _showEncodeAsSetColumn;

	public EventHandler<GridViewSelectEventArgs> SelectedIndexChanged;

	public EventHandler<BeginPointChangedEventArgs> BeginPointChanged;

	public EventHandler<EndPointChangedEventArgs> EndPointChanged;

	public EventHandler<EncodeAsSetChangedEventArgs> EncodeAsSetChanged;

	public FilterBeginPointDelegate FilterBeginPoint;

	public FilterEndPointDelegate FilterEndPoint;

	public string EmptyDataText
	{
		set
		{
			((GridView)(object)_gridView).EmptyDataText = value;
		}
	}

	public string SelectedRowMappingID
	{
		get
		{
			string result = string.Empty;
			if (((GridView)(object)_gridView).EditIndex != -1)
			{
				GridViewRow gridViewRow = ((GridView)(object)_gridView).Rows[((GridView)(object)_gridView).EditIndex];
				TransformerGridViewDataSet.TransformationRow transformationRow = (TransformerGridViewDataSet.TransformationRow)_dataSet.Transformation.Rows[gridViewRow.DataItemIndex];
				result = transformationRow.MappingID;
			}
			return result;
		}
	}

	public ReadOnlyCollection<BIProviderParameter> ProviderParameters
	{
		set
		{
			_providerParameters = value;
		}
	}

	public ReadOnlyCollection<BIConsumerParameter> ConsumerParameters
	{
		set
		{
			_consumerParameters = value;
		}
	}

	public bool ShowEncodeAsSetColumn
	{
		set
		{
			_showEncodeAsSetColumn = value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		string text = string.Format(CultureInfo.InvariantCulture, "\r\nfunction BI_FindAndFixMenu() {{\r\n    var gridView = document.getElementById('{0}');\r\n\r\n    if (gridView === undefined) return;\r\n    if (gridView.all === undefined) return;\r\n\r\n    for (var i = 0; i < gridView.all.length; i++) {{\r\n        var outer = gridView.all[i];\r\n        if (outer === undefined) return;\r\n        if (outer.className == 'ms-MenuUIPopupBody ms-MenuUIPopupScreen' && \r\n            outer.style['visibility'] == 'visible') {{\r\n            \r\n            var inner = outer.firstChild;\r\n            if (inner === undefined) return;\r\n            var iframe = outer.nextSibling;\r\n            if (iframe === undefined) return;\r\n            var last = iframe.nextSibling;\r\n            if (last === undefined) return;\r\n            \r\n            var top = outer.style['top'];\r\n            if (top != '') {{\r\n                if (parseInt(top) < 0) {{\r\n                    var adjustedTop = gridView.parentNode.scrollTop + 'px';\r\n                    outer.style['top'] = adjustedTop;\r\n                    iframe.style['top'] = '0px';\r\n                    if (last !== null) last.style['display'] = 'none';\r\n                }}\r\n            }}\r\n            var left = outer.style['left'];\r\n            if (left != '') {{\r\n                if (parseInt(left) < 0) {{\r\n                    outer.style['left'] = '0px';\r\n                    iframe.style['left'] = '0px';\r\n                    if (last !== null) last.style['left'] = '0px';\r\n                }}\r\n            }}\r\n            var height = outer.style['height'];\r\n            if (height != '') {{\r\n                if (parseInt(height) > 125) {{\r\n                    outer.style['height'] = '125px';\r\n                    inner.style['height'] = '125px';\r\n                    iframe.style['height'] = '127px';\r\n                    if (last !== null) last.style['height'] = '126px';\r\n                }}\r\n            }}\r\n            return;\r\n        }}\r\n    }}\r\n}}\r\nsetInterval('BI_FindAndFixMenu()', 1000);", new object[1] { ClientID });
		if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, Page.GetType(), "fixUpMenus"))
		{
			SPPageContentManager.RegisterClientScriptBlock(Page, Page.GetType(), "fixUpMenus", text);
		}
	}

	protected override void CreateChildControls()
	{
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Expected O, but got Unknown
		CssRegistration.Register((Control)this, "corev4.css");
		Controls.Add(new LiteralControl("<style type=\"text/css\">\r\n.ms-MenuUI { BACKGROUND-IMAGE: none! important }\r\n.ms-MenuUIIcon { DISPLAY: none! important }\r\n</style>"));
		_transformerGridViewPostBackEventHandlers = new TransformerGridViewPostBackEventHandlers(this);
		_transformerGridViewPostBackEventHandlers.ID = "TransformerGridViewPostBackEventHandlers";
		Controls.Add(_transformerGridViewPostBackEventHandlers);
		((GridView)(object)_gridView).AutoGenerateColumns = false;
		((GridView)(object)_gridView).ShowHeader = true;
		((GridView)(object)_gridView).ShowFooter = false;
		((BaseDataBoundControl)(object)_gridView).DataSource = _dataView;
		((GridView)(object)_gridView).RowDataBound += OnRowDataBound;
		((BaseDataBoundControl)(object)_gridView).DataBound += OnDataBound;
		((GridView)(object)_gridView).SelectedIndexChanging += OnSelectedIndexChanging;
		((Control)(object)_sourceValueMenu).ID = "sourceValueMenu";
		Controls.Add((Control)(object)_sourceValueMenu);
		SPMenuField val = new SPMenuField();
		val.TextFields = "SourceValue";
		val.TokenNameAndValueFields = "ID=MappingID";
		val.MenuFormat = (MenuFormat)2;
		val.MenuTemplateId = ((Control)(object)_sourceValueMenu).ID;
		((DataControlField)(object)val).HeaderText = InternalHelper.GetString("TransformerGridViewSourceValueColumnHeader");
		((GridView)(object)_gridView).Columns.Add((DataControlField)(object)val);
		((Control)(object)_connectToMenu).ID = "connectToMenu";
		Controls.Add((Control)(object)_connectToMenu);
		SPMenuField val2 = new SPMenuField();
		val2.TextFields = "ConnectTo";
		val2.TokenNameAndValueFields = "ID=MappingID";
		val2.MenuFormat = (MenuFormat)2;
		val2.MenuTemplateId = ((Control)(object)_connectToMenu).ID;
		((DataControlField)(object)val2).HeaderText = InternalHelper.GetString("TransformerGridViewConnectToColumnHeader");
		((GridView)(object)_gridView).Columns.Add((DataControlField)(object)val2);
		CheckBoxField checkBoxField = new CheckBoxField();
		checkBoxField.HeaderText = InternalHelper.GetString("TransformerGridViewEncodeAsSetColumnHeader");
		checkBoxField.DataField = "EncodeAsSet";
		checkBoxField.Visible = _showEncodeAsSetColumn;
		checkBoxField.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
		((GridView)(object)_gridView).Columns.Add(checkBoxField);
		Controls.Add((Control)(object)_gridView);
		((Control)(object)_gridView).DataBind();
		base.CreateChildControls();
	}

	private void OnDataBound(object sender, EventArgs e)
	{
		UpdateGridViewMenu();
	}

	private void UpdateGridViewMenu()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		((Control)(object)_sourceValueMenu).Controls.Clear();
		if (_providerParameters != null)
		{
			foreach (BIProviderParameter providerParameter in _providerParameters)
			{
				List<Control> list = CreateMenuItemsForParameter(providerParameter);
				if (list.Count <= 0)
				{
					continue;
				}
				MenuItemTemplate val = new MenuItemTemplate(providerParameter.DisplayName);
				val.Attributes.Add("enabled", "false");
				val.Attributes.Add("disabled", "true");
				((Control)(object)_sourceValueMenu).Controls.Add((Control)(object)val);
				foreach (Control item in list)
				{
					((Control)(object)_sourceValueMenu).Controls.Add(item);
				}
			}
		}
		((Control)(object)_connectToMenu).Controls.Clear();
		if (_consumerParameters == null)
		{
			return;
		}
		foreach (BIConsumerParameter consumerParameter in _consumerParameters)
		{
			((Control)(object)_connectToMenu).Controls.Add((Control)(object)CreateMenuItemForConsumerParameter(consumerParameter));
		}
	}

	private MenuItemTemplate CreateMenuItemForConsumerParameter(BIConsumerParameter parameter)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		bool flag = false;
		MenuItemTemplate val = new MenuItemTemplate(parameter.Name);
		if (FilterEndPoint != null)
		{
			flag = FilterEndPoint(parameter);
		}
		if (!flag)
		{
			val.ClientOnClickUsingPostBackEventFromControl((Control)_transformerGridViewPostBackEventHandlers, string.Format(CultureInfo.InvariantCulture, "{0},%ID%,{1}", new object[2] { "UpdateEndPoint", parameter.Name }));
		}
		else
		{
			val.Attributes.Add("enabled", "false");
			val.Attributes.Add("disabled", "true");
		}
		return val;
	}

	private List<Control> CreateMenuItemsForParameter(BIProviderParameter parameter)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		List<Control> list = new List<Control>();
		foreach (PropertyDescriptor item in parameter.Schema)
		{
			bool flag = false;
			MenuItemTemplate val = new MenuItemTemplate(item.DisplayName);
			val.Attributes["style"] = "text-indent: 10px;";
			if (FilterBeginPoint != null)
			{
				flag = FilterBeginPoint(parameter, item.Name);
			}
			if (!flag)
			{
				val.ClientOnClickUsingPostBackEventFromControl((Control)_transformerGridViewPostBackEventHandlers, string.Format(CultureInfo.InvariantCulture, "{0},%ID%,{1},{2}", new object[3] { "UpdateBeginPoint", parameter.Id, item.Name }));
			}
			else
			{
				val.Attributes.Add("enabled", "false");
				val.Attributes.Add("disabled", "true");
			}
			list.Add((Control)(object)val);
		}
		return list;
	}

	private void OnSelectedIndexChanging(object sender, GridViewSelectEventArgs e)
	{
		UpdateEncodeAsSet(((GridView)(object)_gridView).EditIndex);
		((GridView)(object)_gridView).EditIndex = e.NewSelectedIndex;
		if (SelectedIndexChanged != null)
		{
			SelectedIndexChanged(this, e);
		}
	}

	private void OnRowDataBound(object sender, GridViewRowEventArgs e)
	{
		if (e.Row.RowType == DataControlRowType.DataRow)
		{
			e.Row.RowState = DataControlRowState.Edit;
			if ((e.Row.RowState & DataControlRowState.Selected) == 0)
			{
				e.Row.Attributes.Add("onclick", string.Format(CultureInfo.InvariantCulture, "javascript:__doPostBack('{0}', 'Select${1}');", new object[2]
				{
					((Control)(object)_gridView).UniqueID,
					e.Row.RowIndex
				}));
				e.Row.Attributes.Add("onmouseover", "this.style.cursor = 'hand';");
			}
		}
	}

	public void SetView(IEnumerable<TransformProviderConsumerRecord> transformations)
	{
		_dataSet.Transformation.Clear();
		foreach (TransformProviderConsumerRecord transformation in transformations)
		{
			string sourceValue = string.Empty;
			if (!string.IsNullOrEmpty(transformation.ProviderParameterName) && !string.IsNullOrEmpty(transformation.ValuesColumnName))
			{
				sourceValue = string.Format(CultureInfo.InvariantCulture, "{0}: {1}", new object[2] { transformation.ProviderParameterDisplayName, transformation.ValuesColumnName });
			}
			_dataSet.Transformation.AddTransformationRow(sourceValue, transformation.ConsumerParameterName, transformation.MappingId, transformation.EncodeAsSet);
		}
		_dataView = new DataView(_dataSet.Transformation);
		((Control)(object)_gridView).DataBind();
	}

	public void UpdateBeginPoint(string mappingID, string parameterName, string valuesColumnName)
	{
		EnsureRowSelected(mappingID);
		if (BeginPointChanged != null)
		{
			BeginPointChanged(this, new BeginPointChangedEventArgs(mappingID, parameterName, valuesColumnName));
		}
	}

	private void EnsureRowSelected(string mappingID)
	{
		foreach (GridViewRow row in ((GridView)(object)_gridView).Rows)
		{
			TransformerGridViewDataSet.TransformationRow transformationRow = (TransformerGridViewDataSet.TransformationRow)_dataSet.Transformation.Rows[row.DataItemIndex];
			if (transformationRow.MappingID == mappingID)
			{
				((GridView)(object)_gridView).EditIndex = row.RowIndex;
				((GridView)(object)_gridView).SelectedIndex = row.RowIndex;
				break;
			}
		}
	}

	public void UpdateEndPoint(string mappingID, string consumerParameterName)
	{
		EnsureRowSelected(mappingID);
		if (EndPointChanged != null)
		{
			EndPointChanged(this, new EndPointChangedEventArgs(mappingID, consumerParameterName));
		}
	}

	private void UpdateEncodeAsSet(int rowIndex)
	{
		if (rowIndex != -1 && EncodeAsSetChanged != null)
		{
			GridViewRow gridViewRow = ((GridView)(object)_gridView).Rows[rowIndex];
			TransformerGridViewDataSet.TransformationRow transformationRow = (TransformerGridViewDataSet.TransformationRow)_dataSet.Transformation.Rows[gridViewRow.DataItemIndex];
			if (gridViewRow.Cells.Count == 3 && gridViewRow.Cells[2].Controls[0] is CheckBox checkBox)
			{
				EncodeAsSetChanged(this, new EncodeAsSetChangedEventArgs(transformationRow.MappingID, checkBox.Checked));
			}
		}
	}

	public void ClearSelections()
	{
		((GridView)(object)_gridView).EditIndex = -1;
		((GridView)(object)_gridView).SelectedIndex = -1;
	}
}
