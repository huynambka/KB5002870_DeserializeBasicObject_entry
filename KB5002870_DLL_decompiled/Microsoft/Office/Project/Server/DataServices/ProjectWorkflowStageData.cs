using System;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey(new string[] { "ProjectId", "StageId" })]
[EntitySet("ProjectWorkflowStageDataSet")]
public class ProjectWorkflowStageData : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private DateTime? _LastModifiedDate;

	private int _LCID;

	private string _PhaseDescription;

	private string _PhaseName;

	private Guid _ProjectId;

	private string _ProjectName;

	private DateTime? _StageCompletionDate;

	private string _StageDescription;

	private DateTime? _StageEntryDate;

	private Guid _StageId;

	private string _StageInformation;

	private DateTime? _StageLastSubmittedDate;

	private string _StageName;

	private int _StageOrder;

	private string _StageStateDescription;

	private int _StageStatus;

	private Project _Project;

	public DateTime? LastModifiedDate
	{
		get
		{
			return _LastModifiedDate;
		}
		set
		{
			_LastModifiedDate = value;
			OnPropertyChanged("LastModifiedDate");
		}
	}

	public int LCID
	{
		get
		{
			return _LCID;
		}
		set
		{
			_LCID = value;
			OnPropertyChanged("LCID");
		}
	}

	public string PhaseDescription
	{
		get
		{
			return _PhaseDescription;
		}
		set
		{
			_PhaseDescription = value;
			OnPropertyChanged("PhaseDescription");
		}
	}

	public string PhaseName
	{
		get
		{
			return _PhaseName;
		}
		set
		{
			_PhaseName = value;
			OnPropertyChanged("PhaseName");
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

	public DateTime? StageCompletionDate
	{
		get
		{
			return _StageCompletionDate;
		}
		set
		{
			_StageCompletionDate = value;
			OnPropertyChanged("StageCompletionDate");
		}
	}

	public string StageDescription
	{
		get
		{
			return _StageDescription;
		}
		set
		{
			_StageDescription = value;
			OnPropertyChanged("StageDescription");
		}
	}

	public DateTime? StageEntryDate
	{
		get
		{
			return _StageEntryDate;
		}
		set
		{
			_StageEntryDate = value;
			OnPropertyChanged("StageEntryDate");
		}
	}

	public Guid StageId
	{
		get
		{
			return _StageId;
		}
		set
		{
			_StageId = value;
			OnPropertyChanged("StageId");
		}
	}

	public string StageInformation
	{
		get
		{
			return _StageInformation;
		}
		set
		{
			_StageInformation = value;
			OnPropertyChanged("StageInformation");
		}
	}

	public DateTime? StageLastSubmittedDate
	{
		get
		{
			return _StageLastSubmittedDate;
		}
		set
		{
			_StageLastSubmittedDate = value;
			OnPropertyChanged("StageLastSubmittedDate");
		}
	}

	public string StageName
	{
		get
		{
			return _StageName;
		}
		set
		{
			_StageName = value;
			OnPropertyChanged("StageName");
		}
	}

	public int StageOrder
	{
		get
		{
			return _StageOrder;
		}
		set
		{
			_StageOrder = value;
			OnPropertyChanged("StageOrder");
		}
	}

	public string StageStateDescription
	{
		get
		{
			return _StageStateDescription;
		}
		set
		{
			_StageStateDescription = value;
			OnPropertyChanged("StageStateDescription");
		}
	}

	public int StageStatus
	{
		get
		{
			return _StageStatus;
		}
		set
		{
			_StageStatus = value;
			OnPropertyChanged("StageStatus");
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
