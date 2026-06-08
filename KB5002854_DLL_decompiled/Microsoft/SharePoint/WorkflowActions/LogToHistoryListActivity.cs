using System;
using System.ComponentModel;
using System.Drawing;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using System.Workflow.ComponentModel.Design;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityToolboxDisplay("VSTTSharePointWorkflow", true)]
[ToolboxBitmap(typeof(LogToHistoryListActivity), "Resources.LogToHistoryListActivity.bmp")]
[ToolboxItem(typeof(ActivityToolboxItem))]
public class LogToHistoryListActivity : Activity
{
	public static DependencyProperty EventIdProperty = DependencyProperty.Register("EventId", typeof(SPWorkflowHistoryEventType), typeof(LogToHistoryListActivity), new PropertyMetadata((object)(SPWorkflowHistoryEventType)11));

	public static DependencyProperty DurationProperty = DependencyProperty.Register("Duration", typeof(TimeSpan), typeof(LogToHistoryListActivity), new PropertyMetadata(TimeSpan.MinValue));

	public static DependencyProperty UserIdProperty = DependencyProperty.Register("UserId", typeof(int), typeof(LogToHistoryListActivity), new PropertyMetadata(-1));

	public static DependencyProperty HistoryDescriptionProperty = DependencyProperty.Register("HistoryDescription", typeof(string), typeof(LogToHistoryListActivity), new PropertyMetadata(""));

	public static DependencyProperty HistoryOutcomeProperty = DependencyProperty.Register("HistoryOutcome", typeof(string), typeof(LogToHistoryListActivity), new PropertyMetadata(""));

	public static DependencyProperty OtherDataProperty = DependencyProperty.Register("OtherData", typeof(string), typeof(LogToHistoryListActivity), new PropertyMetadata(""));

	public static DependencyProperty MethodInvokingEvent = DependencyProperty.Register("MethodInvoking", typeof(EventHandler), typeof(LogToHistoryListActivity));

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRDescription("L2DescEventId")]
	[ValidationOption(ValidationOption.Optional)]
	public SPWorkflowHistoryEventType EventId
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			return (SPWorkflowHistoryEventType)GetValue(EventIdProperty);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			SetValue(EventIdProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRDescription("L2DescUserId")]
	[ValidationOption(ValidationOption.Optional)]
	public int UserId
	{
		get
		{
			return (int)GetValue(UserIdProperty);
		}
		set
		{
			SetValue(UserIdProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRDescription("L2DescHDesc")]
	[ValidationOption(ValidationOption.Required)]
	public string HistoryDescription
	{
		get
		{
			return (string)GetValue(HistoryDescriptionProperty);
		}
		set
		{
			SetValue(HistoryDescriptionProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRDescription("L2DescHOutcome")]
	[ValidationOption(ValidationOption.Optional)]
	public string HistoryOutcome
	{
		get
		{
			return (string)GetValue(HistoryOutcomeProperty);
		}
		set
		{
			SetValue(HistoryOutcomeProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRDescription("L2DescDuration")]
	[ValidationOption(ValidationOption.Optional)]
	public TimeSpan Duration
	{
		get
		{
			return (TimeSpan)GetValue(DurationProperty);
		}
		set
		{
			SetValue(DurationProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRDescription("L2DescOtherData")]
	[ValidationOption(ValidationOption.Optional)]
	public string OtherData
	{
		get
		{
			return (string)GetValue(OtherDataProperty);
		}
		set
		{
			SetValue(OtherDataProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[ValidationOption(ValidationOption.Optional)]
	public event EventHandler MethodInvoking
	{
		add
		{
			AddHandler(MethodInvokingEvent, value);
		}
		remove
		{
			RemoveHandler(MethodInvokingEvent, value);
		}
	}

	protected virtual void OnMethodInvoking(EventArgs e)
	{
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext context)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		ISharePointService val = (ISharePointService)context.GetService(typeof(ISharePointService));
		if (val == null)
		{
			throw new InvalidOperationException();
		}
		RaiseEvent(MethodInvokingEvent, this, EventArgs.Empty);
		OnMethodInvoking(EventArgs.Empty);
		val.LogToHistoryList(base.WorkflowInstanceId, EventId, UserId, Duration, HistoryOutcome, HistoryDescription, OtherData);
		return ActivityExecutionStatus.Closed;
	}
}
