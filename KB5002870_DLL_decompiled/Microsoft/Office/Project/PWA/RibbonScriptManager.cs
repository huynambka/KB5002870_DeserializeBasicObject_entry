using System.Collections.Generic;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA;

internal class RibbonScriptManager
{
	private bool _registered;

	internal List<string> ClientIDs { get; set; }

	internal RibbonScriptManager()
	{
		ClientIDs = new List<string>();
	}

	internal void RegisterStartupScript(Page page, PJContext pjContext)
	{
		if (!_registered)
		{
			string text = PJUtility.FormatString("\r\n                    {0}\r\n                    SP.SOD.executeOrDelayUntilEventNotified(ProjectServer_InitializeRibbon, 'ProjectServerRibbonReady');\r\n                    function ProjectServer_InitializeRibbon()\r\n                    {{\r\n                        ExecuteOrDelayUntilScriptLoaded(function()\r\n                        {{\r\n                            var pageManager = SP.Ribbon.PageManager.get_instance();\r\n                            var ribbon = pageManager.get_ribbon();\r\n                            if (ribbon == null || typeof (ribbon) == 'undefined')\r\n                            {{\r\n                                pageManager.add_ribbonInited(ProjectServer_DisplayRibbon);\r\n                            }}\r\n                            else\r\n                            {{\r\n                                ProjectServer_DisplayRibbon();\r\n                            }}\r\n                        }}, 'sp.ribbon.js');\r\n                    }}\r\n\r\n                    function ProjectServer_DisplayRibbon()\r\n                    {{\r\n                        if (typeof (ProjectServer) == 'undefined')\r\n                            return;\r\n\r\n                        ProjectServer.Ribbon.ProjectServerPageManager.get_instance().displayProjectServerRibbon();\r\n                        ProjectServer.Ribbon.ProjectServerPageManager.get_instance().set_isStorageReadOnly({1});\r\n                    }}", GenerateWaitScript(), (pjContext != null && pjContext.IsReadOnly) ? "true" : "false");
			SPPageContentManager.RegisterStartupScript(page, page.GetType(), "pwaRibbonInit", text);
			_registered = true;
		}
	}

	private string GenerateWaitScript()
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < ClientIDs.Count; i++)
		{
			stringBuilder.Append("{SP.SOD.executeOrDelayUntilEventNotified(function(){");
		}
		stringBuilder.Append("{NotifyEventAndExecuteWaitingJobs('ProjectServerRibbonReady');}");
		foreach (string clientID in ClientIDs)
		{
			stringBuilder.AppendFormat("}},'{0}');}}", clientID);
		}
		return stringBuilder.ToString();
	}

	internal static void ManualInitRibbon(Page page, PJContext pjContext)
	{
		string text = PJUtility.PWALibraryPath("ps.core.js");
		if (pjContext != null)
		{
			pjContext.RibbonScriptManager.ClientIDs.Add(page.ClientID);
			ScriptLink.RegisterOnDemand(page, text, false);
			SPPageContentManager.RegisterStartupScript(page, page.GetType(), "LoadScriptFile" + text, PJUtility.FormatString("SP.SOD.executeFunc('{0}', 'ProjectServer.Ribbon', function() {{ NotifyEventAndExecuteWaitingJobs('{1}'); }});", text, page.ClientID));
		}
	}
}
