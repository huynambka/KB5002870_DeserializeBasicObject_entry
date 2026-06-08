using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Web.Services.Protocols;
using System.Workflow.Activities;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using System.Workflow.ComponentModel.Design;
using System.Workflow.Runtime;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.Office.Project.Server.Workflow;

[ActivityValidator(typeof(SetProjectStageValidator))]
[Designer(typeof(ActivityDesigner), typeof(IDesigner))]
[DesignerCategory("code")]
[PersistOnClose]
[SRDescription("ACTIVITY_DESC_SET_PROJECT_STAGE")]
[ToolboxBitmap(typeof(SetProjectStage), "Resources.SetProjectStage.bmp")]
[ToolboxItem(typeof(ActivityToolboxItem))]
public sealed class SetProjectStage : System.Workflow.ComponentModel.Activity, IActivityEventListener<QueueEventArgs>
{
	public static DependencyProperty WorkflowContextProperty = DependencyProperty.Register("WorkflowContext", typeof(ProjectWorkflowContext), typeof(SetProjectStage));

	public static DependencyProperty StageUidProperty = DependencyProperty.Register("StageUid", typeof(Guid), typeof(SetProjectStage));

	public static DependencyProperty StageOrderProperty = DependencyProperty.Register("StageOrder", typeof(ushort), typeof(SetProjectStage));

	public static DependencyProperty AlwaysWaitProperty = DependencyProperty.Register("AlwaysWait", typeof(bool), typeof(SetProjectStage));

	private static DependencyProperty SubscriptionUidProperty = DependencyProperty.Register("SubscriptionUid", typeof(Guid), typeof(SetProjectStage));

	private static DependencyProperty TimerUidProperty = DependencyProperty.Register("TimerUid", typeof(Guid), typeof(SetProjectStage));

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRCategory("CATEGORY_PROPERTIES")]
	[SRDescription("PROPERTY_WORKFLOW_CONTEXT")]
	public ProjectWorkflowContext WorkflowContext
	{
		get
		{
			return (ProjectWorkflowContext)GetValue(WorkflowContextProperty);
		}
		set
		{
			SetValue(WorkflowContextProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRCategory("CATEGORY_PROPERTIES")]
	[SRDescription("PROPERTY_STAGE_UID")]
	public Guid StageUid
	{
		get
		{
			return (Guid)GetValue(StageUidProperty);
		}
		set
		{
			SetValue(StageUidProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRCategory("CATEGORY_PROPERTIES")]
	[SRDescription("PROPERTY_STAGE_ORDER")]
	public ushort StageOrder
	{
		get
		{
			return (ushort)GetValue(StageOrderProperty);
		}
		set
		{
			SetValue(StageOrderProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRCategory("CATEGORY_PROPERTIES")]
	[SRDescription("PROPERTY_ALWAYS_WAIT")]
	public bool AlwaysWait
	{
		get
		{
			return (bool)GetValue(AlwaysWaitProperty);
		}
		set
		{
			SetValue(AlwaysWaitProperty, value);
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

	internal Guid TimerUid
	{
		get
		{
			return (Guid)GetValue(TimerUidProperty);
		}
		set
		{
			SetValue(TimerUidProperty, value);
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext context)
	{
		IPSWorkflowService service = WorkflowHelper.GetService<IPSWorkflowService>(context);
		service.SetProjectStage(WorkflowContext, StageUid, leavingStage: false);
		WorkflowQueue queue = null;
		SubscriptionUid = WorkflowHelper.CreateExternalEventSubscription(context, base.WorkflowInstanceId, typeof(IPSWorkflowServiceEvents), "OnProjectSubmit", new string[1] { "CorrelationId" }, new object[1] { base.WorkflowInstanceId }, out queue);
		WorkflowHelper.RegisterForEvent(context, WorkflowContext, base.WorkflowInstanceId, "OnProjectSubmit", base.WorkflowInstanceId, SubscriptionUid);
		queue.RegisterForQueueItemAvailable(this);
		if (CheckRequiredFields(context))
		{
			return ActivityExecutionStatus.Closed;
		}
		AlwaysWait = false;
		return ActivityExecutionStatus.Executing;
	}

	private void StopWaiting(ActivityExecutionContext context)
	{
		if (SubscriptionUid != Guid.Empty)
		{
			WorkflowHelper.UnregisterForEvent(context, WorkflowContext, SubscriptionUid);
			List<CorrelationProperty> list = new List<CorrelationProperty>();
			list.Add(new CorrelationProperty("CorrelationId", base.WorkflowInstanceId));
			EventQueueName queueId = new EventQueueName(typeof(IPSWorkflowServiceEvents), "OnProjectSubmit", list);
			bool deleteQueue = WorkflowHelper.GetEventSubscriptionCount(context, WorkflowContext, base.WorkflowInstanceId, "OnProjectSubmit", base.WorkflowInstanceId) == 0;
			WorkflowHelper.DeleteExternalEventSubscription(context, this, queueId, SubscriptionUid, deleteQueue);
			SubscriptionUid = Guid.Empty;
		}
		if (TimerUid != Guid.Empty)
		{
			WorkflowHelper.DeleteTimeoutEventSubscription(context, this, TimerUid);
			TimerUid = Guid.Empty;
		}
	}

	private bool CheckRequiredFields(ActivityExecutionContext context)
	{
		try
		{
			IPSWorkflowService service = WorkflowHelper.GetService<IPSWorkflowService>(context);
			bool flag = WorkflowContext.SkipToStage && WorkflowContext.StageUid != StageUid;
			if (service.CheckRequiredFields(WorkflowContext, StageUid, AlwaysWait) && (flag || !AlwaysWait))
			{
				StopWaiting(context);
				service.SetProjectStage(WorkflowContext, StageUid, leavingStage: true);
				WorkflowHelper.LogToHistoryList(context, base.WorkflowInstanceId, (SPWorkflowHistoryEventType)11, WorkflowHelper.GetString(WorkflowContext.LanguageCulture, "STATUS_COMPLETED_SUCCESSFULLY", base.Name));
				return true;
			}
			WorkflowHelper.LogToHistoryList(context, base.WorkflowInstanceId, (SPWorkflowHistoryEventType)11, WorkflowHelper.GetString(WorkflowContext.LanguageCulture, "STATUS_CUSTOM_FIELD_VALUE_NOT_FILLED", base.Name));
			return false;
		}
		catch (SoapException e)
		{
			if (WorkflowHelper.ContainsError(e, PSErrorID.ProjectHasWriteLock))
			{
				TimerUid = WorkflowHelper.CreateTimeoutEventSubscription(context, this, base.WorkflowInstanceId, DateTime.UtcNow.AddSeconds(30.0));
				return false;
			}
			StopWaiting(context);
			WorkflowHelper.LogToHistoryList(context, base.WorkflowInstanceId, (SPWorkflowHistoryEventType)10, WorkflowHelper.GetString(WorkflowContext.LanguageCulture, "STATUS_FAILED_EXCEPTION", base.Name, WorkflowHelper.GetErrorString(e)));
			throw;
		}
	}

	private void OnProjectSubmit(object sender, EventArgs eventArgs)
	{
		ActivityExecutionContext context = sender as ActivityExecutionContext;
		if (TimerUid != Guid.Empty)
		{
			WorkflowHelper.DeleteTimeoutEventSubscription(context, this, TimerUid);
			TimerUid = Guid.Empty;
		}
		if (CheckRequiredFields(context))
		{
			WorkflowHelper.CloseActivity(context);
		}
	}

	void IActivityEventListener<QueueEventArgs>.OnEvent(object sender, QueueEventArgs qea)
	{
		ActivityExecutionContext activityExecutionContext = (ActivityExecutionContext)sender;
		WorkflowQueuingService service = activityExecutionContext.GetService<WorkflowQueuingService>();
		EventQueueName eventQueueName = qea.QueueName as EventQueueName;
		if (eventQueueName == null)
		{
			Invoke(OnProjectSubmit, EventArgs.Empty);
		}
		else if (eventQueueName.MethodName.Equals("OnProjectSubmit"))
		{
			WorkflowQueue workflowQueue = service.GetWorkflowQueue(eventQueueName);
			if (workflowQueue.Count != 0)
			{
				workflowQueue.Dequeue();
			}
			Invoke(OnProjectSubmit, EventArgs.Empty);
		}
	}

	protected override ActivityExecutionStatus Cancel(ActivityExecutionContext context)
	{
		StopWaiting(context);
		return base.Cancel(context);
	}
}
