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

[ActivityValidator(typeof(UpdateProjectPropertyValidator))]
[Designer(typeof(ActivityDesigner), typeof(IDesigner))]
[DesignerCategory("code")]
[PersistOnClose]
[SRDescription("ACTIVITY_DESC_UPDATE_PROJECT_PROPERTY")]
[ToolboxBitmap(typeof(UpdateProjectProperty), "Resources.UpdateProjectProperty.bmp")]
[ToolboxItem(typeof(ActivityToolboxItem))]
public sealed class UpdateProjectProperty : System.Workflow.ComponentModel.Activity, IActivityEventListener<QueueEventArgs>
{
	public static DependencyProperty WorkflowContextProperty = DependencyProperty.Register("WorkflowContext", typeof(ProjectWorkflowContext), typeof(UpdateProjectProperty));

	private static DependencyProperty SubscriptionUidProperty = DependencyProperty.Register("SubscriptionUid", typeof(Guid), typeof(UpdateProjectProperty));

	private static DependencyProperty TimerUidProperty = DependencyProperty.Register("TimerUid", typeof(Guid), typeof(UpdateProjectProperty));

	private static DependencyProperty JobUidProperty = DependencyProperty.Register("JobUid", typeof(Guid), typeof(UpdateProjectProperty));

	public static DependencyProperty PropertyNameProperty = DependencyProperty.Register("PropertyName", typeof(string), typeof(UpdateProjectProperty));

	internal static DependencyProperty RetriesProperty = DependencyProperty.Register("Retries", typeof(int), typeof(UpdateProjectProperty));

	public static DependencyProperty TextPropertyValueProperty = DependencyProperty.Register("TextPropertyValue", typeof(string), typeof(UpdateProjectProperty));

	public static DependencyProperty NumericPropertyValueProperty = DependencyProperty.Register("NumericPropertyValue", typeof(decimal), typeof(UpdateProjectProperty));

	public static DependencyProperty DateTimePropertyValueProperty = DependencyProperty.Register("DateTimePropertyValue", typeof(DateTime), typeof(UpdateProjectProperty));

	public static DependencyProperty FlagPropertyValueProperty = DependencyProperty.Register("FlagPropertyValue", typeof(bool), typeof(UpdateProjectProperty));

	public static DependencyProperty DurationPropertyValueProperty = DependencyProperty.Register("DurationPropertyValue", typeof(string), typeof(UpdateProjectProperty));

	public static DependencyProperty CodePropertyValueProperty = DependencyProperty.Register("CodePropertyValue", typeof(Guid), typeof(UpdateProjectProperty));

	public static DependencyProperty MdPropUidProperty = DependencyProperty.Register("MdPropUid", typeof(Guid), typeof(UpdateProjectProperty));

	public static DependencyProperty MaxRetriesProperty = DependencyProperty.Register("MaxRetries", typeof(int), typeof(UpdateProjectProperty));

	public static DependencyProperty DeleteValueProperty = DependencyProperty.Register("DeleteValue", typeof(bool), typeof(UpdateProjectProperty));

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

	internal Guid JobUid
	{
		get
		{
			return (Guid)GetValue(JobUidProperty);
		}
		set
		{
			SetValue(JobUidProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRCategory("CATEGORY_PROPERTIES")]
	[SRDescription("PROPERTY_SET_PROPERTY_NAME")]
	[TypeConverter(typeof(SetProjectPropertyDropdown))]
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

	internal int Retries
	{
		get
		{
			return (int)GetValue(RetriesProperty);
		}
		set
		{
			SetValue(RetriesProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRCategory("CATEGORY_PROPERTY_VALUE_TYPES")]
	[SRDescription("PROPERTY_SET_TEXT_PROPERTY_VALUE")]
	public string TextPropertyValue
	{
		get
		{
			return (string)GetValue(TextPropertyValueProperty);
		}
		set
		{
			SetValue(TextPropertyValueProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRCategory("CATEGORY_PROPERTY_VALUE_TYPES")]
	[SRDescription("PROPERTY_SET_NUMERIC_PROPERTY_VALUE")]
	public decimal NumericPropertyValue
	{
		get
		{
			return (decimal)GetValue(NumericPropertyValueProperty);
		}
		set
		{
			SetValue(NumericPropertyValueProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRCategory("CATEGORY_PROPERTY_VALUE_TYPES")]
	[SRDescription("PROPERTY_SET_DATETIME_PROPERTY_VALUE")]
	public DateTime DateTimePropertyValue
	{
		get
		{
			return (DateTime)GetValue(DateTimePropertyValueProperty);
		}
		set
		{
			SetValue(DateTimePropertyValueProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRCategory("CATEGORY_PROPERTY_VALUE_TYPES")]
	[SRDescription("PROPERTY_SET_FLAG_PROPERTY_VALUE")]
	public bool FlagPropertyValue
	{
		get
		{
			return (bool)GetValue(FlagPropertyValueProperty);
		}
		set
		{
			SetValue(FlagPropertyValueProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRCategory("CATEGORY_PROPERTY_VALUE_TYPES")]
	[SRDescription("PROPERTY_SET_DURATION_PROPERTY_VALUE")]
	public string DurationPropertyValue
	{
		get
		{
			return (string)GetValue(DurationPropertyValueProperty);
		}
		set
		{
			SetValue(DurationPropertyValueProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRCategory("CATEGORY_PROPERTY_VALUE_TYPES")]
	[SRDescription("PROPERTY_SET_CODE_PROPERTY_VALUE")]
	public Guid CodePropertyValue
	{
		get
		{
			return (Guid)GetValue(CodePropertyValueProperty);
		}
		set
		{
			SetValue(CodePropertyValueProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRCategory("CATEGORY_PROPERTIES")]
	[SRDescription("PROPERTY_SET_MDPROPUID")]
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
	[SRCategory("CATEGORY_PROPERTIES")]
	[SRDescription("PROPERTY_SET_MAX_RETRIES")]
	public int MaxRetries
	{
		get
		{
			return (int)GetValue(MaxRetriesProperty);
		}
		set
		{
			SetValue(MaxRetriesProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRCategory("CATEGORY_PROPERTIES")]
	[SRDescription("PROPERTY_SET_DELETE_VALUE")]
	public bool DeleteValue
	{
		get
		{
			return (bool)GetValue(DeleteValueProperty);
		}
		set
		{
			SetValue(DeleteValueProperty, value);
		}
	}

	public UpdateProjectProperty()
	{
		MaxRetries = 5;
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext context)
	{
		MaxRetries = Math.Max(MaxRetries, 0);
		SubscriptionUid = WaitForCheckin(context);
		SetProperty(context);
		return ActivityExecutionStatus.Executing;
	}

	private void SetProperty(ActivityExecutionContext context)
	{
		JobUid = PSUtility.NewSequentialUid();
		IPSWorkflowService service = WorkflowHelper.GetService<IPSWorkflowService>(context);
		try
		{
			service.SetProjectProperty(WorkflowContext, PropertyName, MdPropUid, TextPropertyValue, NumericPropertyValue, DateTimePropertyValue, DurationPropertyValue, FlagPropertyValue, CodePropertyValue, DeleteValue, JobUid);
		}
		catch (SoapException e)
		{
			JobUid = Guid.Empty;
			if (WorkflowHelper.ContainsError(e, PSErrorID.ProjectHasWriteLock) || WorkflowHelper.ContainsError(e, PSErrorID.CICOCheckedOutInOtherSession) || WorkflowHelper.ContainsError(e, PSErrorID.CICOCheckedOutToOtherUser) || WorkflowHelper.ContainsError(e, PSErrorID.CICOAlreadyCheckedOutToYou) || WorkflowHelper.ContainsError(e, PSErrorID.CICOAlreadyCheckedOutInSameSession))
			{
				WorkflowHelper.LogToHistoryList(context, base.WorkflowInstanceId, (SPWorkflowHistoryEventType)11, WorkflowHelper.GetString(WorkflowContext.LanguageCulture, "STATUS_UPDATE_PROPERTY_WAITING_PROJECT_CHECKEDOUT", base.Name));
				return;
			}
			Cleanup(context);
			WorkflowHelper.LogToHistoryList(context, base.WorkflowInstanceId, (SPWorkflowHistoryEventType)10, WorkflowHelper.GetString(WorkflowContext.LanguageCulture, "STATUS_FAILED_EXCEPTION", base.Name, WorkflowHelper.GetErrorString(e)));
			throw;
		}
		WorkflowHelper.LogToHistoryList(context, base.WorkflowInstanceId, (SPWorkflowHistoryEventType)11, WorkflowHelper.GetString(WorkflowContext.LanguageCulture, "STATUS_UPDATE_PROPERTY_WAITING_SUBMITTED", base.Name));
		TimerUid = WorkflowHelper.CreateTimeoutEventSubscription(context, this, base.WorkflowInstanceId, DateTime.UtcNow.AddSeconds(30.0));
	}

	void IActivityEventListener<QueueEventArgs>.OnEvent(object sender, QueueEventArgs qea)
	{
		ActivityExecutionContext activityExecutionContext = (ActivityExecutionContext)sender;
		WorkflowQueuingService service = activityExecutionContext.GetService<WorkflowQueuingService>();
		EventQueueName eventQueueName = qea.QueueName as EventQueueName;
		if (eventQueueName == null)
		{
			Invoke(DelayCompleted, EventArgs.Empty);
			return;
		}
		WorkflowQueue workflowQueue = service.GetWorkflowQueue(eventQueueName);
		if (eventQueueName.MethodName.Equals("OnProjectCheckIn"))
		{
			if (workflowQueue.Count != 0)
			{
				workflowQueue.Dequeue();
			}
			Invoke(CheckinCompleted, EventArgs.Empty);
		}
	}

	private void StopWaiting(ActivityExecutionContext context, Guid subscriptionUid)
	{
		WorkflowHelper.UnregisterForEvent(context, WorkflowContext, subscriptionUid);
		List<CorrelationProperty> list = new List<CorrelationProperty>();
		list.Add(new CorrelationProperty("CorrelationId", WorkflowContext.ProjectUid));
		EventQueueName queueId = new EventQueueName(typeof(IPSWorkflowServiceEvents), "OnProjectCheckIn", list);
		bool deleteQueue = WorkflowHelper.GetEventSubscriptionCount(context, WorkflowContext, base.WorkflowInstanceId, "OnProjectCheckIn", WorkflowContext.ProjectUid) == 0;
		WorkflowHelper.DeleteExternalEventSubscription(context, this, queueId, subscriptionUid, deleteQueue);
	}

	private Guid WaitForCheckin(ActivityExecutionContext context)
	{
		WorkflowQueue queue = null;
		Guid guid = WorkflowHelper.CreateExternalEventSubscription(context, base.WorkflowInstanceId, typeof(IPSWorkflowServiceEvents), "OnProjectCheckIn", new string[1] { "CorrelationId" }, new object[1] { WorkflowContext.ProjectUid }, out queue);
		WorkflowHelper.RegisterForEvent(context, WorkflowContext, base.WorkflowInstanceId, "OnProjectCheckIn", WorkflowContext.ProjectUid, guid);
		queue.RegisterForQueueItemAvailable(this);
		PSWorkflowService service = context.GetService<PSWorkflowService>();
		service.UpdateCurrentStageStatusInformation(WorkflowContext, WorkflowHelper.GetString(WorkflowContext.LanguageCulture, "UPDATE_PROJECT_PROPERTY_WAITING_FOR_CHECKIN", null), UpdateProjectStageStatusFieldValue.WaitingForInput, append: true);
		return guid;
	}

	private void CheckinCompleted(object sender, EventArgs eventArgs)
	{
		ActivityExecutionContext activityExecutionContext = sender as ActivityExecutionContext;
		if (JobUid != Guid.Empty)
		{
			if (CheckProcessed(activityExecutionContext))
			{
				SetCompleted(sender, eventArgs);
			}
		}
		else
		{
			SetProperty(activityExecutionContext);
		}
	}

	private void Cleanup(ActivityExecutionContext context)
	{
		if (TimerUid != Guid.Empty)
		{
			WorkflowHelper.DeleteTimeoutEventSubscription(context, this, TimerUid);
			TimerUid = Guid.Empty;
		}
		if (SubscriptionUid != Guid.Empty)
		{
			StopWaiting(context, SubscriptionUid);
			SubscriptionUid = Guid.Empty;
		}
	}

	private void SetCompleted(object sender, EventArgs eventArgs)
	{
		ActivityExecutionContext activityExecutionContext = sender as ActivityExecutionContext;
		Cleanup(activityExecutionContext);
		PSWorkflowService service = activityExecutionContext.GetService<PSWorkflowService>();
		service.UpdateCurrentStageStatusInformation(WorkflowContext, WorkflowHelper.GetString(WorkflowContext.LanguageCulture, "UPDATE_PROJECT_PROPERTY_PROJECT_IS_CHECKED_IN", null), UpdateProjectStageStatusFieldValue.WorkflowProcessing, append: true);
		WorkflowHelper.LogToHistoryList(activityExecutionContext, base.WorkflowInstanceId, (SPWorkflowHistoryEventType)11, WorkflowHelper.GetString(WorkflowContext.LanguageCulture, "STATUS_COMPLETED_SUCCESSFULLY", base.Name));
		WorkflowHelper.CloseActivity(activityExecutionContext);
	}

	private void DelayCompleted(object sender, EventArgs eventArgs)
	{
		ActivityExecutionContext context = sender as ActivityExecutionContext;
		WorkflowHelper.DeleteTimeoutEventSubscription(context, this, TimerUid);
		TimerUid = Guid.Empty;
		CheckProcessed(context);
	}

	private bool CheckProcessed(ActivityExecutionContext context)
	{
		IPSWorkflowService service = WorkflowHelper.GetService<IPSWorkflowService>(context);
		QueueConstants.JobState jobState;
		try
		{
			jobState = service.CheckQueueProcessed(WorkflowContext, JobUid);
		}
		catch
		{
			Cleanup(context);
			throw;
		}
		switch (jobState)
		{
		case QueueConstants.JobState.Unknown:
		case QueueConstants.JobState.ReadyForProcessing:
		case QueueConstants.JobState.Processing:
			TimerUid = WorkflowHelper.CreateTimeoutEventSubscription(context, this, base.WorkflowInstanceId, DateTime.UtcNow.AddSeconds(30.0));
			break;
		case QueueConstants.JobState.Success:
			return true;
		default:
			if (++Retries > MaxRetries)
			{
				WorkflowHelper.LogToHistoryList(context, base.WorkflowInstanceId, (SPWorkflowHistoryEventType)10, WorkflowHelper.GetString(WorkflowContext.LanguageCulture, "STATUS_UPDATE_PROPERTY_FAILED_SET", base.Name));
				Cleanup(context);
				throw new InvalidOperationException();
			}
			WorkflowHelper.LogToHistoryList(context, base.WorkflowInstanceId, (SPWorkflowHistoryEventType)11, WorkflowHelper.GetString(WorkflowContext.LanguageCulture, "STATUS_UPDATE_PROPERTY_FAILED_QUEUE", base.Name));
			SetProperty(context);
			break;
		}
		return false;
	}

	protected override ActivityExecutionStatus Cancel(ActivityExecutionContext context)
	{
		Cleanup(context);
		return base.Cancel(context);
	}
}
