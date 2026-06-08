using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Workflow.Activities;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using System.Workflow.ComponentModel.Design;
using System.Workflow.Runtime;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Workflow;

[ActivityValidator(typeof(OnProjectCheckInValidator))]
[Designer(typeof(ActivityDesigner), typeof(IDesigner))]
[DesignerCategory("code")]
[PersistOnClose]
[SRDescription("ACTIVITY_DESC_ON_PROJECT_CHECKIN")]
[ToolboxBitmap(typeof(OnProjectCheckIn), "Resources.OnProjectCheckIn.bmp")]
[ToolboxItem(typeof(ActivityToolboxItem))]
public sealed class OnProjectCheckIn : System.Workflow.ComponentModel.Activity, IActivityEventListener<QueueEventArgs>, IEventActivity
{
	private IComparable queueName;

	public static DependencyProperty WorkflowContextProperty = DependencyProperty.Register("WorkflowContext", typeof(ProjectWorkflowContext), typeof(OnProjectCheckIn));

	private static DependencyProperty SubscriptionUidProperty = DependencyProperty.Register("SubscriptionUid", typeof(Guid), typeof(OnProjectCheckIn));

	IComparable IEventActivity.QueueName => queueName;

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

	void IEventActivity.Subscribe(ActivityExecutionContext context, IActivityEventListener<QueueEventArgs> eventHandler)
	{
		if (context == null)
		{
			throw new ArgumentException("context");
		}
		if (eventHandler == null)
		{
			throw new ArgumentException("eventHandler");
		}
		WorkflowQueue queue = null;
		SubscriptionUid = WorkflowHelper.CreateExternalEventSubscription(context, base.WorkflowInstanceId, typeof(IPSWorkflowServiceEvents), "OnProjectCheckIn", new string[1] { "CorrelationId" }, new object[1] { WorkflowContext.ProjectUid }, out queue);
		WorkflowHelper.RegisterForEvent(context, WorkflowContext, base.WorkflowInstanceId, "OnProjectCheckIn", WorkflowContext.ProjectUid, SubscriptionUid);
		queue.RegisterForQueueItemAvailable(eventHandler, base.QualifiedName);
		queueName = queue.QueueName;
	}

	void IEventActivity.Unsubscribe(ActivityExecutionContext context, IActivityEventListener<QueueEventArgs> eventHandler)
	{
		if (context == null)
		{
			throw new ArgumentException("context");
		}
		if (eventHandler == null)
		{
			throw new ArgumentException("eventHandler");
		}
		WorkflowHelper.UnregisterForEvent(context, WorkflowContext, SubscriptionUid);
		List<CorrelationProperty> list = new List<CorrelationProperty>();
		list.Add(new CorrelationProperty("CorrelationId", WorkflowContext.ProjectUid));
		EventQueueName queueId = new EventQueueName(typeof(IPSWorkflowServiceEvents), "OnProjectCheckIn", list);
		bool deleteQueue = WorkflowHelper.GetEventSubscriptionCount(context, WorkflowContext, base.WorkflowInstanceId, "OnProjectCheckIn", WorkflowContext.ProjectUid) == 0;
		WorkflowHelper.DeleteExternalEventSubscription(context, this, queueId, SubscriptionUid, deleteQueue);
	}

	void IActivityEventListener<QueueEventArgs>.OnEvent(object sender, QueueEventArgs qea)
	{
		ActivityExecutionContext activityExecutionContext = (ActivityExecutionContext)sender;
		EventQueueName eventQueueName = qea.QueueName as EventQueueName;
		WorkflowQueuingService service = activityExecutionContext.GetService<WorkflowQueuingService>();
		WorkflowQueue workflowQueue = service.GetWorkflowQueue(eventQueueName);
		if (eventQueueName.MethodName.Equals("OnProjectCheckIn"))
		{
			if (workflowQueue.Count > 0)
			{
				workflowQueue.Dequeue();
			}
			((IEventActivity)this).Unsubscribe(activityExecutionContext, (IActivityEventListener<QueueEventArgs>)this);
			WorkflowHelper.CloseActivity(activityExecutionContext);
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext executionContext)
	{
		if (SubscriptionUid != Guid.Empty)
		{
			return ActivityExecutionStatus.Closed;
		}
		((IEventActivity)this).Subscribe(executionContext, (IActivityEventListener<QueueEventArgs>)this);
		return ActivityExecutionStatus.Executing;
	}

	protected override ActivityExecutionStatus Cancel(ActivityExecutionContext executionContext)
	{
		if (SubscriptionUid != Guid.Empty)
		{
			((IEventActivity)this).Unsubscribe(executionContext, (IActivityEventListener<QueueEventArgs>)this);
		}
		return base.Cancel(executionContext);
	}
}
