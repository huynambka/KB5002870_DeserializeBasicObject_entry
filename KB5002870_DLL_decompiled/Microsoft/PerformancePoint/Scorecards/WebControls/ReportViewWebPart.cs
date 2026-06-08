using System;
using System.Collections;
using System.Collections.Generic;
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
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public sealed class ReportViewWebPart : ClientWebPart, IDesignTimeHtmlProvider, IOfficeExportWebControl
{
	protected override Func<RepositoryLocation, FirstClassElement> RetrieveItem => (RepositoryLocation location) => (FirstClassElement)(object)SPDataStore.GlobalDataStore.GetReportView(location);

	protected override string DynamicViewLocation => ServerUrl.DynamicReportView;

	protected override string WaitImageLocation => ServerUrl.LoadingImagePath;

	protected override string ContentType => InternalHelper.GetString("ReportViewWebPart.ContentType");

	protected override string ContentTypeImage => ServerUrl.WebSiteResourcesItem("PPSContentType.gif");

	public ReportViewWebPart()
	{
		base.IsTitleLink = true;
		base.IsAllowOpenNewWindow = ActionVerbAllowed.Enabled;
		base.IsAllowResetView = ActionVerbAllowed.Enabled;
		base.IsAllowExportToExcel = ActionVerbAllowed.Enabled;
		base.IsAllowExportToPowerPoint = ActionVerbAllowed.Enabled;
	}

	[LocalizableConnectionConsumer("ReportViewInputsBIDataProviderConnectionName", "BIDataProvider", AllowsMultipleConnections = true)]
	public void SetIBIDataProvider(IBIDataProvider biDataProvider)
	{
		if (biDataProvider == null)
		{
			throw new ArgumentNullException("biDataProvider");
		}
		biDataProvider.DataProviderTitle = Title;
		biDataProvider.DataProviderConnectionPointName = InternalHelper.GetString("ReportViewInputsBIDataProviderConnectionName");
		AddProvider(biDataProvider);
	}

	[CLSCompliant(false)]
	[LocalizableConnectionConsumer("ReportViewInputsFilterValuesConnectionName", "IFilterValues", AllowsMultipleConnections = true)]
	public void SetIFilterValues(IFilterValues value)
	{
		AddProvider(value);
	}

	[LocalizableConnectionConsumer("ReportViewInputsWebPartParametersConnectionName", "IWebPartParameters", AllowsMultipleConnections = true)]
	public void SetIWebPartParameters(IWebPartParameters webPartParameter)
	{
		AddProvider(webPartParameter);
	}

	protected override void RenderContentInternal(HtmlTextWriter htmlTextWriter, StringWriter scriptStringWriter, Unit availableHeight, Unit availableWidth)
	{
		bool flag = SPControl.IsAccessibilityMode(HttpContext.Current);
		string value = default(string);
		string value2 = default(string);
		WebPartContextUpdate webPartContextUpdate = default(WebPartContextUpdate);
		BIMonitoringServiceApplicationProxy.Default.RenderReport(ref value, ref value2, ref webPartContextUpdate, base.Location, ClientID, availableHeight, availableWidth, base.WebPartContext, flag);
		htmlTextWriter.Write(value);
		scriptStringWriter.Write(value2);
		SetWebPartContextUpdate(webPartContextUpdate);
	}

	protected override void AddPageLevelDependencies()
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		if (ServerUrl.CompatibilityLevel != 14 || RepositoryLocation.IsNullOrEmpty(base.Location))
		{
			return;
		}
		ResourceDependencies reportDependencies = BIMonitoringServiceApplicationProxy.Default.GetReportDependencies(base.Location);
		if (reportDependencies == null)
		{
			return;
		}
		if (reportDependencies.ExternalCssDependencies != null)
		{
			string[] externalCssDependencies = reportDependencies.ExternalCssDependencies;
			foreach (string cssRelativePath in externalCssDependencies)
			{
				AddCss(cssRelativePath);
			}
		}
		if (reportDependencies.ScriptDependencies != null)
		{
			ScriptDependency[] scriptDependencies = reportDependencies.ScriptDependencies;
			foreach (ScriptDependency scriptDependency in scriptDependencies)
			{
				AddScript(scriptDependency);
			}
		}
		if (!string.IsNullOrEmpty(reportDependencies.CustomStartupScript))
		{
			string text = string.Format(CultureInfo.InvariantCulture, "ReportViewWebPartStartupScript_{0}", new object[1] { ClientID });
			if (!SPPageContentManager.IsStartupScriptRegistered(Page, GetType(), text))
			{
				SPPageContentManager.RegisterStartupScript(Page, GetType(), text, reportDependencies.CustomStartupScript);
			}
		}
	}

	protected override void SetParameters()
	{
		ReportView analyticReportView = BIMonitoringServiceApplicationProxy.Default.GetAnalyticReportView(base.Location);
		if (analyticReportView != null)
		{
			SetConsumerParameters(analyticReportView);
		}
		else
		{
			UpdateException(InternalHelper.GetString("WebPart.Exception.FailedToLoadReportView"));
		}
	}

	private void SetConsumerParameters(ReportView reportView)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		List<BIConsumerParameter> list = new List<BIConsumerParameter>();
		List<ConsumerParameter> list2 = new List<ConsumerParameter>();
		PropertyDescriptorCollection consumerParameters = null;
		if (reportView != null)
		{
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			foreach (EndPoint item in (CollectionBase)(object)reportView.EndPoints)
			{
				EndPoint val = item;
				list.Add(new BIConsumerParameter(val.UniqueName, val.AcceptsMultipleFilterLinks, typeof(string)));
				list2.Add(new ConsumerParameter(val.UniqueName, (ConsumerParameterCapabilities)7));
				dataTable.Columns.Add(new DataColumn(val.UniqueName, typeof(string)));
			}
			dataTable.Rows.Add(dataTable.NewRow());
			consumerParameters = TypeDescriptor.GetProperties(dataTable.DefaultView[0]);
		}
		base.SetConsumerParameters(list);
		base.SetConsumerParameters(list2);
		base.SetConsumerParameters(consumerParameters);
	}

	public string GetDesignTimeHtml()
	{
		return string.Format(CultureInfo.InvariantCulture, "<img src='{0}' title='{1}' />", new object[2]
		{
			ServerUrl.WebSiteResourcesItem("ppsarpvw.png"),
			ContentType
		});
	}

	bool IOfficeExportWebControl.SupportsExportFormat(ExportFormat itemFormat)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		ServerCache val = new ServerCache();
		ReportView val2 = null;
		val2 = ((!base.Location.IsTempFco()) ? SPDataStore.GlobalDataStore.GetReportView(base.Location) : BIMonitoringServiceApplicationProxy.Default.GetAnalyticReportView(base.Location));
		if (val2 != null)
		{
			string text = ServerCache.HashCacheKey("ReportSupportsExportFormat_" + ((object)itemFormat).ToString() + "_" + ((object)base.Location).ToString() + "_" + ((object)((FirstClassElement)val2).Version).ToString());
			bool? flag = val.Get(text) as bool?;
			if (!flag.HasValue)
			{
				flag = BIMonitoringServiceApplicationProxy.Default.ReportSupportsExportFormat(itemFormat, base.Location);
				val.Set(text, (object)flag, TimeSpan.FromMinutes(60.0));
			}
			return flag.Value;
		}
		return false;
	}

	OfficeExportInfo IOfficeExportWebControl.ExportOfficeDocument(ExportSettings exportSettings)
	{
		return BIMonitoringServiceApplicationProxy.Default.ExportReport(exportSettings, base.Location, base.WebPartContext);
	}
}
