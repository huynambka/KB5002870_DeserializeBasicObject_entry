using System;
using System.ComponentModel;
using System.Drawing;
using System.Workflow.Activities;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityToolboxDisplay("VSTTSharePointWorkflow", true)]
[ToolboxBitmap(typeof(DelayUntilActivity), "Resources.DelayUntilActivity.bmp")]
[ToolboxItem(false)]
[WorkflowMarkupSource("D:\\dbs\\el\\zlt\\dev\\sts\\wfactions\\delayuntil.xoml", "9247064185D74C4EAE1453CA3135C7EB")]
public class DelayUntilActivity : SequenceActivity
{
	public string EnterComment = null;

	public string ExitComment = null;

	public static DependencyProperty UntilProperty = DependencyProperty.Register("Until", typeof(DateTime), typeof(DelayUntilActivity));

	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(DelayUntilActivity));

	public static DependencyProperty DurationProperty = DependencyProperty.Register("Duration", typeof(TimeSpan), typeof(DelayUntilActivity));

	private LogToHistoryListActivity logToHistoryListActivity2;

	private DelayActivity delayActivity1;

	private LogToHistoryListActivity logToHistoryListActivity1;

	private CodeActivity codeActivity1;

	[ValidationOption(ValidationOption.Optional)]
	public WorkflowContext __Context
	{
		get
		{
			return (WorkflowContext)GetValue(__ContextProperty);
		}
		set
		{
			SetValue(__ContextProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[ValidationOption(ValidationOption.Optional)]
	public DateTime Until
	{
		get
		{
			return (DateTime)GetValue(UntilProperty);
		}
		set
		{
			SetValue(UntilProperty, value);
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[ValidationOption(ValidationOption.None)]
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

	private void InitializeStrings()
	{
		EnterComment = SR.GetString("LogBeginPauseUntil", Helper.ConvertDateTimeToLocal(__Context, Until));
		ExitComment = SR.GetString("LogEndPause");
	}

	private void ComputeTimeSpan(object sender, EventArgs e)
	{
		DateTime dateTime = Helper.ConvertDateTimeToUtc(__Context, Until);
		if (dateTime > DateTime.UtcNow)
		{
			Duration = dateTime - DateTime.UtcNow;
		}
		else
		{
			Duration = new TimeSpan(0L);
		}
		InitializeStrings();
	}

	public DelayUntilActivity()
	{
		InitializeComponent();
	}

	private void InitializeComponent()
	{
		base.CanModifyActivities = true;
		ActivityBind activityBind = new ActivityBind();
		ActivityBind activityBind2 = new ActivityBind();
		ActivityBind activityBind3 = new ActivityBind();
		logToHistoryListActivity2 = new LogToHistoryListActivity();
		delayActivity1 = new DelayActivity();
		logToHistoryListActivity1 = new LogToHistoryListActivity();
		codeActivity1 = new CodeActivity();
		activityBind.Name = "DelayUntilActivity";
		activityBind.Path = "ExitComment";
		logToHistoryListActivity2.Duration = TimeSpan.Parse("00:00:00");
		logToHistoryListActivity2.EventId = (SPWorkflowHistoryEventType)11;
		logToHistoryListActivity2.HistoryOutcome = "";
		logToHistoryListActivity2.Name = "logToHistoryListActivity2";
		logToHistoryListActivity2.OtherData = "";
		logToHistoryListActivity2.UserId = -1;
		logToHistoryListActivity2.SetBinding(LogToHistoryListActivity.HistoryDescriptionProperty, activityBind);
		activityBind2.Name = "DelayUntilActivity";
		activityBind2.Path = "Duration";
		delayActivity1.Name = "delayActivity1";
		delayActivity1.SetBinding(DelayActivity.TimeoutDurationProperty, activityBind2);
		activityBind3.Name = "DelayUntilActivity";
		activityBind3.Path = "EnterComment";
		logToHistoryListActivity1.Duration = TimeSpan.Parse("00:00:00");
		logToHistoryListActivity1.EventId = (SPWorkflowHistoryEventType)11;
		logToHistoryListActivity1.HistoryOutcome = "";
		logToHistoryListActivity1.Name = "logToHistoryListActivity1";
		logToHistoryListActivity1.OtherData = "";
		logToHistoryListActivity1.UserId = -1;
		logToHistoryListActivity1.SetBinding(LogToHistoryListActivity.HistoryDescriptionProperty, activityBind3);
		codeActivity1.Name = "codeActivity1";
		codeActivity1.ExecuteCode += ComputeTimeSpan;
		base.Activities.Add(codeActivity1);
		base.Activities.Add(logToHistoryListActivity1);
		base.Activities.Add(delayActivity1);
		base.Activities.Add(logToHistoryListActivity2);
		base.Name = "DelayUntilActivity";
		base.CanModifyActivities = false;
	}
}
