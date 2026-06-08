using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Workflow.Activities;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

[ToolboxItem(false)]
public class GroupAssignedTask : SequenceActivity
{
	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(GroupAssignedTask));

	public static DependencyProperty TitleProperty = DependencyProperty.Register("Title", typeof(string), typeof(GroupAssignedTask));

	public static DependencyProperty AssignedToProperty = DependencyProperty.Register("AssignedTo", typeof(ArrayList), typeof(GroupAssignedTask));

	public static DependencyProperty ContentTypeIdProperty = DependencyProperty.Register("ContentTypeId", typeof(string), typeof(GroupAssignedTask));

	private string _fullAssignTo;

	private int _outputId = 0;

	private CollectDataTask CollectDataTask1;

	private ReplicatorActivity replicatorGroupAssignedTask;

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

	public GroupAssignedTask()
	{
		InitializeComponent();
	}

	private void CreateFullAssignTo()
	{
		ArrayList arrayList = new ArrayList();
		foreach (string item2 in AssignedTo)
		{
			if (!Contact.IsPersonXml(item2))
			{
				arrayList.Add(item2);
				continue;
			}
			Contact[] array = Contact.ToContacts(item2, __Context.Web);
			Contact[] array2 = array;
			foreach (Contact contact in array2)
			{
				arrayList.Add(contact.LoginName);
			}
		}
		AssignedTo = arrayList;
		StringBuilder stringBuilder = new StringBuilder();
		List<string> list = new List<string>();
		for (int j = 0; j < AssignedTo.Count; j++)
		{
			if (AssignedTo[j] != null)
			{
				string[] array3 = AssignedTo[j].ToString().Split(';');
				string[] array4 = array3;
				foreach (string item in array4)
				{
					list.Add(item);
				}
			}
			else
			{
				list.Add(string.Empty);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			if (j > 0)
			{
				stringBuilder.Append(";");
			}
			if (list[j] != null)
			{
				stringBuilder.Append(Helper.ResolveToUserName(__Context, list[j].ToString()));
			}
			else
			{
				stringBuilder.Append(string.Empty);
			}
		}
		_fullAssignTo = stringBuilder.ToString();
	}

	private void replicatorGroupAssignedTask_ChildInitialized(object sender, ReplicatorChildEventArgs e)
	{
		CollectDataTask collectDataTask = e.Activity as CollectDataTask;
		if (e.InstanceData != null)
		{
			collectDataTask.AssignedTo = e.InstanceData.ToString();
		}
	}

	private void replicatorGroupAssignedTask_Initialized(object sender, EventArgs e)
	{
		ReplicatorActivity replicatorActivity = sender as ReplicatorActivity;
		replicatorActivity.ExecutionType = ExecutionType.Parallel;
		CreateFullAssignTo();
		string[] array = _fullAssignTo.Split(';');
		string[] array2 = array;
		foreach (string value in array2)
		{
			replicatorGroupAssignedTask.CurrentChildData.Add(value);
		}
	}

	private void replicatorGroupAssignedTask_ChildCompleted(object sender, ReplicatorChildEventArgs e)
	{
		if (e.Activity is CollectDataTask collectDataTask)
		{
			_outputId = collectDataTask.TaskId;
		}
	}

	private void replicatorGroupAssignedTask_Completed(object sender, EventArgs e)
	{
	}

	private void InitializeComponent()
	{
		base.CanModifyActivities = true;
		ActivityBind activityBind = new ActivityBind();
		ActivityBind activityBind2 = new ActivityBind();
		ActivityBind activityBind3 = new ActivityBind();
		replicatorGroupAssignedTask = new ReplicatorActivity();
		CollectDataTask1 = new CollectDataTask();
		replicatorGroupAssignedTask.Activities.Add(CollectDataTask1);
		replicatorGroupAssignedTask.ExecutionType = ExecutionType.Parallel;
		replicatorGroupAssignedTask.Name = "replicatorGroupAssignedTask";
		replicatorGroupAssignedTask.ChildInitialized += replicatorGroupAssignedTask_ChildInitialized;
		replicatorGroupAssignedTask.Initialized += replicatorGroupAssignedTask_Initialized;
		replicatorGroupAssignedTask.ChildCompleted += replicatorGroupAssignedTask_ChildCompleted;
		replicatorGroupAssignedTask.Completed += replicatorGroupAssignedTask_Completed;
		activityBind.Name = "GroupAssignedTask";
		activityBind.Path = "__Context";
		CollectDataTask1.AssignedTo = null;
		activityBind2.Name = "GroupAssignedTask";
		activityBind2.Path = "ContentTypeId";
		CollectDataTask1.InProperties = null;
		CollectDataTask1.Name = "CollectDataTask1";
		CollectDataTask1.OutProperties = null;
		CollectDataTask1.TaskId = 0;
		CollectDataTask1.AssignedTo = string.Empty;
		activityBind3.Name = "GroupAssignedTask";
		activityBind3.Path = "Title";
		CollectDataTask1.SetBinding(CollectDataTask.__ContextProperty, activityBind);
		CollectDataTask1.SetBinding(CollectDataTask.ContentTypeIdProperty, activityBind2);
		CollectDataTask1.SetBinding(CollectDataTask.TitleProperty, activityBind3);
		base.Activities.Add(replicatorGroupAssignedTask);
		base.Name = "GroupAssignedTask";
		base.CanModifyActivities = false;
	}
}
