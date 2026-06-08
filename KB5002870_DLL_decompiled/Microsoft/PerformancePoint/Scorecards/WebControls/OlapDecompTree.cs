using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.PerformancePoint.Scorecards.Common;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public class OlapDecompTree : LayoutsPageBase
{
	private string reportId = string.Empty;

	private string reportType = string.Empty;

	private string requestType = string.Empty;

	private string navigationContext = string.Empty;

	private string tuple = string.Empty;

	private string clientViewState = string.Empty;

	private static string EncodedDecompTreeWebServiceUrl => ServerUrl.DecompTreeWebServiceAbsolute;

	private void Page_Load(object sender, EventArgs e)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		ServerUtils.SetThreadCultures();
		if (((Page)this).Request.Form == null && ((Page)this).Request.QueryString == null)
		{
			throw new BpmDevException("Decomposition Tree error. Missing required parameters in order to perform operation.");
		}
		if (((Page)this).Request.Form.Count > 0)
		{
			GetReportParameters();
			if (string.IsNullOrEmpty(reportType))
			{
				reportType = "olap";
			}
			if (!ForRedirect() && (string.IsNullOrEmpty(reportId) || string.IsNullOrEmpty(tuple)))
			{
				throw new BpmDevException("Error launching Decomposition Tree in New Window. Report location and/or tuple information missing.");
			}
			SetAllVariables();
			return;
		}
		throw new BpmDevException("Decomposition Tree error. Missing required parameters in order to perform operation.");
	}

	private void SetAllVariables()
	{
		CultureInfo currentCulture = CultureInfo.CurrentCulture;
		SetClientSideVariable("locale", SPHttpUtility.NoEncode(currentCulture.Name));
		SetClientSideVariable("serviceUrl", EncodedDecompTreeWebServiceUrl);
		SetClientSideVariable("reportType", SPHttpUtility.UrlKeyValueEncode(reportType));
		SetClientSideVariable("reportId", SPHttpUtility.UrlKeyValueEncode(reportId));
		SetClientSideVariable("tuple", SPHttpUtility.UrlKeyValueEncode(tuple));
		SetClientSideVariable("clientViewState", SPHttpUtility.UrlKeyValueEncode(clientViewState));
	}

	private void SetClientSideVariable(string id, string value)
	{
		if (((Control)(object)this).FindControl(id) is HtmlInputHidden htmlInputHidden)
		{
			htmlInputHidden.Value = value;
		}
	}

	private void GetReportParameters()
	{
		foreach (string key in ((Page)this).Request.Form.Keys)
		{
			switch (key)
			{
			case "reportId":
				reportId = ((Page)this).Request.Form[key];
				break;
			case "tuple":
				tuple = ((Page)this).Request.Form[key];
				break;
			case "requestType":
				requestType = ((Page)this).Request.Form[key];
				break;
			case "navigationContext":
				navigationContext = ((Page)this).Request.Form[key];
				break;
			case "reportType":
				reportType = ((Page)this).Request.Form[key];
				break;
			case "clientViewState":
				clientViewState = ((Page)this).Request.Form[key];
				break;
			}
		}
	}

	private bool ForRedirect()
	{
		if (!string.IsNullOrEmpty(requestType) && !string.IsNullOrEmpty(navigationContext) && !string.IsNullOrEmpty(reportType))
		{
			switch (requestType)
			{
			case "switchToChart":
				RedirectToDynamicReportView("AnalyticChart");
				break;
			case "switchToGrid":
				RedirectToDynamicReportView("OLAPGrid");
				break;
			default:
				RedirectToDynamicReportView("OLAPGrid");
				break;
			}
		}
		return false;
	}

	private void RedirectToDynamicReportView(string analyticReportType)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		StringBuilder stringBuilder = new StringBuilder(ServerUrl.DynamicReportView, 1024);
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		AnalyticDecompNavigationContext val = javaScriptSerializer.Deserialize<AnalyticDecompNavigationContext>(navigationContext);
		IBIMonitoringServiceApplicationProxy val2 = (IBIMonitoringServiceApplicationProxy)(object)BIMonitoringServiceApplicationProxy.Default;
		RepositoryLocation val3 = RepositoryLocation.CreateFromUriString(val.NavigationContext);
		ReportView analyticReportView = val2.GetAnalyticReportView(val3);
		analyticReportView.TypeName = analyticReportType;
		Guid guid = val2.SaveTemporaryAnalyticReport(analyticReportView);
		val3 = new RepositoryLocation(guid);
		string text = Guid.NewGuid().ToString("N");
		ClientConsumerRecord clientConsumerRecord = new ClientConsumerRecord();
		clientConsumerRecord.ClientId = text;
		clientConsumerRecord.Id = text;
		clientConsumerRecord.Configuration = val3.ToUriString();
		clientConsumerRecord.ConsumerInputs = null;
		clientConsumerRecord.InUseProviderParameterNames = new List<string>();
		clientConsumerRecord.ProviderSelections = null;
		clientConsumerRecord.ViewState = new XmlSerializableDictionary<string, string>();
		clientConsumerRecord.AssemblyQualifiedName = typeof(ReportViewWebPart).AssemblyQualifiedName;
		ClientConsumerRecord clientConsumerRecord2 = clientConsumerRecord;
		string text2 = "ReportId:";
		text2 += val3.ToUriString();
		if (analyticReportType == "AnalyticChart")
		{
			((Dictionary<string, string>)(object)clientConsumerRecord2.ViewState).Add(ScriptConstants.OverrideRenderControlKey, "AnalyticChart");
			text2 += ",Page:1,ReportType:1";
		}
		else
		{
			((Dictionary<string, string>)(object)clientConsumerRecord2.ViewState).Add(ScriptConstants.OverrideRenderControlKey, "OLAPGrid");
			text2 += ",Page:1,ReportType:0";
		}
		((Dictionary<string, string>)(object)clientConsumerRecord2.ViewState).Add(ScriptConstants.OpenInNewWindowKey, "True");
		((Dictionary<string, string>)(object)clientConsumerRecord2.ViewState).Add("F775B8BE98A540C2AB08B34D53460E4B", text2);
		stringBuilder.Append("?");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(ScriptConstants.ClientConsumerRecord, javaScriptSerializer.Serialize(clientConsumerRecord2)));
		stringBuilder.Append("&");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(ScriptConstants.WebPartTitle, javaScriptSerializer.Serialize(val.Title)));
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "&{0}=", new object[1] { ScriptConstants.PageTitle });
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "&{0}=false", new object[1] { ScriptConstants.UseConnectionManager });
		SPUtility.Redirect(stringBuilder.ToString(), (SPRedirectFlags)66, HttpContext.Current);
	}
}
