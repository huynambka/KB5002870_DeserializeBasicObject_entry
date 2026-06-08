using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.ProjectDetailPagesCore;
using Microsoft.Office.Project.PWA.PsTimelineJsApiUtils;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class WorkflowStatusPart : PWAPart, IWebEditable, IDeferredRender
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	internal struct WorkflowItemType
	{
		internal const string BarElement = "0";

		internal const string CalloutElement = "1";

		internal const string MilestoneElement = "2";

		internal const string MainArea = "3";

		internal const string Other = "4";

		internal const string BranchElement = "15";

		internal const string ChevronElement = "16";
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	internal struct FormatNumber
	{
		internal const string PastStagesFmt = "0";

		internal const string CalloutFmt = "1";

		internal const string MilestoneFmt = "2";

		internal const string MainAreaFmt = "3";

		internal const string OtherFmt = "4";

		internal const string BranchFmt = "5";

		internal const string PastPhasesFmt = "6";

		internal const string CurrentStageFmt = "7";

		internal const string FutureStagesFmt = "8";

		internal const string FuturePhasesFmt = "9";
	}

	internal const string XmlItemElement = "item";

	internal const string XmlIdNumber = "id";

	internal const string XmlItemStartTime = "startTime";

	internal const string XmlItemFinishTime = "endTime";

	internal const string XmlItemTitle = "title";

	private const int GRID_HEADER_FOOTER_HEIGHT = 50;

	private const int GRID_PER_ROW_HEIGHT = 25;

	private const int GRID_DEFAULT_HEIGHT = 100;

	private bool _displayTitleAndDescription;

	private bool _displayTimeline;

	private bool _displayStage;

	private bool _displayAllStages;

	private bool _allowExpandCollapse;

	private bool _collapseByDefault;

	private PlaceHolder _phTitle = new PlaceHolder();

	private PlaceHolder _phAllStages = new PlaceHolder();

	private PlaceHolder _phCurrentStage = new PlaceHolder();

	private PlaceHolder _timelineSection = new PlaceHolder();

	private Guid _projUid;

	private Image _expandCollapse;

	private Panel _pnlAllStagesSection;

	private WorkflowDataSet _dsWorkflow = new WorkflowDataSet();

	private WorkflowDataSet.WorkflowStatusRow _currentWorkflowStatusRow;

	private PJJSGrid _workflowStatusGrid;

	private PJJSGrid _stageGrid;

	private PDPFeatureInformationDataSet _pdpStageDataSet;

	private TimeSpan _timeZoneOffset;

	private HashSet<Guid> _setPartFields = new HashSet<Guid>();

	private PDPFeature _currentPDPFeature;

	private string _currentStatusInfo;

	private string _lastSubmittedDate;

	private Guid _wfInstanceUid;

	private string _stageName = string.Empty;

	private string _stageDesc = string.Empty;

	private Guid _stageUid = Guid.Empty;

	private IList<KeyValuePair<string, string>> _statusGridFieldData;

	private IList<LookupTypeItem> _rowImageLookup;

	private static IDictionary<Type, ConversionType> _convTypeMap;

	private IList<KeyValuePair<string, string>> _stageGridFieldData;

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool DisplayTitleAndDescription
	{
		get
		{
			return _displayTitleAndDescription;
		}
		set
		{
			_displayTitleAndDescription = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool DisplayTimeline
	{
		get
		{
			return _displayTimeline;
		}
		set
		{
			_displayTimeline = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool DisplayStage
	{
		get
		{
			return _displayStage;
		}
		set
		{
			_displayStage = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool DisplayAllStages
	{
		get
		{
			return _displayAllStages;
		}
		set
		{
			_displayAllStages = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool AllowExpandCollapse
	{
		get
		{
			return _allowExpandCollapse;
		}
		set
		{
			_allowExpandCollapse = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool CollapseByDefault
	{
		get
		{
			return _collapseByDefault;
		}
		set
		{
			_collapseByDefault = value;
		}
	}

	public string FormattingXml { get; set; }

	public string ElementXml { get; set; }

	private string DataSourceIdForTimeline => "tlds" + ((Control)(object)this).ClientID;

	protected override bool MinimizeRibbon => true;

	protected override RibbonTab SPRibbonInitialTab => RibbonTab.Ribbon_Tabs_PDP_Home;

	protected override bool CanOverWriteInitialTab => true;

	protected override RibbonTab[] SPRibbonVisibleTabs => new RibbonTab[1] { RibbonTab.Ribbon_Tabs_PDP_Home };

	internal override ClientApi? JsApiType => ClientApi.WorkflowStatus;

	private PDPFeature CurrentPDPFeature
	{
		get
		{
			if (_currentPDPFeature == null)
			{
				_currentPDPFeature = PDPFeature.GetCurrent(((Control)(object)this).Page);
			}
			return _currentPDPFeature;
		}
	}

	protected override string GeneralErrorCtlName => "idWorkflowStatusGeneralMessagePlaceHolder";

	public DeferredRenderPriority Priority => (DeferredRenderPriority)1000;

	private IList<KeyValuePair<string, string>> StatusGridFieldData
	{
		get
		{
			if (_statusGridFieldData == null)
			{
				_statusGridFieldData = new List<KeyValuePair<string, string>>();
				_statusGridFieldData.Add(new KeyValuePair<string, string>("UID", null));
				_statusGridFieldData.Add(new KeyValuePair<string, string>("STAGE_UID", null));
				_statusGridFieldData.Add(new KeyValuePair<string, string>("STAGE_ORDER", null));
				_statusGridFieldData.Add(new KeyValuePair<string, string>("PhaseSort", string.Empty));
				_statusGridFieldData.Add(new KeyValuePair<string, string>("Image", string.Empty));
				_statusGridFieldData.Add(new KeyValuePair<string, string>("STAGE_NAME", "WORKFLOW_STATUS_PAGE_GRID_STAGE_NAME_COLUMN_TITLE"));
				_statusGridFieldData.Add(new KeyValuePair<string, string>("STAGE_STATUS", "WORKFLOW_STATUS_PAGE_GRID_STAGE_STATE_COLUMN_TITLE"));
				_statusGridFieldData.Add(new KeyValuePair<string, string>("STAGE_ENTRY_DATE", "WORKFLOW_STATUS_PAGE_GRID_STAGE_ENTRY_DATE_COLUMN_TITLE"));
				_statusGridFieldData.Add(new KeyValuePair<string, string>("STAGE_COMPLETION_DATE", "WORKFLOW_STATUS_PAGE_GRID_STAGE_COMPLETION_DATE_COLUMN_TITLE"));
				_statusGridFieldData.Add(new KeyValuePair<string, string>("STAGE_INFO", "WORKFLOW_STATUS_PAGE_GRID_STAGE_INFO_COLUMN_TITLE"));
			}
			return _statusGridFieldData;
		}
	}

	private IList<LookupTypeItem> RowImageLookup
	{
		get
		{
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Expected O, but got Unknown
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Expected O, but got Unknown
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Expected O, but got Unknown
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Expected O, but got Unknown
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Expected O, but got Unknown
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Expected O, but got Unknown
			if (_rowImageLookup == null)
			{
				_rowImageLookup = new List<LookupTypeItem>();
				TextConverter textConverter = new TextConverter(PjContext);
				IList<LookupTypeItem> rowImageLookup = _rowImageLookup;
				LookupTypeItem val = new LookupTypeItem((object)0, textConverter.ToString(ConversionType.WorflowStageStatus, 0));
				val.ImageUrl = PJUtility.PWAImagePath("blank.gif");
				rowImageLookup.Add(val);
				IList<LookupTypeItem> rowImageLookup2 = _rowImageLookup;
				LookupTypeItem val2 = new LookupTypeItem((object)1, textConverter.ToString(ConversionType.WorflowStageStatus, 4));
				val2.ImageUrl = PJUtility.PWAImagePath("cf_53p.png");
				rowImageLookup2.Add(val2);
				if (PjContext.IsLanguageCultureRightToLeft)
				{
					IList<LookupTypeItem> rowImageLookup3 = _rowImageLookup;
					LookupTypeItem val3 = new LookupTypeItem((object)2, PJUtility.GetLocalizedString("ADMIN_MANAGEGROUPS_ADSYNC_IN_PROGRESS_SHORTSTATUS"));
					val3.ImageUrl = PJUtility.PWAImagePath("LeftIndent.gif");
					rowImageLookup3.Add(val3);
				}
				else
				{
					IList<LookupTypeItem> rowImageLookup4 = _rowImageLookup;
					LookupTypeItem val4 = new LookupTypeItem((object)2, PJUtility.GetLocalizedString("ADMIN_MANAGEGROUPS_ADSYNC_IN_PROGRESS_SHORTSTATUS"));
					val4.ImageUrl = PJUtility.PWAImagePath("RightIndent.gif");
					rowImageLookup4.Add(val4);
				}
				IList<LookupTypeItem> rowImageLookup5 = _rowImageLookup;
				LookupTypeItem val5 = new LookupTypeItem((object)3, textConverter.ToString(ConversionType.WorflowStageStatus, 5));
				val5.ImageUrl = PJUtility.PWAImagePath("cf_54p.png");
				rowImageLookup5.Add(val5);
				_rowImageLookup.Add(new LookupTypeItem((object)4, " "));
			}
			return _rowImageLookup;
		}
	}

	public static IDictionary<Type, ConversionType> ConvTypeMap
	{
		get
		{
			if (_convTypeMap == null)
			{
				_convTypeMap = new Dictionary<Type, ConversionType>();
				_convTypeMap[typeof(Guid)] = ConversionType.String;
				_convTypeMap[typeof(string)] = ConversionType.String;
				_convTypeMap[typeof(DateTime)] = ConversionType.Date;
				_convTypeMap[typeof(int)] = ConversionType.Number;
			}
			return _convTypeMap;
		}
	}

	private IList<KeyValuePair<string, string>> StageGridFieldData
	{
		get
		{
			if (_stageGridFieldData == null)
			{
				_stageGridFieldData = new List<KeyValuePair<string, string>>();
				_stageGridFieldData.Add(new KeyValuePair<string, string>("PDP_UID", null));
				_stageGridFieldData.Add(new KeyValuePair<string, string>("PDP_URL", null));
				_stageGridFieldData.Add(new KeyValuePair<string, string>("PAGE_ORDER", null));
				_stageGridFieldData.Add(new KeyValuePair<string, string>("REQUIRES_ATTENTION", " "));
				_stageGridFieldData.Add(new KeyValuePair<string, string>("PAGE_NAME", PJUtility.GetLocalizedString("WEBPART_WORKFLOW_STATUS_PAGES_GRID_PAGE_NAME_COLUMN_TITLE")));
				_stageGridFieldData.Add(new KeyValuePair<string, string>("STATUS", PJUtility.GetLocalizedString("WEBPART_WORKFLOW_STATUS_PAGES_GRID_STATUS_COLUMN_TITLE")));
				_stageGridFieldData.Add(new KeyValuePair<string, string>("DESCRIPTION", PJUtility.GetLocalizedString("WEBPART_WORKFLOW_STATUS_PAGES_GRID_DESCRIPTION_COLUMN_TITLE")));
			}
			return _stageGridFieldData;
		}
	}

	object IWebEditable.WebBrowsableObject => this;

	public WorkflowStatusPart()
	{
		_timeZoneOffset = PJUtility.CurrentTimeZoneOffset;
		PJJSGrid pJJSGrid = new PJJSGrid
		{
			SatelliteImplementation = PJUtility.PWALibraryPath("WorkflowStatus.js")
		};
		((JSGrid)pJJSGrid).JSControllerClassName = "PJ.JSWorkflowStatusGrid";
		((Control)(object)pJJSGrid).ID = "idWorkflowStatusGrid";
		((WebControl)(object)pJJSGrid).Width = Unit.Percentage(100.0);
		pJJSGrid.RegisterStartUpScriptOnInit = true;
		pJJSGrid.MaximizeGrid = false;
		_workflowStatusGrid = pJJSGrid;
		PJJSGrid pJJSGrid2 = new PJJSGrid
		{
			SatelliteImplementation = PJUtility.PWALibraryPath("WorkflowStatus.js")
		};
		((JSGrid)pJJSGrid2).JSControllerClassName = "PJ.JSWorkflowStageGrid";
		((Control)(object)pJJSGrid2).ID = "idStageGrid";
		((WebControl)(object)pJJSGrid2).Width = Unit.Percentage(100.0);
		pJJSGrid2.RegisterStartUpScriptOnInit = true;
		pJJSGrid2.MaximizeGrid = false;
		_stageGrid = pJJSGrid2;
		DisplayTimeline = true;
	}

	protected override void PWA_OnInit(EventArgs e)
	{
		if (PDPFeature.IsPageInPDPContext(((Control)(object)this).Page))
		{
			base.PWA_OnInit(e);
			Page page = ((Control)(object)this).Page;
			((DeltaPage)((page is WebPartPage) ? page : null)).RegisterDeferredRenderControl((IDeferredRender)(object)this);
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWAResxFile(new string[1] { "WorkflowStatusPart" }), false);
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "SP.UI.Timeline.js", false);
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("PSTimelineSharedApi.generated.js"), false);
			Microsoft.Office.Project.PWA.PsTimelineJsApiUtils.JsApiManager.RegisterJsApiScript(((Control)(object)this).Page, ((Control)(object)this).Context);
			Microsoft.Office.Project.PWA.PsTimelineJsApiUtils.JsApiManager.RegisterApiOfType(Microsoft.Office.Project.PWA.PsTimelineJsApiUtils.ClientApi.WorkflowTimelineDataSrc, ((Control)(object)this).Page);
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("PS.Timeline.js"), false);
			_projUid = PDPFeature.ReadQueryStringParam(((Control)(object)this).Page, "ProjUid");
			_phTitle = TemplateContainer.FindControl("idTitleDescPlaceHolder") as PlaceHolder;
			_timelineSection = TemplateContainer.FindControl("idTimelinePlaceHolder") as PlaceHolder;
			_phCurrentStage = TemplateContainer.FindControl("idCurrentStagePlaceHolder") as PlaceHolder;
			_phAllStages = TemplateContainer.FindControl("idAllStagesPlaceHolder") as PlaceHolder;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PWA_OnLoad(EventArgs e)
	{
		if (!PDPFeature.IsPageInPDPContext(((Control)(object)this).Page))
		{
			AddWebPartGeneralErrorMessage(PJUtility.GetLocalizedString("WEBPARTS_STRATEGICIMPACTPART_CANNOT_BE_DISPLAYED_ALERT"));
			return;
		}
		LogUserEngagement("WorkflowStatus");
		base.PWA_OnLoad(e);
	}

	protected override void PWA_OnPreRender(EventArgs e)
	{
		if (!PDPFeature.IsPageInPDPContext(((Control)(object)this).Page))
		{
			return;
		}
		base.PWA_OnPreRender(e);
		bool flag = false;
		if (_projUid != Guid.Empty)
		{
			try
			{
				_dsWorkflow = CurrentPDPFeature.PDPFeatureInfo.WorkflowDS;
				LoadCurrentWorkflowInstanceInfo();
				PrepareDataSet();
			}
			catch (SoapException)
			{
				flag = true;
			}
		}
		if (flag || _projUid == Guid.Empty)
		{
			PlaceHolder phError = TemplateContainer.FindControl("idErrorMessagePlaceHolder") as PlaceHolder;
			DrawErrorPane(phError, PJUtility.GetLocalizedString("WORKFLOW_STATUS_PAGE_ERROR_NO_PROJECT"));
			return;
		}
		if (_dsWorkflow.WorkflowStatus.Count == 0)
		{
			PlaceHolder phError2 = TemplateContainer.FindControl("idErrorMessagePlaceHolder") as PlaceHolder;
			string s = ((_dsWorkflow.WorkflowInstance.Count > 0) ? _dsWorkflow.WorkflowInstance[0].ENTERPRISE_PROJECT_TYPE_NAME : string.Empty);
			DrawErrorPane(phError2, PJUtility.FormatString(PJUtility.GetLocalizedString("WORKFLOW_STATUS_PAGE_ERROR_NO_WORKFLOW"), HttpUtility.HtmlEncode(s)));
			return;
		}
		ApplyWSDisplaySettings();
		if (_projUid != Guid.Empty)
		{
			_pdpStageDataSet = CurrentPDPFeature.PDPStageDataSet;
			if (_pdpStageDataSet != null && _pdpStageDataSet.StageInformation.Count > 0)
			{
				_stageName = PJUtility.FormatString(PJUtility.GetLocalizedString("WEBPART_WORKFLOW_STATUS_WORKFLOW_STATUS_STAGE_NAME"), HttpUtility.HtmlEncode(_pdpStageDataSet.StageInformation[0].STAGE_NAME));
				_stageDesc = _pdpStageDataSet.StageInformation[0].STAGE_DESCRIPTION;
				_stageUid = _pdpStageDataSet.StageInformation[0].STAGE_UID;
			}
		}
		if (DisplayTitleAndDescription)
		{
			BuildTitleAndDescriptionSection();
		}
		if (DisplayTimeline)
		{
			InitializeTimeline(_timelineSection);
		}
		if (DisplayStage)
		{
			BuildStageSection();
		}
		if (DisplayAllStages)
		{
			BuildAllStagesSection();
			if (AllowExpandCollapse)
			{
				SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "InitScriptMethod", "\r\n      var g_bIsAllStagesSectionExpanded = " + (CollapseByDefault ? "false" : "true") + "\r\n      var idExpandCollapseImg = \"" + _expandCollapse.ClientID + "\";\r\n      var idPnlAllStagesSection = \"" + _pnlAllStagesSection.ClientID + "\";\r\n\r\n      //---------------------------------------------------------------------------------------------------------------------\r\n      function ToggleAllStagesSection()\r\n      {\r\n         var panelObj = document.getElementById(idPnlAllStagesSection);\r\n         var imgObj = document.getElementById(idExpandCollapseImg);\r\n         var workflowStatusGrid = " + ((JSGrid)_workflowStatusGrid).JSControllerInstanceName + ";\r\n\r\n         if (g_bIsAllStagesSectionExpanded)\r\n         {\r\n            panelObj.style.display = \"none\";\r\n         }\r\n         else\r\n         {\r\n            panelObj.style.display = \"block\";\r\n            workflowStatusGrid.NotifyExpand();\r\n         }\r\n         imgObj.src = (g_bIsAllStagesSectionExpanded) ? \"" + PJUtility.PWAImagePath("whiteplus.gif") + "\" : \"" + PJUtility.PWAImagePath("whiteminus.gif") + "\";\r\n         g_bIsAllStagesSectionExpanded = !g_bIsAllStagesSectionExpanded;\r\n      }\r\n         ");
			}
		}
	}

	private void InitializeTimeline(PlaceHolder timelineSection)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		if (Microsoft.Office.Project.Server.BusinessLayer.Workflow.IsWorkflow4Instance(_dsWorkflow.WorkflowInstance[0]))
		{
			FillElementAndFormatXml();
		}
		else
		{
			FillElementAndFormatXmlLegacyWF();
		}
		TimelineControl val = new TimelineControl();
		val.DataSourceVariableName = DataSourceIdForTimeline;
		val.TimelineControlType = "PS.Timeline.WorkflowTimeline";
		TimelineControl val2 = val;
		timelineSection.Controls.Add((Control)(object)val2);
		string text = string.Format(CultureInfo.InvariantCulture, "var {0} = new PS.Timeline.WorkflowTimelineDataSource(); {0}.Init(\"{1}\",\"{2}\", function (serializedState) {{ }});", new object[3]
		{
			DataSourceIdForTimeline,
			NoNewLines(FormattingXml),
			NoNewLines(ElementXml)
		});
		val2.AddScriptBlockToPage(text);
	}

	private static string NoNewLines(string input)
	{
		StringBuilder stringBuilder = new StringBuilder(input);
		stringBuilder.Replace("\r\n", string.Empty);
		stringBuilder.Replace("\"", "\\\"");
		return stringBuilder.ToString();
	}

	private void FillElementAndFormatXml()
	{
		List<Guid> list = new List<Guid>();
		List<Guid> list2 = new List<Guid>();
		List<Guid> list3 = new List<Guid>();
		Guid branchGuid = Guid.Empty;
		List<Guid> list4 = new List<Guid>();
		Guid stageUid = _stageUid;
		Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
		IEnumerable<WorkflowDataSet.WorkflowPhaseRow> source = _dsWorkflow.WorkflowPhase.Rows.OfType<WorkflowDataSet.WorkflowPhaseRow>();
		Dictionary<Guid, string> toGrow = source.ToDictionary((WorkflowDataSet.WorkflowPhaseRow row) => row.PHASE_UID, (WorkflowDataSet.WorkflowPhaseRow row) => row.GetValue<string>("PHASE_DESCRIPTION") ?? string.Empty);
		IEnumerable<WorkflowDataSet.WorkflowStageRow> source2 = _dsWorkflow.WorkflowStage.Rows.OfType<WorkflowDataSet.WorkflowStageRow>();
		toGrow = (Dictionary<Guid, string>)toGrow.AppendDictionary(source2.ToDictionary((WorkflowDataSet.WorkflowStageRow row) => row.STAGE_UID, (WorkflowDataSet.WorkflowStageRow row) => row.GetValue<string>("STAGE_DESCRIPTION") ?? string.Empty));
		IOrderedEnumerable<WorkflowDataSet.WorkflowStatusRow> source3 = from row in _dsWorkflow.WorkflowStatus.Rows.OfType<WorkflowDataSet.WorkflowStatusRow>()
			where row.STAGE_STATUS == 4 || row.STAGE_STATUS == 5 || row.STAGE_STATUS == 6
			orderby row.STAGE_COMPLETION_DATE
			select row;
		Dictionary<Guid, WorkflowDataSet.WorkflowStatusRow> dictionary2 = _dsWorkflow.WorkflowStatus.Rows.OfType<WorkflowDataSet.WorkflowStatusRow>().ToDictionary((WorkflowDataSet.WorkflowStatusRow row) => row.STAGE_UID);
		WorkflowDataSet.WorkflowStatusRow workflowStatusRow = dictionary2[stageUid];
		Guid pHASE_UID = workflowStatusRow.PHASE_UID;
		List<WorkflowDataSet.WorkflowStatusRow> list5 = source3.ToList();
		for (int num = 0; num < list5.Count; num++)
		{
			WorkflowDataSet.WorkflowStatusRow workflowStatusRow2 = list5[num];
			if (workflowStatusRow2.PHASE_UID == pHASE_UID)
			{
				bool flag = true;
				for (int num2 = num; num2 < list5.Count; num2++)
				{
					if (list5[num2].PHASE_UID != pHASE_UID)
					{
						flag = false;
						break;
					}
				}
				if (!flag)
				{
					Guid guid = PSUtility.NewSequentialUid();
					dictionary.Add(guid, workflowStatusRow2.PHASE_NAME);
					string value = toGrow[workflowStatusRow2.PHASE_UID];
					toGrow.Add(guid, value);
					list.Add(guid);
				}
				else if (!list2.Contains(workflowStatusRow2.STAGE_UID) && workflowStatusRow2.STAGE_UID != stageUid)
				{
					list2.Add(workflowStatusRow2.STAGE_UID);
					dictionary.Add(workflowStatusRow2.STAGE_UID, workflowStatusRow2.STAGE_NAME);
				}
			}
			else if (list.Count == 0 || list.Last() != workflowStatusRow2.PHASE_UID)
			{
				Guid guid2 = workflowStatusRow2.PHASE_UID;
				if (list.Contains(guid2))
				{
					guid2 = PSUtility.NewSequentialUid();
					toGrow.Add(guid2, toGrow[workflowStatusRow2.PHASE_UID]);
				}
				dictionary.Add(guid2, workflowStatusRow2.PHASE_NAME);
				list.Add(guid2);
			}
		}
		bool flag2 = false;
		List<Guid> list6 = new List<Guid>();
		while (workflowStatusRow != null && !flag2)
		{
			list6.Add(workflowStatusRow.STAGE_UID);
			if (!dictionary.Keys.Contains(workflowStatusRow.STAGE_UID))
			{
				dictionary.Add(workflowStatusRow.STAGE_UID, workflowStatusRow.STAGE_NAME);
			}
			if (!dictionary.Keys.Contains(workflowStatusRow.PHASE_UID))
			{
				dictionary.Add(workflowStatusRow.PHASE_UID, workflowStatusRow.PHASE_NAME);
			}
			Guid nEXT_STAGE = workflowStatusRow.NEXT_STAGE1;
			Guid nEXT_STAGE2 = workflowStatusRow.NEXT_STAGE2;
			Guid guid3 = nEXT_STAGE;
			if (nEXT_STAGE == Guid.Empty)
			{
				if (nEXT_STAGE2 == Microsoft.Office.Project.Server.Library.Workflow.EndOfWorkflowStageUid || nEXT_STAGE2 == Guid.Empty)
				{
					flag2 = true;
					continue;
				}
				guid3 = nEXT_STAGE2;
			}
			else
			{
				if (nEXT_STAGE == Microsoft.Office.Project.Server.Library.Workflow.EndOfWorkflowStageUid)
				{
					if (nEXT_STAGE2 == Microsoft.Office.Project.Server.Library.Workflow.EndOfWorkflowStageUid || nEXT_STAGE2 == Guid.Empty)
					{
						flag2 = true;
						continue;
					}
					branchGuid = PSUtility.NewSequentialUid();
					flag2 = true;
					continue;
				}
				if (nEXT_STAGE2 != Guid.Empty)
				{
					branchGuid = PSUtility.NewSequentialUid();
					flag2 = true;
					continue;
				}
				guid3 = nEXT_STAGE;
			}
			if (list6.Contains(guid3))
			{
				flag2 = true;
				continue;
			}
			WorkflowDataSet.WorkflowStatusRow workflowStatusRow3 = dictionary2[guid3];
			Guid guid4 = workflowStatusRow3.PHASE_UID;
			if (guid4 == pHASE_UID && list4.Count == 0)
			{
				if (list3.Contains(guid3) || list2.Contains(guid3))
				{
					Guid guid5 = PSUtility.NewSequentialUid();
					dictionary.Add(guid5, workflowStatusRow3.STAGE_NAME);
					toGrow.Add(guid5, toGrow[guid3]);
					guid3 = guid5;
				}
				list3.Add(guid3);
			}
			else if (list4.Count == 0 || list4.Last() != guid4)
			{
				if (list4.Contains(guid4) || list.Contains(guid4) || guid4 == pHASE_UID)
				{
					Guid guid6 = PSUtility.NewSequentialUid();
					dictionary.Add(guid6, workflowStatusRow3.PHASE_NAME);
					toGrow.Add(guid6, toGrow[guid4]);
					guid4 = guid6;
				}
				list4.Add(guid4);
			}
			workflowStatusRow = workflowStatusRow3;
		}
		ElementXml = BuildElementXml(list, list2, stageUid, list3, branchGuid, list4, pHASE_UID, dictionary, toGrow);
		FormattingXml = BuildFormatXml(list, list2, stageUid, list3, branchGuid, pHASE_UID, list4);
	}

	private static void AddElement(XElement root, Guid e, ref DateTime startTime, ref DateTime endTime, string name, string desc)
	{
		XElement xElement = new XElement("item");
		xElement.SetAttributeValue("id", e);
		xElement.SetAttributeValue("startTime", startTime);
		xElement.SetAttributeValue("endTime", endTime);
		xElement.SetAttributeValue("title", name);
		xElement.SetAttributeValue("desc", desc);
		root.Add(xElement);
		startTime = startTime.AddDays(1.0);
		endTime = endTime.AddDays(1.0);
	}

	private string BuildElementXml(List<Guid> pastPhases, List<Guid> pastStageGuids, Guid currentStageGuid, List<Guid> futureStageGuids, Guid branchGuid, List<Guid> futurePhases, Guid currentPhaseGuid, Dictionary<Guid, string> names, Dictionary<Guid, string> descs)
	{
		XElement xElement = new XElement("items");
		DateTime startTime = new DateTime(2011, 1, 1, 0, 0, 0);
		DateTime endTime = new DateTime(2011, 1, 1, 23, 0, 0);
		DateTime minValue = DateTime.MinValue;
		DateTime minValue2 = DateTime.MinValue;
		foreach (Guid pastPhase in pastPhases)
		{
			AddElement(xElement, pastPhase, ref startTime, ref endTime, names[pastPhase], descs[pastPhase]);
		}
		minValue = startTime;
		minValue2 = endTime;
		foreach (Guid pastStageGuid in pastStageGuids)
		{
			minValue2 = endTime;
			AddElement(xElement, pastStageGuid, ref startTime, ref endTime, names[pastStageGuid], descs[pastStageGuid]);
		}
		minValue2 = endTime;
		AddElement(xElement, currentStageGuid, ref startTime, ref endTime, names[currentStageGuid], descs[currentStageGuid]);
		foreach (Guid futureStageGuid in futureStageGuids)
		{
			minValue2 = endTime;
			AddElement(xElement, futureStageGuid, ref startTime, ref endTime, names[futureStageGuid], descs[futureStageGuid]);
		}
		AddElement(xElement, currentPhaseGuid, ref minValue, ref minValue2, names[currentPhaseGuid], descs[currentPhaseGuid]);
		foreach (Guid futurePhase in futurePhases)
		{
			AddElement(xElement, futurePhase, ref startTime, ref endTime, names[futurePhase], descs[futurePhase]);
		}
		if (branchGuid != Guid.Empty)
		{
			endTime = startTime.AddHours(12.0);
			AddElement(xElement, branchGuid, ref startTime, ref endTime, PJUtility.GetLocalizedString("PSTIMELINE_BRANCH_TITLE"), PJUtility.GetLocalizedString("PSTIMELINE_BRANCH_DESCRIPTION"));
		}
		return xElement.ToString();
	}

	private void FillElementAndFormatXmlLegacyWF()
	{
		List<Guid> list = new List<Guid>();
		List<Guid> list2 = new List<Guid>();
		Guid empty = Guid.Empty;
		List<Guid> list3 = new List<Guid>();
		List<Guid> list4 = new List<Guid>();
		Guid stageUid = _stageUid;
		IEnumerable<WorkflowDataSet.WorkflowPhaseRow> source = _dsWorkflow.WorkflowPhase.Rows.OfType<WorkflowDataSet.WorkflowPhaseRow>();
		Dictionary<Guid, string> dictionary = source.ToDictionary((WorkflowDataSet.WorkflowPhaseRow row) => row.PHASE_UID, (WorkflowDataSet.WorkflowPhaseRow row) => row.GetValue<string>("PHASE_DESCRIPTION") ?? string.Empty);
		IEnumerable<WorkflowDataSet.WorkflowStageRow> source2 = _dsWorkflow.WorkflowStage.Rows.OfType<WorkflowDataSet.WorkflowStageRow>();
		Dictionary<Guid, string> dictionary2 = source2.ToDictionary((WorkflowDataSet.WorkflowStageRow row) => row.STAGE_UID, (WorkflowDataSet.WorkflowStageRow row) => row.GetValue<string>("STAGE_DESCRIPTION") ?? string.Empty);
		List<WorkflowDataSet.WorkflowStatusRow> list5 = new List<WorkflowDataSet.WorkflowStatusRow>();
		List<WorkflowDataSet.WorkflowStatusRow> list6 = new List<WorkflowDataSet.WorkflowStatusRow>();
		List<WorkflowDataSet.WorkflowStatusRow> list7 = (from dr in _dsWorkflow.WorkflowStatus.Rows.OfType<WorkflowDataSet.WorkflowStatusRow>()
			orderby dr.STAGE_ORDER
			select dr).ToList();
		DateTime startTime = new DateTime(2011, 1, 1, 0, 0, 0);
		DateTime endTime = new DateTime(2011, 1, 1, 23, 0, 0);
		XElement xElement = new XElement("items");
		WorkflowDataSet.WorkflowStatusRow workflowStatusRow = (from dr in _dsWorkflow.WorkflowStatus.Rows.OfType<WorkflowDataSet.WorkflowStatusRow>()
			where dr.STAGE_UID == _stageUid
			select dr).First();
		Guid pHASE_UID = workflowStatusRow.PHASE_UID;
		string pHASE_NAME = workflowStatusRow.PHASE_NAME;
		DateTime minValue = DateTime.MinValue;
		DateTime minValue2 = DateTime.MinValue;
		bool flag = false;
		foreach (WorkflowDataSet.WorkflowStatusRow item in list7)
		{
			if (!list4.Contains(item.PHASE_UID) && !list3.Contains(item.PHASE_UID))
			{
				list5.Add(item);
				if (flag)
				{
					list4.Add(item.PHASE_UID);
				}
				else
				{
					list3.Add(item.PHASE_UID);
				}
			}
			if (!(item.PHASE_UID == pHASE_UID))
			{
				continue;
			}
			if (flag && !list2.Contains(item.STAGE_UID))
			{
				list6.Add(item);
				list2.Add(item.STAGE_UID);
			}
			else if (!flag && !list.Contains(item.STAGE_UID))
			{
				list6.Add(item);
				if (item.STAGE_UID == stageUid)
				{
					flag = true;
				}
				else
				{
					list.Add(item.STAGE_UID);
				}
			}
		}
		foreach (WorkflowDataSet.WorkflowStatusRow item2 in list5)
		{
			if (item2.PHASE_UID == pHASE_UID)
			{
				minValue = startTime;
				minValue2 = endTime;
				foreach (WorkflowDataSet.WorkflowStatusRow item3 in list6)
				{
					minValue2 = endTime;
					AddElement(xElement, item3.STAGE_UID, ref startTime, ref endTime, item3.STAGE_NAME, dictionary2[item3.STAGE_UID]);
				}
				AddElement(xElement, pHASE_UID, ref minValue, ref minValue2, pHASE_NAME, dictionary[pHASE_UID]);
			}
			else
			{
				AddElement(xElement, item2.PHASE_UID, ref startTime, ref endTime, item2.PHASE_NAME, dictionary[item2.PHASE_UID]);
			}
		}
		ElementXml = xElement.ToString();
		FormattingXml = BuildFormatXml(list3, list, stageUid, list2, empty, pHASE_UID, list4);
	}

	private XElement CreateFmtSet()
	{
		XElement xElement = new XElement("fmtSet");
		xElement.Add(CreateFmtElement("0", "0", "FFCBEC62", "FF05"));
		xElement.Add(CreateFmtElement("1", "1", "FFDDEAB8", "FF07"));
		xElement.Add(CreateFmtElement("3", "3", "FFC7C7C7", "FF04"));
		xElement.Add(CreateFmtElement("5", "15", "FFCBEC62", "0001"));
		xElement.Add(CreateFmtElement("6", "16", "FF2E9AFE", "FF05"));
		xElement.Add(CreateFmtElement("7", "0", "FFF7FE2E", "0500"));
		xElement.Add(CreateFmtElement("8", "0", "FFF7FE2E", "0703"));
		xElement.Add(CreateFmtElement("9", "16", "", "0703"));
		return xElement;
	}

	private XElement CreateFmtElement(string id, string type, string clr, string thm)
	{
		XElement xElement = new XElement("fmt");
		xElement.SetAttributeValue("id", id);
		xElement.SetAttributeValue("type", type);
		xElement.SetAttributeValue("clr", clr);
		xElement.SetAttributeValue("t1", id);
		xElement.SetAttributeValue("t2", id);
		xElement.SetAttributeValue("thm", thm);
		return xElement;
	}

	private XElement CreateTxtSet()
	{
		XElement xElement = new XElement("txtSet");
		xElement.Add(CreateStyleElement("0", "0", "0", "FF999999", "FF06"));
		xElement.Add(CreateStyleElement("1", "0", "1", "FF999999", "FF08"));
		xElement.Add(CreateStyleElement("3", "0", "3", "FF999999", "0001"));
		xElement.Add(CreateStyleElement("7", "0", "0", "FF999999", "FF06"));
		xElement.Add(CreateStyleElement("8", "0", "0", "FF999999", "FF06"));
		xElement.Add(CreateStyleElement("5", "0", "15", "FF999999", "0001"));
		xElement.Add(CreateStyleElement("6", "0", "16", "FF999999", "FF06"));
		xElement.Add(CreateStyleElement("9", "0", "16", "FF999999", "FF06"));
		return xElement;
	}

	private XElement CreateStyleElement(string id, string shared, string type, string clr, string thm)
	{
		XElement xElement = new XElement("style");
		xElement.SetAttributeValue("id", id);
		xElement.SetAttributeValue("shared", shared);
		xElement.SetAttributeValue("type", type);
		xElement.SetAttributeValue("clr", clr);
		xElement.SetAttributeValue("thm", thm);
		xElement.SetAttributeValue("bold", "0");
		xElement.SetAttributeValue("ital", "0");
		xElement.SetAttributeValue("und", "0");
		xElement.SetAttributeValue("strk", "0");
		return xElement;
	}

	private string BuildFormatXml(List<Guid> pastPhaseGuids, List<Guid> pastStageGuids, Guid currentStageGuid, List<Guid> futureStageGuids, Guid branchGuid, Guid currentPhaseGuid, List<Guid> futurePhaseGuids)
	{
		XElement xElement = new XElement("TLViewData");
		xElement.Add(CreateFmtSet());
		xElement.Add(CreateTxtSet());
		XElement xElement2 = new XElement("options");
		xElement2.SetAttributeValue("round", "1");
		xElement2.SetAttributeValue("zoom2Screen", "1");
		xElement2.SetAttributeValue("minMode", "0");
		xElement2.SetAttributeValue("timescaleT", "6");
		xElement2.SetAttributeValue("panZoomT", "9");
		xElement2.SetAttributeValue("todayT", "5");
		xElement2.SetAttributeValue("showOverlaps", "1");
		xElement2.SetAttributeValue("showPanZoom", "1");
		xElement2.SetAttributeValue("showTS", "0");
		xElement2.SetAttributeValue("showToday", "0");
		xElement2.SetAttributeValue("ProjSummFmt", "3");
		xElement2.SetAttributeValue("dateFormat", "255");
		xElement2.SetAttributeValue("numTextLines", "1");
		xElement2.SetAttributeValue("showDates", "0");
		xElement2.SetAttributeValue("showMarkers", "0");
		xElement.Add(xElement2);
		XElement xElement3 = new XElement("tskSet");
		XElement xElement4 = new XElement("t");
		xElement4.SetAttributeValue("id", "{00000000-0000-0000-0000-000000000000}");
		xElement4.SetAttributeValue("uid", "4294967295");
		xElement4.SetAttributeValue("onTL", "0");
		xElement4.SetAttributeValue("fmt", "0");
		xElement4.SetAttributeValue("ch", "4294967295");
		xElement3.Add(xElement4);
		foreach (Guid pastStageGuid in pastStageGuids)
		{
			XElement xElement5 = new XElement("t");
			xElement5.SetAttributeValue("id", pastStageGuid);
			xElement5.SetAttributeValue("onTL", "1");
			xElement3.Add(xElement5);
		}
		XElement xElement6 = new XElement("t");
		xElement6.SetAttributeValue("id", currentStageGuid);
		xElement6.SetAttributeValue("onTL", "1");
		xElement6.SetAttributeValue("fmt", "7");
		xElement3.Add(xElement6);
		foreach (Guid futureStageGuid in futureStageGuids)
		{
			XElement xElement7 = new XElement("t");
			xElement7.SetAttributeValue("id", futureStageGuid);
			xElement7.SetAttributeValue("onTL", "1");
			xElement7.SetAttributeValue("fmt", "8");
			xElement3.Add(xElement7);
		}
		foreach (Guid pastPhaseGuid in pastPhaseGuids)
		{
			if (pastPhaseGuid != currentPhaseGuid)
			{
				XElement xElement8 = new XElement("t");
				xElement8.SetAttributeValue("id", pastPhaseGuid);
				xElement8.SetAttributeValue("onTL", "1");
				xElement8.SetAttributeValue("fmt", "6");
				xElement3.Add(xElement8);
			}
		}
		foreach (Guid futurePhaseGuid in futurePhaseGuids)
		{
			if (futurePhaseGuid != currentPhaseGuid)
			{
				XElement xElement9 = new XElement("t");
				xElement9.SetAttributeValue("id", futurePhaseGuid);
				xElement9.SetAttributeValue("onTL", "1");
				xElement9.SetAttributeValue("fmt", "9");
				xElement3.Add(xElement9);
			}
		}
		xElement.Add(xElement3);
		XElement xElement10 = new XElement("branchSet");
		XElement xElement11 = new XElement("branch");
		xElement11.SetAttributeValue("id", "{00000000-0000-0000-0000-000000000000}");
		xElement11.SetAttributeValue("uid", "4294967295");
		xElement11.SetAttributeValue("onTL", "0");
		xElement11.SetAttributeValue("fmt", "5");
		xElement11.SetAttributeValue("ch", "4294967295");
		xElement10.Add(xElement11);
		if (branchGuid != Guid.Empty)
		{
			XElement xElement12 = new XElement("branch");
			xElement12.SetAttributeValue("id", branchGuid);
			xElement12.SetAttributeValue("onTL", "1");
			xElement12.SetAttributeValue("fmt", "5");
			xElement10.Add(xElement12);
		}
		xElement.Add(xElement10);
		XElement xElement13 = new XElement("fltSet");
		XElement xElement14 = new XElement("ft");
		xElement14.SetAttributeValue("id", "{00000000-0000-0000-0000-000000000000}");
		xElement14.SetAttributeValue("uid", "4294967295");
		xElement14.SetAttributeValue("onTL", "0");
		xElement14.SetAttributeValue("fmt", "1");
		xElement14.SetAttributeValue("x", "0");
		xElement14.SetAttributeValue("y", "4294967290");
		xElement14.SetAttributeValue("h", "30");
		xElement14.SetAttributeValue("top", "1");
		xElement13.Add(xElement14);
		if (currentPhaseGuid != Guid.Empty)
		{
			XElement xElement15 = new XElement("ft");
			xElement15.SetAttributeValue("id", currentPhaseGuid);
			xElement15.SetAttributeValue("onTL", "1");
			xElement13.Add(xElement15);
		}
		xElement.Add(xElement13);
		return xElement.ToString();
	}

	private void LoadCurrentWorkflowInstanceInfo()
	{
		GetCurrentWorkflowStatus();
		_wfInstanceUid = ((_dsWorkflow.WorkflowStatus.Count > 0) ? _dsWorkflow.WorkflowStatus[0].WORKFLOW_INSTANCE_UID : Guid.Empty);
		if (_wfInstanceUid != Guid.Empty)
		{
			GetCurrentWorkflowInformation(_wfInstanceUid, out _currentStatusInfo, out _lastSubmittedDate);
		}
	}

	private string GetCurrentWorkflowStatus()
	{
		WorkflowDataSet.WorkflowStatusRow workflowStatusRow = WorkflowStatus.FindCurrentStage(_dsWorkflow);
		if (workflowStatusRow != null)
		{
			_currentWorkflowStatusRow = workflowStatusRow;
			return workflowStatusRow.STAGE_NAME;
		}
		return string.Empty;
	}

	private void GetCurrentWorkflowInformation(Guid wfInstance, out string currentStatusInfo, out string lastSubmittedDate)
	{
		try
		{
			TextConverter textConverter = new TextConverter(PjContext);
			textConverter.Date.DefaultFormat = DateFormatType.ShortDateTime;
			currentStatusInfo = (_currentWorkflowStatusRow.IsSTAGE_INFONull() ? string.Empty : _currentWorkflowStatusRow.STAGE_INFO);
			DateTime utcDate = (from row in _dsWorkflow.WorkflowStatus.OfType<WorkflowDataSet.WorkflowStatusRow>()
				where !row.IsSUBMITTED_DATENull()
				select row.SUBMITTED_DATE into x
				orderby x descending
				select x).FirstOrDefault();
			lastSubmittedDate = textConverter.Date.ToString(PJUtility.ConvertUtcToLocal(utcDate, _timeZoneOffset));
		}
		catch (ArgumentNullException)
		{
			PJUtility.SendTraceTag(963010919u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Cannot read current workflow information for projectUid: {0}, instanceUid: {0}", _projUid.ToString(), wfInstance.ToString());
			currentStatusInfo = PJUtility.GetLocalizedString("WORKFLOW_STATUS_PAGE_WORKFLOW_DATA_UNAVAILBLE");
			lastSubmittedDate = PJUtility.GetLocalizedString("WORKFLOW_STATUS_PAGE_WORKFLOW_DATA_UNAVAILBLE");
		}
	}

	private void BuildTitleAndDescriptionSection()
	{
		Panel panel = new Panel();
		panel.Style.Add(HtmlTextWriterStyle.PaddingTop, "10px");
		Table child = BuildCurrentWorkflowInformationSection();
		panel.Controls.Add(child);
		_phTitle.Controls.Add(panel);
	}

	private Table BuildCurrentWorkflowInformationSection()
	{
		Table table = new Table();
		table.Style.Add(HtmlTextWriterStyle.PaddingBottom, "10px");
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		Label label = new Label();
		label.Text = _stageName;
		label.CssClass = "ms-WPTitle";
		tableCell.Controls.Add(label);
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		AddDescriptionLabels(_stageDesc, table);
		tableRow = new TableRow();
		tableCell = new TableCell();
		Label label2 = new Label();
		label2.CssClass = "ms-WPTitle";
		label2.Text = PJUtility.GetLocalizedString("WEBPART_WORKFLOW_STATUS_CURRENT_WORKFLOW_STATUS_MESSAGE");
		tableCell.Controls.Add(label2);
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		Label label3 = new Label();
		label3.Text = _currentStatusInfo;
		label3.Style.Add(HtmlTextWriterStyle.PaddingLeft, "2px");
		tableCell.Controls.Add(label3);
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		return table;
	}

	private void AddDescriptionLabels(string description, Table workflowHtmlTable)
	{
		if (string.IsNullOrEmpty(description))
		{
			return;
		}
		string[] array = description.Split('\r');
		if (array == null)
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			string s = array[i];
			bool flag = i == array.Length - 1;
			TableRow tableRow = new TableRow();
			TableCell tableCell = new TableCell();
			Label label = new Label();
			label.Text = HttpUtility.HtmlEncode(s);
			label.Style.Add(HtmlTextWriterStyle.PaddingLeft, "2px");
			tableCell.Controls.Add(label);
			if (flag)
			{
				tableCell.Style.Add(HtmlTextWriterStyle.PaddingBottom, "10px");
			}
			tableRow.Cells.Add(tableCell);
			workflowHtmlTable.Rows.Add(tableRow);
		}
	}

	private void BuildStageSection()
	{
		Panel panel = new Panel();
		panel.Style.Add(HtmlTextWriterStyle.PaddingTop, "10px");
		panel.Style.Add(HtmlTextWriterStyle.PaddingLeft, "1px");
		panel.Style.Add(HtmlTextWriterStyle.PaddingBottom, "10px");
		Table table = new Table();
		AddTableRowForLocalizedString(table, "WEBPART_WORKFLOW_STATUS_AVAILABLE_PAGES_TITLE", "ms-WPTitle", null);
		AddTableRowForLocalizedString(table, "WEBPART_WORKFLOW_STATUS_AVAILABLE_PAGES_DESC", null, "2px");
		panel.Controls.Add(table);
		_phCurrentStage.Controls.Add(panel);
		if (!_projUid.Equals(Guid.Empty))
		{
			((WebControl)(object)_stageGrid).Height = Unit.Pixel(CalculateStageGridHeight());
			panel = new Panel();
			panel.Controls.Add((Control)(object)_stageGrid);
			_phCurrentStage.Controls.Add(panel);
			BuildPDPRequireAttention();
		}
	}

	private void AddTableRowForLocalizedString(Table htmlTable, string localizedStringId, string className, string leftPadding)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		Label label = new Label();
		label.Text = PJUtility.GetLocalizedString(localizedStringId);
		if (!string.IsNullOrEmpty(className))
		{
			label.CssClass = className;
		}
		if (!string.IsNullOrEmpty(leftPadding))
		{
			label.Style.Add(HtmlTextWriterStyle.PaddingLeft, leftPadding);
		}
		tableCell.Controls.Add(label);
		tableRow.Cells.Add(tableCell);
		htmlTable.Rows.Add(tableRow);
	}

	private void BuildPDPRequireAttention()
	{
		Table table = new Table();
		TableRow tableRow = new TableRow();
		tableRow.Height = Unit.Pixel(20);
		TableCell tableCell = new TableCell();
		Label label = new Label();
		label.Text = PJUtility.GetLocalizedString("WEBPART_WORKFLOW_STATUS_PDP_REQUIRE_ATTENTION");
		label.Style.Add(HtmlTextWriterStyle.PaddingLeft, "2px");
		tableCell.Controls.Add(label);
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		_phCurrentStage.Controls.Add(table);
	}

	private void BuildAllStagesSection()
	{
		Panel panel = new Panel();
		panel.Style.Add(HtmlTextWriterStyle.MarginTop, "10px");
		BuildHintExpandCollapseRow(panel);
		_phAllStages.Controls.Add(panel);
		_pnlAllStagesSection = new Panel();
		BuildLegend(_pnlAllStagesSection);
		((WebControl)(object)_workflowStatusGrid).Height = Unit.Pixel(CalculateWorkflowStatusGridHeight());
		_pnlAllStagesSection.Controls.Add((Control)(object)_workflowStatusGrid);
		BuildAdditionalInformationRow(_pnlAllStagesSection);
		_pnlAllStagesSection.Style.Add(HtmlTextWriterStyle.Display, CollapseByDefault ? "none" : "block");
		_phAllStages.Controls.Add(_pnlAllStagesSection);
	}

	private void BuildHintExpandCollapseRow(Panel pnl)
	{
		Table table = new Table();
		table.CellPadding = 0;
		table.CellSpacing = 0;
		table.Width = Unit.Percentage(100.0);
		TableRow tableRow = new TableRow();
		tableRow.VerticalAlign = VerticalAlign.Middle;
		TableCell tableCell;
		if (AllowExpandCollapse)
		{
			tableCell = new TableCell();
			tableCell.VerticalAlign = VerticalAlign.Middle;
			Image image = new Image();
			image.ImageUrl = PJUtility.PWAImagePath(CollapseByDefault ? "whiteplus.gif" : "whiteminus.gif");
			image.Attributes.Add("onclick", "ToggleAllStagesSection();");
			_expandCollapse = image;
			tableCell.Controls.Add(image);
			tableRow.Controls.Add(tableCell);
		}
		tableCell = new TableCell();
		tableCell.Width = Unit.Percentage(100.0);
		tableCell.Style.Add(HtmlTextWriterStyle.WhiteSpace, "nowrap");
		tableCell.Style.Add(HtmlTextWriterStyle.FontWeight, "bold");
		if (AllowExpandCollapse)
		{
			tableCell.Attributes.Add("onclick", "ToggleAllStagesSection();");
			tableCell.Attributes.Add("tabindex", "0");
			tableCell.Attributes.Add("onkeypress", "if (event.keyCode==13 || event.keyCode == 32) ToggleAllStagesSection();return false;");
		}
		Label label = new Label();
		label.Text = PJUtility.GetLocalizedString("WEBPART_WORKFLOW_STATUS_ALL_STAGES_SECTION_HINT");
		label.CssClass = "ms-WPTitle";
		tableCell.Controls.Add(label);
		tableRow.Controls.Add(tableCell);
		table.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableRow.Height = Unit.Pixel(10);
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		pnl.Controls.Add(table);
	}

	private void BuildLegend(Panel pnl)
	{
		Table table = new Table();
		table.CellPadding = 1;
		TableRow tableRow = new TableRow();
		tableRow.Height = Unit.Pixel(10);
		TableCell tableCell = new TableCell();
		Label label = new Label();
		label.Text = PJUtility.GetLocalizedString("WEBPART_WORKFLOW_STATUS_ALL_STAGES_SECTION_LEGEND");
		label.Style.Add(HtmlTextWriterStyle.PaddingLeft, "2px");
		tableCell.Controls.Add(label);
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableRow.Height = Unit.Pixel(10);
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		pnl.Controls.Add(table);
	}

	private void BuildAdditionalInformationRow(Panel pnl)
	{
		Table table = new Table();
		TableRow tableRow = new TableRow();
		tableRow.Height = Unit.Pixel(10);
		TableCell tableCell = new TableCell();
		tableCell.HorizontalAlign = HorizontalAlign.Left;
		tableCell.Style.Add(HtmlTextWriterStyle.WhiteSpace, "nowrap");
		if (_lastSubmittedDate.Length > 0)
		{
			Literal literal = new Literal();
			literal.Text = string.Format(PJUtility.GetLocalizedString("WEBPART_WORKFLOW_STATUS_LAST_SUBMITTED_DATE"), _lastSubmittedDate);
			tableCell.Controls.Add(literal);
		}
		tableRow.Cells.Add(tableCell);
		if (CurrentPDPFeature.HasManageWSSGlobalPermission)
		{
			tableCell = new TableCell();
			tableCell.Style.Add(HtmlTextWriterStyle.Width, "100%");
			tableCell.HorizontalAlign = HorizontalAlign.Right;
			bool flag = Microsoft.Office.Project.Server.BusinessLayer.Workflow.IsWorkflow4Instance(_dsWorkflow.WorkflowInstance[0]);
			Literal literal2 = new Literal();
			literal2.Text = string.Format(CultureInfo.InvariantCulture, flag ? "<a href=\"{0}/{3}/wrkstat.aspx?WorkflowInstanceName={1:B}\" target=\"_blank\">{2}</a>" : "<a href=\"{0}/{3}/wrkstat.aspx?WorkflowInstanceID={1:B}\" target=\"_blank\">{2}</a>", PjContext.PWAWebSitePath, _wfInstanceUid, PJUtility.GetLocalizedString("WORKFLOW_STATUS_PAGE_INSTANCE_URL"), PsSharePointUtils.GetWssLayoutsFolder(PjContext.Site));
			tableCell.Controls.Add(literal2);
			tableRow.Cells.Add(tableCell);
		}
		table.Rows.Add(tableRow);
		pnl.Controls.Add(table);
	}

	private void DrawErrorPane(PlaceHolder phError, string errorText)
	{
		Panel panel = new Panel();
		panel.Style.Add(HtmlTextWriterStyle.Padding, "10px");
		Label label = new Label();
		label.CssClass = "ms-error";
		label.Text = errorText;
		panel.Controls.Add(label);
		phError.Controls.Add(panel);
	}

	internal void ApplyWSDisplaySettings()
	{
		_phTitle.Visible = DisplayTitleAndDescription;
		_phCurrentStage.Visible = DisplayStage;
		_phAllStages.Visible = DisplayAllStages;
		_timelineSection.Visible = DisplayTimeline;
	}

	public void PostRender(HtmlTextWriter writer)
	{
		if (!((Control)(object)this).Page.IsPostBack && _projUid != Guid.Empty)
		{
			if (DisplayStage)
			{
				GridSerializer workflowStageGridSerializer = GetWorkflowStageGridSerializer();
				string gridJson = Serializer.Shared.SerializeToJson((object)workflowStageGridSerializer);
				_stageGrid.PostRenderInitialData(writer, gridJson);
			}
			if (DisplayAllStages)
			{
				GridSerializer workflowStatusGridSerializer = GetWorkflowStatusGridSerializer(_dsWorkflow);
				string gridJson2 = Serializer.Shared.SerializeToJson((object)workflowStatusGridSerializer);
				_workflowStatusGrid.PostRenderInitialData(writer, gridJson2);
			}
		}
	}

	private int CalculateWorkflowStatusGridHeight()
	{
		if (_dsWorkflow == null || _dsWorkflow.WorkflowStatus == null)
		{
			return 100;
		}
		int count = _dsWorkflow.WorkflowStatus.Count;
		int num = _dsWorkflow.WorkflowStatus.OfType<WorkflowDataSet.WorkflowStatusRow>().Distinct((WorkflowDataSet.WorkflowStatusRow dr) => dr.PHASE_UID).Count();
		int num2 = count + num;
		return 50 + 25 * num2;
	}

	private void PrepareDataSet()
	{
		_dsWorkflow.WorkflowStatus.Columns.Add("UID", typeof(Guid));
		_dsWorkflow.WorkflowStatus.Columns.Add("PhaseSort", typeof(int));
		_dsWorkflow.WorkflowStatus.Columns.Add("Image", typeof(int));
		_dsWorkflow.WorkflowStatus.Columns["STAGE_STATUS"].AllowDBNull = true;
		Dictionary<string, int> dictionary = (from dr in _dsWorkflow.WorkflowStatus.Rows.OfType<WorkflowDataSet.WorkflowStatusRow>()
			orderby dr.STAGE_ORDER
			select dr.PHASE_NAME).Distinct().Select((string phase_name, int idx) => new { phase_name, idx }).ToDictionary(th => th.phase_name, th => th.idx);
		foreach (WorkflowDataSet.WorkflowStatusRow item in _dsWorkflow.WorkflowStatus)
		{
			item["UID"] = PSUtility.NewSequentialUid();
			if (!item.IsSTAGE_INFONull())
			{
				item.STAGE_INFO = StripCRLF(SPHttpUtility.ConvertSimpleHtmlToText(item.STAGE_INFO, item.STAGE_INFO.Length));
			}
			Microsoft.Office.Project.Server.Library.Workflow.StageStatus stageStatus = (Microsoft.Office.Project.Server.Library.Workflow.StageStatus)item["STAGE_STATUS"];
			if (Microsoft.Office.Project.Server.Library.Workflow.IsInStage(stageStatus))
			{
				item["Image"] = 2;
			}
			else
			{
				switch (stageStatus)
				{
				case Microsoft.Office.Project.Server.Library.Workflow.StageStatus.Completed:
				case Microsoft.Office.Project.Server.Library.Workflow.StageStatus.WorkflowCompleted:
					item["Image"] = 1;
					break;
				case Microsoft.Office.Project.Server.Library.Workflow.StageStatus.CompletedWithErrors:
					item["Image"] = 3;
					break;
				default:
					item["Image"] = 0;
					break;
				}
			}
			item["PhaseSort"] = dictionary[item.PHASE_NAME];
			if (!item.IsCREATED_DATENull())
			{
				item.CREATED_DATE = PJUtility.ConvertUtcToLocal(item.CREATED_DATE, _timeZoneOffset);
			}
			if (!item.IsSTAGE_ENTRY_DATENull())
			{
				item.STAGE_ENTRY_DATE = PJUtility.ConvertUtcToLocal(item.STAGE_ENTRY_DATE, _timeZoneOffset);
			}
			if (!item.IsSTAGE_COMPLETION_DATENull())
			{
				item.STAGE_COMPLETION_DATE = PJUtility.ConvertUtcToLocal(item.STAGE_COMPLETION_DATE, _timeZoneOffset);
			}
			if (!item.IsWORKFLOW_MOD_DATENull())
			{
				item.WORKFLOW_MOD_DATE = PJUtility.ConvertUtcToLocal(item.WORKFLOW_MOD_DATE, _timeZoneOffset);
			}
			item.AcceptChanges();
		}
	}

	private IList<GridField> GetStatusGridFields(DataTable table)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected O, but got Unknown
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Expected O, but got Unknown
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected O, but got Unknown
		ValueLocalizer val = null;
		ValueLocalizer val2 = null;
		List<GridField> list = new List<GridField>();
		TextConverter tc = new TextConverter(PjContext);
		tc.Date.DefaultFormat = DateFormatType.ShortDateTime;
		foreach (KeyValuePair<string, string> statusGridFieldDatum in StatusGridFieldData)
		{
			ValueLocalizer val3 = null;
			DataColumn dc = table.Columns[statusGridFieldDatum.Key];
			GridField val4 = new GridField();
			val4.FieldKey = statusGridFieldDatum.Key;
			val4.SerializeDataValue = statusGridFieldDatum.Value == null;
			if (statusGridFieldDatum.Value != null)
			{
				val4.PropertyTypeId = ConvTypeMap[dc.DataType].ToString();
				if (string.Equals(statusGridFieldDatum.Key, "Image", StringComparison.Ordinal))
				{
					val4.PropertyTypeId = "RowImageLookup";
					val4.SerializeLocalizedValue = true;
					if (val == null)
					{
						val = (ValueLocalizer)delegate(DataRow row, object toConvert)
						{
							string result = string.Empty;
							foreach (LookupTypeItem item in RowImageLookup)
							{
								if (item.Value.Equals(toConvert))
								{
									result = ((object)item).ToString();
									break;
								}
							}
							return result;
						};
					}
					val4.Localizer = val;
				}
				else
				{
					val4.SerializeLocalizedValue = true;
					ValueLocalizer localizer;
					if (!(statusGridFieldDatum.Key == "STAGE_STATUS"))
					{
						if (val3 == null)
						{
							val3 = (ValueLocalizer)((DataRow row, object toConvert) => tc.ToString(ConvTypeMap[dc.DataType], toConvert));
						}
						localizer = val3;
					}
					else
					{
						if (val2 == null)
						{
							val2 = (ValueLocalizer)((DataRow row, object toConvert) => (toConvert != null && Enum.IsDefined(typeof(Microsoft.Office.Project.Server.Library.Workflow.StageStatus), toConvert)) ? tc.ToString(ConversionType.WorflowStageStatus, toConvert) : string.Empty);
						}
						localizer = val2;
					}
					val4.Localizer = localizer;
				}
			}
			val4.EditMode = (EditMode)0;
			list.Add(val4);
		}
		return list;
	}

	private IList<GridColumn> GetStatusGridColumns()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		List<GridColumn> list = new List<GridColumn>();
		foreach (KeyValuePair<string, string> statusGridFieldDatum in StatusGridFieldData)
		{
			if (!string.Equals(statusGridFieldDatum.Key, "PHASE_NAME", StringComparison.Ordinal) && !string.Equals(statusGridFieldDatum.Key, "PhaseSort", StringComparison.Ordinal) && statusGridFieldDatum.Value != null)
			{
				GridColumn val = new GridColumn();
				val.FieldKey = statusGridFieldDatum.Key;
				if (string.Equals(statusGridFieldDatum.Key, "Image", StringComparison.Ordinal))
				{
					((BaseGridColumn)val).Width = 20;
					((BaseGridColumn)val).Name = string.Empty;
					val.IsResizable = false;
				}
				else if (string.Equals(statusGridFieldDatum.Key, "STAGE_NAME", StringComparison.Ordinal))
				{
					((BaseGridColumn)val).Width = 225;
					((BaseGridColumn)val).Name = PJUtility.GetLocalizedString(statusGridFieldDatum.Value);
				}
				else if (string.Equals(statusGridFieldDatum.Key, "STAGE_STATUS", StringComparison.Ordinal))
				{
					((BaseGridColumn)val).Width = 210;
					((BaseGridColumn)val).Name = PJUtility.GetLocalizedString(statusGridFieldDatum.Value);
				}
				else if (string.Equals(statusGridFieldDatum.Key, "STAGE_ENTRY_DATE", StringComparison.Ordinal))
				{
					((BaseGridColumn)val).Width = 135;
					((BaseGridColumn)val).Name = PJUtility.GetLocalizedString(statusGridFieldDatum.Value);
				}
				else if (string.Equals(statusGridFieldDatum.Key, "STAGE_COMPLETION_DATE", StringComparison.Ordinal))
				{
					((BaseGridColumn)val).Width = 135;
					((BaseGridColumn)val).Name = PJUtility.GetLocalizedString(statusGridFieldDatum.Value);
				}
				else
				{
					((BaseGridColumn)val).Width = 450;
					((BaseGridColumn)val).Name = PJUtility.GetLocalizedString(statusGridFieldDatum.Value);
				}
				list.Add(val);
			}
		}
		return list;
	}

	private GridSerializer GetWorkflowStatusGridSerializer(WorkflowDataSet dsWorkflow)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected O, but got Unknown
		//IL_00f8: Expected O, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected O, but got Unknown
		DataTable workflowStatus = dsWorkflow.WorkflowStatus;
		workflowStatus.Columns["WORKFLOW_INSTANCE_UID"].DefaultValue = Guid.Empty;
		workflowStatus.Columns["PROJ_UID"].DefaultValue = Guid.Empty;
		workflowStatus.Columns["STAGE_UID"].DefaultValue = Guid.Empty;
		GridSerializer val = new GridSerializer((SerializeMode)0, (DataTable)dsWorkflow.WorkflowStatus, "UID", new FieldOrderCollection((IEnumerable<string>)new string[1] { "STAGE_ORDER" }), (IEnumerable<GridField>)GetStatusGridFields(dsWorkflow.WorkflowStatus), (IEnumerable<GridColumn>)GetStatusGridColumns());
		GroupingUtilities.RegisterGroupingGridRowStyles(PjContext.PSI.PWAWebService.AdminGetGroupSettingsForGridTyped(), Microsoft.Office.Project.Server.Library.Admin.GenericGroupSchemeUid, val);
		val.EnableGrouping(new FieldOrderCollection((IEnumerable<string>)new string[1] { "PhaseSort" }), GroupingUtilities.GetGroupingGridRowStyleIds(Microsoft.Office.Project.Server.Library.Admin.GenericGroupSchemeUid), (IEnumerable<object>)null, new PopulateGroupingRows(PopulateGroupingRows), "STAGE_NAME", false);
		LookupTypeInfo val2 = new LookupTypeInfo("RowImageLookup", (IEnumerable<LookupTypeItem>)RowImageLookup);
		val2.ShowText = false;
		val2.ShowImage = true;
		val.RegisterPropLookupType(val2);
		return val;
	}

	private void PopulateGroupingRows(IEnumerable<GroupingNode> nodes)
	{
		foreach (GroupingNode node in nodes)
		{
			((HierarchyNode)node).Row["STAGE_NAME"] = string.Format(CultureInfo.CurrentUICulture, PJUtility.GetLocalizedString("WEBPART_WORKFLOW_STATUS_PHASE"), new object[1] { ((HierarchyNode)node).Children[0].Row["PHASE_NAME"] });
			((HierarchyNode)node).Row["Image"] = 4;
		}
	}

	private void InitStageGrid()
	{
		SPList pDPListObject = PJUtility.GetPDPListObject(PjContext);
		if (_pdpStageDataSet == null || _pdpStageDataSet.PDPInformation.Count <= 0 || pDPListObject == null)
		{
			return;
		}
		try
		{
			DataSet dataSet = PjContext.PSI.PWAWebService.ProjectValidateRequiredProjectSummaryData(_projUid, 255);
			HashSet<Guid> requiredCustomFieldsUids = GetRequiredCustomFieldsUids(pDPListObject);
			bool bStrategicImpactRequired = false;
			if (!_pdpStageDataSet.StageInformation[0].IsSTRATEGIC_IMPACT_BEHAVIORNull())
			{
				bStrategicImpactRequired = _pdpStageDataSet.StageInformation[0].STRATEGIC_IMPACT_BEHAVIOR == 2;
			}
			if (dataSet != null && dataSet.Tables["CustomFields"] != null)
			{
				foreach (DataRow row in dataSet.Tables["CustomFields"].Rows)
				{
					Guid columnAsGuid = PSDataTable.GetColumnAsGuid(row, "MD_PROP_UID");
					if (!_setPartFields.Contains(columnAsGuid))
					{
						_setPartFields.Add(columnAsGuid);
					}
				}
			}
			PDPTitleRetriever instance = PDPTitleRetriever.GetInstance(pDPListObject);
			foreach (PDPFeatureInformationDataSet.PDPInformationRow item2 in _pdpStageDataSet.PDPInformation)
			{
				Guid pDP_UID = item2.PDP_UID;
				if (pDPListObject.TryGetItemByUniqueId(pDP_UID, out var item))
				{
					item2.BeginEdit();
					item2.PDP_URL = PJUtility.BuildSiteRelativeUrl(HttpUtility.UrlPathEncode(item.Url), ((Control)(object)this).Page.Request.QueryString, PjContext.Web).ToString();
					item2.STATUS = CheckPDPStatus(item, dataSet, requiredCustomFieldsUids, bStrategicImpactRequired);
					item2.DESCRIPTION = DescriptionForPDP(item2, item);
					item2.PAGE_NAME = instance.GetDisplayName(pDP_UID);
				}
				_pdpStageDataSet.AcceptChanges();
			}
		}
		catch (SoapException e)
		{
			PSErrorInfo[] allErrors = new PSClientError(e).GetAllErrors();
			PSErrorInfo[] array = allErrors;
			foreach (PSErrorInfo pSErrorInfo in array)
			{
				if (pSErrorInfo.ErrId == PSErrorID.GeneralSecurityAccessDenied)
				{
					ULS.SendTraceTag(19408281u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.High, "WorkflowStatusPart: User does not have permission to validate project summary data. This WebPart may not load properly. {0}", pSErrorInfo.ErrName);
				}
				else
				{
					ULS.SendTraceTag(19408282u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Unexpected, "WorkflowStatusPart: Unexpected error while validating project summary data. This WebPart may not load properly {0}", pSErrorInfo.ErrName);
				}
			}
		}
	}

	private static string DescriptionForPDP(PDPFeatureInformationDataSet.PDPInformationRow pdpRow, SPListItem item)
	{
		string text = string.Empty;
		if (!pdpRow.IsDESCRIPTIONNull())
		{
			text = pdpRow.DESCRIPTION;
		}
		if (string.IsNullOrEmpty(text))
		{
			try
			{
				object obj = ((SPItem)item)["Description"];
				if (obj != null)
				{
					text = System.Convert.ToString(obj, CultureInfo.InvariantCulture);
				}
			}
			catch (ArgumentException)
			{
			}
		}
		return StripCRLF(text);
	}

	private HashSet<Guid> GetRequiredCustomFieldsUids(SPList pdpList)
	{
		HashSet<Guid> hashSet = new HashSet<Guid>();
		Guid[] array = AllVisibleCustomFields(pdpList);
		if (array != null && array.Length != 0)
		{
			CustomFieldDataSet customFieldDataSet = PjContext.PSI.CustomFieldsWebService.ReadCustomFieldsByMdPropUids(array, autoCheckOut: false);
			foreach (CustomFieldDataSet.CustomFieldsRow row in customFieldDataSet.CustomFields.Rows)
			{
				if (!row.IsMD_PROP_IS_REQUIREDNull() && row.MD_PROP_IS_REQUIRED)
				{
					hashSet.Add(row.MD_PROP_UID);
				}
			}
		}
		foreach (PDPFeatureInformationDataSet.StageRequiredCustomFieldsRow stageRequiredCustomField in _pdpStageDataSet.StageRequiredCustomFields)
		{
			AddGuidIfNotPresent(hashSet, stageRequiredCustomField.MD_PROP_UID);
		}
		AddGuidIfNotPresent(hashSet, new Guid("{8452F6A8-BC6C-4367-8836-A6AE55BBDDA4}"));
		return hashSet;
	}

	private Guid[] AllVisibleCustomFields(SPList pdpList)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("AllVisibleCustomFields", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			ViewFieldList viewFieldList = PjContext.PSI.PWAWebService.ViewGetAllPortfolioFieldsAndTypesTyped2();
			List<ProjectFieldPartBase> allVisibleProjectFieldParts = GetAllVisibleProjectFieldParts(_pdpStageDataSet, pdpList);
			List<Guid> list = new List<Guid>();
			foreach (ProjectFieldPartBase item in allVisibleProjectFieldParts)
			{
				Guid[] fieldList = item.FieldList;
				foreach (Guid guid in fieldList)
				{
					ViewField viewField = viewFieldList[guid];
					if (viewField != null && viewField.FieldType == ViewConstants.FieldType.EnterpriseCustomField)
					{
						list.Add(guid);
					}
				}
			}
			return list.OfType<Guid>().Distinct().ToArray();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static List<ProjectFieldPartBase> GetAllVisibleProjectFieldParts(PDPFeatureInformationDataSet pdpStageDataSet, SPList pdpList)
	{
		List<ProjectFieldPartBase> list = new List<ProjectFieldPartBase>();
		if (pdpStageDataSet == null)
		{
			return list;
		}
		foreach (PDPFeatureInformationDataSet.PDPInformationRow item2 in pdpStageDataSet.PDPInformation)
		{
			if (!pdpList.TryGetItemByUniqueId(item2.PDP_UID, out var item))
			{
				continue;
			}
			ISharePointListItem instance = SharePointListItem.GetInstance(item);
			foreach (ProjectFieldPartBase openWebPart in WSSWebPartUtility.GetOpenWebParts<ProjectFieldPartBase>(instance))
			{
				list.Add(openWebPart);
			}
		}
		return list;
	}

	private static void AddGuidIfNotPresent(HashSet<Guid> requiredCustomFields, Guid customFieldUid)
	{
		if (!requiredCustomFields.Contains(customFieldUid))
		{
			requiredCustomFields.Add(customFieldUid);
		}
	}

	private string CheckPDPStatus(SPListItem item, DataSet dsFieldsValidation, HashSet<Guid> setRequiredFieldsForStage, bool bStrategicImpactRequired)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = true;
		PDPWebPartValidator instance = PDPWebPartValidator.GetInstance(item);
		ISharePointListItem instance2 = SharePointListItem.GetInstance(item);
		foreach (StrategicImpactPart openWebPart in WSSWebPartUtility.GetOpenWebParts<StrategicImpactPart>(instance2))
		{
			_ = openWebPart;
			flag = true;
			if (dsFieldsValidation != null && dsFieldsValidation.Tables["Drivers"] != null && dsFieldsValidation.Tables["Drivers"].Rows.Count > 0)
			{
				return PJUtility.GetLocalizedString("WEBPART_WORKFLOW_STATUS_PAGE_INCOMPLETE");
			}
		}
		foreach (ProjectFieldPartBase openWebPart2 in WSSWebPartUtility.GetOpenWebParts<ProjectFieldPartBase>(instance2))
		{
			flag2 = true;
			if (openWebPart2.FieldList == null)
			{
				continue;
			}
			Guid[] fieldList = openWebPart2.FieldList;
			foreach (Guid item2 in fieldList)
			{
				if (_setPartFields.Contains(item2))
				{
					return PJUtility.GetLocalizedString("WEBPART_WORKFLOW_STATUS_PAGE_INCOMPLETE");
				}
				if (flag3 && setRequiredFieldsForStage.Contains(item2))
				{
					flag3 = false;
				}
			}
		}
		if (!flag && !flag2 && instance == null)
		{
			return PJUtility.GetLocalizedString("WEBPART_WORKFLOW_STATUS_PAGE_NO_REQUIREMENT");
		}
		if (flag && !bStrategicImpactRequired && (dsFieldsValidation == null || dsFieldsValidation.Tables["Drivers"] == null || dsFieldsValidation.Tables["Drivers"].Rows.Count == 0))
		{
			return PJUtility.GetLocalizedString("WEBPART_WORKFLOW_STATUS_PAGE_NO_REQUIREMENT");
		}
		if (flag2 && flag3)
		{
			return PJUtility.GetLocalizedString("WEBPART_WORKFLOW_STATUS_PAGE_NO_REQUIREMENT");
		}
		if (instance != null && instance.PageHasValidationErrors)
		{
			return PJUtility.GetLocalizedString("WEBPART_WORKFLOW_STATUS_PAGE_INCOMPLETE");
		}
		return PJUtility.GetLocalizedString("WEBPART_WORKFLOW_STATUS_PAGE_COMPLETE");
	}

	private int CalculateStageGridHeight()
	{
		if (_pdpStageDataSet == null)
		{
			return 100;
		}
		return 50 + 25 * _pdpStageDataSet.PDPInformation.Count;
	}

	private GridSerializer GetWorkflowStageGridSerializer()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		InitStageGrid();
		_pdpStageDataSet.PDPInformation.Columns.Add("_GRIDROWSTYLEID", typeof(string));
		GridSerializer val = new GridSerializer((SerializeMode)0, (DataTable)_pdpStageDataSet.PDPInformation, "PDP_UID", new FieldOrderCollection((IEnumerable<string>)new string[1] { "PAGE_ORDER" }), (IEnumerable<GridField>)GetStageGridFields(_pdpStageDataSet.PDPInformation), (IEnumerable<GridColumn>)GetStageGridColumns());
		val.EnableGridRowStyles((PostFilterUpdate)delegate(GridSerializer GDS, DataTable table)
		{
			foreach (DataRow row in table.Rows)
			{
				row[GDS.GridRowStyleIdColumnName] = "DefaultStyle";
			}
		});
		return val;
	}

	private IList<GridField> GetStageGridFields(DataTable table)
	{
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Expected O, but got Unknown
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected O, but got Unknown
		List<GridField> list = new List<GridField>();
		TextConverter tc = new TextConverter(PjContext);
		tc.Date.DefaultFormat = DateFormatType.ShortDateTime;
		foreach (KeyValuePair<string, string> stageGridFieldDatum in StageGridFieldData)
		{
			ValueLocalizer val = null;
			if (!table.HasColumn(stageGridFieldDatum.Key))
			{
				throw new ArgumentException($"Argument 'table' is missing expected column '{stageGridFieldDatum.Key}'");
			}
			DataColumn dc = table.Columns[stageGridFieldDatum.Key];
			if (!ConvTypeMap.ContainsKey(dc.DataType))
			{
				throw new ArgumentException($"Argument 'table' has column '{stageGridFieldDatum.Key}' with unexpected data type '{dc.DataType}'");
			}
			GridField val2 = new GridField();
			val2.FieldKey = stageGridFieldDatum.Key;
			val2.SerializeDataValue = true;
			if (stageGridFieldDatum.Value != null)
			{
				val2.PropertyTypeId = ConvTypeMap[dc.DataType].ToString();
				val2.SerializeLocalizedValue = true;
				if (string.Equals(stageGridFieldDatum.Key, "REQUIRES_ATTENTION", StringComparison.Ordinal))
				{
					val2.Localizer = (ValueLocalizer)((DataRow row, object toConvert) => ((int)toConvert != 1) ? string.Empty : "*");
				}
				else
				{
					if (val == null)
					{
						val = (ValueLocalizer)((DataRow row, object toConvert) => tc.ToString(ConvTypeMap[dc.DataType], toConvert));
					}
					val2.Localizer = val;
				}
			}
			val2.EditMode = (EditMode)0;
			list.Add(val2);
		}
		return list;
	}

	private IList<GridColumn> GetStageGridColumns()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		List<GridColumn> list = new List<GridColumn>();
		foreach (KeyValuePair<string, string> stageGridFieldDatum in StageGridFieldData)
		{
			if (stageGridFieldDatum.Value != null)
			{
				GridColumn val = new GridColumn();
				val.FieldKey = stageGridFieldDatum.Key;
				if (string.Equals(stageGridFieldDatum.Key, "REQUIRES_ATTENTION", StringComparison.Ordinal))
				{
					((BaseGridColumn)val).Width = 20;
					val.IsResizable = false;
				}
				else if (string.Equals(stageGridFieldDatum.Key, "PAGE_NAME", StringComparison.Ordinal))
				{
					((BaseGridColumn)val).Width = 225;
				}
				else if (string.Equals(stageGridFieldDatum.Key, "STATUS", StringComparison.Ordinal))
				{
					((BaseGridColumn)val).Width = 210;
				}
				else
				{
					((BaseGridColumn)val).Width = 720;
				}
				((BaseGridColumn)val).Name = stageGridFieldDatum.Value;
				list.Add(val);
			}
		}
		return list;
	}

	private static string StripCRLF(string s)
	{
		return s.Replace("\r", "").Replace('\n', '\t');
	}

	EditorPartCollection IWebEditable.CreateEditorParts()
	{
		List<EditorPart> list = new List<EditorPart>();
		if (PjContext != null)
		{
			list.Add(new WorkflowStatusEditor(PjContext, PWAPartTemplates["WorkflowStatusPartEditor"].Template));
		}
		return new EditorPartCollection(list);
	}
}
