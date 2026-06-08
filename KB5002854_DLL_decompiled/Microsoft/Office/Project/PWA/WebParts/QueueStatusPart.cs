using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class QueueStatusPart : PWAPart, IPostBackEventHandler
{
	private enum ViewFilter
	{
		InProgressAndFailedJobsInThePastWeek,
		AllInProgressandFailedJobs,
		SuccessfulJobsInThePastWeek,
		AllSuccessfulJobs,
		AllJobsInThePastWeek,
		AllJobs
	}

	private class QueueStatusPartPropertyGroup : IPropertyGroup
	{
		[PWAProperty(PersistenceType.IfChanged)]
		public string ViewSelection { get; set; }

		public QueueStatusPartPropertyGroup()
		{
			ViewSelection = ViewFilter.InProgressAndFailedJobsInThePastWeek.ToString();
		}
	}

	private PropertyManager propertyManager;

	private QueueStatusPartPropertyGroup properties;

	private XmlGrid JobsGrid;

	protected override Guid? HomePageUID => PageGuid.MyJobs;

	protected override RibbonTab SPRibbonInitialTab => RibbonTab.Ribbon_ContextualTabs_MyQueuedJobs_Home;

	protected override RibbonTab[] SPRibbonVisibleTabs => new RibbonTab[1] { RibbonTab.Ribbon_ContextualTabs_MyQueuedJobs_Home };

	protected override RibbonContextualGroup[] SPRibbonContextualGroups => new RibbonContextualGroup[1]
	{
		new RibbonContextualGroup(RibbonContextualGroupId.Ribbon_ContextualTabs_MyQueuedJobs, RibbonContextualGroupCommand.MyQueuedJobsGroup)
		{
			NormalizeGroup = WebpartIsOnItsHome()
		}
	};

	protected override string SPRibbonScript => PJUtility.FormatString("\r\n   ExecuteOrDelayUntilScriptLoaded(function() {{\r\n   var queuedJobsComponent = new ProjectServer.Ribbon.QueuedJobsComponent({0}, '{1}', unescape('{2}'));\r\n   ProjectServer.Ribbon.ProjectServerPageManager.get_instance().addPageComponent(queuedJobsComponent);\r\n   {3}\r\n   }}, '{4}');\r\n   ", Serializer.Shared.SerializeToJson((object)propertyManager), (SPRibbon.GetCurrent(((Control)(object)this).Page) != null) ? SPRibbon.GetWebPartPageComponentId((WebPart)(object)this) : string.Empty, PJUtility.PJEscape(PsiUrl), SPRibbonContextualGroups[0].NormalizeGroup ? "" : $"ProjectServer.Ribbon.ProjectServerPageManager.get_instance().addContextualGroup('{SPRibbonContextualGroups[0].GetId()}');", PJUtility.PWALibraryPath("ps.teammembers.js"));

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PWA_OnInit(EventArgs e)
	{
		base.PWA_OnInit(e);
		PjContext.RibbonScriptManager.ClientIDs.Add(((Control)(object)this).ClientID);
		InitPropertyManager();
		JobsGrid = TemplateContainer.FindControl("Grid") as XmlGrid;
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWAResxFile(new string[1] { "RibbonPage" }), false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, PJUtility.PWALibraryPath("ps.teammembers.js"), false);
	}

	private void InitPropertyManager()
	{
		string text = PjContext.UserGuid.ToString() + "_QueueStatusPart";
		DataSet dataSet = PjContext.PSI.PWAWebService.AdminGetUserWebpartProperties(text);
		properties = new QueueStatusPartPropertyGroup();
		propertyManager = new PropertyManager();
		string value = ((Control)(object)this).Page.Request.QueryString["ViewSelectionId"];
		if (Enum.TryParse<ViewFilter>(value, out var result))
		{
			DataRow dataRow = (from r in dataSet.Tables[0].Rows.OfType<DataRow>()
				where string.Equals((r["NAME"] == null) ? null : r["NAME"].ToString(), "ViewSelection", StringComparison.OrdinalIgnoreCase)
				select r).FirstOrDefault();
			if (dataRow != null)
			{
				dataRow["STRING_VALUE"] = string.Format(CultureInfo.InvariantCulture, "\"{0}\"", new object[1] { result.ToString() });
				dataSet.AcceptChanges();
			}
		}
		propertyManager.Init(null, properties, dataSet, text);
	}

	protected override void PWA_OnLoad(EventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		List<IRibbonCommand> list = new List<IRibbonCommand>();
		list.Add((IRibbonCommand)new SPRibbonPostBackCommand("QueueRefresh", (IPostBackEventHandler)this));
		SPRibbonScriptManager val = new SPRibbonScriptManager();
		val.RegisterHandleCommandFunction((Control)(object)this, "handleCommand", (IEnumerable<IRibbonCommand>)list);
		LogUserEngagement("QueueStatus");
		base.PWA_OnLoad(e);
	}

	void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PWA_OnDataBinding(EventArgs e)
	{
		QueueStatusDataSet ds = CreateDataSet(JobsGrid);
		QueueUI.InitGrid(JobsGrid, ds, isWebPart: true, ((Control)(object)this).Page.IsPostBack, string.Empty);
	}

	protected override void PWA_Render(HtmlTextWriter writer)
	{
		base.PWA_Render(writer);
		SPPageContentManager.RegisterStartupScript((Control)(object)this, ((object)this).GetType(), ((Control)(object)this).ClientID + "_ready", PJUtility.FormatString("EnsureScriptFunc('{0}', 'ProjectServer.Ribbon', function(){{ NotifyEventAndExecuteWaitingJobs('{1}'); }});", PJUtility.PWALibraryPath("ps.teammembers.js"), ((Control)(object)this).ClientID));
	}

	private QueueStatusDataSet CreateDataSet(XmlGrid JobsGrid)
	{
		DateTime dateTime = new DateTime(1753, 1, 1);
		DateTime dateTime2 = PJUtility.GetCurrentLocalDateTime() - new TimeSpan(7, 0, 0, 0);
		QueueConstants.JobState[] array = new QueueConstants.JobState[1] { QueueConstants.JobState.Success };
		QueueConstants.JobState[] jobCompletionState = null;
		DateTime fromDate = dateTime2;
		if (properties.ViewSelection == ViewFilter.InProgressAndFailedJobsInThePastWeek.ToString())
		{
			jobCompletionState = QueueUI.GetNonSuccessfulJobStates();
		}
		else if (properties.ViewSelection == ViewFilter.AllInProgressandFailedJobs.ToString())
		{
			jobCompletionState = QueueUI.GetNonSuccessfulJobStates();
			fromDate = dateTime;
		}
		else if (properties.ViewSelection == ViewFilter.SuccessfulJobsInThePastWeek.ToString())
		{
			jobCompletionState = array;
		}
		else if (properties.ViewSelection == ViewFilter.AllSuccessfulJobs.ToString())
		{
			jobCompletionState = array;
			fromDate = dateTime;
		}
		else if (properties.ViewSelection == ViewFilter.AllJobs.ToString())
		{
			fromDate = dateTime;
		}
		QueueConstants.SortColumn sortColumn = QueueConstants.SortColumn.Undefined;
		QueueConstants.SortOrder sortOrder = QueueConstants.SortOrder.Undefined;
		if (((Control)(object)this).Page.IsPostBack)
		{
			QueueUI.GetSortParams(JobsGrid, out sortColumn, out sortOrder);
		}
		return PjContext.PSI.PWAWebService.QueueSystemReadMyJobStatusUI(null, jobCompletionState, fromDate, DateTime.MaxValue, 500, includeWaitTime: false, "", "", sortColumn, sortOrder);
	}
}
