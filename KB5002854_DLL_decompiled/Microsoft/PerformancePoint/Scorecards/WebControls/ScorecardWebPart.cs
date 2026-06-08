using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.PerformancePoint.Scorecards.Script;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.PerformancePoint.Scorecards.ServerCommon.Export;
using Microsoft.PerformancePoint.Scorecards.Store;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public sealed class ScorecardWebPart : ClientWebPart, IDesignTimeHtmlProvider, IOfficeExportWebControl
{
	private string _scorecardControlManagerId;

	private DataTable _visibilitySet;

	private bool _isVisibilitySetInitailized;

	protected override string DynamicViewLocation => ServerUrl.DynamicScorecardView;

	protected override string WaitImageLocation => ServerUrl.LoadingImagePath;

	public override bool IsVisibilityDefined => true;

	public override DataTable VisibilitySet
	{
		get
		{
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Expected O, but got Unknown
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Invalid comparison between Unknown and I4
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Expected O, but got Unknown
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Invalid comparison between Unknown and I4
			if (_isVisibilitySetInitailized)
			{
				return _visibilitySet;
			}
			_isVisibilitySetInitailized = true;
			Scorecard scorecard = SPDataStore.GlobalDataStore.GetScorecard(base.Location);
			if (scorecard == null)
			{
				return null;
			}
			ParameterDefinition val = null;
			foreach (ParameterDefinition item in (CollectionBase)(object)scorecard.BeginPoints)
			{
				ParameterDefinition val2 = item;
				if (((int)val2.EmitterType == 0 || (int)val2.EmitterType == 1) && val2.CustomDefinition == Constants.BeginPoint_Kpi)
				{
					val = val2;
					break;
				}
			}
			if (val != null && scorecard.ConfiguredViews != null && ((CollectionBase)(object)scorecard.ConfiguredViews).Count > 0 && scorecard.ConfiguredView.GridViewDefinition != null && scorecard.ConfiguredView.GridViewDefinition.RootRowHeader != null)
			{
				KpiCollection val3 = new KpiCollection();
				List<GridHeaderItem> allHeadersInTree = scorecard.ConfiguredView.GridViewDefinition.RootRowHeader.GetAllHeadersInTree();
				foreach (GridHeaderItem item2 in allHeadersInTree)
				{
					if ((int)item2.HeaderType == 8)
					{
						Kpi kpi = SPDataStore.GlobalDataStore.GetKpi(item2.LinkedKpiLocation);
						if (kpi != null)
						{
							((Collection<Kpi>)(object)val3).Add(kpi);
						}
					}
				}
				_visibilitySet = ScorecardBeginPointsUpdateUtil.BuildDisplayDataTable(val, val3, scorecard.ConfiguredView.GridViewDefinition);
				_visibilitySet.TableName = val.ParameterUniqueName;
				base.VisibilityDisplayColumn = val.DisplayColumn;
				base.VisibilityKeyColumn = val.KeyColumn;
			}
			return _visibilitySet;
		}
	}

	protected override Func<RepositoryLocation, FirstClassElement> RetrieveItem => (RepositoryLocation location) => (FirstClassElement)(object)SPDataStore.GlobalDataStore.GetScorecard(location);

	protected override string ContentType => InternalHelper.GetString("ScorecardWebPart.ContentType");

	protected override string ContentTypeImage => ServerUrl.WebSiteResourcesItem("PPSContentType.gif");

	public ScorecardWebPart()
	{
		base.IsAllowOpenNewWindow = ActionVerbAllowed.Enabled;
		base.IsAllowResetView = ActionVerbAllowed.Enabled;
		base.IsAllowExportToExcel = ActionVerbAllowed.Enabled;
		base.IsAllowExportToPowerPoint = ActionVerbAllowed.Enabled;
		base.IsTitleLink = true;
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		try
		{
			if (!RepositoryLocation.IsNullOrEmpty(base.Location))
			{
				Scorecard scorecard = SPDataStore.GlobalDataStore.GetScorecard(base.Location);
				if (scorecard != null)
				{
					InitProviderParameters(scorecard);
					InitConditionalVisibility(scorecard);
				}
				else
				{
					UpdateException(InternalHelper.GetString("WebPart.Exception.FailedToLoadScorecard"));
				}
			}
		}
		catch (Exception ex)
		{
			Exception ex2 = ServerUtils.HandleException(ex);
			UpdateException(ex2.Message);
		}
	}

	[LocalizableConnectionProvider("ScorecardOutputsConnectionName", "TransformableBIDataProvider", AllowsMultipleConnections = true)]
	public ITransformableBIDataProvider GetITransformableBIDataProvider()
	{
		base.TransformableDataProviderTitle = Title;
		base.TransformableDataProviderConnectionPointName = InternalHelper.GetString("ScorecardOutputsConnectionName");
		return this;
	}

	[LocalizableConnectionConsumer("ScorecardInputsBIDataProviderConnectionName", "BIDataProvider", AllowsMultipleConnections = true)]
	public void SetIBIDataProvider(IBIDataProvider biDataProvider)
	{
		if (biDataProvider == null)
		{
			throw new ArgumentNullException("biDataProvider");
		}
		biDataProvider.DataProviderTitle = Title;
		biDataProvider.DataProviderConnectionPointName = InternalHelper.GetString("ScorecardInputsBIDataProviderConnectionName");
		AddProvider(biDataProvider);
	}

	[CLSCompliant(false)]
	[LocalizableConnectionConsumer("ScorecardInputsFilterValuesConnectionName", "IFilterValues", AllowsMultipleConnections = true)]
	public void SetIFilterValues(IFilterValues value)
	{
		AddProvider(value);
	}

	[LocalizableConnectionConsumer("ScorecardInputsWebPartParametersConnectionName", "IWebPartParameters", AllowsMultipleConnections = true)]
	public void SetIWebPartParameters(IWebPartParameters webPartParameter)
	{
		AddProvider(webPartParameter);
	}

	protected override void RenderContentInternal(HtmlTextWriter htmlTextWriter, StringWriter scriptStringWriter, Unit availableHeight, Unit availableWidth)
	{
		_ = ServerUrl.Resources;
		bool flag = SPControl.IsAccessibilityMode(HttpContext.Current);
		string value = default(string);
		string value2 = default(string);
		WebPartContextUpdate webPartContextUpdate = default(WebPartContextUpdate);
		BIMonitoringServiceApplicationProxy.Default.RenderScorecard(ref value, ref value2, ref webPartContextUpdate, base.Location, ClientID, availableHeight, availableWidth, base.WebPartContext, flag);
		htmlTextWriter.Write(value);
		scriptStringWriter.Write(value2);
		SetWebPartContextUpdate(webPartContextUpdate);
	}

	protected override void AddPageLevelDependencies()
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		if (RepositoryLocation.IsNullOrEmpty(base.Location))
		{
			return;
		}
		if (ServerUrl.CompatibilityLevel == 14)
		{
			ResourceDependencies scorecardDependencies = BIMonitoringServiceApplicationProxy.Default.GetScorecardDependencies(base.Location);
			if (scorecardDependencies != null)
			{
				if (scorecardDependencies.ExternalCssDependencies != null)
				{
					string[] externalCssDependencies = scorecardDependencies.ExternalCssDependencies;
					foreach (string cssRelativePath in externalCssDependencies)
					{
						AddCss(cssRelativePath);
					}
				}
				if (scorecardDependencies.ScriptDependencies != null)
				{
					ScriptDependency[] scriptDependencies = scorecardDependencies.ScriptDependencies;
					foreach (ScriptDependency scriptDependency in scriptDependencies)
					{
						AddScript(scriptDependency);
					}
				}
				if (!string.IsNullOrEmpty(scorecardDependencies.CustomStartupScript))
				{
					string text = string.Format(CultureInfo.InvariantCulture, "ScorecardWebPartStartupScript_{0}", new object[1] { ClientID });
					if (!SPPageContentManager.IsStartupScriptRegistered(Page, GetType(), text))
					{
						SPPageContentManager.RegisterStartupScript(Page, GetType(), text, scorecardDependencies.CustomStartupScript);
					}
				}
			}
		}
		RegisterGlobalScorecardSettings();
		RegisterLocalScorecardSettings();
	}

	public override void OnInitProvider()
	{
		base.OnInitProvider();
		InitProviderParameters(SPDataStore.GlobalDataStore.GetScorecard(base.Location));
	}

	private void InitProviderParameters(Scorecard scorecard)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		if (scorecard == null)
		{
			return;
		}
		foreach (ParameterDefinition item in (CollectionBase)(object)scorecard.BeginPoints)
		{
			ParameterDefinition val = item;
			ParameterMessage val2 = new ParameterMessage();
			((ParameterDefinition)val2).CopyFrom(val);
			val2.DashboardItemId = Guid.Empty;
			((ParameterDefinition)val2).ParameterProviderId = val.ParameterProviderId;
			DataTable dataTable = val.DisplayValues.Clone();
			dataTable.TableName = val.ParameterUniqueName;
			if (base.ProviderParameterSelections.TryGetValue(val.ParameterUniqueName, out var value))
			{
				foreach (string item2 in value)
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow[val.KeyColumn] = SPHttpUtility.UrlKeyValueDecode(item2);
					dataTable.Rows.Add(dataRow);
				}
			}
			SetProviderParameterSelectedValues(dataTable, val.KeyColumn);
		}
	}

	private void InitConditionalVisibility(Scorecard scorecard)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		if (scorecard == null)
		{
			return;
		}
		foreach (ParameterDefinition item in (CollectionBase)(object)scorecard.BeginPoints)
		{
			ParameterDefinition val = item;
			if (((int)val.EmitterType == 0 || (int)val.EmitterType == 1) && val.CustomDefinition == Constants.BeginPoint_Kpi)
			{
				base.VisibilityParameterName = val.ParameterUniqueName;
				break;
			}
		}
	}

	protected override DataTable ProcessDataRequest(DataTable parameterValues, BIDataRequest request)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected O, but got Unknown
		if (parameterValues == null)
		{
			throw new ArgumentNullException("parameterValues");
		}
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		Scorecard scorecard = SPDataStore.GlobalDataStore.GetScorecard(base.Location);
		if (scorecard == null || scorecard.ConfiguredView == null || scorecard.ConfiguredView.GridViewDefinition == null)
		{
			return null;
		}
		ParameterDefinition val = null;
		foreach (ParameterDefinition item in (CollectionBase)(object)scorecard.BeginPoints)
		{
			ParameterDefinition val2 = item;
			if (val2.ParameterUniqueName == request.ProviderParameterName)
			{
				val = val2;
				break;
			}
		}
		ParameterMessage val3 = new ParameterMessage();
		((ParameterDefinition)val3).CopyFrom(val);
		val3.Values = parameterValues;
		val3.DashboardItemId = Guid.Empty;
		val3.MappingId = new Guid(request.MappingId);
		((ParameterDefinition)val3).ParameterProviderId = val.ParameterProviderId;
		ParameterMapping val4 = new ParameterMapping();
		val4.Id = val3.MappingId;
		val4.DashboardItemId = val3.DashboardItemId;
		val4.ParameterUniqueName = val.ParameterUniqueName;
		val4.EndPointUniqueName = parameterValues.TableName;
		val4.SourceColumnName = request.ValuesColumnName;
		val4.PostFormula = request.QueryFormula;
		return BIMonitoringServiceApplicationProxy.Default.GetParameterMessageData(base.Location, val3, scorecard.ConfiguredView.DataSourceLocation, val4, base.WebPartContext);
	}

	protected override void SetParameters()
	{
		SetConsumerParameters();
		SetProviderParameters();
	}

	private void SetProviderParameters()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		Scorecard scorecard = SPDataStore.GlobalDataStore.GetScorecard(base.Location);
		if (scorecard == null)
		{
			return;
		}
		List<BIProviderParameter> list = new List<BIProviderParameter>();
		foreach (ParameterDefinition item in (CollectionBase)(object)scorecard.BeginPoints)
		{
			ParameterDefinition val = item;
			DataTable dataTable = new DataTable(val.ParameterUniqueName);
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
			list.Add(new BIProviderParameter(val.ParameterUniqueName, val.DisplayName, val.DisplayColumn, TypeDescriptor.GetProperties(dataTable.DefaultView[0]), allowQueryFormula: true));
			dataTable.Rows.Clear();
		}
		SetProviderParameters(list);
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
		Scorecard scorecard = SPDataStore.GlobalDataStore.GetScorecard(base.Location);
		if (scorecard != null)
		{
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			foreach (EndPoint item in (CollectionBase)(object)scorecard.EndPoints)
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

	private void RegisterGlobalScorecardSettings()
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		stringWriter.WriteLine("var g_Menu_Text=\"" + InternalHelper.GetString("ScorecardCtrl.AnnotationMenu.Open") + "\";");
		stringWriter.WriteLine("var g_Annotation_Text =\"" + InternalHelper.GetString("ScorecardCtrl.AnnotationMenu.Text") + "\";");
		stringWriter.WriteLine("var g_EnableAnnotation_Tooltip=\"" + InternalHelper.GetString("ScorecardCtrl.AnnotationMode.Enable") + "\";");
		stringWriter.WriteLine("var g_DisableAnnotation_Tooltip =\"" + InternalHelper.GetString("ScorecardCtrl.AnnotationMode.Disable") + "\";");
		stringWriter.WriteLine("var g_ShowDetails_Text =\"" + InternalHelper.GetString("ScorecardCtrl.ShowDetailsMenu.Text") + "\";");
		stringWriter.WriteLine("var g_AnalyzeInDecomp_Text =\"" + InternalHelper.GetString("ScorecardCtrl.AnalyzeInDecompMenu.Text") + "\";");
		stringWriter.WriteLine("var g_EnableInline_Text =\"" + InternalHelper.GetString("SortAndFilterTableCtrl.ToolBar.ShowText") + "\";");
		stringWriter.WriteLine("var g_DisableInline_Text =\"" + InternalHelper.GetString("SortAndFilterTableCtrl.ToolBar.DisableText") + "\";");
		stringWriter.WriteLine("var g_Collapsed_Text =\"" + InternalHelper.GetString("ScorecardCtrl.Collapsed") + "\";");
		stringWriter.WriteLine("var g_Expanded_Text =\"" + InternalHelper.GetString("ScorecardCtrl.Expanded") + "\";");
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "GlobalScorecardSettings", stringWriter.ToString());
	}

	private void RegisterLocalScorecardSettings()
	{
		string resources = ServerUrl.Resources;
		_scorecardControlManagerId = "scm_" + ClientID;
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		stringWriter.WriteLine("var {0} = null", SPHttpUtility.EcmaScriptStringLiteralEncode(_scorecardControlManagerId));
		if (ServerUrl.CompatibilityLevel > 14)
		{
			stringWriter.WriteLine("ExecuteOrDelayUntilScriptLoaded(function() {");
			stringWriter.WriteLine("ExecuteOrDelayUntilScriptLoaded(function() {");
			stringWriter.WriteLine("ExecuteOrDelayUntilScriptLoaded(function() {");
		}
		if (ServerUrl.CompatibilityLevel > 14)
		{
			stringWriter.WriteLine("{0} = new PPSMA.ScorecardControlManager('{1}', '{2}', '{3}', '{4}', '{5}', '{6}')", SPHttpUtility.EcmaScriptStringLiteralEncode(_scorecardControlManagerId), base.Location.ToUriString(), SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID), resources, SPHttpUtility.EcmaScriptStringLiteralEncode(CultureInfo.CurrentCulture.NumberFormat.CurrencyGroupSeparator), SPHttpUtility.EcmaScriptStringLiteralEncode(CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator), SPHttpUtility.EcmaScriptStringLiteralEncode(CultureInfo.CurrentCulture.DateTimeFormat.FullDateTimePattern));
		}
		else
		{
			stringWriter.WriteLine("{0} = new PPSMA.ScorecardControlManager('{1}', '{2}', '{3}')", SPHttpUtility.EcmaScriptStringLiteralEncode(_scorecardControlManagerId), base.Location.ToUriString(), SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID), resources);
		}
		if (ServerUrl.CompatibilityLevel > 14)
		{
			stringWriter.WriteLine("}, 'scorecard.js');");
			stringWriter.WriteLine("EnsureScript('scorecard.js', typeof(PPSMA.ScorecardControlManager));");
			stringWriter.WriteLine("}, 'analyticreports.js');");
			stringWriter.WriteLine("EnsureScript('analyticreports.js', typeof(PPSMA.OlapViewContext));");
			stringWriter.WriteLine("}, 'dashboardframework.js');");
		}
		SPPageContentManager.RegisterStartupScript(Page, GetType(), _scorecardControlManagerId, stringWriter.ToString());
	}

	public string GetDesignTimeHtml()
	{
		return string.Format(CultureInfo.InvariantCulture, "<img src='{0}' title='{1}' />", new object[2]
		{
			ServerUrl.WebSiteResourcesItem("ppsscorepvw.png"),
			ContentType
		});
	}

	bool IOfficeExportWebControl.SupportsExportFormat(ExportFormat itemFormat)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		ServerCache val = new ServerCache();
		Scorecard val2 = null;
		try
		{
			val2 = SPDataStore.GlobalDataStore.GetScorecard(base.Location);
		}
		catch
		{
			val2 = null;
		}
		if (val2 != null)
		{
			string text = ServerCache.HashCacheKey("ScorecardSupportsExportFormat_" + ((object)itemFormat).ToString() + "_" + ((object)base.Location).ToString() + "_" + ((object)((FirstClassElement)val2).Version).ToString());
			bool? flag = val.Get(text) as bool?;
			if (!flag.HasValue)
			{
				flag = BIMonitoringServiceApplicationProxy.Default.ScorecardSupportsExportFormat(itemFormat, base.Location);
				val.Set(text, (object)flag, TimeSpan.FromMinutes(60.0));
			}
			return flag.Value;
		}
		return false;
	}

	OfficeExportInfo IOfficeExportWebControl.ExportOfficeDocument(ExportSettings exportSettings)
	{
		return BIMonitoringServiceApplicationProxy.Default.ExportScorecard(exportSettings, base.Location, base.WebPartContext);
	}
}
