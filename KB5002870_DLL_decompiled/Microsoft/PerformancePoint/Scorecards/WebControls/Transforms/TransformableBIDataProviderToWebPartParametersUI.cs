using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.WebControls.Transforms;

internal sealed class TransformableBIDataProviderToWebPartParametersUI : TransformerUIBase
{
	private readonly TransformableBIDataProviderToWebPartParametersTransformer _transformer;

	private readonly TransformerGridView _transformerGridView = new TransformerGridView();

	private readonly Panel _transformerGridViewPanel = new Panel();

	private readonly TransformerToolBar _transformerToolBar = new TransformerToolBar();

	private readonly TransformerToolBarCell _addMappingToolBarCell = new AddMappingToolBarCell("AddRow");

	private readonly TransformerToolBarCell _removeMappingToolBarCell = new RemoveMappingToolBarCell("RemoveRow");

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

	public TransformableBIDataProviderToWebPartParametersUI(TransformableBIDataProviderToWebPartParametersTransformer transformer)
	{
		_transformer = transformer;
		base.Succeeded += TransformerUI_Succeeded;
		base.ConfigurationLoaded += TransformerUI_ConfigurationLoaded;
	}

	private void TransformerUI_ConfigurationLoaded(object sender, EventArgs e)
	{
		UpdateView();
	}

	private void TransformerUI_Succeeded(object sender, EventArgs e)
	{
		_transformer.ConfigurationState = base.CurrentConfiguration;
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
			_transformerGridView.ShowEncodeAsSetColumn = true;
			TransformerGridView transformerGridView = _transformerGridView;
			transformerGridView.SelectedIndexChanged = (EventHandler<GridViewSelectEventArgs>)Delegate.Combine(transformerGridView.SelectedIndexChanged, new EventHandler<GridViewSelectEventArgs>(OnSelectedIndexChanged));
			TransformerGridView transformerGridView2 = _transformerGridView;
			transformerGridView2.BeginPointChanged = (EventHandler<BeginPointChangedEventArgs>)Delegate.Combine(transformerGridView2.BeginPointChanged, new EventHandler<BeginPointChangedEventArgs>(OnBeginPointChanged));
			TransformerGridView transformerGridView3 = _transformerGridView;
			transformerGridView3.EndPointChanged = (EventHandler<EndPointChangedEventArgs>)Delegate.Combine(transformerGridView3.EndPointChanged, new EventHandler<EndPointChangedEventArgs>(OnEndPointChanged));
			TransformerGridView transformerGridView4 = _transformerGridView;
			transformerGridView4.EncodeAsSetChanged = (EventHandler<EncodeAsSetChangedEventArgs>)Delegate.Combine(transformerGridView4.EncodeAsSetChanged, new EventHandler<EncodeAsSetChangedEventArgs>(OnEncodeAsSetChanged));
			TransformerGridView transformerGridView5 = _transformerGridView;
			transformerGridView5.FilterBeginPoint = (TransformerGridView.FilterBeginPointDelegate)Delegate.Combine(transformerGridView5.FilterBeginPoint, new TransformerGridView.FilterBeginPointDelegate(ShouldFilterBeginPoint));
			TransformerGridView transformerGridView6 = _transformerGridView;
			transformerGridView6.FilterEndPoint = (TransformerGridView.FilterEndPointDelegate)Delegate.Combine(transformerGridView6.FilterEndPoint, new TransformerGridView.FilterEndPointDelegate(ShouldFilterEndPoint));
			_transformerGridViewPanel.Controls.Add(_transformerGridView);
			updatePanel.ContentTemplateContainer.Controls.Add(_transformerToolBar);
			updatePanel.ContentTemplateContainer.Controls.Add(_transformerGridViewPanel);
			UpdateView();
			if (_transformer.Schema == null || _transformer.Schema.Count == 0)
			{
				_transformerGridView.EmptyDataText = InternalHelper.GetString("TransformerNoSchemaError");
				base.IsFinishEnabled = false;
			}
		}
		return tableRow;
	}

	private void OnSelectedIndexChanged(object sender, GridViewSelectEventArgs e)
	{
		UpdateView();
	}

	private void OnEncodeAsSetChanged(object sender, EncodeAsSetChangedEventArgs e)
	{
		ProviderConsumerTransformations providerConsumerTransformations = base.CurrentConfiguration.ProviderConsumerTransformations;
		TransformProviderConsumerRecord val = providerConsumerTransformations.FindByMappingId(e.MappingID);
		if (val != null)
		{
			val.EncodeAsSet = e.EncodeAsSet;
		}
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

	private void UpdateView()
	{
		XmlSerializer xmlSerializer = new XmlSerializer(((object)base.CurrentConfiguration).GetType());
		StringWriter textWriter = new StringWriter(CultureInfo.InvariantCulture);
		xmlSerializer.Serialize(textWriter, base.CurrentConfiguration);
		_transformerGridView.SetView(base.CurrentConfiguration.ProviderConsumerTransformations.Records);
		_addMappingToolBarCell.Enabled = IsAddEnabled;
		_removeMappingToolBarCell.Enabled = IsDeleteEnabled;
	}

	private bool IsAddEnabledForConsumerParameters()
	{
		bool result = false;
		foreach (BIConsumerParameter consumerParameter in _transformer.ConsumerParameters)
		{
			if (!ShouldFilterEndPoint(consumerParameter))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private bool IsAddEnabledForProviderParameters()
	{
		bool flag = false;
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
		return flag;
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
}
