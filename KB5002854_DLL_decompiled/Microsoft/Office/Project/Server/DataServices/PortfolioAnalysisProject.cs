using System;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey(new string[] { "AnalysisId", "ProjectId" })]
[EntitySet("PortfolioAnalysisProjects")]
public class PortfolioAnalysisProject : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private double _AbsolutePriority;

	private Guid _AnalysisId;

	private string _AnalysisName;

	private decimal? _Duration;

	private DateTime? _FinishNoLaterThan;

	private byte? _Locked;

	private DateTime? _OriginalEndDate;

	private DateTime? _OriginalStartDate;

	private double _Priority;

	private Guid _ProjectId;

	private string _ProjectName;

	private DateTime? _StartDate;

	private DateTime? _StartNoEarlierThan;

	private PortfolioAnalysis _Analysis;

	private Project _Project;

	public double AbsolutePriority
	{
		get
		{
			return _AbsolutePriority;
		}
		set
		{
			_AbsolutePriority = value;
			OnPropertyChanged("AbsolutePriority");
		}
	}

	public Guid AnalysisId
	{
		get
		{
			return _AnalysisId;
		}
		set
		{
			_AnalysisId = value;
			OnPropertyChanged("AnalysisId");
		}
	}

	public string AnalysisName
	{
		get
		{
			return _AnalysisName;
		}
		set
		{
			_AnalysisName = value;
			OnPropertyChanged("AnalysisName");
		}
	}

	public decimal? Duration
	{
		get
		{
			return _Duration;
		}
		set
		{
			_Duration = value;
			OnPropertyChanged("Duration");
		}
	}

	public DateTime? FinishNoLaterThan
	{
		get
		{
			return _FinishNoLaterThan;
		}
		set
		{
			_FinishNoLaterThan = value;
			OnPropertyChanged("FinishNoLaterThan");
		}
	}

	public byte? Locked
	{
		get
		{
			return _Locked;
		}
		set
		{
			_Locked = value;
			OnPropertyChanged("Locked");
		}
	}

	public DateTime? OriginalEndDate
	{
		get
		{
			return _OriginalEndDate;
		}
		set
		{
			_OriginalEndDate = value;
			OnPropertyChanged("OriginalEndDate");
		}
	}

	public DateTime? OriginalStartDate
	{
		get
		{
			return _OriginalStartDate;
		}
		set
		{
			_OriginalStartDate = value;
			OnPropertyChanged("OriginalStartDate");
		}
	}

	public double Priority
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

	public DateTime? StartNoEarlierThan
	{
		get
		{
			return _StartNoEarlierThan;
		}
		set
		{
			_StartNoEarlierThan = value;
			OnPropertyChanged("StartNoEarlierThan");
		}
	}

	public PortfolioAnalysis Analysis
	{
		get
		{
			return _Analysis;
		}
		set
		{
			_Analysis = value;
			OnPropertyChanged("Analysis");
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
