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

[ActivityValidator(typeof(CompareProjectPropertyValidator))]
[Designer(typeof(ActivityDesigner), typeof(IDesigner))]
[DesignerCategory("code")]
[PersistOnClose]
[SRDescription("ACTIVITY_DESC_COMPARE_PROJECT_PROPERTY")]
[ToolboxBitmap(typeof(CompareProjectProperty), "Resources.CompareProjectProperty.bmp")]
[ToolboxItem(typeof(ActivityToolboxItem))]
public sealed class CompareProjectProperty : System.Workflow.ComponentModel.Activity, IActivityEventListener<QueueEventArgs>
{
	public static DependencyProperty WorkflowContextProperty = DependencyProperty.Register("WorkflowContext", typeof(ProjectWorkflowContext), typeof(CompareProjectProperty));

	public static DependencyProperty PropertyNameProperty = DependencyProperty.Register("PropertyName", typeof(string), typeof(CompareProjectProperty));

	public static DependencyProperty TextPropertyValueProperty = DependencyProperty.Register("TextPropertyValue", typeof(string), typeof(CompareProjectProperty));

	public static DependencyProperty NumericPropertyValueProperty = DependencyProperty.Register("NumericPropertyValue", typeof(decimal), typeof(CompareProjectProperty));

	public static DependencyProperty DateTimePropertyValueProperty = DependencyProperty.Register("DateTimePropertyValue", typeof(DateTime), typeof(CompareProjectProperty));

	public static DependencyProperty FlagPropertyValueProperty = DependencyProperty.Register("FlagPropertyValue", typeof(bool), typeof(CompareProjectProperty));

	public static DependencyProperty DurationPropertyValueProperty = DependencyProperty.Register("DurationPropertyValue", typeof(string), typeof(CompareProjectProperty));

	public static DependencyProperty CodePropertyValueProperty = DependencyProperty.Register("CodePropertyValue", typeof(Guid), typeof(CompareProjectProperty));

	public static DependencyProperty CompareOperatorProperty = DependencyProperty.Register("CompareOperator", typeof(ProjectPropertyCompareOperator), typeof(CompareProjectProperty));

	public static DependencyProperty MdPropUidProperty = DependencyProperty.Register("MdPropUid", typeof(Guid), typeof(CompareProjectProperty));

	public static DependencyProperty WaitUntilValueIsSetProperty = DependencyProperty.Register("WaitUntilValueIsSet", typeof(bool), typeof(CompareProjectProperty));

	public static DependencyProperty ConditionValidProperty = DependencyProperty.Register("ConditionValid", typeof(bool), typeof(CompareProjectProperty));

	private static DependencyProperty SubscriptionUidProperty = DependencyProperty.Register("SubscriptionUid", typeof(Guid), typeof(CompareProjectProperty));

	private static DependencyProperty TimerUidProperty = DependencyProperty.Register("TimerUid", typeof(Guid), typeof(CompareProjectProperty));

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
	[SRDescription("PROPERTY_COMPARE_PROPERTY_NAME")]
	[TypeConverter(typeof(CompareProjectPropertyDropDown))]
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
	[SRCategory("CATEGORY_PROPERTY_VALUE_TYPES")]
	[SRDescription("PROPERTY_COMPARE_TEXT_PROPERTY_VALUE")]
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
	[SRDescription("PROPERTY_COMPARE_NUMERIC_PROPERTY_VALUE")]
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
	[SRDescription("PROPERTY_COMPARE_DATETIME_PROPERTY_VALUE")]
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
	[SRDescription("PROPERTY_COMPARE_FLAG_PROPERTY_VALUE")]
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
	[SRDescription("PROPERTY_COMPARE_DURATION_PROPERTY_VALUE")]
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
	[SRDescription("PROPERTY_COMPARE_CODE_PROPERTY_VALUE")]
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
	[SRDescription("PROPERTY_COMPARE_OPERATOR")]
	[TypeConverter(typeof(OperatorDropDown))]
	public ProjectPropertyCompareOperator CompareOperator
	{
		get
		{
			return (ProjectPropertyCompareOperator)GetValue(CompareOperatorProperty);
		}
		set
		{
			SetValue(CompareOperatorProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRCategory("CATEGORY_PROPERTIES")]
	[SRDescription("PROPERTY_COMPARE_MDPROPUID")]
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
	[SRDescription("PROPERTY_COMPARE_WAIT_FOR_VALUE")]
	public bool WaitUntilValueIsSet
	{
		get
		{
			return (bool)GetValue(WaitUntilValueIsSetProperty);
		}
		set
		{
			SetValue(WaitUntilValueIsSetProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRCategory("CATEGORY_OUTPUT_VALUES")]
	[SRDescription("PROPERTY_COMPARE_CONDITIONVALID_PROPERTY_VALUE")]
	public bool ConditionValid
	{
		get
		{
			return (bool)GetValue(ConditionValidProperty);
		}
		set
		{
			SetValue(ConditionValidProperty, value);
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
		if (CompareProperty(context))
		{
			return ActivityExecutionStatus.Closed;
		}
		PSWorkflowService service = context.GetService<PSWorkflowService>();
		service.UpdateCurrentStageStatusInformation(WorkflowContext, WorkflowHelper.GetString(WorkflowContext.LanguageCulture, "STATUS_COMPARE_WAITING_FOR_FIELD_VALUE_2"), UpdateProjectStageStatusFieldValue.WaitingForInput, append: false);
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

	private bool CompareProperty(ActivityExecutionContext context)
	{
		IPSWorkflowService service = WorkflowHelper.GetService<IPSWorkflowService>(context);
		try
		{
			CompareProjectPropertyResult compareProjectPropertyResult = service.CompareProjectProperty(WorkflowContext, PropertyName, MdPropUid, CompareOperator, TextPropertyValue, NumericPropertyValue, DateTimePropertyValue, DurationPropertyValue, FlagPropertyValue, CodePropertyValue);
			if (compareProjectPropertyResult.ValueNotSet && WaitUntilValueIsSet)
			{
				WorkflowHelper.LogToHistoryList(context, base.WorkflowInstanceId, (SPWorkflowHistoryEventType)11, WorkflowHelper.GetString(WorkflowContext.LanguageCulture, "STATUS_COMPARE_WAITING_FOR_FIELD_VALUE", base.Name));
				return false;
			}
			StopWaiting(context);
			ConditionValid = compareProjectPropertyResult.CompareResult;
			if (compareProjectPropertyResult.CompareResult)
			{
				WorkflowHelper.LogToHistoryList(context, base.WorkflowInstanceId, (SPWorkflowHistoryEventType)11, WorkflowHelper.GetString(WorkflowContext.LanguageCulture, "STATUS_COMPARE_COMPLETED_TRUE", base.Name));
			}
			else
			{
				WorkflowHelper.LogToHistoryList(context, base.WorkflowInstanceId, (SPWorkflowHistoryEventType)11, WorkflowHelper.GetString(WorkflowContext.LanguageCulture, "STATUS_COMPARE_COMPLETED_FALSE", base.Name));
			}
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
			WorkflowHelper.LogToHistoryList(context, base.WorkflowInstanceId, (SPWorkflowHistoryEventType)10, WorkflowHelper.GetString(WorkflowContext.LanguageCulture, "STATUS_COMPARE_FAILED", base.Name, WorkflowHelper.GetErrorString(e)));
			ConditionValid = false;
			return true;
		}
	}

	private void OnProjectSubmit(object sender, EventArgs eventArgs)
	{
		ActivityExecutionContext activityExecutionContext = sender as ActivityExecutionContext;
		PSWorkflowService service = activityExecutionContext.GetService<PSWorkflowService>();
		if (TimerUid != Guid.Empty)
		{
			WorkflowHelper.DeleteTimeoutEventSubscription(activityExecutionContext, this, TimerUid);
			TimerUid = Guid.Empty;
		}
		if (CompareProperty(activityExecutionContext))
		{
			service.UpdateCurrentStageStatusInformation(WorkflowContext, string.Empty, UpdateProjectStageStatusFieldValue.WorkflowProcessing, append: true);
			WorkflowHelper.CloseActivity(activityExecutionContext);
		}
		else
		{
			service.UpdateCurrentStageStatusInformation(WorkflowContext, WorkflowHelper.GetString(WorkflowContext.LanguageCulture, "STATUS_COMPARE_WAITING_FOR_FIELD_VALUE_2"), UpdateProjectStageStatusFieldValue.WaitingForInput, append: false);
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
