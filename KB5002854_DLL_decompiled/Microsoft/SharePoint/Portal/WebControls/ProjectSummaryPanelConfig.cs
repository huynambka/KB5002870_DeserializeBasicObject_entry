using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ProjectSummaryPanelConfig : SPAutoSerializingObject
{
	public bool IsLatePanel { get; set; }

	public string Title => StringResourceManager.GetString((LocStringId)(IsLatePanel ? 8240 : 8252));

	public bool Enabled { get; set; }

	public int DaysToSearch { get; set; }

	public string[] ListUrls { get; set; }

	public ProjectSummaryPanelConfig()
	{
		Enabled = true;
	}

	internal ProjectSummaryPanelConfig DeepCopy()
	{
		ProjectSummaryPanelConfig projectSummaryPanelConfig = new ProjectSummaryPanelConfig();
		projectSummaryPanelConfig.IsLatePanel = IsLatePanel;
		projectSummaryPanelConfig.Enabled = Enabled;
		projectSummaryPanelConfig.ListUrls = ((ListUrls == null) ? null : new List<string>(ListUrls).ToArray());
		projectSummaryPanelConfig.DaysToSearch = DaysToSearch;
		return projectSummaryPanelConfig;
	}
}
