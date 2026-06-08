using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ResourceRequestsPart : PWAPart, IDeferredRender
{
	private class ResourceRequestsPropertyGroup : JSGridViewPropertyGroup
	{
		[PWAProperty(PersistenceType.IfChanged)]
		public int JSGridWidth { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public string ResourceUids { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public string CorrelationUid { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public string FromDate { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public string ToDate { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public int TimeScale { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public int WorkUnits { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public bool Timephased { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public bool Proposed { get; set; }

		public ResourceRequestsPropertyGroup()
		{
			JSGridWidth = -1;
			FromDate = string.Empty;
			ToDate = string.Empty;
			TimeScale = 5;
			WorkUnits = 0;
			Timephased = false;
			Proposed = true;
		}
	}

	private ResourceRequestsPropertyGroup PageProperties { get; set; }

	private PJViewJSGrid Grid { get; set; }

	private HtmlControl OwnerDiv { get; set; }

	internal override ClientApi? JsApiType => ClientApi.ResourceRequests;

	protected override Guid? HomePageUID => PageGuid.ResourceRequests;

	protected override RibbonTab SPRibbonInitialTab => RibbonTab.Ribbon_ContextualTabs_ResourceRequests_Home;

	protected override RibbonTab[] SPRibbonVisibleTabs => new RibbonTab[2]
	{
		RibbonTab.Ribbon_ContextualTabs_ResourceRequests_Home,
		RibbonTab.Ribbon_ContextualTabs_ResourceRequests_Options
	};

	protected override RibbonContextualGroup[] SPRibbonContextualGroups => new RibbonContextualGroup[1]
	{
		new RibbonContextualGroup(RibbonContextualGroupId.Ribbon_ContextualTabs_ResourceRequests, RibbonContextualGroupCommand.cxtResourceRequestsPart)
		{
			NormalizeGroup = WebpartIsOnItsHome()
		}
	};

	protected override string SPRibbonScript => Grid.SPRibbonScript;

	protected override bool MinimizeRibbon => true;

	protected override bool PrefetchScript => false;

	public DeferredRenderPriority Priority => (DeferredRenderPriority)1000;

	protected override RibbonItem[] SPRibbonTrimmedItems
	{
		get
		{
			List<RibbonItem> list = new List<RibbonItem>();
			if (!PjContext.PSI.PWAWebService.IsResourceEngagementsFeatureEnabled())
			{
				list.Add(RibbonItem.Ribbon_ContextualTabs_ResourceRequests_Home_GoTo_CapacityPlanning);
			}
			if (list.Count == 0)
			{
				return null;
			}
			return list.ToArray();
		}
	}

	public ResourceRequestsPart()
	{
		Grid = new PJViewJSGrid();
	}

	protected override void PWA_OnInit(EventArgs e)
	{
		base.PWA_OnInit(e);
		Page page = ((Control)(object)this).Page;
		((DeltaPage)((page is WebPartPage) ? page : null)).RegisterDeferredRenderControl((IDeferredRender)(object)this);
		SvrDoc.SetDataEditCaching(PjContext, enable: true);
		string text = ((Control)(object)this).Page.Request["RESOURCE_UIDS"];
		if (string.IsNullOrEmpty(text))
		{
			text = PjContext.UserGuid.ToString();
			ULS.SendTraceTag(6333321u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "ResourceRequestsPart - no resource found in request, defaulting to current user ");
		}
		((Part)(object)this).Title = PJUtility.GetLocalizedString("ROOTFILES_RESOURCEREQUESTS_PAGE_TITLE");
		ResourceRequestsPropertyGroup resourceRequestsPropertyGroup = new ResourceRequestsPropertyGroup();
		resourceRequestsPropertyGroup.ResourceUids = text;
		resourceRequestsPropertyGroup.CorrelationUid = PjContext.ContextInfo.UlsCorrelationUid.ToInvariantString();
		((JSGrid)Grid).JSControllerClassName = "PJ.ResourceRequestsSatelliteImpl";
		((JSGrid)Grid).IncludeGanttJavaScript = false;
		Grid.RibbonComponentFullyQualifiedClassName = "ProjectServer.Ribbon.ResourceRequestsComponent";
		Grid.RibbonContextualGroup = SPRibbonContextualGroups[0];
		Grid.RibbonComponentInstanceName = "resourceRequestsComponent";
		Grid.WebpartComponentId = ((SPRibbon.GetCurrent(((Control)(object)this).Page) != null) ? SPRibbon.GetWebPartPageComponentId((WebPart)(object)this) : null);
		PJViewJSGrid grid = Grid;
		string iD = (Grid.ControlId = "ResourcerequestsJSGridControl");
		((Control)(object)grid).ID = iD;
		Grid.ServerInReadOnlyMode = PjContext != null && PjContext.IsReadOnly;
		Grid.SatelliteImplementation = PJUtility.PWALibraryPath("ps.resourcemanagers.js");
		Grid.SatelliteDependencies.Add("SP.DateTimeUtil.js");
		Grid.SatelliteDependencies.Add(PJUtility.PWALibraryPath("ScrollListManager.js"));
		Grid.ViewType = ViewConstants.ViewType.ENGAGEMENT;
		Grid.DefaultViewId = ViewConstants.ViewReportEngagementDetails2;
		Grid.PropertyGroup = resourceRequestsPropertyGroup;
		Grid.PsiUrl = PsiUrl;
	}

	protected override void PWA_OnLoad(EventArgs e)
	{
		OwnerDiv = new HtmlGenericControl("div");
		OwnerDiv.Controls.Add((Control)(object)Grid);
		((Control)(object)this).Controls.Add(OwnerDiv);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWAResxFile(new string[2] { "ResRequestsPart", "EngagementDialog" }), false);
		LogUserEngagement("ResourceRequests");
		base.PWA_OnLoad(e);
	}

	protected override void PWA_OnPreRender(EventArgs e)
	{
		Grid.PropertyGroup.TemplateContainerClientId = ((TemplateContainer != null) ? TemplateContainer.ClientID : null);
		Grid.InitializationParams["GridOwnerId"] = OwnerDiv.ClientID;
		base.PWA_OnPreRender(e);
	}

	public void PostRender(HtmlTextWriter writer)
	{
		ResourceRequestsPropertyGroup resourceRequestsPropertyGroup = Grid.PropertyGroup as ResourceRequestsPropertyGroup;
		JsGridSerializerArguments jsGridSerializerArguments = new JsGridSerializerArguments();
		jsGridSerializerArguments.PagingInfo = new string[1] { "FirstVisible:40" };
		JsGridSerializerArguments gridSerializerArgs = jsGridSerializerArguments;
		Guid[] resourceUids = (from str in resourceRequestsPropertyGroup.ResourceUids.Split(',')
			select new Guid(str)).ToArray();
		try
		{
			string gridJson = PjContext.PSI.PWAWebService.EngagementGetResourceRequestsForGridJson(gridSerializerArgs, resourceUids, resourceRequestsPropertyGroup.ViewUid, resourceRequestsPropertyGroup.FromDate, resourceRequestsPropertyGroup.ToDate, resourceRequestsPropertyGroup.WorkUnits, resourceRequestsPropertyGroup.TimeScale, resourceRequestsPropertyGroup.Timephased, 1, clearPersistedProperties: false, string.Empty, string.Empty);
			Grid.PostRenderInitialData(writer, gridJson);
		}
		catch (SoapException se)
		{
			string localizedErrorMessageFromSoapException = GetLocalizedErrorMessageFromSoapException(se);
			if (!string.IsNullOrEmpty(localizedErrorMessageFromSoapException))
			{
				string script = string.Format(CultureInfo.InvariantCulture, "PJAlert(unescape('{0}'), null, false, function () {{ }});", new object[1] { PJUtility.PJEscape(localizedErrorMessageFromSoapException) });
				ULS.SendTraceTag(20022359u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Medium, "Failed to load Resource Request page with exception: {0}", localizedErrorMessageFromSoapException);
				Grid.PostRenderJavaScript(writer, script);
			}
		}
	}
}
