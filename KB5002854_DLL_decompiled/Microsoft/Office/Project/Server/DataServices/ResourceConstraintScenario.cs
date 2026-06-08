using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Services.Client;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey("ScenarioId")]
[EntitySet("ResourceConstraintScenarios")]
public class ResourceConstraintScenario : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private decimal _AllocationThreshold;

	private Guid _AnalysisId;

	private string _AnalysisName;

	private byte _ConstraintType;

	private decimal _ConstraintValue;

	private Guid _CostConstraintScenarioId;

	private string _CostConstraintScenarioName;

	private Guid _CreatedByResourceId;

	private string _CreatedByResourceName;

	private DateTime _CreatedDate;

	private bool _EnforceProjectDependencies;

	private bool _EnforceSchedulingConstraints;

	private byte _HiringType;

	private Guid _ModifiedByResourceId;

	private string _ModifiedByResourceName;

	private DateTime _ModifiedDate;

	private byte _RateTable;

	private string _ScenarioDescription;

	private Guid _ScenarioId;

	private string _ScenarioName;

	private Resource _CreatedByResource;

	private Resource _ModifiedByResource;

	private PortfolioAnalysis _Analysis;

	private CostConstraintScenario _CostConstraintScenario;

	private DataServiceCollection<ResourceScenarioProject> _ResourceScenarioProjects = new DataServiceCollection<ResourceScenarioProject>((IEnumerable<ResourceScenarioProject>)null, (TrackingMode)0);

	public decimal AllocationThreshold
	{
		get
		{
			return _AllocationThreshold;
		}
		set
		{
			_AllocationThreshold = value;
			OnPropertyChanged("AllocationThreshold");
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

	public byte ConstraintType
	{
		get
		{
			return _ConstraintType;
		}
		set
		{
			_ConstraintType = value;
			OnPropertyChanged("ConstraintType");
		}
	}

	public decimal ConstraintValue
	{
		get
		{
			return _ConstraintValue;
		}
		set
		{
			_ConstraintValue = value;
			OnPropertyChanged("ConstraintValue");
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

	public Guid CreatedByResourceId
	{
		get
		{
			return _CreatedByResourceId;
		}
		set
		{
			_CreatedByResourceId = value;
			OnPropertyChanged("CreatedByResourceId");
		}
	}

	public string CreatedByResourceName
	{
		get
		{
			return _CreatedByResourceName;
		}
		set
		{
			_CreatedByResourceName = value;
			OnPropertyChanged("CreatedByResourceName");
		}
	}

	public DateTime CreatedDate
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

	public bool EnforceProjectDependencies
	{
		get
		{
			return _EnforceProjectDependencies;
		}
		set
		{
			_EnforceProjectDependencies = value;
			OnPropertyChanged("EnforceProjectDependencies");
		}
	}

	public bool EnforceSchedulingConstraints
	{
		get
		{
			return _EnforceSchedulingConstraints;
		}
		set
		{
			_EnforceSchedulingConstraints = value;
			OnPropertyChanged("EnforceSchedulingConstraints");
		}
	}

	public byte HiringType
	{
		get
		{
			return _HiringType;
		}
		set
		{
			_HiringType = value;
			OnPropertyChanged("HiringType");
		}
	}

	public Guid ModifiedByResourceId
	{
		get
		{
			return _ModifiedByResourceId;
		}
		set
		{
			_ModifiedByResourceId = value;
			OnPropertyChanged("ModifiedByResourceId");
		}
	}

	public string ModifiedByResourceName
	{
		get
		{
			return _ModifiedByResourceName;
		}
		set
		{
			_ModifiedByResourceName = value;
			OnPropertyChanged("ModifiedByResourceName");
		}
	}

	public DateTime ModifiedDate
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

	public byte RateTable
	{
		get
		{
			return _RateTable;
		}
		set
		{
			_RateTable = value;
			OnPropertyChanged("RateTable");
		}
	}

	public string ScenarioDescription
	{
		get
		{
			return _ScenarioDescription;
		}
		set
		{
			_ScenarioDescription = value;
			OnPropertyChanged("ScenarioDescription");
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

	public Resource CreatedByResource
	{
		get
		{
			return _CreatedByResource;
		}
		set
		{
			_CreatedByResource = value;
			OnPropertyChanged("CreatedByResource");
		}
	}

	public Resource ModifiedByResource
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

	public DataServiceCollection<ResourceScenarioProject> ResourceScenarioProjects
	{
		get
		{
			return _ResourceScenarioProjects;
		}
		set
		{
			_ResourceScenarioProjects = value;
			OnPropertyChanged("ResourceScenarioProjects");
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
