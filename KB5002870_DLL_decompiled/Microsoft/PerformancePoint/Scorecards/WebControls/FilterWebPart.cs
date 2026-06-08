using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.PerformancePoint.Scorecards.Script;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.PerformancePoint.Scorecards.Store;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public class FilterWebPart : ClientWebPart, IDesignTimeHtmlProvider, IApplyAbleFilter
{
	private DataTable _visibilitySet;

	private Filter _filter;

	public override bool IsProviderSelectionsViewState => true;

	public override bool IsVisibilityDefined => true;

	public override DataTable VisibilitySet
	{
		get
		{
			if (_visibilitySet == null)
			{
				InitVisibilitySet();
			}
			return _visibilitySet;
		}
	}

	protected override Func<RepositoryLocation, FirstClassElement> RetrieveItem => (RepositoryLocation location) => (FirstClassElement)(object)SPDataStore.GlobalDataStore.GetFilter(location);

	protected override string ContentType => InternalHelper.GetString("FilterWebPart.ContentType");

	protected override string ContentTypeImage => ServerUrl.WebSiteResourcesItem("PPSContentType.gif");

	public bool FilterConfigured
	{
		[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return true;
		}
	}

	public bool FilterConnected
	{
		[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return true;
		}
	}

	private Filter CurrentFilter
	{
		get
		{
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			if (_filter == null && !RepositoryLocation.IsNullOrEmpty(base.Location))
			{
				_filter = SPDataStore.GlobalDataStore.GetFilter(base.Location);
				if (_filter == null)
				{
					throw new BpmException(InternalHelper.GetString("WebPart.Exception.FailedToLoadFilter"));
				}
			}
			return _filter;
		}
	}

	public FilterWebPart()
	{
		base.IsTitleLink = false;
	}

	private void SetConsumerParameters()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		List<BIConsumerParameter> list = new List<BIConsumerParameter>();
		List<ConsumerParameter> list2 = new List<ConsumerParameter>();
		PropertyDescriptorCollection consumerParameters = null;
		Filter filter = SPDataStore.GlobalDataStore.GetFilter(base.Location);
		if (filter != null)
		{
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			foreach (EndPoint item in (CollectionBase)(object)filter.EndPoints)
			{
				EndPoint val = item;
				list.Add(new BIConsumerParameter(val.UniqueName, val.AcceptsMultipleFilterLinks, typeof(string)));
				list2.Add(new ConsumerParameter(val.UniqueName, (ConsumerParameterCapabilities)7));
				dataTable.Columns.Add(new DataColumn(val.UniqueName, typeof(string)));
			}
			dataTable.Rows.Add(dataTable.NewRow());
			consumerParameters = TypeDescriptor.GetProperties(dataTable.DefaultView[0]);
		}
		SetConsumerParameters(list);
		SetConsumerParameters(list2);
		SetConsumerParameters(consumerParameters);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		try
		{
			base.IsFilterWebPart = true;
			InitProviderParameters();
			InitConditionalVisibility();
		}
		catch (Exception ex)
		{
			UpdateException(ex.Message);
		}
	}

	[LocalizableConnectionProvider("FilterOutputsConnectionName", "TransformableBIDataProvider", AllowsMultipleConnections = true)]
	public ITransformableBIDataProvider GetITransformableBIDataProvider()
	{
		base.TransformableDataProviderTitle = Title;
		base.TransformableDataProviderConnectionPointName = InternalHelper.GetString("FilterOutputsConnectionName");
		return this;
	}

	[LocalizableConnectionConsumer("FilterInputsBIDataProviderConnectionName", "BIDataProvider", AllowsMultipleConnections = true)]
	public void SetIBIDataProvider(IBIDataProvider biDataProvider)
	{
		if (biDataProvider == null)
		{
			throw new ArgumentNullException("biDataProvider");
		}
		biDataProvider.DataProviderTitle = Title;
		biDataProvider.DataProviderConnectionPointName = InternalHelper.GetString("FilterInputsBIDataProviderConnectionName");
		AddProvider(biDataProvider);
	}

	protected override void RenderContentInternal(HtmlTextWriter htmlTextWriter, StringWriter scriptStringWriter, Unit availableHeight, Unit availableWidth)
	{
		string value = default(string);
		string value2 = default(string);
		WebPartContextUpdate webPartContextUpdate = default(WebPartContextUpdate);
		BIMonitoringServiceApplicationProxy.Default.RenderFilter(ref value, ref value2, ref webPartContextUpdate, base.Location, ClientID, availableHeight, availableWidth, base.WebPartContext);
		htmlTextWriter.Write(value);
		scriptStringWriter.Write(value2);
		SetWebPartContextUpdate(webPartContextUpdate);
	}

	protected override void AddPageLevelDependencies()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (RepositoryLocation.IsNullOrEmpty(base.Location))
		{
			return;
		}
		ResourceDependencies filterDependencies = BIMonitoringServiceApplicationProxy.Default.GetFilterDependencies(base.Location);
		if (filterDependencies == null)
		{
			return;
		}
		if (filterDependencies.ExternalCssDependencies != null)
		{
			string[] externalCssDependencies = filterDependencies.ExternalCssDependencies;
			foreach (string cssRelativePath in externalCssDependencies)
			{
				AddCss(cssRelativePath);
			}
		}
		if (filterDependencies.ScriptDependencies != null)
		{
			ScriptDependency[] scriptDependencies = filterDependencies.ScriptDependencies;
			foreach (ScriptDependency scriptDependency in scriptDependencies)
			{
				AddScript(scriptDependency);
			}
		}
		if (!string.IsNullOrEmpty(filterDependencies.CustomStartupScript))
		{
			string text = string.Format(CultureInfo.InvariantCulture, "FilterWebPartStartupScript_{0}", new object[1] { ClientID });
			if (!SPPageContentManager.IsStartupScriptRegistered(Page, GetType(), text))
			{
				SPPageContentManager.RegisterStartupScript(Page, GetType(), text, filterDependencies.CustomStartupScript);
			}
		}
	}

	public override void OnInitProvider()
	{
		base.OnInitProvider();
		InitProviderParameters();
	}

	protected void InitProviderParameters()
	{
		Filter currentFilter = CurrentFilter;
		if (currentFilter == null)
		{
			return;
		}
		ParameterDefinition val = currentFilter.BeginPoints[0];
		DataTable dataTable;
		if (base.ProviderParameterSelections.TryGetValue(Constants.FilterWebPartParameterName, out var value))
		{
			dataTable = val.DisplayValues.Clone();
			foreach (string item in value)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow[val.KeyColumn] = item;
				dataTable.Rows.Add(dataRow);
			}
		}
		else
		{
			dataTable = BIMonitoringServiceApplicationProxy.Default.GetFilterDisplayData(base.Location, val, value, true, true, base.WebPartContext);
		}
		if (dataTable != null)
		{
			dataTable.TableName = Constants.FilterWebPartParameterName;
			SetProviderParameterSelectedValues(dataTable, val.KeyColumn);
		}
	}

	protected void InitConditionalVisibility()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		Filter currentFilter = CurrentFilter;
		if (currentFilter != null)
		{
			ParameterDefinition val = currentFilter.BeginPoints[0];
			if ((int)val.EmitterType == 0 || (int)val.EmitterType == 1)
			{
				base.VisibilityParameterName = Constants.FilterWebPartParameterName;
			}
		}
	}

	protected void InitVisibilitySet()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		Filter currentFilter = CurrentFilter;
		if (currentFilter != null)
		{
			ParameterDefinition val = currentFilter.BeginPoints[0];
			if ((int)val.EmitterType == 0 || (int)val.EmitterType == 1)
			{
				base.VisibilityParameterName = Constants.FilterWebPartParameterName;
				_visibilitySet = BIMonitoringServiceApplicationProxy.Default.GetFilterDisplayData(base.Location, val, (List<string>)null, false, false, (WebPartContext)null);
				_visibilitySet.TableName = Constants.FilterWebPartParameterName;
				base.VisibilityDisplayColumn = val.DisplayColumn;
				base.VisibilityKeyColumn = val.KeyColumn;
			}
		}
	}

	protected override DataTable ProcessDataRequest(DataTable parameterValues, BIDataRequest request)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		if (parameterValues == null)
		{
			throw new ArgumentNullException("parameterValues");
		}
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		Filter currentFilter = CurrentFilter;
		ParameterDefinition val = currentFilter.BeginPoints[0];
		ParameterMessage val2 = new ParameterMessage();
		((ParameterDefinition)val2).CopyFrom(val);
		val2.Values = parameterValues;
		val2.DashboardItemId = Guid.Empty;
		val2.MappingId = new Guid(request.MappingId);
		((ParameterDefinition)val2).ParameterProviderId = val.ParameterProviderId;
		ParameterMapping val3 = new ParameterMapping();
		val3.Id = val2.MappingId;
		val3.DashboardItemId = val2.DashboardItemId;
		val3.ParameterUniqueName = val.ParameterUniqueName;
		val3.EndPointUniqueName = parameterValues.TableName;
		val3.SourceColumnName = request.ValuesColumnName;
		val3.PostFormula = request.QueryFormula;
		WebPartContext val4 = null;
		if (((CollectionBase)(object)currentFilter.EndPoints).Count > 0 && base.WebPartContext.FilterSelections.Count > 0)
		{
			val4 = base.WebPartContext;
		}
		DataTable parameterMessageData = BIMonitoringServiceApplicationProxy.Default.GetParameterMessageData(base.Location, val2, currentFilter.DataSourceLocation, val3, val4);
		parameterMessageData.TableName = Constants.FilterWebPartParameterName;
		return parameterMessageData;
	}

	protected override void SetParameters()
	{
		SetConsumerParameters();
		SetProviderParameters();
	}

	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public void SaveCurrentChoicesAsPersonalized()
	{
		if (base.ProviderParameterSelections.TryGetValue(Constants.FilterWebPartParameterName, out var value))
		{
			ParameterDefinition val = CurrentFilter.BeginPoints[0];
			BIMonitoringServiceApplicationProxy.Default.SaveFilterValues(base.Location, val, value);
		}
	}

	public string GetDesignTimeHtml()
	{
		return string.Format(CultureInfo.InvariantCulture, "<img src='{0}' title='{1}' />", new object[2]
		{
			ServerUrl.WebSiteResourcesItem("ppsfpvw.png"),
			ContentType
		});
	}

	private void SetProviderParameters()
	{
		List<BIProviderParameter> list = new List<BIProviderParameter>();
		ParameterDefinition val = CurrentFilter.BeginPoints[0];
		DataTable dataTable = new DataTable(Constants.FilterWebPartParameterName);
		dataTable.Locale = CultureInfo.InvariantCulture;
		if (val.DisplayValues != null)
		{
			foreach (DataColumn column in val.DisplayValues.Columns)
			{
				if (column.ExtendedProperties.ContainsKey("ShowColumn") && bool.TryParse(column.ExtendedProperties["ShowColumn"].ToString(), out var result) && result)
				{
					dataTable.Columns.Add(new DataColumn(column.ColumnName, typeof(string)));
				}
			}
		}
		dataTable.Rows.Add(dataTable.NewRow());
		list.Add(new BIProviderParameter(Constants.FilterWebPartParameterName, InternalHelper.GetString("FilterValuesDisplayName"), val.DisplayColumn, TypeDescriptor.GetProperties(dataTable.DefaultView[0]), allowQueryFormula: true));
		dataTable.Rows.Clear();
		SetProviderParameters(list);
	}
}
