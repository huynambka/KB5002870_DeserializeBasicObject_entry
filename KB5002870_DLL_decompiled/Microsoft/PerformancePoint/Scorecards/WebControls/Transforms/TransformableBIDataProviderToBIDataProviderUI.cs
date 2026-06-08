using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.WebControls.Transforms;

internal sealed class TransformableBIDataProviderToBIDataProviderUI : TransformerUIBase
{
	private const int _parameterValuesColumnIndex = 0;

	private const string ConditionalVisibilityTabID = "conditionalVisibilityTab";

	private const string ProviderFormulaTabID = "providerFormulaTab";

	private const string InformationTabID = "informationTab";

	private readonly TransformableBIDataProviderTransformer _transformer;

	private readonly TransformerToolBar _transformerToolBar = new TransformerToolBar();

	private readonly TransformerToolBarCell _addMappingToolBarCell = new AddMappingToolBarCell("AddRow");

	private readonly TransformerToolBarCell _removeMappingToolBarCell = new RemoveMappingToolBarCell("RemoveRow");

	private readonly TransformerGridView _transformerGridView = new TransformerGridView();

	private readonly Panel _transformerGridViewPanel = new Panel();

	private readonly TransformerTabControl _transformerTabControl = new TransformerTabControl();

	private readonly TransformerProviderFormulaPanel _providerFormulaTabPanel = new TransformerProviderFormulaPanel();

	private readonly TransformerConditionalVisibilityPanel _conditionalVisibilityTabPanel = new TransformerConditionalVisibilityPanel();

	private readonly TransformerInformationTabPanel _informationTabPanel = new TransformerInformationTabPanel();

	private bool IsAddEnabled
	{
		get
		{
			if (IsAddEnabledForProviderParameters())
			{
				return IsAddEnabledForConsumerParameters();
			}
			return false;
		}
	}

	private bool IsDeleteEnabled => !string.IsNullOrEmpty(_transformerGridView.SelectedRowMappingID);

	protected override bool IsValidState
	{
		get
		{
			base.CurrentConfiguration.ConditionalVisibilityRecord.IsDefined = _conditionalVisibilityTabPanel.IsDefined;
			if (!base.IsProviderConsumerTransformationsEmpty && base.IsProviderConsumerTransformationsIncomplete)
			{
				return false;
			}
			if (IsVisibilityDefined && !IsVisibilityIncomplete)
			{
				return true;
			}
			if (base.IsProviderConsumerTransformationsEmpty)
			{
				return false;
			}
			return true;
		}
	}

	private bool IsVisibilityDefined => _conditionalVisibilityTabPanel.IsDefined;

	private bool IsVisibilityIncomplete => !base.CurrentConfiguration.ConditionalVisibilityRecord.IsValid();

	public TransformableBIDataProviderToBIDataProviderUI(TransformableBIDataProviderTransformer transformer)
	{
		_transformer = transformer;
		base.FinishClicked += TransformerUI_FinishClicked;
		base.Succeeded += TransformerUI_Succeeded;
		base.ConfigurationLoaded += TransformerUI_ConfigurationLoaded;
	}

	private void TransformerUI_ConfigurationLoaded(object sender, EventArgs e)
	{
		UpdateView();
	}

	protected override void OnInit(EventArgs e)
	{
		if (Page != null)
		{
			Page.RegisterRequiresControlState(this);
		}
		base.OnInit(e);
	}

	protected override void LoadControlState(object savedState)
	{
		object[] array = (object[])savedState;
		base.LoadControlState(array[0]);
		object obj = array[1];
		base.CurrentConfiguration = (TransformerConfigurationRecord)((obj is TransformerConfigurationRecord) ? obj : null);
	}

	protected override object SaveControlState()
	{
		return new object[2]
		{
			base.SaveControlState(),
			base.CurrentConfiguration
		};
	}

	protected override void OnNotValidState()
	{
		ScriptManager current = ScriptManager.GetCurrent(Page);
		if (current != null)
		{
			if (IsVisibilityDefined && IsVisibilityIncomplete)
			{
				string script = string.Format(CultureInfo.InvariantCulture, "alert('{0}')", new object[1] { InternalHelper.GetString("TransformerVisibilityIncompleteConnections") });
				ScriptManager.RegisterStartupScript(Page, Page.GetType(), "stateNotValid", script, addScriptTags: true);
			}
			else
			{
				base.OnNotValidState();
			}
		}
	}

	public override TableRow CreateContentRow()
	{
		UpdatePanel updatePanel = new UpdatePanel();
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.Controls.Add(updatePanel);
		tableRow.Cells.Add(tableCell);
		if (!Page.IsPostBack)
		{
			updatePanel.ContentTemplateContainer.Controls.Add(new LiteralControl(string.Format(CultureInfo.InvariantCulture, "<span>{0}</span><br />", new object[1] { InternalHelper.GetString("TransformerLoading") })));
		}
		else
		{
			if (base.CurrentConfiguration == null)
			{
				base.CurrentConfiguration = _transformer.ConfigurationState;
			}
			_transformerToolBar.ID = "transformerToolBar";
			_transformerToolBar.ResourcePath = base.ResourcePath;
			_transformerToolBar.Width = 550;
			TransformerToolBarCell addMappingToolBarCell = _addMappingToolBarCell;
			addMappingToolBarCell.OnLinkClick = (EventHandler<EventArgs>)Delegate.Combine(addMappingToolBarCell.OnLinkClick, new EventHandler<EventArgs>(OnAddRowClick));
			_transformerToolBar.AddToolBarCell(_addMappingToolBarCell);
			TransformerToolBarCell removeMappingToolBarCell = _removeMappingToolBarCell;
			removeMappingToolBarCell.OnLinkClick = (EventHandler<EventArgs>)Delegate.Combine(removeMappingToolBarCell.OnLinkClick, new EventHandler<EventArgs>(OnRemoveRowClick));
			_transformerToolBar.AddToolBarCell(_removeMappingToolBarCell);
			_transformerGridViewPanel.ID = "transformerGridViewPanel";
			_transformerGridViewPanel.Height = new Unit(130.0, UnitType.Pixel);
			_transformerGridViewPanel.Width = new Unit(550.0, UnitType.Pixel);
			_transformerGridViewPanel.ScrollBars = ScrollBars.Auto;
			_transformerGridViewPanel.BorderStyle = BorderStyle.Solid;
			_transformerGridViewPanel.BorderWidth = 1;
			_transformerGridViewPanel.BackColor = Color.White;
			_transformerGridView.ID = "transformerGridView";
			_transformerGridView.Height = new Unit(100.0, UnitType.Percentage);
			_transformerGridView.ProviderParameters = _transformer.ProviderParameters;
			_transformerGridView.ConsumerParameters = _transformer.ConsumerParameters;
			TransformerGridView transformerGridView = _transformerGridView;
			transformerGridView.SelectedIndexChanged = (EventHandler<GridViewSelectEventArgs>)Delegate.Combine(transformerGridView.SelectedIndexChanged, new EventHandler<GridViewSelectEventArgs>(OnSelectedIndexChanged));
			TransformerGridView transformerGridView2 = _transformerGridView;
			transformerGridView2.BeginPointChanged = (EventHandler<BeginPointChangedEventArgs>)Delegate.Combine(transformerGridView2.BeginPointChanged, new EventHandler<BeginPointChangedEventArgs>(OnBeginPointChanged));
			TransformerGridView transformerGridView3 = _transformerGridView;
			transformerGridView3.EndPointChanged = (EventHandler<EndPointChangedEventArgs>)Delegate.Combine(transformerGridView3.EndPointChanged, new EventHandler<EndPointChangedEventArgs>(OnEndPointChanged));
			TransformerGridView transformerGridView4 = _transformerGridView;
			transformerGridView4.FilterBeginPoint = (TransformerGridView.FilterBeginPointDelegate)Delegate.Combine(transformerGridView4.FilterBeginPoint, new TransformerGridView.FilterBeginPointDelegate(ShouldFilterBeginPoint));
			TransformerGridView transformerGridView5 = _transformerGridView;
			transformerGridView5.FilterEndPoint = (TransformerGridView.FilterEndPointDelegate)Delegate.Combine(transformerGridView5.FilterEndPoint, new TransformerGridView.FilterEndPointDelegate(ShouldFilterEndPoint));
			_transformerGridViewPanel.Controls.Add(_transformerGridView);
			_transformerTabControl.ID = "transformerTabControl";
			_transformerTabControl.Style.Add(HtmlTextWriterStyle.MarginTop, "10px");
			_transformerTabControl.Height = new Unit(200.0, UnitType.Pixel);
			_transformerTabControl.Width = new Unit(550.0, UnitType.Pixel);
			TransformerTabControl transformerTabControl = _transformerTabControl;
			transformerTabControl.SelectedTabChanged = (EventHandler<EventArgs>)Delegate.Combine(transformerTabControl.SelectedTabChanged, new EventHandler<EventArgs>(OnSelectedTabChanged));
			TransformerTabControlTabStripTab transformerTabControlTabStripTab = new TransformerTabControlTabStripTab();
			transformerTabControlTabStripTab.ID = "informationTab";
			transformerTabControlTabStripTab.Text = InternalHelper.GetString("TransformerInformationTabCaption");
			transformerTabControlTabStripTab.Panel = _informationTabPanel;
			_transformerTabControl.Tabs.Add(transformerTabControlTabStripTab);
			TransformerTabControlTabStripTab transformerTabControlTabStripTab2 = new TransformerTabControlTabStripTab();
			transformerTabControlTabStripTab2.ID = "providerFormulaTab";
			transformerTabControlTabStripTab2.Text = InternalHelper.GetString("TransformerProviderFormulaTabCaption");
			TransformerProviderFormulaPanel providerFormulaTabPanel = _providerFormulaTabPanel;
			providerFormulaTabPanel.ProviderFormulaChanged = (EventHandler<EventArgs>)Delegate.Combine(providerFormulaTabPanel.ProviderFormulaChanged, new EventHandler<EventArgs>(OnProviderFormulaTextChanged));
			transformerTabControlTabStripTab2.Panel = _providerFormulaTabPanel;
			_transformerTabControl.Tabs.Add(transformerTabControlTabStripTab2);
			TransformerTabControlTabStripTab transformerTabControlTabStripTab3 = new TransformerTabControlTabStripTab();
			transformerTabControlTabStripTab3.ID = "conditionalVisibilityTab";
			transformerTabControlTabStripTab3.Text = InternalHelper.GetString("TransformerConditionalVisibilityTabCaption");
			transformerTabControlTabStripTab3.Panel = _conditionalVisibilityTabPanel;
			_conditionalVisibilityTabPanel.ResourcePath = base.ResourcePath;
			_transformerTabControl.Tabs.Add(transformerTabControlTabStripTab3);
			updatePanel.ContentTemplateContainer.Controls.Add(_transformerToolBar);
			updatePanel.ContentTemplateContainer.Controls.Add(_transformerGridViewPanel);
			updatePanel.ContentTemplateContainer.Controls.Add(_transformerTabControl);
			UpdateView();
		}
		return tableRow;
	}

	private void TransformerUI_FinishClicked(object sender, EventArgs e)
	{
		SaveConditionalVisibility();
	}

	private void TransformerUI_Succeeded(object sender, EventArgs e)
	{
		_transformer.ConfigurationState = base.CurrentConfiguration;
	}

	private void LoadConditionalVisibility()
	{
		TransformConditionalVisibilityRecord conditionalVisibilityRecord = base.CurrentConfiguration.ConditionalVisibilityRecord;
		if (!_transformer.Provider.IsVisibilityDefined)
		{
			conditionalVisibilityRecord.IsDefined = false;
		}
		else
		{
			_conditionalVisibilityTabPanel.Initialize(_transformer.Provider.VisibilitySet, _transformer.Provider.VisibilityKeyColumn, _transformer.Provider.VisibilityDisplayColumn, conditionalVisibilityRecord.VisibilitySelections, conditionalVisibilityRecord.IsDefaultVisibility);
		}
	}

	private void SaveConditionalVisibility()
	{
		TransformConditionalVisibilityRecord conditionalVisibilityRecord = base.CurrentConfiguration.ConditionalVisibilityRecord;
		conditionalVisibilityRecord.IsDefined = _conditionalVisibilityTabPanel.IsDefined;
		if (conditionalVisibilityRecord.IsDefined)
		{
			conditionalVisibilityRecord.ProviderParameterName = _conditionalVisibilityTabPanel.ProviderParameterName;
			conditionalVisibilityRecord.IsDefaultVisibility = _conditionalVisibilityTabPanel.IsDefaultVisibility;
			conditionalVisibilityRecord.VisibilitySelections.Clear();
			conditionalVisibilityRecord.VisibilitySelections.AddRange(_conditionalVisibilityTabPanel.VisibilitySelections);
		}
	}

	private void OnSelectedIndexChanged(object sender, GridViewSelectEventArgs e)
	{
		UpdateView();
	}

	private void OnEndPointChanged(object sender, EndPointChangedEventArgs e)
	{
		ProviderConsumerTransformations providerConsumerTransformations = base.CurrentConfiguration.ProviderConsumerTransformations;
		TransformProviderConsumerRecord val = providerConsumerTransformations.FindByMappingId(e.MappingID);
		if (val != null)
		{
			val.ConsumerParameterName = e.ConsumerParameterName;
		}
		UpdateView();
	}

	private void OnBeginPointChanged(object sender, BeginPointChangedEventArgs e)
	{
		ProviderConsumerTransformations providerConsumerTransformations = base.CurrentConfiguration.ProviderConsumerTransformations;
		TransformProviderConsumerRecord val = providerConsumerTransformations.FindByMappingId(e.MappingID);
		if (val != null)
		{
			BIProviderParameter bIProviderParameter = _transformer.LookupProviderParameter(e.ParameterName);
			if (bIProviderParameter != null)
			{
				val.ProviderParameterDisplayName = bIProviderParameter.DisplayName;
				val.DisplayColumnName = bIProviderParameter.DisplayColumnName;
			}
			val.ProviderParameterName = e.ParameterName;
			val.ValuesColumnName = e.ValuesColumnName;
		}
		UpdateView();
	}

	private bool ShouldFilterBeginPoint(BIProviderParameter parameter, string beginPointName)
	{
		bool result = false;
		foreach (TransformProviderConsumerRecord record in base.CurrentConfiguration.ProviderConsumerTransformations.Records)
		{
			if (record.ProviderParameterName == parameter.Id && record.ValuesColumnName == beginPointName)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private bool ShouldFilterEndPoint(BIConsumerParameter parameter)
	{
		bool result = false;
		if (!parameter.AcceptsMultipleValues)
		{
			foreach (TransformProviderConsumerRecord record in base.CurrentConfiguration.ProviderConsumerTransformations.Records)
			{
				if (record.ConsumerParameterName == parameter.Name)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	private void OnProviderFormulaTextChanged(object sender, EventArgs e)
	{
		string selectedRowMappingID = _transformerGridView.SelectedRowMappingID;
		if (!string.IsNullOrEmpty(selectedRowMappingID))
		{
			ProviderConsumerTransformations providerConsumerTransformations = base.CurrentConfiguration.ProviderConsumerTransformations;
			TransformProviderConsumerRecord val = providerConsumerTransformations.FindByMappingId(selectedRowMappingID);
			if (val != null)
			{
				val.ProviderFormula = _providerFormulaTabPanel.ProviderFormula;
			}
			UpdateView();
		}
	}

	public void LoadProviderFormula()
	{
		string providerFormula = string.Empty;
		bool isEditingEnabled = false;
		string selectedRowMappingID = _transformerGridView.SelectedRowMappingID;
		if (!string.IsNullOrEmpty(selectedRowMappingID))
		{
			ProviderConsumerTransformations providerConsumerTransformations = base.CurrentConfiguration.ProviderConsumerTransformations;
			TransformProviderConsumerRecord val = providerConsumerTransformations.FindByMappingId(selectedRowMappingID);
			if (val != null)
			{
				isEditingEnabled = true;
				providerFormula = val.ProviderFormula;
			}
		}
		_providerFormulaTabPanel.IsEditingEnabled = isEditingEnabled;
		_providerFormulaTabPanel.ProviderFormula = providerFormula;
	}

	private void OnSelectedTabChanged(object sender, EventArgs e)
	{
		LoadProviderFormula();
		LoadConditionalVisibility();
	}

	private void LoadInformationalMarkup()
	{
		string selectedRowMappingID = _transformerGridView.SelectedRowMappingID;
		_informationTabPanel.WebPartInformation.Clear();
		_informationTabPanel.WebPartInformation.Add(string.Format(CultureInfo.InvariantCulture, InternalHelper.GetString("TransformerInformationTabPanel.WebPartInformationSendToFormatString"), new object[2]
		{
			_transformer.Provider.TransformableDataProviderTitle,
			_transformer.Provider.TransformableDataProviderConnectionPointName
		}));
		_informationTabPanel.WebPartInformation.Add(string.Format(CultureInfo.InvariantCulture, InternalHelper.GetString("TransformerInformationTabPanel.WebPartInformationGetFromFormatString"), new object[2] { _transformer.DataProviderTitle, _transformer.DataProviderConnectionPointName }));
		if (!string.IsNullOrEmpty(selectedRowMappingID))
		{
			ProviderConsumerTransformations providerConsumerTransformations = base.CurrentConfiguration.ProviderConsumerTransformations;
			TransformProviderConsumerRecord val = providerConsumerTransformations.FindByMappingId(selectedRowMappingID);
			if (val != null)
			{
				_informationTabPanel.FilterInformation.Clear();
				string value = (string.IsNullOrEmpty(val.ValuesColumnName) ? val.ProviderParameterDisplayName : string.Format(CultureInfo.InvariantCulture, "{0}: {1}", new object[2] { val.ProviderParameterDisplayName, val.ValuesColumnName }));
				_informationTabPanel.FilterInformation.Add(new KeyValuePair<string, string>(InternalHelper.GetString("TransformerInformationTabPanel.FilterInformationSourceValue"), value));
				_informationTabPanel.FilterInformation.Add(new KeyValuePair<string, string>(InternalHelper.GetString("TransformerInformationTabPanel.FilterInformationConnectTo"), val.ConsumerParameterName));
				_informationTabPanel.PanelDisplayMode = TransformerInformationTabPanel.DisplayMode.WebPartInformation | TransformerInformationTabPanel.DisplayMode.FilterInformation;
			}
		}
		else
		{
			_informationTabPanel.PanelDisplayMode = TransformerInformationTabPanel.DisplayMode.WebPartInformation | TransformerInformationTabPanel.DisplayMode.Instructions;
		}
	}

	private void OnAddRowClick(object sender, EventArgs e)
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected O, but got Unknown
		ProviderConsumerTransformations providerConsumerTransformations = base.CurrentConfiguration.ProviderConsumerTransformations;
		string text = string.Empty;
		string text2 = string.Empty;
		string text3 = string.Empty;
		string text4 = string.Empty;
		string text5 = string.Empty;
		if (_transformer.ConsumerParameters.Count == 1)
		{
			BIConsumerParameter bIConsumerParameter = _transformer.ConsumerParameters[0];
			text = bIConsumerParameter.Name;
		}
		if (_transformer.ProviderParameters.Count == 1)
		{
			BIProviderParameter bIProviderParameter = _transformer.ProviderParameters[0];
			if (bIProviderParameter.Schema.Count == 1)
			{
				text2 = bIProviderParameter.DisplayName;
				text3 = bIProviderParameter.Id;
				text5 = bIProviderParameter.DisplayColumnName;
				text4 = bIProviderParameter.Schema[0].Name;
			}
		}
		providerConsumerTransformations.Records.Add(new TransformProviderConsumerRecord(text, text3, text2, text4, text5, typeof(string), string.Empty));
		UpdateView();
	}

	private void OnRemoveRowClick(object sender, EventArgs e)
	{
		string selectedRowMappingID = _transformerGridView.SelectedRowMappingID;
		if (!string.IsNullOrEmpty(selectedRowMappingID))
		{
			ProviderConsumerTransformations providerConsumerTransformations = base.CurrentConfiguration.ProviderConsumerTransformations;
			TransformProviderConsumerRecord val = providerConsumerTransformations.FindByMappingId(selectedRowMappingID);
			if (val != null)
			{
				providerConsumerTransformations.Records.Remove(val);
				_transformerGridView.ClearSelections();
			}
			UpdateView();
		}
	}

	private bool IsAddEnabledForConsumerParameters()
	{
		bool result = false;
		if (_transformer.ConsumerParameters != null)
		{
			foreach (BIConsumerParameter consumerParameter in _transformer.ConsumerParameters)
			{
				if (!ShouldFilterEndPoint(consumerParameter))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	private bool IsAddEnabledForProviderParameters()
	{
		bool flag = false;
		if (_transformer.ProviderParameters != null)
		{
			foreach (BIProviderParameter providerParameter in _transformer.ProviderParameters)
			{
				foreach (PropertyDescriptor item in providerParameter.Schema)
				{
					if (!ShouldFilterBeginPoint(providerParameter, item.Name))
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					break;
				}
			}
		}
		return flag;
	}

	private void UpdateView()
	{
		if (base.CurrentConfiguration != null)
		{
			XmlSerializer xmlSerializer = new XmlSerializer(((object)base.CurrentConfiguration).GetType());
			StringWriter textWriter = new StringWriter(CultureInfo.InvariantCulture);
			xmlSerializer.Serialize(textWriter, base.CurrentConfiguration);
			_transformerGridView.SetView(base.CurrentConfiguration.ProviderConsumerTransformations.Records);
			_addMappingToolBarCell.Enabled = IsAddEnabled;
			_removeMappingToolBarCell.Enabled = IsDeleteEnabled;
			LoadProviderFormula();
			LoadConditionalVisibility();
			LoadInformationalMarkup();
		}
	}
}
