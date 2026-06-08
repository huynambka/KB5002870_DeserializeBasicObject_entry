using System;
using System.ComponentModel;
using System.Workflow.Activities;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using System.Workflow.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions.WithKey;

[ToolboxItem(false)]
public class CollectDataTask : SequenceActivity
{
	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(CollectDataTask));

	public static DependencyProperty TaskIdProperty = DependencyProperty.Register("TaskId", typeof(SPItemKey), typeof(CollectDataTask));

	public CorrelationToken _corrWorkflow = new CorrelationToken();

	public CorrelationToken _corrTask = new CorrelationToken();

	public Guid _taskId = default(Guid);

	public Guid _workflowId = default(Guid);

	public SPWorkflowTaskProperties _outProperties = new SPWorkflowTaskProperties();

	public SPWorkflowTaskProperties _inProperties = new SPWorkflowTaskProperties();

	private bool _taskShouldContinue;

	public string _OuTCOME = null;

	public string _lastExecutor = null;

	public static DependencyProperty TitleProperty = DependencyProperty.Register("Title", typeof(string), typeof(CollectDataTask));

	public static DependencyProperty AssignedToProperty = DependencyProperty.Register("AssignedTo", typeof(string), typeof(CollectDataTask));

	public static DependencyProperty ContentTypeIdProperty = DependencyProperty.Register("ContentTypeId", typeof(string), typeof(CollectDataTask));

	public static DependencyProperty InPropertiesProperty = DependencyProperty.Register("InProperties", typeof(SPWorkflowTaskProperties), typeof(CollectDataTask));

	public static DependencyProperty OutPropertiesProperty = DependencyProperty.Register("OutProperties", typeof(SPWorkflowTaskProperties), typeof(CollectDataTask));

	private CreateTaskWithContentType createTaskWithContentType1;

	private InitializeWorkflow initializeWorkflow1;

	private CompleteTask completeTask1;

	private WhileActivity while1;

	private OnTaskChanged onTaskChanged1;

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
	[ValidationOption(ValidationOption.Optional)]
	public SPItemKey TaskId
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			return (SPItemKey)GetValue(TaskIdProperty);
		}
		set
		{
			SetValue(TaskIdProperty, value);
		}
	}

	private string CompletedString => SPUtility.GetLocalizedString("$Resources:core,Tasks_Completed;", "core", (uint)Helper.CurrentUICulture(__Context).LCID);

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[ValidationOption(ValidationOption.Optional)]
	public string Title
	{
		get
		{
			return (string)GetValue(TitleProperty);
		}
		set
		{
			SetValue(TitleProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[ValidationOption(ValidationOption.Optional)]
	public string AssignedTo
	{
		get
		{
			return (string)GetValue(AssignedToProperty);
		}
		set
		{
			SetValue(AssignedToProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[ValidationOption(ValidationOption.Optional)]
	public string ContentTypeId
	{
		get
		{
			return (string)GetValue(ContentTypeIdProperty);
		}
		set
		{
			SetValue(ContentTypeIdProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[ValidationOption(ValidationOption.Optional)]
	public SPWorkflowTaskProperties InProperties
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			return (SPWorkflowTaskProperties)GetValue(InPropertiesProperty);
		}
		set
		{
			SetValue(InPropertiesProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[ValidationOption(ValidationOption.Optional)]
	public SPWorkflowTaskProperties OutProperties
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			return (SPWorkflowTaskProperties)GetValue(OutPropertiesProperty);
		}
		set
		{
			SetValue(OutPropertiesProperty, value);
		}
	}

	public CollectDataTask()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		InitializeComponent();
		_taskShouldContinue = true;
		_taskId = Guid.NewGuid();
		_workflowId = Guid.NewGuid();
	}

	private void AfterOnTaskChanged(object sender, EventArgs e)
	{
		if (_outProperties.ExtendedProperties.Contains(SPBuiltInFieldId.FormData))
		{
			_taskShouldContinue &= string.CompareOrdinal((string)_outProperties.ExtendedProperties[SPBuiltInFieldId.FormData], "Completed") != 0;
		}
		if (_outProperties.ExtendedProperties.Contains("TaskStatus"))
		{
			_taskShouldContinue &= string.CompareOrdinal((string)_outProperties.ExtendedProperties["TaskStatus"], "Completed") != 0;
		}
		else if (_outProperties.ExtendedProperties.Contains(SPBuiltInFieldId.TaskStatus))
		{
			_taskShouldContinue &= string.CompareOrdinal((string)_outProperties.ExtendedProperties[SPBuiltInFieldId.TaskStatus], "Completed") != 0;
		}
		OutProperties = _outProperties;
	}

	private void TaskShouldContinue(object sender, ConditionalEventArgs e)
	{
		e.Result = _taskShouldContinue;
		completeTask1.TaskOutcome = CompletedString;
	}

	private void CreateAssignmentInfo()
	{
		string text = AssignedTo;
		if (Contact.IsPersonXml(text))
		{
			string inputXml = text;
			Contact[] array = Contact.ToContacts(inputXml, __Context.Web);
			if (array.Length >= 1)
			{
				if (array.Length > 1)
				{
					ULS.SendTraceTag(1731355702u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Workflow, (ULSTraceLevel)50, $"CollectDataTask.AssignedTo was detected as a blob of InfoPath PersonXml, but it was decoded to {array.Length} persons instead of the expected 1. The task will be assigned to the first person only.");
				}
				text = array[0].LoginName;
			}
			else
			{
				ULS.SendTraceTag(1731355703u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Workflow, (ULSTraceLevel)50, "CollectDataTask.AssignedTo was detected as a blob of InfoPath PersonXml, but it was decoded to zero persons instead of the expected 1. Nobody will be assigned to the task.");
				text = string.Empty;
			}
		}
		_inProperties.AssignedTo = Helper.ResolveToUserName(__Context, text);
		_inProperties.TaskType = 0;
		_inProperties.Title = Title;
		_inProperties.DueDate = DateTime.MinValue;
		_taskId = Guid.NewGuid();
	}

	private void CreateInProperties(object sender, EventArgs e)
	{
		CreateAssignmentInfo();
		if (InProperties == null)
		{
			return;
		}
		foreach (object key in InProperties.ExtendedProperties.Keys)
		{
			_inProperties.ExtendedProperties[key] = InProperties.ExtendedProperties[key];
		}
	}

	private void GetTaskId(object sender, EventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		TaskId = new SPItemKey(_outProperties.TaskItemId);
	}

	private void InitializeComponent()
	{
		base.CanModifyActivities = true;
		ActivityBind activityBind = new ActivityBind();
		ActivityBind activityBind2 = new ActivityBind();
		ActivityBind activityBind3 = new ActivityBind();
		CodeCondition codeCondition = new CodeCondition();
		ActivityBind activityBind4 = new ActivityBind();
		ActivityBind activityBind5 = new ActivityBind();
		ActivityBind activityBind6 = new ActivityBind();
		ActivityBind activityBind7 = new ActivityBind();
		ActivityBind activityBind8 = new ActivityBind();
		ActivityBind activityBind9 = new ActivityBind();
		ActivityBind activityBind10 = new ActivityBind();
		ActivityBind activityBind11 = new ActivityBind();
		ActivityBind activityBind12 = new ActivityBind();
		ActivityBind activityBind13 = new ActivityBind();
		ActivityBind activityBind14 = new ActivityBind();
		CorrelationToken correlationToken = new CorrelationToken();
		CorrelationToken correlationToken2 = new CorrelationToken();
		CorrelationToken correlationToken3 = new CorrelationToken();
		CorrelationToken correlationToken4 = new CorrelationToken();
		CorrelationToken correlationToken5 = new CorrelationToken();
		CorrelationToken correlationToken6 = new CorrelationToken();
		initializeWorkflow1 = new InitializeWorkflow();
		while1 = new WhileActivity();
		completeTask1 = new CompleteTask();
		onTaskChanged1 = new OnTaskChanged();
		createTaskWithContentType1 = new CreateTaskWithContentType();
		activityBind.Name = "/Parent";
		activityBind.Path = "_corrWorkflow";
		correlationToken.Name = "_corrWorkflow";
		correlationToken.OwnerActivityName = "/Parent";
		initializeWorkflow1.CorrelationToken = correlationToken;
		initializeWorkflow1.Name = "initializeWorkflow1";
		activityBind2.Name = "/Parent";
		activityBind2.Path = "_workflowId";
		initializeWorkflow1.MethodInvoking += CreateInProperties;
		initializeWorkflow1.SetBinding(InitializeWorkflow.WorkflowIdProperty, activityBind2);
		while1.Activities.Add(onTaskChanged1);
		codeCondition.Condition += TaskShouldContinue;
		while1.Condition = codeCondition;
		while1.Name = "while1";
		activityBind4.Name = "/Parent";
		activityBind4.Path = "_corrTask";
		correlationToken3.Name = "_corrTask";
		correlationToken3.OwnerActivityName = "/Parent";
		completeTask1.CorrelationToken = correlationToken3;
		completeTask1.Name = "completeTask1";
		activityBind5.Name = "/Parent";
		activityBind5.Path = "_taskId";
		completeTask1.TaskOutcome = "Completed";
		completeTask1.MethodInvoking += GetTaskId;
		completeTask1.SetBinding(CompleteTask.TaskIdProperty, activityBind5);
		activityBind7.Name = "/Parent/Parent";
		activityBind7.Path = "_outProperties";
		activityBind8.Name = "/Parent/Parent";
		activityBind8.Path = "_inProperties";
		activityBind9.Name = "/Parent/Parent";
		activityBind9.Path = "_corrTask";
		correlationToken5.Name = "_corrTask";
		correlationToken5.OwnerActivityName = "/Parent/Parent";
		onTaskChanged1.CorrelationToken = correlationToken5;
		activityBind10.Name = "/Parent/Parent";
		activityBind10.Path = "_lastExecutor";
		onTaskChanged1.Name = "onTaskChanged1";
		onTaskChanged1.Roles = null;
		activityBind11.Name = "/Parent/Parent";
		activityBind11.Path = "_taskId";
		onTaskChanged1.Invoked += AfterOnTaskChanged;
		onTaskChanged1.SetBinding(OnTaskChanged.TaskIdProperty, activityBind11);
		onTaskChanged1.SetBinding(OnTaskChanged.AfterPropertiesProperty, activityBind7);
		onTaskChanged1.SetBinding(OnTaskChanged.BeforePropertiesProperty, activityBind8);
		onTaskChanged1.SetBinding(OnTaskChanged.ExecutorProperty, activityBind10);
		activityBind12.Name = "/Parent";
		activityBind12.Path = "ContentTypeId";
		correlationToken6.Name = "_corrTask";
		correlationToken6.OwnerActivityName = "/Parent";
		createTaskWithContentType1.CorrelationToken = correlationToken6;
		createTaskWithContentType1.Name = "createTaskWithContentType1";
		activityBind13.Name = "/Parent";
		activityBind13.Path = "_taskId";
		activityBind14.Name = "/Parent";
		activityBind14.Path = "_inProperties";
		createTaskWithContentType1.SetBinding(CreateTaskWithContentType.TaskIdProperty, activityBind13);
		createTaskWithContentType1.SetBinding(CreateTaskWithContentType.TaskPropertiesProperty, activityBind14);
		createTaskWithContentType1.SetBinding(CreateTaskWithContentType.ContentTypeIdProperty, activityBind12);
		base.Activities.Add(initializeWorkflow1);
		base.Activities.Add(createTaskWithContentType1);
		base.Activities.Add(while1);
		base.Activities.Add(completeTask1);
		base.CanModifyActivities = false;
	}
}
