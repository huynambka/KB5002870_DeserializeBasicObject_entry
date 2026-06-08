using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Services.Client;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey("ScenarioId")]
[EntitySet("CostConstraintScenarios")]
public class CostConstraintScenario : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private Guid _AnalysisId;

	private string _AnalysisName;

	private Guid? _CreatedByResourceId;

	private string _CreatedByResourceName;

	private DateTime _CreatedDate;

	private Guid? _ModifiedByResourceId;

	private string _ModifiedByResourceName;

	private DateTime _ModifiedDate;

	private string _ScenarioDescription;

	private Guid _ScenarioId;

	private string _ScenarioName;

	private decimal? _SelectedProjectsCost;

	private double? _SelectedProjectsPriority;

	private decimal? _UnselectedProjectsCost;

	private double? _UnselectedProjectsPriority;

	private bool _UseDependencies;

	private Resource _CreatedByResource;

	private Resource _ModifiedByResource;

	private PortfolioAnalysis _Analysis;

	private DataServiceCollection<ResourceConstraintScenario> _ResourceConstraintScenarios = new DataServiceCollection<ResourceConstraintScenario>((IEnumerable<ResourceConstraintScenario>)null, (TrackingMode)0);

	private DataServiceCollection<CostScenarioProject> _CostScenarioProjects = new DataServiceCollection<CostScenarioProject>((IEnumerable<CostScenarioProject>)null, (TrackingMode)0);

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

	public Guid? CreatedByResourceId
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

	public Guid? ModifiedByResourceId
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

	public decimal? SelectedProjectsCost
	{
		get
		{
			return _SelectedProjectsCost;
		}
		set
		{
			_SelectedProjectsCost = value;
			OnPropertyChanged("SelectedProjectsCost");
		}
	}

	public double? SelectedProjectsPriority
	{
		get
		{
			return _SelectedProjectsPriority;
		}
		set
		{
			_SelectedProjectsPriority = value;
			OnPropertyChanged("SelectedProjectsPriority");
		}
	}

	public decimal? UnselectedProjectsCost
	{
		get
		{
			return _UnselectedProjectsCost;
		}
		set
		{
			_UnselectedProjectsCost = value;
			OnPropertyChanged("UnselectedProjectsCost");
		}
	}

	public double? UnselectedProjectsPriority
	{
		get
		{
			return _UnselectedProjectsPriority;
		}
		set
		{
			_UnselectedProjectsPriority = value;
			OnPropertyChanged("UnselectedProjectsPriority");
		}
	}

	public bool UseDependencies
	{
		get
		{
			return _UseDependencies;
		}
		set
		{
			_UseDependencies = value;
			OnPropertyChanged("UseDependencies");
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

	public DataServiceCollection<ResourceConstraintScenario> ResourceConstraintScenarios
	{
		get
		{
			return _ResourceConstraintScenarios;
		}
		set
		{
			_ResourceConstraintScenarios = value;
			OnPropertyChanged("ResourceConstraintScenarios");
		}
	}

	public DataServiceCollection<CostScenarioProject> CostScenarioProjects
	{
		get
		{
			return _CostScenarioProjects;
		}
		set
		{
			_CostScenarioProjects = value;
			OnPropertyChanged("CostScenarioProjects");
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
