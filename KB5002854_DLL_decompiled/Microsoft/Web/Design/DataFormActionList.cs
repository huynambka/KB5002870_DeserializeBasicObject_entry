using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.Reflection;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class DataFormActionList : DesignerActionList
{
	private IWebDataFormCallback _callback;

	private DataFormDropDownItem _currentPreview;

	private DataFormDropDownItem _currentDataSource;

	private DataFormDesigner _designer;

	private bool _badWebPart;

	private bool _noSort;

	private bool _noFilter;

	private bool _enableSampleData = true;

	private bool _InvalidDataSource;

	private bool _noEditColumn;

	private bool _noWebPartSupport = true;

	private bool _disablePaging;

	private bool _dfwpSafeEditingRestricted;

	private bool _noMoreOption;

	private int _sourceCount;

	private string[] _rgszSourceName;

	private string _filterText;

	private string _sortGroupText;

	private string _pagingText;

	private bool _showWithSampleData;

	private bool _bEnableEdit;

	private bool _bEnableDelete;

	private bool _bEnableInsert;

	private int _dataViewMode;

	[Editor(typeof(DataFormPreviewUITypeEditor), typeof(UITypeEditor))]
	[TypeConverter(typeof(DataFormControlDropDownItemConverter))]
	public DataFormDropDownItem CurrentPreview
	{
		get
		{
			return _currentPreview;
		}
		set
		{
			int previewIndex = _currentPreview.PreviewIndex;
			_currentPreview = value;
			if (previewIndex != value.PreviewIndex)
			{
				_callback.SwitchToPreview(value.PreviewIndex);
			}
		}
	}

	public bool ShowWithSampleData
	{
		get
		{
			return _showWithSampleData;
		}
		set
		{
			_showWithSampleData = value;
			_callback.DoShowWithSampleData(_showWithSampleData);
		}
	}

	public bool EnableSampleData
	{
		get
		{
			return _enableSampleData;
		}
		set
		{
			_enableSampleData = value;
		}
	}

	public bool EnableEdit
	{
		get
		{
			return _bEnableEdit;
		}
		set
		{
			_bEnableEdit = value;
		}
	}

	public bool EnableDelete
	{
		get
		{
			return _bEnableDelete;
		}
		set
		{
			_bEnableDelete = value;
		}
	}

	public bool EnableInsert
	{
		get
		{
			return _bEnableInsert;
		}
		set
		{
			_bEnableInsert = value;
		}
	}

	internal int DataViewMode
	{
		get
		{
			return _dataViewMode;
		}
		set
		{
			_dataViewMode = value;
		}
	}

	internal string FilterText
	{
		get
		{
			return _filterText;
		}
		set
		{
			_filterText = CutOffText(value);
		}
	}

	internal string SortGroupText
	{
		get
		{
			return _sortGroupText;
		}
		set
		{
			_sortGroupText = CutOffText(value);
		}
	}

	internal bool BadWebPart
	{
		get
		{
			return _badWebPart;
		}
		set
		{
			_badWebPart = value;
		}
	}

	internal bool NoSort
	{
		get
		{
			return _noSort;
		}
		set
		{
			_noSort = value;
		}
	}

	internal bool NoFilter
	{
		get
		{
			return _noFilter;
		}
		set
		{
			_noFilter = value;
		}
	}

	internal bool InvalidDataSource
	{
		get
		{
			return _InvalidDataSource;
		}
		set
		{
			_InvalidDataSource = value;
		}
	}

	internal bool NoEditColumn
	{
		get
		{
			return _noEditColumn;
		}
		set
		{
			_noEditColumn = value;
		}
	}

	internal bool NoWebPartSupport
	{
		get
		{
			return _noWebPartSupport;
		}
		set
		{
			_noWebPartSupport = value;
		}
	}

	internal bool DisablePaging
	{
		get
		{
			return _disablePaging;
		}
		set
		{
			_disablePaging = value;
		}
	}

	internal bool DFWPSafeEditingRestricted
	{
		get
		{
			return _dfwpSafeEditingRestricted;
		}
		set
		{
			_dfwpSafeEditingRestricted = value;
		}
	}

	internal bool NoMoreOption
	{
		get
		{
			return _noMoreOption;
		}
		set
		{
			_noMoreOption = value;
		}
	}

	internal string PagingText
	{
		get
		{
			return _pagingText;
		}
		set
		{
			_pagingText = CutOffText(value);
		}
	}

	internal Font ParentFont => ((IWebSmartTasksProvider)_designer).GetPanelFont();

	internal void SetCurrentPreview(int previewMode)
	{
		_currentPreview = new DataFormDropDownItem(previewMode, DataFormPreviewUITypeEditor.s_rgszPreview[previewMode]);
	}

	public string CutOffText(string text)
	{
		if (text.Length <= 35)
		{
			return text;
		}
		return text.Substring(0, 35) + "...";
	}

	internal int ItemCount()
	{
		return _sourceCount;
	}

	internal void Reset()
	{
		_currentPreview = new DataFormDropDownItem(0, DataFormPreviewUITypeEditor.s_rgszPreview[0]);
	}

	internal string ItemAt(int index)
	{
		if (index >= 0 && index <= _sourceCount)
		{
			return _rgszSourceName[index];
		}
		return string.Empty;
	}

	internal void SetAvailableDataSource(string dataSourceText, int srcIndex)
	{
		string text = dataSourceText;
		while (!string.IsNullOrEmpty(text))
		{
			int num = text.IndexOf(';');
			text = ((num <= 0) ? string.Empty : text.Substring(num + 1));
			_sourceCount++;
		}
		_rgszSourceName = new string[_sourceCount + 1];
		_sourceCount = 0;
		text = dataSourceText;
		while (!string.IsNullOrEmpty(text))
		{
			int num2 = text.IndexOf(';');
			if (num2 > 0)
			{
				_rgszSourceName[_sourceCount] = text.Substring(0, num2);
				text = text.Substring(num2 + 1);
			}
			else
			{
				_rgszSourceName[_sourceCount] = text;
				text = string.Empty;
			}
			_sourceCount++;
		}
		_rgszSourceName[_sourceCount++] = "From Data Source Library";
		_currentDataSource = new DataFormDropDownItem(srcIndex, _rgszSourceName[srcIndex]);
	}

	public DataFormActionList(IWebDataFormCallback callback, DataFormDesigner designer)
		: base(null)
	{
		_callback = callback;
		_designer = designer;
		Reset();
	}

	public override DesignerActionItemCollection GetSortedActionItems()
	{
		DesignerActionItemCollection designerActionItemCollection = new DesignerActionItemCollection();
		if (!InvalidDataSource && !DFWPSafeEditingRestricted && !NoFilter)
		{
			string text = SR.GetString(SR.Ids.DfwpFilter, CultureInfo.CurrentUICulture);
			designerActionItemCollection.Add(new DesignerActionMethodItem(this, "DoFilter", text + FilterText, "Query Actions"));
		}
		if (!NoSort && !InvalidDataSource && !DFWPSafeEditingRestricted)
		{
			string text = (NoWebPartSupport ? SR.GetString(SR.Ids.DfwpSort, CultureInfo.CurrentUICulture) : SR.GetString(SR.Ids.DfwpSortGroup, CultureInfo.CurrentUICulture));
			designerActionItemCollection.Add(new DesignerActionMethodItem(this, "DoSortGroup", text + SortGroupText, "Query Actions"));
		}
		if (!NoWebPartSupport && !BadWebPart && !InvalidDataSource && !DisablePaging && !DFWPSafeEditingRestricted)
		{
			string text = SR.GetString(SR.Ids.DfwpPaging, CultureInfo.CurrentUICulture);
			designerActionItemCollection.Add(new DesignerActionMethodItem(this, "DoPaging", text + PagingText, "Query Actions"));
		}
		if (!NoEditColumn && !InvalidDataSource && !DFWPSafeEditingRestricted)
		{
			string text = SR.GetString(SR.Ids.DfwpEditColumn, CultureInfo.CurrentUICulture);
			designerActionItemCollection.Add(new DesignerActionMethodItem(this, "DoEditColumn", text, "View Actions"));
		}
		if (!BadWebPart && !InvalidDataSource && !DFWPSafeEditingRestricted)
		{
			string text = SR.GetString(SR.Ids.DfwpLayout, CultureInfo.CurrentUICulture);
			designerActionItemCollection.Add(new DesignerActionMethodItem(this, "DoViewFormat", text, "View Actions"));
		}
		if (!InvalidDataSource && !DFWPSafeEditingRestricted)
		{
			string text = SR.GetString(SR.Ids.DfwpPreview, CultureInfo.CurrentUICulture);
			string description = SR.GetString(SR.Ids.PreviewActionsToolTip, CultureInfo.CurrentUICulture);
			designerActionItemCollection.Add(new DesignerActionPropertyItem("CurrentPreview", text, "Preview Actions", description));
			if (EnableSampleData)
			{
				text = SR.GetString(SR.Ids.PreviewSampleData, CultureInfo.CurrentUICulture);
				string description2 = SR.GetString(SR.Ids.PreviewSampleDataToolTip, CultureInfo.CurrentUICulture);
				designerActionItemCollection.Add(new DesignerActionPropertyItem("ShowWithSampleData", text, "Show Sample Data", description2));
			}
			text = SR.GetString(SR.Ids.DfwpConditionalFormatting, CultureInfo.CurrentUICulture);
			designerActionItemCollection.Add(new DesignerActionMethodItem(this, "DoConditionalFormat", text, "More View Actions"));
			if (!NoWebPartSupport)
			{
				text = SR.GetString(SR.Ids.DfwpConnection, CultureInfo.CurrentUICulture);
				designerActionItemCollection.Add(new DesignerActionMethodItem(this, "DoConnections", text, "More View Actions"));
				text = SR.GetString(SR.Ids.DfwpParameters, CultureInfo.CurrentUICulture);
				designerActionItemCollection.Add(new DesignerActionMethodItem(this, "DoParameter", text, "More View Actions"));
			}
		}
		if (!InvalidDataSource)
		{
			string text = SR.GetString(SR.Ids.DfwpRefreshDataView, CultureInfo.CurrentUICulture);
			designerActionItemCollection.Add(new DesignerActionMethodItem(this, "RefreshDataView", text, "Refresh Actions"));
		}
		if (!NoMoreOption && !InvalidDataSource && !DFWPSafeEditingRestricted)
		{
			string text = SR.GetString(SR.Ids.DfwpMoreOptions, CultureInfo.CurrentUICulture);
			designerActionItemCollection.Add(new DesignerActionMethodItem(this, "DoMoreOptions", text, "Refresh Actions"));
		}
		return designerActionItemCollection;
	}

	public void RefreshDataView()
	{
		_callback.RefreshDataView();
	}

	public void DoFilter()
	{
		_callback.DoFilter();
	}

	public void DoSortGroup()
	{
		_callback.DoSortGroup();
	}

	public void DoPaging()
	{
		_callback.DoPaging();
	}

	public void DoEditColumn()
	{
		_callback.DoEditColumn();
	}

	public void DoViewFormat()
	{
		_callback.DoViewFormat();
	}

	public void DoMoreOptions()
	{
		_callback.DoMoreOptions();
	}

	public void DoConnections()
	{
		_callback.DoConnections();
	}

	public void DoConditionalFormat()
	{
		_callback.DoConditionalFormat();
	}

	public void DoParameter()
	{
		_callback.DoParameter();
	}

	public void DoXSLSource()
	{
		_callback.DoXSLSource();
	}

	public void DoConfigDataBase()
	{
		_callback.DoConfigDatabase();
	}
}
