using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Workflow.Activities;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using System.Workflow.Runtime;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions.WithKey;

[ToolboxItem(false)]
[WorkflowMarkupSource("D:\\dbs\\el\\zlt\\dev\\sts\\wfactions\\waitforwithkey.xoml", "EE522C9C6305C2304AFA3760B4B8C04E")]
public class WaitForActivity : SequenceActivity
{
	public static DependencyProperty FieldNameProperty = DependencyProperty.Register("FieldName", typeof(string), typeof(WaitForActivity));

	public string EnterWaitComment = null;

	public string ExitWaitComment = null;

	public static DependencyProperty OperatorProperty = DependencyProperty.Register("Operator", typeof(string), typeof(WaitForActivity));

	public static DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(object), typeof(WaitForActivity));

	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(WaitForActivity));

	public static DependencyProperty __ListIdProperty = DependencyProperty.Register("__ListId", typeof(string), typeof(WaitForActivity));

	public static DependencyProperty __ListItemProperty = DependencyProperty.Register("__ListItem", typeof(SPItemKey), typeof(WaitForActivity));

	public CorrelationToken _corrWorkflow = new CorrelationToken();

	public Guid _workflowId = Guid.NewGuid();

	public Hashtable _afterProperties = new Hashtable();

	public Hashtable _beforeProperties = new Hashtable();

	private OnWorkflowItemChanged onWorkflowItemChanged2;

	private SequenceActivity sequenceActivity1;

	private WhileActivity whileActivity1;

	private InitializeWorkflow initializeWorkflow1;

	private IfElseBranchActivity ifElseBranchActivity2;

	private IfElseBranchActivity ifElseBranchActivity1;

	private LogToHistoryListActivity logToHistoryListActivity2;

	private IfElseActivity ifElseActivity1;

	private LogToHistoryListActivity logToHistoryListActivity1;

	private CodeActivity InitializeStringsFromResource;

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[ValidationOption(ValidationOption.Required)]
	public string FieldName
	{
		get
		{
			return (string)GetValue(FieldNameProperty);
		}
		set
		{
			SetValue(FieldNameProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[ValidationOption(ValidationOption.Optional)]
	public string Operator
	{
		get
		{
			return (string)GetValue(OperatorProperty);
		}
		set
		{
			SetValue(OperatorProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[ValidationOption(ValidationOption.Required)]
	public object Value
	{
		get
		{
			return GetValue(ValueProperty);
		}
		set
		{
			SetValue(ValueProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[ValidationOption(ValidationOption.Required)]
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
	[ValidationOption(ValidationOption.Required)]
	public string __ListId
	{
		get
		{
			return (string)GetValue(__ListIdProperty);
		}
		set
		{
			SetValue(__ListIdProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[ValidationOption(ValidationOption.Required)]
	public SPItemKey __ListItem
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			return (SPItemKey)GetValue(__ListItemProperty);
		}
		set
		{
			SetValue(__ListItemProperty, value);
		}
	}

	private void ConditionNotTrue(object sender, ConditionalEventArgs e)
	{
		e.Result = !Helper.TestListItem(__Context, __ListId, __ListItem, FieldName, Operator, Value);
	}

	private void InititializeStrings(object sender, EventArgs e)
	{
		string fieldDisplayName = Helper.GetFieldDisplayName(__Context, __ListId, FieldName);
		CultureInfo locale = __Context.Web.Locale;
		EnterWaitComment = SR.GetString(locale, "LogBeginWait", fieldDisplayName);
		ExitWaitComment = SR.GetString(locale, "LogEndWait", fieldDisplayName);
	}

	public WaitForActivity()
	{
		InitializeComponent();
	}

	private void InitializeComponent()
	{
		base.CanModifyActivities = true;
		ActivityBind activityBind = new ActivityBind();
		ActivityBind activityBind2 = new ActivityBind();
		ActivityBind activityBind3 = new ActivityBind();
		CorrelationToken correlationToken = new CorrelationToken();
		CodeCondition codeCondition = new CodeCondition();
		ActivityBind activityBind4 = new ActivityBind();
		CorrelationToken correlationToken2 = new CorrelationToken();
		CodeCondition codeCondition2 = new CodeCondition();
		ActivityBind activityBind5 = new ActivityBind();
		ActivityBind activityBind6 = new ActivityBind();
		onWorkflowItemChanged2 = new OnWorkflowItemChanged();
		sequenceActivity1 = new SequenceActivity();
		whileActivity1 = new WhileActivity();
		initializeWorkflow1 = new InitializeWorkflow();
		ifElseBranchActivity2 = new IfElseBranchActivity();
		ifElseBranchActivity1 = new IfElseBranchActivity();
		logToHistoryListActivity2 = new LogToHistoryListActivity();
		ifElseActivity1 = new IfElseActivity();
		logToHistoryListActivity1 = new LogToHistoryListActivity();
		InitializeStringsFromResource = new CodeActivity();
		activityBind.Name = "WaitForActivity";
		activityBind.Path = "_beforeProperties";
		activityBind2.Name = "WaitForActivity";
		activityBind2.Path = "_workflowId";
		activityBind3.Name = "WaitForActivity";
		activityBind3.Path = "_afterProperties";
		correlationToken.Name = "_corrWorkflow";
		correlationToken.OwnerActivityName = "/Parent/Parent/Parent";
		onWorkflowItemChanged2.CorrelationToken = correlationToken;
		onWorkflowItemChanged2.Name = "onWorkflowItemChanged2";
		onWorkflowItemChanged2.SetBinding(OnWorkflowItemChanged.BeforePropertiesProperty, activityBind);
		onWorkflowItemChanged2.SetBinding(OnWorkflowItemChanged.WorkflowIdProperty, activityBind2);
		onWorkflowItemChanged2.SetBinding(OnWorkflowItemChanged.AfterPropertiesProperty, activityBind3);
		sequenceActivity1.Activities.Add(onWorkflowItemChanged2);
		sequenceActivity1.Name = "sequenceActivity1";
		whileActivity1.Activities.Add(sequenceActivity1);
		codeCondition.Condition += ConditionNotTrue;
		whileActivity1.Condition = codeCondition;
		whileActivity1.Name = "whileActivity1";
		activityBind4.Name = "WaitForActivity";
		activityBind4.Path = "_workflowId";
		correlationToken2.Name = "_corrWorkflow";
		correlationToken2.OwnerActivityName = "/Parent";
		initializeWorkflow1.CorrelationToken = correlationToken2;
		initializeWorkflow1.Name = "initializeWorkflow1";
		initializeWorkflow1.SetBinding(InitializeWorkflow.WorkflowIdProperty, activityBind4);
		ifElseBranchActivity2.Name = "ifElseBranchActivity2";
		ifElseBranchActivity1.Activities.Add(initializeWorkflow1);
		ifElseBranchActivity1.Activities.Add(whileActivity1);
		codeCondition2.Condition += ConditionNotTrue;
		ifElseBranchActivity1.Condition = codeCondition2;
		ifElseBranchActivity1.Name = "ifElseBranchActivity1";
		activityBind5.Name = "WaitForActivity";
		activityBind5.Path = "ExitWaitComment";
		logToHistoryListActivity2.Duration = TimeSpan.Parse("00:00:00");
		logToHistoryListActivity2.EventId = (SPWorkflowHistoryEventType)11;
		logToHistoryListActivity2.HistoryOutcome = "";
		logToHistoryListActivity2.Name = "logToHistoryListActivity2";
		logToHistoryListActivity2.OtherData = "";
		logToHistoryListActivity2.UserId = -1;
		logToHistoryListActivity2.SetBinding(LogToHistoryListActivity.HistoryDescriptionProperty, activityBind5);
		ifElseActivity1.Activities.Add(ifElseBranchActivity1);
		ifElseActivity1.Activities.Add(ifElseBranchActivity2);
		ifElseActivity1.Name = "ifElseActivity1";
		activityBind6.Name = "WaitForActivity";
		activityBind6.Path = "EnterWaitComment";
		logToHistoryListActivity1.Duration = TimeSpan.Parse("00:00:00");
		logToHistoryListActivity1.EventId = (SPWorkflowHistoryEventType)11;
		logToHistoryListActivity1.HistoryOutcome = "";
		logToHistoryListActivity1.Name = "logToHistoryListActivity1";
		logToHistoryListActivity1.OtherData = "";
		logToHistoryListActivity1.UserId = -1;
		logToHistoryListActivity1.SetBinding(LogToHistoryListActivity.HistoryDescriptionProperty, activityBind6);
		InitializeStringsFromResource.Name = "InitializeStringsFromResource";
		InitializeStringsFromResource.ExecuteCode += InititializeStrings;
		base.Activities.Add(InitializeStringsFromResource);
		base.Activities.Add(logToHistoryListActivity1);
		base.Activities.Add(ifElseActivity1);
		base.Activities.Add(logToHistoryListActivity2);
		base.Name = "WaitForActivity";
		base.CanModifyActivities = false;
	}
}
