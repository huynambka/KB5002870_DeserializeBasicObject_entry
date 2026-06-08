using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Services.Client;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey(new string[] { "ProjectId", "IssueId" })]
[EntitySet("Issues")]
public class Issue : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private string _AssignedToResource;

	private string _Category;

	private string _CreateByResource;

	private DateTime? _CreatedDate;

	private string _Discussion;

	private DateTime? _DueDate;

	private bool _IsFolder;

	private Guid _IssueId;

	private string _ItemRelativeUrlPath;

	private string _ModifiedByResource;

	private DateTime? _ModifiedDate;

	private int? _NumberOfAttachments;

	private string _Owner;

	private string _Priority;

	private Guid _ProjectId;

	private string _ProjectName;

	private string _Resolution;

	private string _Status;

	private string _Title;

	private Project _Project;

	private DataServiceCollection<Risk> _RelatedRisks = new DataServiceCollection<Risk>((IEnumerable<Risk>)null, (TrackingMode)0);

	private DataServiceCollection<Task> _Tasks = new DataServiceCollection<Task>((IEnumerable<Task>)null, (TrackingMode)0);

	private DataServiceCollection<Issue> _SubIssues = new DataServiceCollection<Issue>((IEnumerable<Issue>)null, (TrackingMode)0);

	public string AssignedToResource
	{
		get
		{
			return _AssignedToResource;
		}
		set
		{
			_AssignedToResource = value;
			OnPropertyChanged("AssignedToResource");
		}
	}

	public string Category
	{
		get
		{
			return _Category;
		}
		set
		{
			_Category = value;
			OnPropertyChanged("Category");
		}
	}

	public string CreateByResource
	{
		get
		{
			return _CreateByResource;
		}
		set
		{
			_CreateByResource = value;
			OnPropertyChanged("CreateByResource");
		}
	}

	public DateTime? CreatedDate
	{
		get
		{
			return _CreatedDate;
		}
		set
		{
			_CreatedDate = value;
			OnPropertyChanged("CreatedDate");
		}
	}

	public string Discussion
	{
		get
		{
			return _Discussion;
		}
		set
		{
			_Discussion = value;
			OnPropertyChanged("Discussion");
		}
	}

	public DateTime? DueDate
	{
		get
		{
			return _DueDate;
		}
		set
		{
			_DueDate = value;
			OnPropertyChanged("DueDate");
		}
	}

	public bool IsFolder
	{
		get
		{
			return _IsFolder;
		}
		set
		{
			_IsFolder = value;
			OnPropertyChanged("IsFolder");
		}
	}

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

	public string ItemRelativeUrlPath
	{
		get
		{
			return _ItemRelativeUrlPath;
		}
		set
		{
			_ItemRelativeUrlPath = value;
			OnPropertyChanged("ItemRelativeUrlPath");
		}
	}

	public string ModifiedByResource
	{
		get
		{
			return _ModifiedByResource;
		}
		set
		{
			_ModifiedByResource = value;
			OnPropertyChanged("ModifiedByResource");
		}
	}

	public DateTime? ModifiedDate
	{
		get
		{
			return _ModifiedDate;
		}
		set
		{
			_ModifiedDate = value;
			OnPropertyChanged("ModifiedDate");
		}
	}

	public int? NumberOfAttachments
	{
		get
		{
			return _NumberOfAttachments;
		}
		set
		{
			_NumberOfAttachments = value;
			OnPropertyChanged("NumberOfAttachments");
		}
	}

	public string Owner
	{
		get
		{
			return _Owner;
		}
		set
		{
			_Owner = value;
			OnPropertyChanged("Owner");
		}
	}

	public string Priority
	{
		get
		{
			return _Priority;
		}
		set
		{
			_Priority = value;
			OnPropertyChanged("Priority");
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

	public string Resolution
	{
		get
		{
			return _Resolution;
		}
		set
		{
			_Resolution = value;
			OnPropertyChanged("Resolution");
		}
	}

	public string Status
	{
		get
		{
			return _Status;
		}
		set
		{
			_Status = value;
			OnPropertyChanged("Status");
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

	public DataServiceCollection<Risk> RelatedRisks
	{
		get
		{
			return _RelatedRisks;
		}
		set
		{
			_RelatedRisks = value;
			OnPropertyChanged("RelatedRisks");
		}
	}

	public DataServiceCollection<Task> Tasks
	{
		get
		{
			return _Tasks;
		}
		set
		{
			_Tasks = value;
			OnPropertyChanged("Tasks");
		}
	}

	public DataServiceCollection<Issue> SubIssues
	{
		get
		{
			return _SubIssues;
		}
		set
		{
			_SubIssues = value;
			OnPropertyChanged("SubIssues");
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
