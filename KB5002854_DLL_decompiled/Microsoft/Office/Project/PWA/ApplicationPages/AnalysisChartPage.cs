using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web.UI;
using System.Xml.Linq;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public abstract class AnalysisChartPage : AnalysisWizardPage
{
	protected string _chartRenderingJson;

	protected bool _callbackException;

	protected abstract void RegisterCallbackFunctions();

	public override void RaiseCallbackEvent(string eventArgument)
	{
		XDocument xDocument = XDocument.Parse(eventArgument);
		XElement root = xDocument.Root;
		try
		{
			PortfolioChartBuilderBase portfolioChartBuilderBase = PortfolioChartBuilderFactory.CreateChartBuilder(root);
			_chartRenderingJson = portfolioChartBuilderBase.SerializeToJson();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(525325u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ex, "Page is {0}, argument was {1}", ((Control)(object)this).Page, eventArgument);
			_callbackException = true;
		}
	}

	public override string GetCallbackResult()
	{
		if (_callbackException)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("FailureMessage", PJUtility.GetLocalizedString("PROJECT_CHART_GENERIC_ERROR_MESSAGE"));
			Dictionary<string, string> dictionary2 = dictionary;
			return Serializer.Shared.SerializeToJson((object)dictionary2);
		}
		return _chartRenderingJson ?? string.Empty;
	}
}
