using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ResourceAssignmentsPart : PWAPart
{
	private class ResourceAssignmentsPropertyGroup : JSGridViewPropertyGroup
	{
		[PWAProperty(PersistenceType.Never)]
		public string ResourceUids { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public bool TimephasedPane { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public bool IncludeSummaryTasks { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public bool ShowOvertimeWork { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public bool ShowScheduledWork { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public string DateEarliestSerialized { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public string DateLatestSerialized { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public bool HasViewResourceAvailabilityPermission { get; set; }

		public ResourceAssignmentsPropertyGroup()
		{
			TimephasedPane = false;
			ShowOvertimeWork = true;
			ShowScheduledWork = true;
			DateEarliestSerialized = string.Empty;
			DateLatestSerialized = string.Empty;
		}
	}

	private PJViewJSGrid Grid { get; set; }

	private HtmlControl OwnerDiv { get; set; }

	internal override ClientApi? JsApiType => ClientApi.ResourceAssignments;

	protected override Guid? HomePageUID => PageGuid.ResourceAssignments;

	protected override RibbonTab SPRibbonInitialTab => RibbonTab.Ribbon_ContextualTabs_ResourceAssignments_Home;

	protected override RibbonTab[] SPRibbonVisibleTabs => new RibbonTab[1] { RibbonTab.Ribbon_ContextualTabs_ResourceAssignments_Home };

	protected override RibbonContextualGroup[] SPRibbonContextualGroups => new RibbonContextualGroup[1]
	{
		new RibbonContextualGroup(RibbonContextualGroupId.Ribbon_ContextualTabs_ResourceAssignments, RibbonContextualGroupCommand.ResourceAssignments)
		{
			NormalizeGroup = WebpartIsOnItsHome()
		}
	};

	protected override string SPRibbonScript => Grid.SPRibbonScript;

	protected override RibbonItem[] SPRibbonTrimmedItems
	{
		get
		{
			List<RibbonItem> list = new List<RibbonItem>();
			if (!PjContext.PSI.PWAWebService.IsResourceEngagementsFeatureEnabled())
			{
				list.Add(RibbonItem.Ribbon_ContextualTabs_ResourceAssignments_Home_GoTo_CapacityPlanning);
				list.Add(RibbonItem.Ribbon_ContextualTabs_ResourceAssignments_Home_GoTo_Requests);
			}
			else
			{
				list.Add(RibbonItem.Ribbon_ContextualTabs_ResourceAssignments_Home_GoTo_Availability);
			}
			if (list.Count == 0)
			{
				return null;
			}
			return list.ToArray();
		}
	}

	public ResourceAssignmentsPart()
	{
		Grid = new PJViewJSGrid();
	}

	protected override void PWA_OnInit(EventArgs e)
	{
		base.PWA_OnInit(e);
		string text = ((Control)(object)this).Page.Request["RESOURCE_UIDS"];
		if (string.IsNullOrEmpty(text))
		{
			text = PjContext.UserGuid.ToString();
		}
		ResourceAssignmentsPropertyGroup resourceAssignmentsPropertyGroup = new ResourceAssignmentsPropertyGroup();
		resourceAssignmentsPropertyGroup.ResourceUids = text;
		resourceAssignmentsPropertyGroup.HasViewResourceAvailabilityPermission = PjContext.Security.GetGlobalPermissions()[PSSecurityGlobalPermission.ViewResourceAvailability];
		((JSGrid)Grid).JSControllerClassName = "PJ.ResourceAssignmentsSatelliteImpl";
		((JSGrid)Grid).IncludeGanttJavaScript = true;
		Grid.RibbonComponentFullyQualifiedClassName = "ProjectServer.Ribbon.ResourceAssignmentsComponent";
		Grid.RibbonContextualGroup = SPRibbonContextualGroups[0];
		Grid.RibbonComponentInstanceName = "resourceAssignmentsComponent";
		Grid.WebpartComponentId = ((SPRibbon.GetCurrent(((Control)(object)this).Page) != null) ? SPRibbon.GetWebPartPageComponentId((WebPart)(object)this) : null);
		PJViewJSGrid grid = Grid;
		string iD = (Grid.ControlId = "ResourceAssignmentsJSGridControl");
		((Control)(object)grid).ID = iD;
		Grid.ServerInReadOnlyMode = PjContext != null && PjContext.IsReadOnly;
		Grid.SatelliteImplementation = PJUtility.PWALibraryPath("ps.resourcemanagers.js");
		Grid.SatelliteDependencies.Add("SP.DateTimeUtil.js");
		Grid.ViewType = ViewConstants.ViewType.RESOURCEASSN;
		Grid.DefaultViewId = new Guid("d81deb03-5c19-4058-b00c-9601790c99c0");
		Grid.PropertyGroup = resourceAssignmentsPropertyGroup;
		Grid.PsiUrl = PsiUrl;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary["WEBPARTS_STATUSAPPROVALSPART_WORK_HEADER"] = PJUtility.GetLocalizedString("WEBPARTS_STATUSAPPROVALSPART_WORK_HEADER");
		dictionary["WEBPARTS_STATUSAPPROVALSPART_ACTWORK_HEADER"] = PJUtility.GetLocalizedString("WEBPARTS_STATUSAPPROVALSPART_ACTWORK_HEADER");
		dictionary["WEBPARTS_STATUSAPPROVALSPART_ACTOVTWORK_HEADER"] = PJUtility.GetLocalizedString("WEBPARTS_STATUSAPPROVALSPART_ACTOVTWORK_HEADER");
		Grid.InitializationParams.Add("LocStrs", dictionary);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PWA_OnLoad(EventArgs e)
	{
		OwnerDiv = new HtmlGenericControl("div");
		OwnerDiv.Controls.Add((Control)(object)Grid);
		((Control)(object)this).Controls.Add(OwnerDiv);
		LogUserEngagement("ResourceAssignments");
		base.PWA_OnLoad(e);
	}

	protected override void PWA_OnPreRender(EventArgs e)
	{
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWAResxFile(new string[1] { "ResourceAssignmentsWebPart" }), false);
		Grid.PropertyGroup.TemplateContainerClientId = ((TemplateContainer != null) ? TemplateContainer.ClientID : null);
		Grid.InitializationParams["GridOwnerId"] = OwnerDiv.ClientID;
		base.PWA_OnPreRender(e);
	}
}
