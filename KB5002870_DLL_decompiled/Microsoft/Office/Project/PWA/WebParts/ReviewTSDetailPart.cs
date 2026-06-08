using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.TimeSheets;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ReviewTSDetailPart : TimesheetGridPart, IDeferredRender
{
	protected override RibbonTab SPRibbonInitialTab => RibbonTab.Ribbon_Tabs_ReviewTimesheetDetail_Home;

	protected override RibbonTab[] SPRibbonVisibleTabs => new RibbonTab[1] { RibbonTab.Ribbon_Tabs_ReviewTimesheetDetail_Home };

	protected override RibbonContextualGroup[] SPRibbonContextualGroups => null;

	internal override ClientApi? JsApiType => ClientApi.ReviewTSDetail;

	private int WorkFormat { get; set; }

	public DeferredRenderPriority Priority => (DeferredRenderPriority)1000;

	protected override void PWA_OnInit(EventArgs e)
	{
		base.PWA_OnInit(e);
		Page page = ((Control)(object)this).Page;
		((DeltaPage)((page is WebPartPage) ? page : null)).RegisterDeferredRenderControl((IDeferredRender)(object)this);
		TimeSheetSettings instance = TimeSheetSettings.GetInstance(PjContext);
		timesheetProperties.tsUid = new Guid(((Control)(object)this).Page.Request["TSUID"]);
		timesheetProperties.source = 1;
		timesheetProperties.display = instance.DefaultDisplayEnum;
		((JSGrid)base.Grid).JSControllerClassName = "PJ.ReviewTSDetailSatelliteImpl";
		base.Grid.RibbonComponentFullyQualifiedClassName = "ProjectServer.Ribbon.ReviewTimesheetDetailsComponent";
		base.Grid.RibbonComponentInstanceName = "reviewTSComponent";
		base.Grid.WebpartComponentId = ((SPRibbon.GetCurrent(((Control)(object)this).Page) != null) ? SPRibbon.GetWebPartPageComponentId((WebPart)(object)this) : null);
		PJViewJSGrid grid = base.Grid;
		string iD = (base.Grid.ControlId = "ReviewTSDetailPartJSGridControl");
		((Control)(object)grid).ID = iD;
		base.Grid.ServerInReadOnlyMode = PjContext != null && PjContext.IsReadOnly;
		base.Grid.SatelliteImplementation = PJUtility.PWALibraryPath("ps.teammembers.js");
		base.Grid.SatelliteDependencies.Add(PJUtility.PWALibraryPath("CustomFieldWidget.js"));
		base.Grid.ViewType = ViewConstants.ViewType.TIMESHEET;
		base.Grid.TSProjectUid = timesheetProperties.tsUid;
		base.Grid.DefaultViewId = instance.DefaultViewUid;
		base.Grid.PropertyGroup = timesheetProperties;
		base.Grid.PsiUrl = PsiUrl;
		WorkFormat = (int)instance.WorkFormat;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PWA_OnLoad(EventArgs e)
	{
		base.PWA_OnLoad(e);
		TreePickerUtility.RegisterTreePickerCssAndJavaScript(((Control)(object)this).Page);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWAResxFile(new string[1] { "TimesheetWebpart" }), false);
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "DateFormatScript", RibbonUtility.GenerateDateFormatRibbonFunctions("Timesheet", PjContext));
		((Control)(object)this).Controls.Add((Control)(object)base.Grid);
		LogUserEngagement("ReviewTimesheet");
	}

	protected override void PWA_OnPreRender(EventArgs e)
	{
		((WebControl)(object)base.Grid).Width = new Unit("100%", CultureInfo.InvariantCulture);
		((WebControl)(object)base.Grid).Height = new Unit(570);
		base.PWA_OnPreRender(e);
		SetTimesheetProperties(WorkFormat, tiedMode: false);
	}

	public void PostRender(HtmlTextWriter writer)
	{
		if (base.Grid.PropertyGroup is TimesheetPropertyGroup timesheetPropertyGroup)
		{
			JsGridSerializerArguments jsGridSerializerArguments = new JsGridSerializerArguments();
			jsGridSerializerArguments.PagingInfo = new string[1] { "FirstVisible:40" };
			JsGridSerializerArguments gridSerializerArgs = jsGridSerializerArguments;
			string gridJson = PjContext.PSI.PWAWebService.TimeSheetGetTimesheetForGridJsonFromViewUid(gridSerializerArgs, timesheetPropertyGroup.tsUid, timesheetPropertyGroup.ViewUid, string.Empty, TimesheetGridPart.GetViewOptionsString(timesheetPropertyGroup));
			base.Grid.PostRenderInitialData(writer, gridJson);
		}
	}
}
