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

[ActivityValidator(typeof(ReadProjectPropertyValidator))]
[Designer(typeof(ActivityDesigner), typeof(IDesigner))]
[DesignerCategory("code")]
[PersistOnClose]
[SRDescription("ACTIVITY_DESC_READ_PROJECT_PROPERTY")]
[ToolboxBitmap(typeof(ReadProjectProperty), "Resources.ReadProjectProperty.bmp")]
[ToolboxItem(typeof(ActivityToolboxItem))]
public sealed class ReadProjectProperty : System.Workflow.ComponentModel.Activity, IActivityEventListener<QueueEventArgs>
{
	public static DependencyProperty WorkflowContextProperty = DependencyProperty.Register("WorkflowContext", typeof(ProjectWorkflowContext), typeof(ReadProjectProperty));

	public static DependencyProperty PropertyNameProperty = DependencyProperty.Register("PropertyName", typeof(string), typeof(ReadProjectProperty));

	public static DependencyProperty MdPropUidProperty = DependencyProperty.Register("MdPropUid", typeof(Guid), typeof(ReadProjectProperty));

	public static DependencyProperty PropertyValuesProperty = DependencyProperty.Register("PropertyValues", typeof(string[]), typeof(ReadProjectProperty));

	private static DependencyProperty SubscriptionUidProperty = DependencyProperty.Register("SubscriptionUid", typeof(Guid), typeof(ReadProjectProperty));

	private static DependencyProperty TimerUidProperty = DependencyProperty.Register("TimerUid", typeof(Guid), typeof(ReadProjectProperty));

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
	[SRDescription("PROPERTY_READ_PROPERTY_NAME")]
	[TypeConverter(typeof(ReadProjectPropertyDropDown))]
	public string PropertyName
	{
		get
		{
			return (string)GetValue(PropertyNameProperty);
		}
		set
		{
			SetValue(PropertyNameProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRCategory("CATEGORY_PROPERTIES")]
	[SRDescription("PROPERTY_READ_MDPROPUID")]
	public Guid MdPropUid
	{
		get
		{
			return (Guid)GetValue(MdPropUidProperty);
		}
		set
		{
			SetValue(MdPropUidProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRCategory("CATEGORY_OUTPUT_VALUES")]
	[SRDescription("PROPERTY_READ_PROPERTY_VALUES")]
	public string[] PropertyValues
	{
		get
		{
			return (string[])GetValue(PropertyValuesProperty);
		}
		set
		{
			SetValue(PropertyValuesProperty, value);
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
		WorkflowQueue queue = null;
		SubscriptionUid = WorkflowHelper.CreateExternalEventSubscription(context, base.WorkflowInstanceId, typeof(IPSWorkflowServiceEvents), "OnProjectSubmit", new string[1] { "CorrelationId" }, new object[1] { base.WorkflowInstanceId }, out queue);
		WorkflowHelper.RegisterForEvent(context, WorkflowContext, base.WorkflowInstanceId, "OnProjectSubmit", base.WorkflowInstanceId, SubscriptionUid);
		queue.RegisterForQueueItemAvailable(this);
		if (ReadProperty(context))
		{
			return ActivityExecutionStatus.Closed;
		}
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

	private bool ReadProperty(ActivityExecutionContext context)
	{
		IPSWorkflowService service = WorkflowHelper.GetService<IPSWorkflowService>(context);
		try
		{
			PropertyValues = service.ReadProjectProperty(WorkflowContext, PropertyName, MdPropUid);
			StopWaiting(context);
			return true;
		}
		catch (SoapException e)
		{
			if (WorkflowHelper.ContainsError(e, PSErrorID.ProjectHasWriteLock))
			{
				TimerUid = WorkflowHelper.CreateTimeoutEventSubscription(context, this, base.WorkflowInstanceId, DateTime.UtcNow.AddSeconds(30.0));
				return false;
			}
			StopWaiting(context);
			if (WorkflowHelper.ContainsError(e, PSErrorID.GeneralSecurityAccessDenied) || WorkflowHelper.ContainsError(e, PSErrorID.ProjectDoesNotExist))
			{
				WorkflowHelper.LogToHistoryList(context, base.WorkflowInstanceId, (SPWorkflowHistoryEventType)10, WorkflowHelper.GetString(WorkflowContext.LanguageCulture, "STATUS_FAILED_EXCEPTION", base.Name, WorkflowHelper.GetErrorString(e)));
				throw;
			}
			WorkflowHelper.LogToHistoryList(context, base.WorkflowInstanceId, (SPWorkflowHistoryEventType)10, WorkflowHelper.GetString(WorkflowContext.LanguageCulture, "STATUS_READ_FAILED", base.Name, WorkflowHelper.GetErrorString(e)));
			return true;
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
		if (ReadProperty(context))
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
