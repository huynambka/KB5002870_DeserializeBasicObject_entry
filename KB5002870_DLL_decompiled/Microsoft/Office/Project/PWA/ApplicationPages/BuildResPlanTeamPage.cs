using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class BuildResPlanTeamPage : TeamBuilderPage
{
	protected PJViewJSGrid ResPlanTeamBuilder_MainGrid;

	protected override string PageTitleFormatString => "WEBPARTS_BUILDRESPLANTEAMPART_PAGE_TITLE";

	protected override PJViewJSGrid Grid => ResPlanTeamBuilder_MainGrid;

	protected override string ControlId => "TeamBuilderHomeTab";

	protected override Guid DefaultViewUid => new Guid("00007bea-a42d-4ebc-8dd0-3415085c5f43");

	protected override RibbonTab RibbonHomeTabId => RibbonTab.Ribbon_Tabs_TeamBuilder_Home;

	protected override string QueryInfoClassName => "ResPlanTeamQueryInfo";

	protected override string SatelliteClassName => "PJ.ResPlanTeamBuilderSatelliteImpl";

	protected override string TeamBuilderPageDescription => PJUtility.GetLocalizedString("PAGE_DESCRIPTION_BUILDRESPLANTEAM");

	protected override RibbonItem[] RibbonTrimmedItems
	{
		get
		{
			List<RibbonItem> list = new List<RibbonItem>();
			list.Add(RibbonItem.Ribbon_Tabs_TeamBuilder_Home_Synchronize);
			if (!base.PjContext.PSI.PWAWebService.IsResourceEngagementsFeatureEnabled())
			{
				list.Add(RibbonItem.Ribbon_Tabs_TeamBuilder_Home_GoTo_CapacityPlanning);
			}
			else
			{
				list.Add(RibbonItem.Ribbon_Tabs_TeamBuilder_Home_GoTo_Availability);
			}
			return list.ToArray();
		}
	}

	protected override void OnInit(EventArgs e)
	{
		if (base.PjContext.PSI.PWAWebService.IsResourceEngagementsFeatureEnabled())
		{
			InitProjUid();
			base.PjContext.RedirectWebPartPage("ResourcePlans.aspx?_projectUid=" + base.ProjectUid);
			return;
		}
		base.OnInit(e);
		Grid.RibbonComponentFullyQualifiedClassName = "ProjectServer.Ribbon.ResPlanTeamBuilderComponent";
		Grid.RibbonComponentInstanceName = "resPlanTeamBuilderComponent";
		Grid.RibbonComponentCustomConstructorArgs = "PJ.ClientApi.ResPlanTeamBuilder";
		LogUserEngagement("BuildResPlanTeam");
	}
}
