using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class BuildTeamPage : TeamBuilderPage
{
	protected PJViewJSGrid TeamBuilder_MainGrid;

	internal override ClientApi? JsApiType => ClientApi.TeamBuilder;

	protected override string PageTitleFormatString => "WEBPARTS_BUILDTEAMPART_PAGE_TITLE";

	protected override PJViewJSGrid Grid => TeamBuilder_MainGrid;

	protected override string ControlId => "TeamBuilderJSGridControl";

	protected override Guid DefaultViewUid => new Guid("00000301-4bb0-487e-af0e-990bd1647a04");

	protected override RibbonTab RibbonHomeTabId => RibbonTab.Ribbon_Tabs_TeamBuilder_Home;

	protected override string QueryInfoClassName => "TeamBuilderTeamQueryInfo";

	protected override string SatelliteClassName => "PJ.TeamBuilderSatelliteImpl";

	protected override string TeamBuilderPageDescription => PJUtility.GetLocalizedString("PAGE_DESCRIPTION_BUILDTEAM");

	protected override RibbonItem[] RibbonTrimmedItems
	{
		get
		{
			List<RibbonItem> list = new List<RibbonItem>();
			if (!base.PjContext.PSI.PWAWebService.IsResourceEngagementsFeatureEnabled())
			{
				list.Add(RibbonItem.Ribbon_Tabs_TeamBuilder_Home_GoTo_CapacityPlanning);
			}
			else
			{
				list.Add(RibbonItem.Ribbon_Tabs_TeamBuilder_Home_GoTo_Availability);
				list.Add(RibbonItem.Ribbon_Tabs_TeamBuilder_Home_Synchronize_SyncResourcePlan);
			}
			if (list.Count == 0)
			{
				return null;
			}
			return list.ToArray();
		}
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		LogUserEngagement("BuildTeam");
	}
}
