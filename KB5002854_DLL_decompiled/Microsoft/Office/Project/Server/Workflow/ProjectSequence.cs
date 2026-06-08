using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Web.Services.Protocols;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using System.Workflow.ComponentModel.Design;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.Office.Project.Server.Workflow;

[ActivityValidator(typeof(ProjectSequenceValidator))]
[Designer(typeof(SequentialActivityDesigner), typeof(IDesigner))]
[DesignerCategory("code")]
[SRDescription("ACTIVITY_DESC_PROJECT_SEQUENCE")]
[ToolboxBitmap(typeof(ProjectSequence), "Resources.ProjectSequence.bmp")]
[ToolboxItem(typeof(ActivityToolboxItem))]
public class ProjectSequence : CompositeActivity, IActivityEventListener<ActivityExecutionStatusChangedEventArgs>
{
	public static DependencyProperty WorkflowContextProperty = DependencyProperty.Register("WorkflowContext", typeof(ProjectWorkflowContext), typeof(ProjectSequence));

	public static DependencyProperty InitiationDataProperty = DependencyProperty.Register("InitiationData", typeof(string), typeof(ProjectSequence));

	private static DependencyProperty SubscriptionUidProperty = DependencyProperty.Register("SubscriptionUid", typeof(Guid), typeof(ProjectSequence));

	private static DependencyProperty CurrentChildProperty = DependencyProperty.Register("CurrentChild", typeof(int), typeof(ProjectSequence));

	private Guid currentlyExecutingGuid;

	private bool cancelStarted;

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRCategory("CATEGORY_PROPERTIES")]
	[SRDescription("PROPERTY_WORKFLOW_CONTEXT")]
	public ProjectWorkflowContext WorkflowContext => (ProjectWorkflowContext)GetValue(WorkflowContextProperty);

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRCategory("CATEGORY_PROPERTIES")]
	[SRDescription("PROPERTY_INITIATION_DATA")]
	public string InitiationData
	{
		get
		{
			return (string)GetValue(InitiationDataProperty);
		}
		set
		{
			SetValue(InitiationDataProperty, value);
		}
	}

	internal Guid SubscriptionUid
	{
		get
		{
			return (Guid)GetValue(SubscriptionUidProperty);
		}
		set
		{
			SetValue(SubscriptionUidProperty, value);
		}
	}

	internal int CurrentChild
	{
		get
		{
			return (int)GetValue(CurrentChildProperty);
		}
		set
		{
			SetValue(CurrentChildProperty, value);
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext context)
	{
		CreateProjectWorkflowContext(context);
		SetInitialStages(context);
		RunNextChild(context, EventArgs.Empty);
		return ActivityExecutionStatus.Executing;
	}

	private void CreateProjectWorkflowContext(ActivityExecutionContext context)
	{
		try
		{
			ProjectWorkflowContext value = ProjectWorkflowContext.ParseXml(InitiationData);
			SetValue(WorkflowContextProperty, value);
		}
		catch (ArgumentNullException)
		{
			ULS.SendTraceTag(1819948337u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Error initializing workflow, InitiationData is null or empty. InstanceId = {0}", base.WorkflowInstanceId);
			WorkflowHelper.LogToHistoryList(context, base.WorkflowInstanceId, (SPWorkflowHistoryEventType)10, WorkflowHelper.GetString(CultureInfo.CurrentCulture, "SET_INITIAL_STAGES_INITIATIONDATA_NULL_ERROR"));
			throw;
		}
	}

	private void RunNextChild(object sender, EventArgs eventArgs)
	{
		ActivityExecutionContext activityExecutionContext = sender as ActivityExecutionContext;
		while (CurrentChild < base.Activities.Count)
		{
			System.Workflow.ComponentModel.Activity activity = base.Activities[CurrentChild++];
			if (activity.Enabled)
			{
				ActivityExecutionContext activityExecutionContext2 = activityExecutionContext.ExecutionContextManager.CreateExecutionContext(activity);
				activityExecutionContext2.Activity.RegisterForStatusChange(System.Workflow.ComponentModel.Activity.ClosedEvent, this);
				currentlyExecutingGuid = activityExecutionContext2.ContextGuid;
				ULS.SendTraceTag(1819948338u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Preparing to run child workflow activity: ActivityName = {0}, InstanceId = {1}, ProjectUid = {2}", activityExecutionContext2.Activity.Name, base.WorkflowInstanceId, WorkflowContext.ProjectUid);
				activityExecutionContext2.ExecuteActivity(activityExecutionContext2.Activity);
				return;
			}
		}
		IPSWorkflowService service = WorkflowHelper.GetService<IPSWorkflowService>(activityExecutionContext);
		service.CleanupAfterWF(WorkflowContext, error: false);
		WorkflowHelper.CloseActivity(activityExecutionContext);
	}

	protected override ActivityExecutionStatus Cancel(ActivityExecutionContext executionContext)
	{
		cancelStarted = true;
		if (CancelChild(currentlyExecutingGuid, executionContext))
		{
			return ActivityExecutionStatus.Canceling;
		}
		return base.Cancel(executionContext);
	}

	private bool CancelChild(Guid executionGuid, ActivityExecutionContext maincontext)
	{
		ActivityExecutionContextManager executionContextManager = maincontext.ExecutionContextManager;
		ActivityExecutionContext executionContext = GetExecutionContext(executionContextManager, executionGuid);
		if (executionContext != null)
		{
			switch (executionContext.Activity.ExecutionStatus)
			{
			case ActivityExecutionStatus.Executing:
				ULS.SendTraceTag(1819948339u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Preparing to cancel a workflow activity: ActivityName = {0}, InstanceId = {1}, ProjectUid = {2} ", executionContext.Activity.Name, base.WorkflowInstanceId, WorkflowContext.ProjectUid);
				executionContext.CancelActivity(executionContext.Activity);
				return true;
			case ActivityExecutionStatus.Canceling:
				return true;
			case ActivityExecutionStatus.Faulting:
				return true;
			}
		}
		return false;
	}

	private static ActivityExecutionContext GetExecutionContext(ActivityExecutionContextManager contextManager, Guid contextIdGuid)
	{
		foreach (ActivityExecutionContext executionContext in contextManager.ExecutionContexts)
		{
			if (executionContext.ContextGuid == contextIdGuid)
			{
				return executionContext;
			}
		}
		return null;
	}

	protected override ActivityExecutionStatus HandleFault(ActivityExecutionContext executionContext, Exception exception)
	{
		SoapException ex = exception as SoapException;
		if (WorkflowContext != null)
		{
			GeneralExceptionHandler.SendExceptionTag(1819948340u, ULSCat.msoulscat_PS_PWAWorkflow, exception, "Exception encountered when running workflow. InstanceId = {0}, ProjectUid = {1}", base.WorkflowInstanceId, WorkflowContext.ProjectUid);
			WorkflowHelper.LogToHistoryList(executionContext, base.WorkflowInstanceId, (SPWorkflowHistoryEventType)10, exception.Message);
			if (ex != null)
			{
				if (WorkflowHelper.ContainsError(ex, PSErrorID.GeneralSecurityAccessDenied))
				{
					ULS.SendTraceTag(897216564u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Workflow Proxy User account does not have permission to complete the requested PSI call: ProjectUid = {0}, ProxyUserAccount = {1}", WorkflowContext.ProjectUid, PIIUtility.FormatForPIIScrub(WorkflowContext.ProxyUserAccount));
					WorkflowHelper.LogToHistoryList(executionContext, base.WorkflowInstanceId, (SPWorkflowHistoryEventType)10, WorkflowHelper.GetString(WorkflowContext.LanguageCulture, "STATUS_FAILED_PERMISSION", WorkflowContext.ProjectUid, WorkflowContext.ProxyUserAccount));
				}
				else
				{
					try
					{
						IPSWorkflowService service = WorkflowHelper.GetService<IPSWorkflowService>(executionContext);
						service.CleanupAfterWF(WorkflowContext, error: true);
					}
					catch (Exception)
					{
					}
				}
			}
		}
		else
		{
			GeneralExceptionHandler.SendExceptionTag(1819948341u, ULSCat.msoulscat_PS_PWAWorkflow, exception, "Exception encountered when running workflow. InstanceId = {0}", base.WorkflowInstanceId);
			WorkflowHelper.LogToHistoryList(executionContext, base.WorkflowInstanceId, (SPWorkflowHistoryEventType)10, exception.Message);
		}
		return base.HandleFault(executionContext, exception);
	}

	void IActivityEventListener<ActivityExecutionStatusChangedEventArgs>.OnEvent(object sender, ActivityExecutionStatusChangedEventArgs e)
	{
		ActivityExecutionContext activityExecutionContext = (ActivityExecutionContext)sender;
		ActivityExecutionContextManager executionContextManager = activityExecutionContext.ExecutionContextManager;
		ActivityExecutionContext executionContext = executionContextManager.GetExecutionContext(e.Activity);
		ULS.SendTraceTag(1819948342u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Finished running child workflow activity: ActivityName = {0}, InstanceId = {1}, ProjectUid = {2}", e.Activity.Name, base.WorkflowInstanceId, WorkflowContext.ProjectUid);
		executionContextManager.CompleteExecutionContext(executionContext);
		if (!cancelStarted)
		{
			Invoke(RunNextChild, EventArgs.Empty);
		}
	}

	private void SetInitialStages(ActivityExecutionContext context)
	{
		System.Workflow.ComponentModel.Activity activity = base.Parent;
		while (activity.Parent != null)
		{
			activity = activity.Parent;
		}
		WorkflowDataSet ds = new WorkflowDataSet();
		CompositeActivity root = activity as CompositeActivity;
		int count = 0;
		FillDataSet(root, ref ds, ref count);
		if (WorkflowContext.SkipToStage)
		{
			IEnumerable<bool> source = from WorkflowDataSet.WorkflowStatusRow statusRow in ds.WorkflowStatus
				where statusRow.STAGE_UID == WorkflowContext.StageUid
				select true;
			if (source.Count() == 0)
			{
				WorkflowContext.StageUid = Guid.Empty;
				WorkflowContext.SkipToStage = false;
			}
		}
		IPSWorkflowService service = WorkflowHelper.GetService<IPSWorkflowService>(context);
		try
		{
			service.SetInitialStages(WorkflowContext, ds);
		}
		catch (SoapException e)
		{
			if (WorkflowHelper.ContainsError(e, PSErrorID.GeneralItemDoesNotExist))
			{
				WorkflowHelper.LogToHistoryList(context, base.WorkflowInstanceId, (SPWorkflowHistoryEventType)10, WorkflowHelper.GetString(WorkflowContext.LanguageCulture, "STATUS_INITIALIZE_FAILED_INVALID_STAGES", base.Name));
			}
			else
			{
				WorkflowHelper.LogToHistoryList(context, base.WorkflowInstanceId, (SPWorkflowHistoryEventType)10, WorkflowHelper.GetString(WorkflowContext.LanguageCulture, "STATUS_FAILED_EXCEPTION", base.Name, WorkflowHelper.GetErrorString(e)));
			}
			throw;
		}
		WorkflowHelper.LogToHistoryList(context, base.WorkflowInstanceId, (SPWorkflowHistoryEventType)1, WorkflowHelper.GetString(WorkflowContext.LanguageCulture, "STATUS_COMPLETED_SUCCESSFULLY", base.Name));
	}

	private void FillDataSet(CompositeActivity root, ref WorkflowDataSet ds, ref int count)
	{
		if (ds.WorkflowInstance.Count == 0)
		{
			WorkflowDataSet.WorkflowInstanceRow workflowInstanceRow = ds.WorkflowInstance.NewWorkflowInstanceRow();
			workflowInstanceRow.PROJ_UID = WorkflowContext.ProjectUid;
			workflowInstanceRow.WORKFLOW_INSTANCE_UID = base.WorkflowInstanceId;
			workflowInstanceRow.ENTERPRISE_PROJECT_TYPE_UID = WorkflowContext.EnterpriseProjectTypeUid;
			workflowInstanceRow.ENTERPRISE_PROJECT_TYPE_NAME = WorkflowContext.EnterpriseProjectTypeName;
			ds.WorkflowInstance.AddWorkflowInstanceRow(workflowInstanceRow);
		}
		foreach (System.Workflow.ComponentModel.Activity activity in root.Activities)
		{
			if (activity is SetProjectStage { Enabled: not false } setProjectStage)
			{
				WorkflowDataSet.WorkflowStatusRow workflowStatusRow = ds.WorkflowStatus.NewWorkflowStatusRow();
				if (ds.WorkflowStatus.FindByWORKFLOW_INSTANCE_UIDPROJ_UIDSTAGE_UID(base.WorkflowInstanceId, WorkflowContext.ProjectUid, setProjectStage.StageUid) != null)
				{
					ULS.SendTraceTag(846558842u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Monitorable, "You are trying to add stage {0} more than once to the same workflow, InstanceId = {1}, ProjectUid = {2}", setProjectStage.StageUid, base.WorkflowInstanceId, WorkflowContext.ProjectUid);
					throw new ArgumentException(WorkflowHelper.GetString(WorkflowContext.LanguageCulture, "SET_INITIAL_STAGES_STAGE_EXISTS_ERROR"));
				}
				workflowStatusRow.WORKFLOW_INSTANCE_UID = base.WorkflowInstanceId;
				workflowStatusRow.PROJ_UID = WorkflowContext.ProjectUid;
				workflowStatusRow.STAGE_UID = setProjectStage.StageUid;
				workflowStatusRow.STAGE_STATUS = 0;
				workflowStatusRow.STAGE_ORDER = setProjectStage.StageOrder;
				ds.WorkflowStatus.AddWorkflowStatusRow(workflowStatusRow);
			}
			else if (activity is CompositeActivity root2)
			{
				FillDataSet(root2, ref ds, ref count);
			}
		}
	}
}
