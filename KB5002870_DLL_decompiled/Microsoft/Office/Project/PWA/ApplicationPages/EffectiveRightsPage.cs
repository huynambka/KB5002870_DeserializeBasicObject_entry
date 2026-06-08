using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class EffectiveRightsPage : PJWebPage
{
	private class EffectiveRightsPropertyGroup : JSGridPageBasedViewPropertyGroup
	{
		[PWAProperty(PersistenceType.IfChanged)]
		public int PrincipalColumnWidth { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public int CategoryColumnWidth { get; set; }
	}

	private static readonly List<string> permissionTypeValues = new List<string> { "ADMIN_EFFECTIVE_RIGHTS_PERMISSION_TYPE_GLOBAL", "ADMIN_EFFECTIVE_RIGHTS_PERMISSION_TYPE_CATEGORY_PROJECT", "ADMIN_EFFECTIVE_RIGHTS_PERMISSION_TYPE_CATEGORY_RESOURCE", "ADMIN_EFFECTIVE_RIGHTS_PERMISSION_TYPE_CATEGORY_VIEW" };

	private static readonly Dictionary<ViewConstants.ViewType, string> viewTypeValues = new Dictionary<ViewConstants.ViewType, string>
	{
		{
			ViewConstants.ViewType.PROJECT,
			"ADMIN_VIEWSMAIN_VIEW_TYPE_PROJECT"
		},
		{
			ViewConstants.ViewType.PORTFOLIO,
			"ADMIN_VIEWSMAIN_VIEW_TYPE_PROJECT_CENTER"
		},
		{
			ViewConstants.ViewType.RESOURCEASSN,
			"ADMIN_VIEWSMAIN_VIEW_TYPE_ASSIGNMENT"
		},
		{
			ViewConstants.ViewType.RESCENTER,
			"ADMIN_VIEWSMAIN_VIEW_TYPE_RESOURCE_CENTER"
		},
		{
			ViewConstants.ViewType.MYWORK,
			"ADMIN_VIEWSMAIN_VIEW_TYPE_MY_WORK"
		},
		{
			ViewConstants.ViewType.RESPLAN,
			"ADMIN_VIEWSMAIN_VIEW_TYPE_RESOURCE_PLANS"
		},
		{
			ViewConstants.ViewType.RESTEAM,
			"ADMIN_VIEWSMAIN_VIEW_TYPE_TEAM_ASSIGNMENTS"
		},
		{
			ViewConstants.ViewType.BUILDTEAM,
			"ADMIN_VIEWSMAIN_VIEW_TYPE_TEAM_BUILDER"
		},
		{
			ViewConstants.ViewType.TIMESHEET,
			"ADMIN_VIEWSMAIN_VIEW_TYPE_TIMESHEET"
		},
		{
			ViewConstants.ViewType.ANALYSIS,
			"ADMIN_VIEWSMAIN_VIEW_TYPE_ANALYSIS"
		},
		{
			ViewConstants.ViewType.ANALYSIS_PROJECT_SELECTION,
			"ADMIN_VIEWSMAIN_VIEW_TYPE_ANALYSIS_PROJECT_SELECTION"
		},
		{
			ViewConstants.ViewType.ENGAGEMENT,
			"ADMIN_VIEWSMAIN_VIEW_TYPE_RESOURCE_REQUESTS"
		},
		{
			ViewConstants.ViewType.PROJECTENGAGEMENT,
			"ADMIN_VIEWSMAIN_VIEW_TYPE_PROJECT_ENGAGEMENT"
		}
	};

	protected Guid resUid;

	private string resName;

	protected PWADropdown PermissionTypeDropDown;

	protected ItemSwapper ProjectsSelector;

	protected ItemSwapper ResourcesSelector;

	protected PWADropdown ViewsDropDown;

	protected PJJSGrid EffectiveRightsGrid;

	private string ResName
	{
		get
		{
			if (string.IsNullOrEmpty(resName))
			{
				ResourceDataSet resourceDataSet = PJContext.Current.PSI.ResourceWebService.ReadResource(resUid);
				resName = ((resourceDataSet.Resources.Count > 0) ? resourceDataSet.Resources[0].RES_NAME : string.Empty);
			}
			return resName;
		}
	}

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.EffectiveRights;
		}
	}

	public override bool DisabledInSharePointPermissionMode => true;

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		Guid.TryParse(((Control)(object)this).Page.Request["ResUid"], out resUid);
		PageTitle = PJUtility.GetLocalizedString("ADMIN_EFFECTIVE_RIGHTS_PAGE_TITLE", ResName);
		PageDescription = PJUtility.GetLocalizedString("ADMIN_EFFECTIVE_RIGHTS_PAGE_DESCRIPTION");
		AddClientIDReferences();
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWAResxFile(new string[1] { "RibbonPage" }), false);
		LogUserEngagement("EffectiveRights");
		base.PJWebPage_OnLoad(e);
	}

	protected override void OnInit(EventArgs e)
	{
		InitDropDowns();
		InitJsGrid();
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	private void InitDropDowns()
	{
		for (int i = 0; i < permissionTypeValues.Count; i++)
		{
			PermissionTypeDropDown.Items.Add(i.ToString(), PJUtility.GetLocalizedString(permissionTypeValues[i]));
		}
		bool flag = base.PjContext.PSI.PWAWebService.IsResourceEngagementsFeatureEnabled();
		foreach (KeyValuePair<ViewConstants.ViewType, string> viewTypeValue in viewTypeValues)
		{
			if (viewTypeValue.Key != ViewConstants.ViewType.PROJECTENGAGEMENT && !(flag ? (viewTypeValue.Key == ViewConstants.ViewType.RESPLAN) : (viewTypeValue.Key == ViewConstants.ViewType.ENGAGEMENT)))
			{
				ViewsDropDown.Items.Add(((int)viewTypeValue.Key).ToString(), PJUtility.GetLocalizedString(viewTypeValue.Value));
			}
		}
		Unit unit = new Unit(100.0, UnitType.Percentage);
		bool flag2 = base.PjContext.PSI.PWAWebService.ProjectReadProjectCount() > 1000;
		ProjectDataSet.ProjectDataTable source = (flag2 ? new ProjectDataSet().Project : base.PjContext.PSI.PWAWebService.ProjectReadProjectList().Project);
		ProjectsSelector.EnableFiltering = flag2;
		ProjectsSelector.FilterPSICallIsPwaWebMethod = true;
		ProjectsSelector.FilterPSIMethod = "AdminReadFilteredProjects";
		ProjectsSelector.AlphaListID = "secObjProjects";
		ProjectsSelector.ShowBetaList = false;
		ProjectsSelector.TrackAlphaListChanges = false;
		ProjectsSelector.TrackBetaListChanges = false;
		ProjectsSelector.DisplaySelectedItemText = false;
		ProjectsSelector.ListWidth = unit.ToString(CultureInfo.InvariantCulture);
		ProjectsSelector.AlphaSelect.Multiple = false;
		ProjectsSelector.AlphaSelect.DataValueField = "PROJ_UID";
		ProjectsSelector.AlphaSelect.DataTextField = "PROJ_NAME";
		ItemSwapper.SetSortedSource(source, "PROJ_NAME", ProjectsSelector.AlphaSelect);
		flag2 = base.PjContext.PSI.PWAWebService.ResourceReadResourceCount(1) > 1000;
		ResourceDataSet.ResourcesDataTable source2 = (flag2 ? new ResourceDataSet().Resources : base.PjContext.PSI.ResourceWebService.ReadResources(null, autoCheckOut: false).Resources);
		ResourcesSelector.EnableFiltering = flag2;
		ResourcesSelector.FilterPSICallIsPwaWebMethod = true;
		ResourcesSelector.FilterPSIMethod = "AdminReadFilteredUsers";
		ResourcesSelector.AlphaListID = "secObjResources";
		ResourcesSelector.ShowBetaList = false;
		ResourcesSelector.TrackAlphaListChanges = false;
		ResourcesSelector.TrackBetaListChanges = false;
		ResourcesSelector.DisplaySelectedItemText = false;
		ResourcesSelector.ListWidth = unit.ToString(CultureInfo.InvariantCulture);
		ResourcesSelector.AlphaSelect.Multiple = false;
		ResourcesSelector.AlphaSelect.DataValueField = "RES_UID";
		ResourcesSelector.AlphaSelect.DataTextField = "RES_NAME";
		ItemSwapper.SetSortedSource(source2, "RES_NAME", ResourcesSelector.AlphaSelect);
	}

	private void InitJsGrid()
	{
		((JSGrid)EffectiveRightsGrid).JSControllerClassName = "PJ.EffectiveRightsSatelliteImpl";
		EffectiveRightsGrid.ControlId = ((Control)(object)EffectiveRightsGrid).ID;
		((JSGrid)EffectiveRightsGrid).ShowLoadingIndicator = true;
		EffectiveRightsGrid.PropertyGroup = new EffectiveRightsPropertyGroup();
		EffectiveRightsGrid.ServerInReadOnlyMode = base.PjContext != null && base.PjContext.IsReadOnly;
		EffectiveRightsGrid.SatelliteImplementation = PJUtility.PWALibraryPath("ps.admin.js");
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(PermissionTypeDropDown);
		AddClientIDReference(ProjectsSelector);
		AddClientIDReference(ResourcesSelector);
		AddClientIDReference(ViewsDropDown);
		AddClientIDReference((Control)(object)EffectiveRightsGrid);
	}
}
