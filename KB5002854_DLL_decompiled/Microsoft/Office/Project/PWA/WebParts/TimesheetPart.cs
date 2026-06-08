using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.TimeSheets;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TimesheetPart : TimesheetGridPart, IDeferredRender
{
	private class TimeSheetSettingsAndPeriodLoader
	{
		internal static TimeSheetSettingsAndPeriodDataSet LoadTimeSheetSettingsAndPeriodForPage(PJContext context, HttpRequest pageRequest)
		{
			Guid? requestedTimeSheetUid = null;
			Guid? requestedTimePeriodUid = null;
			DateTime? requestedDateTime = null;
			ParseOptionsFromQueryString(pageRequest, context, ref requestedTimeSheetUid, ref requestedTimePeriodUid, ref requestedDateTime);
			if (!requestedDateTime.HasValue)
			{
				requestedDateTime = PJUtility.GetCurrentLocalDateTime(PJUtility.CurrentTimeZoneOffset);
			}
			return context.PSI.PWAWebService.TimeSheetReadTimeSheetSettingsAndPeriod(requestedTimeSheetUid, requestedTimePeriodUid, requestedDateTime);
		}

		private static void ParseOptionsFromQueryString(HttpRequest pageRequest, PJContext context, ref Guid? requestedTimeSheetUid, ref Guid? requestedTimePeriodUid, ref DateTime? requestedDateTime)
		{
			if (TryParseQueryStringGuid("tsUID", pageRequest, out var queryStringUid))
			{
				requestedTimeSheetUid = queryStringUid;
			}
			if (TryParseQueryStringGuid("tsPRD", pageRequest, out queryStringUid))
			{
				requestedTimePeriodUid = queryStringUid;
			}
			if (!string.IsNullOrEmpty(pageRequest["tsDATE"]) && new TextConverter(context).Date.TryParse(pageRequest["tsDATE"], MissingTimeAction.None, out var result))
			{
				requestedDateTime = result;
			}
		}

		private static bool TryParseQueryStringGuid(string querySringParam, HttpRequest pageRequest, out Guid queryStringUid)
		{
			string text = pageRequest[querySringParam];
			if (!string.IsNullOrEmpty(text) && PSUtility.TryParseGuid(text, out queryStringUid))
			{
				return true;
			}
			queryStringUid = Guid.Empty;
			return false;
		}
	}

	private TimeSheetSettings timesheetSettings;

	private static Dictionary<string, string> invalidQueryStringToExplinationStringMap = new Dictionary<string, string>
	{
		{ "tsUID", "TIMESHEET_INVALID_TIMESHEET_SPECIFIED" },
		{ "tsPRD", "TIMESHEET_INVALID_TIMESHEET_PERIOD_SPECIFIED" },
		{ "tsDATE", "TIMESHEET_INVALID_DATE_NO_TIMESHEET_FOUND" }
	};

	protected override RibbonTab SPRibbonInitialTab
	{
		get
		{
			if (!timesheetSettings.IsTiedMode)
			{
				return RibbonTab.Ribbon_ContextualTabs_Timesheet_Home;
			}
			return RibbonTab.Ribbon_ContextualTabs_TiedMode_Home;
		}
	}

	protected override RibbonTab[] SPRibbonVisibleTabs
	{
		get
		{
			if (timesheetSettings == null || !timesheetSettings.IsTiedMode)
			{
				return new RibbonTab[2]
				{
					RibbonTab.Ribbon_ContextualTabs_Timesheet_Home,
					RibbonTab.Ribbon_ContextualTabs_Timesheet_Options
				};
			}
			return new RibbonTab[2]
			{
				RibbonTab.Ribbon_ContextualTabs_TiedMode_Home,
				RibbonTab.Ribbon_ContextualTabs_TiedMode_Options
			};
		}
	}

	internal override ClientApi? JsApiType => ClientApi.Timesheet;

	protected override Guid? HomePageUID => PageGuid.Timesheet;

	protected override RibbonContextualGroup[] SPRibbonContextualGroups
	{
		get
		{
			if (timesheetSettings == null || !timesheetSettings.IsTiedMode)
			{
				return new RibbonContextualGroup[1]
				{
					new RibbonContextualGroup(RibbonContextualGroupId.Ribbon_ContextualTabs_Timesheet, RibbonContextualGroupCommand.TimesheetGroup)
					{
						NormalizeGroup = WebpartIsOnItsHome()
					}
				};
			}
			return new RibbonContextualGroup[1]
			{
				new RibbonContextualGroup(RibbonContextualGroupId.Ribbon_ContextualTabs_TiedMode, RibbonContextualGroupCommand.TiedModeGroup)
				{
					NormalizeGroup = WebpartIsOnItsHome()
				}
			};
		}
	}

	protected override bool MinimizeRibbon => true;

	protected override bool PrefetchScript => false;

	public DeferredRenderPriority Priority => (DeferredRenderPriority)1000;

	private string CreateOrLoadTimesheet(Guid prdUid, Guid tsUid, JsGridSerializerArguments gridSerializerArgs, Guid viewUid, string viewOptionsJson)
	{
		return PjContext.TryPSITag(0u, new StackFrame(0, fNeedFileInfo: true), (PSI psi) => psi.PWAWebService.TimesheetCreatePreviewTimesheetForGridJsonFromViewUid(tsUid, prdUid, (byte)timesheetProperties.preloadType, gridSerializerArgs, viewUid, viewOptionsJson, string.Empty, timesheetProperties.TimesheetTitle, timesheetProperties.TimesheetComment), delegate(PSI psi, PSClientError err)
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			if (err.GetAllGeneralErrors().Any((PSErrorInfo error) => error.ErrId == PSErrorID.GeneralActionCanceledByEventHandler))
			{
				throw new SPException(PJUtility.GetLocalizedString("SHARED_EVENT_SERVICE_CANCEL_ERROR_EXPLANATION"));
			}
			throw new SPException(PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALPSIERROR"));
		}, () => false);
	}

	private SelectPeriodItem CreateSelectPeriodItem(DataRow row, TextConverter tc)
	{
		SelectPeriodItem selectPeriodItem = new SelectPeriodItem();
		selectPeriodItem.StartDate = tc.Date.ToString(row.Field<DateTime>("WPRD_START_DATE"), DateFormatType.ShortDate);
		selectPeriodItem.FinishDate = tc.Date.ToString(row.Field<DateTime>("WPRD_FINISH_DATE").AddDays(-1.0), DateFormatType.ShortDate);
		selectPeriodItem.PeriodUid = row.Field<Guid>("WPRD_UID");
		return selectPeriodItem;
	}

	protected override void PWA_OnInit(EventArgs e)
	{
		base.PWA_OnInit(e);
		Page page = ((Control)(object)this).Page;
		((DeltaPage)((page is WebPartPage) ? page : null)).RegisterDeferredRenderControl((IDeferredRender)(object)this);
		SvrDoc.SetDataEditCaching(PjContext, enable: true);
		TimeSheetSettingsAndPeriodDataSet timeSheetSettingsAndPeriodDataSet = TimeSheetSettingsAndPeriodLoader.LoadTimeSheetSettingsAndPeriodForPage(PjContext, ((Control)(object)this).Page.Request);
		timesheetSettings = TimeSheetSettings.GetInstance(timeSheetSettingsAndPeriodDataSet.TimeSheetSettings[0]);
		timesheetProperties.tiedMode = timesheetSettings.IsTiedMode;
		timesheetProperties.source = 0;
		timesheetProperties.display = timesheetSettings.DefaultDisplayEnum;
		timesheetProperties.preloadType = TimesheetEnum.PreloadType.Default;
		TextConverter tc = new TextConverter(PjContext);
		timeSheetSettingsAndPeriodDataSet.Tables[2].Rows.OfType<DataRow>().Apply(delegate(DataRow row)
		{
			timesheetProperties.previousPeriods.Add(CreateSelectPeriodItem(row, tc));
		});
		timeSheetSettingsAndPeriodDataSet.Tables[3].Rows.OfType<DataRow>().Apply(delegate(DataRow row)
		{
			timesheetProperties.nextPeriods.Add(CreateSelectPeriodItem(row, tc));
		});
		SetPeriodAndTimesheetUids(timeSheetSettingsAndPeriodDataSet.TimeSheetPeriod[0]);
		if (timeSheetSettingsAndPeriodDataSet.TimeSheetPeriod[0].BASED_ON_REQUESTED_DATA_FLAG == 0)
		{
			AddNotificationsForAnyInvalidQueryStringTimeSheetRequests();
		}
		((JSGrid)base.Grid).JSControllerClassName = "PJ.TimesheetSatelliteImpl";
		base.Grid.RibbonComponentFullyQualifiedClassName = (timesheetSettings.IsTiedMode ? "ProjectServer.Ribbon.TiedModeComponent" : "ProjectServer.Ribbon.TimesheetComponent");
		base.Grid.RibbonComponentInstanceName = "timesheetComponent";
		base.Grid.WebpartComponentId = ((SPRibbon.GetCurrent(((Control)(object)this).Page) != null) ? SPRibbon.GetWebPartPageComponentId((WebPart)(object)this) : null);
		PJViewJSGrid grid = base.Grid;
		string iD = (base.Grid.ControlId = "TimesheetPartJSGridControl");
		((Control)(object)grid).ID = iD;
		base.Grid.ServerInReadOnlyMode = PjContext != null && PjContext.IsReadOnly;
		base.Grid.SatelliteImplementation = PJUtility.PWALibraryPath("ps.teammembers.js");
		base.Grid.SatelliteDependencies.Add(PJUtility.PWALibraryPath("CustomFieldWidget.js"));
		base.Grid.ViewType = ViewConstants.ViewType.TIMESHEET;
		base.Grid.TSProjectUid = timesheetProperties.tsUid;
		base.Grid.DefaultViewId = timesheetSettings.DefaultViewUid;
		base.Grid.PropertyGroup = timesheetProperties;
		base.Grid.PsiUrl = PsiUrl;
		TreePickerUtility.RegisterTreePickerCssAndJavaScript(((Control)(object)this).Page);
	}

	private void AddNotificationsForAnyInvalidQueryStringTimeSheetRequests()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string key in invalidQueryStringToExplinationStringMap.Keys)
		{
			if (!string.IsNullOrEmpty(((Control)(object)this).Page.Request[key]))
			{
				if (stringBuilder.Length == 0)
				{
					stringBuilder.Append(PJUtility.GetLocalizedString("TIMESHEET_INVALID_QUERY_STRING_PARAM_HEADER"));
				}
				stringBuilder.AppendFormat("\n{0}", PJUtility.GetLocalizedString(invalidQueryStringToExplinationStringMap[key]));
			}
		}
		if (stringBuilder.Length != 0)
		{
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "onBodyLoad", $"alert(unescape('{PJUtility.PJEscape(stringBuilder.ToString())}'));");
		}
	}

	private void SetPeriodAndTimesheetUids(TimeSheetSettingsAndPeriodDataSet.TimeSheetPeriodRow timesheetAndPeriodInfo)
	{
		if (!timesheetAndPeriodInfo.IsWPRD_UIDNull())
		{
			timesheetProperties.prdUid = timesheetAndPeriodInfo.WPRD_UID;
			if (!timesheetAndPeriodInfo.IsWPRD_PREVIOUS_UIDNull())
			{
				timesheetProperties.prevPrd = timesheetAndPeriodInfo.WPRD_PREVIOUS_UID;
			}
			if (!timesheetAndPeriodInfo.IsWPRD_NEXT_UIDNull())
			{
				timesheetProperties.nextPrd = timesheetAndPeriodInfo.WPRD_NEXT_UID;
			}
			if (!timesheetAndPeriodInfo.IsTS_UIDNull())
			{
				timesheetProperties.tsUid = timesheetAndPeriodInfo.TS_UID;
			}
			else
			{
				timesheetProperties.tsUid = PSUtility.NewSequentialUid();
			}
			timesheetProperties.TimesheetComment = PJUtility.GetLocalizedString("TIMESHEET_CREATION_DEFAULT_COMMENT");
			timesheetProperties.TimesheetTitle = PJUtility.GetLocalizedString("TIMESHEET_CREATION_DEFAULT_TITLE");
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PWA_OnLoad(EventArgs e)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		base.PWA_OnLoad(e);
		if (!PjContext.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ViewTimesheetCenter))
		{
			throw new SPException(PJUtility.GetLocalizedString("GENERAL_ERROR_GENERIC_ACCESS_DENIED_PAGE"));
		}
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWAResxFile(new string[1] { "TimesheetWebpart" }), false);
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "DateFormatScript", RibbonUtility.GenerateDateFormatRibbonFunctions(timesheetSettings.IsTiedMode ? "TiedMode" : "Timesheet", PjContext));
		((Control)(object)this).Controls.Add((Control)(object)base.Grid);
		LogUserEngagement("Timesheet");
	}

	protected override void PWA_OnPreRender(EventArgs e)
	{
		if (timesheetProperties.tsUid == Guid.Empty)
		{
			PJViewJSGrid grid = base.Grid;
			Unit width = (((WebControl)(object)base.Grid).Height = Unit.Pixel(0));
			((WebControl)(object)grid).Width = width;
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
			LiteralControl literalControl = new LiteralControl();
			literalControl.Text = PJUtility.GetLocalizedString("TIMESHEET_ERROR_NO_PERIOD");
			htmlGenericControl.Controls.Add(literalControl);
			htmlGenericControl.Style.Add(HtmlTextWriterStyle.Width, "100%");
			htmlGenericControl.Style.Add(HtmlTextWriterStyle.Height, "570px");
			((Control)(object)this).Controls.Add(htmlGenericControl);
		}
		base.PWA_OnPreRender(e);
		SetTimesheetProperties((int)timesheetSettings.WorkFormat, timesheetSettings.IsTiedMode);
	}

	public void PostRender(HtmlTextWriter writer)
	{
		TimesheetPropertyGroup timesheetPropertyGroup = base.Grid.PropertyGroup as TimesheetPropertyGroup;
		JsGridSerializerArguments jsGridSerializerArguments = new JsGridSerializerArguments();
		jsGridSerializerArguments.PagingInfo = new string[1] { "FirstVisible:40" };
		jsGridSerializerArguments.utcOffsetTicks = timesheetPropertyGroup.UtcOffsetTicks;
		JsGridSerializerArguments gridSerializerArgs = jsGridSerializerArguments;
		string text = CreateOrLoadTimesheet(timesheetPropertyGroup.prdUid, timesheetPropertyGroup.tsUid, gridSerializerArgs, timesheetPropertyGroup.ViewUid, TimesheetGridPart.GetViewOptionsString(timesheetPropertyGroup));
		if (!string.IsNullOrWhiteSpace(text))
		{
			if (SPKillSwitch.IsActivated(TimesheetGridPart.TimesheetTableNamesKillSwitch, "1/10/2018", "TimesheetTableCaption_Feature"))
			{
				base.Grid.PostRenderInitialData(writer, text);
			}
			else
			{
				base.Grid.PostRenderInitialData(writer, text, "_leftpane_mainTable", "_rightpane_mainTable");
			}
		}
	}
}
