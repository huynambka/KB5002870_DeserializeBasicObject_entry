using System;
using System.Web.UI;
using Microsoft.PerformancePoint.Scorecards.Script;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public class PageOverview : Control
{
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (ServerUrl.CompatibilityLevel == 14)
		{
			InternalHelper.AddScript(Page, "Microsoft.PerformancePoint.Scorecards.Script.Resources.DashboardFramework.js", typeof(ScriptDependency).Assembly.FullName);
		}
		else
		{
			ScriptLink.RegisterOnDemand(Page, "PageOverview.js", false);
			ScriptManager.RegisterClientScriptBlock(Page, GetType(), "ppsPageOverview", "\r\nvar _ppsPageOverviewTabs = [];\r\n\r\nType.registerNamespace('PPSMA');\r\n\r\nPPSMA.PageOverview = function(caption) {\r\n}\r\n\r\nPPSMA.PageOverview.createPageOverview = function(caption, tabs) {\r\n    ExecuteOrDelayUntilScriptLoaded(function() {\r\n        PPSMA.PageOverviewSelector.createPageOverview(_ppsPageOverviewTabs);\r\n    }, 'pageoverview.js');\r\n    EnsureScript('pageoverview.js', typeof(PPSMA.PageOverviewSelector));\r\n    return document.createTextNode('');\r\n}\r\n\r\nPPSMA.PageOverview.createPageOverviewTab = function(caption, href, isActive) {\r\n    _ppsPageOverviewTabs.push({'caption':caption, 'href':href, 'isActive':isActive});\r\n    return null;\r\n}\r\n", addScriptTags: true);
		}
		CssRegistration.Register("ppsDashboard.css");
	}
}
