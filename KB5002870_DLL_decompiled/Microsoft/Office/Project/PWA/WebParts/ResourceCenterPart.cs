using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ResourceCenterPart : PWAPart, IDeferredRender
{
	private class ResourceCenterPropertyGroup : JSGridViewPropertyGroup
	{
		[PWAProperty(PersistenceType.IfChanged)]
		public bool ShowSelectedList { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public int JSGridWidth { get; set; }

		[PWAProperty(PersistenceType.Always)]
		public IList<Guid> SelectedResources { get; private set; }

		[PWAProperty(PersistenceType.Always)]
		public List<int> SelectedResourceIds { get; private set; }

		[PWAProperty(PersistenceType.Never)]
		public bool HasNewResourcePermission { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public bool HasViewResourceAvailabilityPermission { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public string CorrelationUid { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public bool HasADSyncERPPermission { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public string ADSyncLnkUrl { get; set; }

		public ResourceCenterPropertyGroup()
		{
			SelectedResources = new List<Guid>();
			SelectedResourceIds = new List<int>();
			JSGridWidth = -1;
		}
	}

	private ResourceCenterPropertyGroup PageProperties { get; set; }

	private PJViewJSGrid Grid { get; set; }

	private HtmlControl OwnerDiv { get; set; }

	internal override ClientApi? JsApiType => ClientApi.ResourceCenter;

	protected override Guid? HomePageUID => PageGuid.Resources;

	protected override RibbonTab SPRibbonInitialTab => RibbonTab.Ribbon_ContextualTabs_ResourceCenter_Home;

	protected override RibbonTab[] SPRibbonVisibleTabs => new RibbonTab[1] { RibbonTab.Ribbon_ContextualTabs_ResourceCenter_Home };

	protected override RibbonContextualGroup[] SPRibbonContextualGroups => new RibbonContextualGroup[1]
	{
		new RibbonContextualGroup(RibbonContextualGroupId.Ribbon_ContextualTabs_ResourceCenter, RibbonContextualGroupCommand.cxtResourceCenter)
		{
			NormalizeGroup = WebpartIsOnItsHome()
		}
	};

	protected override string SPRibbonScript => Grid.SPRibbonScript;

	protected override bool MinimizeRibbon => true;

	protected override bool PrefetchScript => false;

	protected override RibbonItem[] SPRibbonTrimmedItems
	{
		get
		{
			List<RibbonItem> list = new List<RibbonItem>();
			bool flag = PjContext.PSI.PWAWebService.IsResourceEngagementsFeatureEnabled();
			bool flag2 = PjContext.PSI.PWAWebService.IsEmailNotificationEnabled();
			if (!flag)
			{
				list.Add(RibbonItem.Ribbon_ContextualTabs_ResourceCenter_Home_GoTo_CapacityPlanning);
				list.Add(RibbonItem.Ribbon_ContextualTabs_ResourceCenter_Home_GoTo_Requests);
			}
			else
			{
				list.Add(RibbonItem.Ribbon_ContextualTabs_ResourceCenter_Home_GoTo_Availability);
			}
			if (!flag || !flag2)
			{
				list.Add(RibbonItem.Ribbon_ContextualTabs_ResourceCenter_Home_Share_Subscribe);
			}
			if (list.Count == 0)
			{
				return null;
			}
			return list.ToArray();
		}
	}

	public bool OpenedInPublished { get; set; }

	public DeferredRenderPriority Priority => (DeferredRenderPriority)1000;

	public ResourceCenterPart()
	{
		Grid = new PJViewJSGrid();
	}

	protected void InitializePermissionProperties()
	{
		PermissionBitmask globalPermissions = PjContext.Security.GetGlobalPermissions();
		PageProperties.HasNewResourcePermission = globalPermissions[PSSecurityGlobalPermission.NewResource];
		PageProperties.HasViewResourceAvailabilityPermission = globalPermissions[PSSecurityGlobalPermission.ViewResourceAvailability];
		PageProperties.HasADSyncERPPermission = globalPermissions[PSSecurityGlobalPermission.ManageActiveDirectorySettings];
	}

	protected override void PWA_OnInit(EventArgs e)
	{
		base.PWA_OnInit(e);
		Page page = ((Control)(object)this).Page;
		((DeltaPage)((page is WebPartPage) ? page : null)).RegisterDeferredRenderControl((IDeferredRender)(object)this);
		((JSGrid)Grid).JSControllerClassName = "PJ.ResourceCenterSatelliteImpl";
		((JSGrid)Grid).IncludeGanttJavaScript = false;
		Grid.RibbonComponentFullyQualifiedClassName = "ProjectServer.Ribbon.ResourceCenterComponent";
		Grid.RibbonContextualGroup = SPRibbonContextualGroups[0];
		Grid.RibbonComponentInstanceName = "resourceCenterComponent";
		Grid.WebpartComponentId = ((SPRibbon.GetCurrent(((Control)(object)this).Page) != null) ? SPRibbon.GetWebPartPageComponentId((WebPart)(object)this) : null);
		PJViewJSGrid grid = Grid;
		string iD = (Grid.ControlId = "ResourceCenterJSGridControl");
		((Control)(object)grid).ID = iD;
		Grid.ServerInReadOnlyMode = PjContext != null && PjContext.IsReadOnly;
		Grid.SatelliteImplementation = PJUtility.PWALibraryPath("ps.resourcemanagers.js");
		Grid.SatelliteDependencies.Add(PJUtility.PWALibraryPath("ScrollListManager.js"));
		Grid.ViewType = ViewConstants.ViewType.RESCENTER;
		Grid.DefaultViewId = new Guid("000010fc-7b06-45a9-9bd2-1cbfc2f64ce4");
		PJViewJSGrid grid2 = Grid;
		ResourceCenterPropertyGroup propertyGroup = (PageProperties = new ResourceCenterPropertyGroup());
		grid2.PropertyGroup = propertyGroup;
		InitializePermissionProperties();
		Grid.PsiUrl = PsiUrl;
		PageProperties.ADSyncLnkUrl = (KillSwitch.XSSSingleQuoteDoubleQuoteKillSwitch_IsActivated ? PJUtility.GetLocalizedString("RESCENTER_ADSYNC_LINK", PjContext.GetPWAPageUrl("Admin/ADSyncERP.aspx?returnLocation=1")) : PJUtility.GetLocalizedString("RESCENTER_ADSYNC_LINK", SPHttpUtility.HtmlEncode(PjContext.GetPWAPageUrl("Admin/ADSyncERP.aspx?returnLocation=1"))));
		PageProperties.CorrelationUid = PjContext.ContextInfo.UlsCorrelationUid.ToInvariantString();
	}

	protected override void PWA_OnLoad(EventArgs e)
	{
		OwnerDiv = new HtmlGenericControl("div");
		OwnerDiv.Controls.Add((Control)(object)Grid);
		((Control)(object)this).Controls.Add(OwnerDiv);
		PJUtility.RegisterRMBannerStatusBarScripts(((Control)(object)this).Page, PjContext);
		LogUserEngagement("ResourceCenter");
		base.PWA_OnLoad(e);
	}

	protected override void PWA_OnPreRender(EventArgs e)
	{
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWAResxFile(new string[1] { "ResourceCenterWebPart" }), false);
		if (PjContext.ContextInfo.DelegateGuid.Equals(Guid.Empty))
		{
			InitAxTaskLauncherScript();
		}
		Grid.PropertyGroup.TemplateContainerClientId = ((TemplateContainer != null) ? TemplateContainer.ClientID : null);
		Grid.InitializationParams["GridOwnerId"] = OwnerDiv.ClientID;
		base.PWA_OnPreRender(e);
	}

	public void PostRender(HtmlTextWriter writer)
	{
		ResourceCenterPropertyGroup resourceCenterPropertyGroup = Grid.PropertyGroup as ResourceCenterPropertyGroup;
		JsGridSerializerArguments jsGridSerializerArguments = new JsGridSerializerArguments();
		jsGridSerializerArguments.ShowTimeWithDates = resourceCenterPropertyGroup.ShowTimeWithDates;
		jsGridSerializerArguments.PagingInfo = new string[1] { "FirstVisible:40" };
		jsGridSerializerArguments.utcOffsetTicks = resourceCenterPropertyGroup.UtcOffsetTicks;
		JsGridSerializerArguments gridSerializerArgs = jsGridSerializerArguments;
		try
		{
			string gridJson = PjContext.PSI.PWAWebService.ResourceGetResourceCenterResourcesForGridJson(gridSerializerArgs, resourceCenterPropertyGroup.ViewUid, 1, ((Control)(object)this).ClientID, clearPersistedProperties: false);
			Grid.PostRenderInitialData(writer, gridJson);
		}
		catch (SoapException se)
		{
			string localizedErrorMessageFromSoapException = GetLocalizedErrorMessageFromSoapException(se);
			if (!string.IsNullOrEmpty(localizedErrorMessageFromSoapException))
			{
				string script = string.Format(CultureInfo.InvariantCulture, "PJAlert(unescape('{0}'), null, false, function () {{ }});", new object[1] { PJUtility.PJEscape(localizedErrorMessageFromSoapException) });
				ULS.SendTraceTag(20022358u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Medium, "Failed to load Resource Center page with exception: {0}", localizedErrorMessageFromSoapException);
				Grid.PostRenderJavaScript(writer, script);
			}
		}
	}
}
