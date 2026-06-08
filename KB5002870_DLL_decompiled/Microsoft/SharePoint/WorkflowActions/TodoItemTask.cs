using System.Collections;
using System.ComponentModel;
using System.Workflow.Activities;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

[ToolboxItem(false)]
public class TodoItemTask : SequenceActivity
{
	public static DependencyProperty ContentTypeIdProperty = DependencyProperty.Register("ContentTypeId", typeof(string), typeof(TodoItemTask));

	public static DependencyProperty TitleProperty = DependencyProperty.Register("Title", typeof(string), typeof(TodoItemTask));

	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(TodoItemTask));

	public static DependencyProperty AssignedToProperty = DependencyProperty.Register("AssignedTo", typeof(ArrayList), typeof(TodoItemTask));

	private GroupAssignedTask groupAssignedTask1;

	[Browsable(false)]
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

	[Browsable(false)]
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

	[Browsable(false)]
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

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[ValidationOption(ValidationOption.Required)]
	public ArrayList AssignedTo
	{
		get
		{
			return (ArrayList)GetValue(AssignedToProperty);
		}
		set
		{
			SetValue(AssignedToProperty, value);
		}
	}

	public TodoItemTask()
	{
		InitializeComponent();
	}

	private void InitializeComponent()
	{
		base.CanModifyActivities = true;
		ActivityBind activityBind = new ActivityBind();
		ActivityBind activityBind2 = new ActivityBind();
		ActivityBind activityBind3 = new ActivityBind();
		ActivityBind activityBind4 = new ActivityBind();
		groupAssignedTask1 = new GroupAssignedTask();
		activityBind.Name = "TodoItemTask";
		activityBind.Path = "__Context";
		groupAssignedTask1.AssignedTo = null;
		activityBind2.Name = "TodoItemTask";
		activityBind2.Path = "ContentTypeId";
		groupAssignedTask1.Name = "groupAssignedTask1";
		activityBind3.Name = "TodoItemTask";
		activityBind3.Path = "Title";
		activityBind4.Name = "TodoItemTask";
		activityBind4.Path = "AssignedTo";
		groupAssignedTask1.SetBinding(GroupAssignedTask.ContentTypeIdProperty, activityBind2);
		groupAssignedTask1.SetBinding(GroupAssignedTask.TitleProperty, activityBind3);
		groupAssignedTask1.SetBinding(GroupAssignedTask.__ContextProperty, activityBind);
		groupAssignedTask1.SetBinding(GroupAssignedTask.AssignedToProperty, activityBind4);
		base.Activities.Add(groupAssignedTask1);
		base.Name = "TodoItemTask";
		base.CanModifyActivities = false;
	}
}
