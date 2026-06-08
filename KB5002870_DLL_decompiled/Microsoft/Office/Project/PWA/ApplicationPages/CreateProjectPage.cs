using System;
using System.Web.UI;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

public class CreateProjectPage : PJWebPage
{
	public override void PJWebPage_OnLoad(EventArgs ea)
	{
		string text = ((Page)(object)this).Request.QueryString["src"];
		if (!string.IsNullOrEmpty(text))
		{
			if (text.Equals("RibbonNewProject", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(4285150u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Navigated to CreateProject wizard from Project Center Ribbon - New EPT Project");
			}
			else if (text.Equals("GettingStarted", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(4285151u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Navigated to CreateProject wizard from Getting Started Web Part - Create Project tile");
			}
			else if (text.Equals("projCenterNewProjectLink", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(4285152u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Navigated to CreateProject wizard from Empty Project Center - New Project Link");
			}
			else
			{
				ULS.SendTraceTag(4285153u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Navigated to CreateProject wizard from {0}", text);
			}
		}
		else
		{
			ULS.SendTraceTag(4285154u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Navigated to CreateProject wizard with no src specified. Likely url typed in directly.");
		}
		LogUserEngagement("CreateProject");
	}
}
