using System;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey(new string[] { "ProjectId", "IssueId", "TaskId", "RelationshipType" })]
[EntitySet("IssueTaskAssociations")]
public class IssueTaskAssociation : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private Guid _IssueId;

	private Guid _ProjectId;

	private string _ProjectName;

	private Guid _RelatedProjectId;

	private string _RelatedProjectName;

	private int _RelationshipType;

	private Guid _TaskId;

	private string _TaskName;

	private string _Title;

	private Issue _Issue;

	private Task _Task;

	private Project _Project;

	private Project _RelatedProject;

	public Guid IssueId
	{
		get
		{
			return _IssueId;
		}
		set
		{
			_IssueId = value;
			OnPropertyChanged("IssueId");
		}
	}

	public Guid ProjectId
	{
		get
		{
			return _ProjectId;
		}
		set
		{
			_ProjectId = value;
			OnPropertyChanged("ProjectId");
		}
	}

	public string ProjectName
	{
		get
		{
			return _ProjectName;
		}
		set
		{
			_ProjectName = value;
			OnPropertyChanged("ProjectName");
		}
	}

	public Guid RelatedProjectId
	{
		get
		{
			return _RelatedProjectId;
		}
		set
		{
			_RelatedProjectId = value;
			OnPropertyChanged("RelatedProjectId");
		}
	}

	public string RelatedProjectName
	{
		get
		{
			return _RelatedProjectName;
		}
		set
		{
			_RelatedProjectName = value;
			OnPropertyChanged("RelatedProjectName");
		}
	}

	public int RelationshipType
	{
		get
		{
			return _RelationshipType;
		}
		set
		{
			_RelationshipType = value;
			OnPropertyChanged("RelationshipType");
		}
	}

	public Guid TaskId
	{
		get
		{
			return _TaskId;
		}
		set
		{
			_TaskId = value;
			OnPropertyChanged("TaskId");
		}
	}

	public string TaskName
	{
		get
		{
			return _TaskName;
		}
		set
		{
			_TaskName = value;
			OnPropertyChanged("TaskName");
		}
	}

	public string Title
	{
		get
		{
			return _Title;
		}
		set
		{
			_Title = value;
			OnPropertyChanged("Title");
		}
	}

	public Issue Issue
	{
		get
		{
			return _Issue;
		}
		set
		{
			_Issue = value;
			OnPropertyChanged("Issue");
		}
	}

	public Task Task
	{
		get
		{
			return _Task;
		}
		set
		{
			_Task = value;
			OnPropertyChanged("Task");
		}
	}

	public Project Project
	{
		get
		{
			return _Project;
		}
		set
		{
			_Project = value;
			OnPropertyChanged("Project");
		}
	}

	public Project RelatedProject
	{
		get
		{
			return _RelatedProject;
		}
		set
		{
			_RelatedProject = value;
			OnPropertyChanged("RelatedProject");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged(string property)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(property));
		}
	}
}
