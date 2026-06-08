using System;
using System.ComponentModel;
using System.Drawing;
using System.Workflow.Activities;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityToolboxDisplay("VSTTSharePointWorkflow", true)]
[ToolboxBitmap(typeof(DelayForActivity), "Resources.DelayForActivity.bmp")]
[ToolboxItem(false)]
[WorkflowMarkupSource("D:\\dbs\\el\\zlt\\dev\\sts\\wfactions\\delayfor.xoml", "5B9B61D215AA242E0A522D54B1689493")]
public class DelayForActivity : SequenceActivity
{
	public string EnterComment = null;

	public string ExitComment = null;

	public static DependencyProperty DaysProperty = DependencyProperty.Register("Days", typeof(double), typeof(DelayForActivity));

	public static DependencyProperty HoursProperty = DependencyProperty.Register("Hours", typeof(double), typeof(DelayForActivity));

	public static DependencyProperty MinutesProperty = DependencyProperty.Register("Minutes", typeof(double), typeof(DelayForActivity));

	public static DependencyProperty DurationProperty = DependencyProperty.Register("Duration", typeof(TimeSpan), typeof(DelayForActivity));

	private LogToHistoryListActivity logToHistoryListActivity2;

	private DelayActivity delayActivity1;

	private LogToHistoryListActivity logToHistoryListActivity1;

	private CodeActivity codeActivity1;

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[ValidationOption(ValidationOption.Optional)]
	public double Days
	{
		get
		{
			return (double)GetValue(DaysProperty);
		}
		set
		{
			SetValue(DaysProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[ValidationOption(ValidationOption.Optional)]
	public double Hours
	{
		get
		{
			return (double)GetValue(HoursProperty);
		}
		set
		{
			SetValue(HoursProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[ValidationOption(ValidationOption.Optional)]
	public double Minutes
	{
		get
		{
			return (double)GetValue(MinutesProperty);
		}
		set
		{
			SetValue(MinutesProperty, value);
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
		EnterComment = SR.GetString("LogBeginPauseFor", Duration.TotalMinutes);
		ExitComment = SR.GetString("LogEndPause");
	}

	private void ComputeTimeSpan(object sender, EventArgs e)
	{
		int minutes = (int)(Days * 1440.0 + Hours * 60.0 + Minutes + 0.5);
		Duration = new TimeSpan(0, 0, minutes, 0);
		if (Duration.Ticks < 0)
		{
			Duration = new TimeSpan(0L);
		}
		InitializeStrings();
	}

	public DelayForActivity()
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
		activityBind.Name = "DelayForActivity";
		activityBind.Path = "ExitComment";
		logToHistoryListActivity2.Duration = TimeSpan.Parse("00:00:00");
		logToHistoryListActivity2.EventId = (SPWorkflowHistoryEventType)11;
		logToHistoryListActivity2.HistoryOutcome = "";
		logToHistoryListActivity2.Name = "logToHistoryListActivity2";
		logToHistoryListActivity2.OtherData = "";
		logToHistoryListActivity2.UserId = -1;
		logToHistoryListActivity2.SetBinding(LogToHistoryListActivity.HistoryDescriptionProperty, activityBind);
		activityBind2.Name = "DelayForActivity";
		activityBind2.Path = "Duration";
		delayActivity1.Name = "delayActivity1";
		delayActivity1.SetBinding(DelayActivity.TimeoutDurationProperty, activityBind2);
		activityBind3.Name = "DelayForActivity";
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
		base.Name = "DelayForActivity";
		base.CanModifyActivities = false;
	}
}
