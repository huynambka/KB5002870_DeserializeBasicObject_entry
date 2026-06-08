using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Services.Client;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey(new string[] { "ProjectId", "DeliverableId" })]
[EntitySet("Deliverables")]
public class Deliverable : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private string _CreateByResource;

	private DateTime? _CreatedDate;

	private Guid _DeliverableId;

	private string _Description;

	private DateTime? _FinishDate;

	private bool _IsFolder;

	private string _ItemRelativeUrlPath;

	private string _ModifiedByResource;

	private DateTime? _ModifiedDate;

	private Guid _ProjectId;

	private string _ProjectName;

	private DateTime? _StartDate;

	private string _Title;

	private DataServiceCollection<Project> _DependentProjects = new DataServiceCollection<Project>((IEnumerable<Project>)null, (TrackingMode)0);

	private DataServiceCollection<Task> _DependentTasks = new DataServiceCollection<Task>((IEnumerable<Task>)null, (TrackingMode)0);

	private DataServiceCollection<Project> _ParentProjects = new DataServiceCollection<Project>((IEnumerable<Project>)null, (TrackingMode)0);

	private DataServiceCollection<Task> _ParentTasks = new DataServiceCollection<Task>((IEnumerable<Task>)null, (TrackingMode)0);

	private Project _Project;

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

	public Guid DeliverableId
	{
		get
		{
			return _DeliverableId;
		}
		set
		{
			_DeliverableId = value;
			OnPropertyChanged("DeliverableId");
		}
	}

	public string Description
	{
		get
		{
			return _Description;
		}
		set
		{
			_Description = value;
			OnPropertyChanged("Description");
		}
	}

	public DateTime? FinishDate
	{
		get
		{
			return _FinishDate;
		}
		set
		{
			_FinishDate = value;
			OnPropertyChanged("FinishDate");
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

	public DateTime? StartDate
	{
		get
		{
			return _StartDate;
		}
		set
		{
			_StartDate = value;
			OnPropertyChanged("StartDate");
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

	public DataServiceCollection<Project> DependentProjects
	{
		get
		{
			return _DependentProjects;
		}
		set
		{
			_DependentProjects = value;
			OnPropertyChanged("DependentProjects");
		}
	}

	public DataServiceCollection<Task> DependentTasks
	{
		get
		{
			return _DependentTasks;
		}
		set
		{
			_DependentTasks = value;
			OnPropertyChanged("DependentTasks");
		}
	}

	public DataServiceCollection<Project> ParentProjects
	{
		get
		{
			return _ParentProjects;
		}
		set
		{
			_ParentProjects = value;
			OnPropertyChanged("ParentProjects");
		}
	}

	public DataServiceCollection<Task> ParentTasks
	{
		get
		{
			return _ParentTasks;
		}
		set
		{
			_ParentTasks = value;
			OnPropertyChanged("ParentTasks");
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

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged(string property)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(property));
		}
	}
}
