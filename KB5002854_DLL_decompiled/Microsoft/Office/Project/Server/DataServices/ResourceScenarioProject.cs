using System;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey(new string[] { "ScenarioId", "ProjectId" })]
[EntitySet("ResourceScenarioProjects")]
public class ResourceScenarioProject : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private double _AbsolutePriority;

	private Guid _AnalysisId;

	private string _AnalysisName;

	private Guid _CostConstraintScenarioId;

	private string _CostConstraintScenarioName;

	private Guid? _ForceAliasLookupTableId;

	private string _ForceAliasLookupTableName;

	private byte _ForceStatus;

	private decimal _HardConstraintValue;

	private DateTime _NewStartDate;

	private double _Priority;

	private Guid _ProjectId;

	private string _ProjectName;

	private decimal _ResourceCost;

	private decimal _ResourceWork;

	private Guid _ScenarioId;

	private string _ScenarioName;

	private byte _Status;

	private Project _Project;

	private PortfolioAnalysis _Analysis;

	private CostConstraintScenario _CostConstraintScenario;

	private ResourceConstraintScenario _ResourceConstraintScenario;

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

	public Guid CostConstraintScenarioId
	{
		get
		{
			return _CostConstraintScenarioId;
		}
		set
		{
			_CostConstraintScenarioId = value;
			OnPropertyChanged("CostConstraintScenarioId");
		}
	}

	public string CostConstraintScenarioName
	{
		get
		{
			return _CostConstraintScenarioName;
		}
		set
		{
			_CostConstraintScenarioName = value;
			OnPropertyChanged("CostConstraintScenarioName");
		}
	}

	public Guid? ForceAliasLookupTableId
	{
		get
		{
			return _ForceAliasLookupTableId;
		}
		set
		{
			_ForceAliasLookupTableId = value;
			OnPropertyChanged("ForceAliasLookupTableId");
		}
	}

	public string ForceAliasLookupTableName
	{
		get
		{
			return _ForceAliasLookupTableName;
		}
		set
		{
			_ForceAliasLookupTableName = value;
			OnPropertyChanged("ForceAliasLookupTableName");
		}
	}

	public byte ForceStatus
	{
		get
		{
			return _ForceStatus;
		}
		set
		{
			_ForceStatus = value;
			OnPropertyChanged("ForceStatus");
		}
	}

	public decimal HardConstraintValue
	{
		get
		{
			return _HardConstraintValue;
		}
		set
		{
			_HardConstraintValue = value;
			OnPropertyChanged("HardConstraintValue");
		}
	}

	public DateTime NewStartDate
	{
		get
		{
			return _NewStartDate;
		}
		set
		{
			_NewStartDate = value;
			OnPropertyChanged("NewStartDate");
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

	public decimal ResourceCost
	{
		get
		{
			return _ResourceCost;
		}
		set
		{
			_ResourceCost = value;
			OnPropertyChanged("ResourceCost");
		}
	}

	public decimal ResourceWork
	{
		get
		{
			return _ResourceWork;
		}
		set
		{
			_ResourceWork = value;
			OnPropertyChanged("ResourceWork");
		}
	}

	public Guid ScenarioId
	{
		get
		{
			return _ScenarioId;
		}
		set
		{
			_ScenarioId = value;
			OnPropertyChanged("ScenarioId");
		}
	}

	public string ScenarioName
	{
		get
		{
			return _ScenarioName;
		}
		set
		{
			_ScenarioName = value;
			OnPropertyChanged("ScenarioName");
		}
	}

	public byte Status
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

	public CostConstraintScenario CostConstraintScenario
	{
		get
		{
			return _CostConstraintScenario;
		}
		set
		{
			_CostConstraintScenario = value;
			OnPropertyChanged("CostConstraintScenario");
		}
	}

	public ResourceConstraintScenario ResourceConstraintScenario
	{
		get
		{
			return _ResourceConstraintScenario;
		}
		set
		{
			_ResourceConstraintScenario = value;
			OnPropertyChanged("ResourceConstraintScenario");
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
