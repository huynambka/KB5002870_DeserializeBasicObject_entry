using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Services.Client;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey("AnalysisId")]
[EntitySet("PortfolioAnalyses")]
public class PortfolioAnalysis : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private Guid? _AlternateProjectEndDateCustomFieldId;

	private string _AlternateProjectEndDateCustomFieldName;

	private Guid? _AlternateProjectStartDateCustomFieldId;

	private string _AlternateProjectStartDateCustomFieldName;

	private string _AnalysisDescription;

	private Guid _AnalysisId;

	private string _AnalysisName;

	private int _AnalysisType;

	private byte _BookingType;

	private Guid? _CreatedByResourceId;

	private string _CreatedByResourceName;

	private DateTime _CreatedDate;

	private Guid? _DepartmentId;

	private string _DepartmentName;

	private bool? _FilterResourcesByDepartment;

	private bool? _FilterResourcesByRBS;

	private Guid? _FilterResourcesByRBSValueId;

	private string _FilterResourcesByRBSValueText;

	private Guid? _ForcedInAliasLookupTableId;

	private string _ForcedInAliasLookupTableName;

	private Guid? _ForcedOutAliasLookupTableId;

	private string _ForcedOutAliasLookupTableName;

	private Guid _HardConstraintCustomFieldId;

	private string _HardConstraintCustomFieldName;

	private Guid? _ModifiedByResourceId;

	private string _ModifiedByResourceName;

	private DateTime _ModifiedDate;

	private DateTime? _PlanningHorizonEndDate;

	private DateTime? _PlanningHorizonStartDate;

	private Guid? _PrioritizationId;

	private string _PrioritizationName;

	private int _PrioritizationType;

	private Guid? _RoleCustomFieldId;

	private string _RoleCustomFieldName;

	private byte _TimeScale;

	private bool? _UseAlternateProjectDatesForResourcePlans;

	private Resource _CreatedByResource;

	private Resource _ModifiedByResource;

	private Prioritization _Prioritization;

	private DataServiceCollection<PortfolioAnalysisProject> _AnalysisProjects = new DataServiceCollection<PortfolioAnalysisProject>((IEnumerable<PortfolioAnalysisProject>)null, (TrackingMode)0);

	private DataServiceCollection<CostConstraintScenario> _CostConstraintScenarios = new DataServiceCollection<CostConstraintScenario>((IEnumerable<CostConstraintScenario>)null, (TrackingMode)0);

	private DataServiceCollection<ResourceConstraintScenario> _ResourceConstraintScenarios = new DataServiceCollection<ResourceConstraintScenario>((IEnumerable<ResourceConstraintScenario>)null, (TrackingMode)0);

	public Guid? AlternateProjectEndDateCustomFieldId
	{
		get
		{
			return _AlternateProjectEndDateCustomFieldId;
		}
		set
		{
			_AlternateProjectEndDateCustomFieldId = value;
			OnPropertyChanged("AlternateProjectEndDateCustomFieldId");
		}
	}

	public string AlternateProjectEndDateCustomFieldName
	{
		get
		{
			return _AlternateProjectEndDateCustomFieldName;
		}
		set
		{
			_AlternateProjectEndDateCustomFieldName = value;
			OnPropertyChanged("AlternateProjectEndDateCustomFieldName");
		}
	}

	public Guid? AlternateProjectStartDateCustomFieldId
	{
		get
		{
			return _AlternateProjectStartDateCustomFieldId;
		}
		set
		{
			_AlternateProjectStartDateCustomFieldId = value;
			OnPropertyChanged("AlternateProjectStartDateCustomFieldId");
		}
	}

	public string AlternateProjectStartDateCustomFieldName
	{
		get
		{
			return _AlternateProjectStartDateCustomFieldName;
		}
		set
		{
			_AlternateProjectStartDateCustomFieldName = value;
			OnPropertyChanged("AlternateProjectStartDateCustomFieldName");
		}
	}

	public string AnalysisDescription
	{
		get
		{
			return _AnalysisDescription;
		}
		set
		{
			_AnalysisDescription = value;
			OnPropertyChanged("AnalysisDescription");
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

	public int AnalysisType
	{
		get
		{
			return _AnalysisType;
		}
		set
		{
			_AnalysisType = value;
			OnPropertyChanged("AnalysisType");
		}
	}

	public byte BookingType
	{
		get
		{
			return _BookingType;
		}
		set
		{
			_BookingType = value;
			OnPropertyChanged("BookingType");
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

	public Guid? DepartmentId
	{
		get
		{
			return _DepartmentId;
		}
		set
		{
			_DepartmentId = value;
			OnPropertyChanged("DepartmentId");
		}
	}

	public string DepartmentName
	{
		get
		{
			return _DepartmentName;
		}
		set
		{
			_DepartmentName = value;
			OnPropertyChanged("DepartmentName");
		}
	}

	public bool? FilterResourcesByDepartment
	{
		get
		{
			return _FilterResourcesByDepartment;
		}
		set
		{
			_FilterResourcesByDepartment = value;
			OnPropertyChanged("FilterResourcesByDepartment");
		}
	}

	public bool? FilterResourcesByRBS
	{
		get
		{
			return _FilterResourcesByRBS;
		}
		set
		{
			_FilterResourcesByRBS = value;
			OnPropertyChanged("FilterResourcesByRBS");
		}
	}

	public Guid? FilterResourcesByRBSValueId
	{
		get
		{
			return _FilterResourcesByRBSValueId;
		}
		set
		{
			_FilterResourcesByRBSValueId = value;
			OnPropertyChanged("FilterResourcesByRBSValueId");
		}
	}

	public string FilterResourcesByRBSValueText
	{
		get
		{
			return _FilterResourcesByRBSValueText;
		}
		set
		{
			_FilterResourcesByRBSValueText = value;
			OnPropertyChanged("FilterResourcesByRBSValueText");
		}
	}

	public Guid? ForcedInAliasLookupTableId
	{
		get
		{
			return _ForcedInAliasLookupTableId;
		}
		set
		{
			_ForcedInAliasLookupTableId = value;
			OnPropertyChanged("ForcedInAliasLookupTableId");
		}
	}

	public string ForcedInAliasLookupTableName
	{
		get
		{
			return _ForcedInAliasLookupTableName;
		}
		set
		{
			_ForcedInAliasLookupTableName = value;
			OnPropertyChanged("ForcedInAliasLookupTableName");
		}
	}

	public Guid? ForcedOutAliasLookupTableId
	{
		get
		{
			return _ForcedOutAliasLookupTableId;
		}
		set
		{
			_ForcedOutAliasLookupTableId = value;
			OnPropertyChanged("ForcedOutAliasLookupTableId");
		}
	}

	public string ForcedOutAliasLookupTableName
	{
		get
		{
			return _ForcedOutAliasLookupTableName;
		}
		set
		{
			_ForcedOutAliasLookupTableName = value;
			OnPropertyChanged("ForcedOutAliasLookupTableName");
		}
	}

	public Guid HardConstraintCustomFieldId
	{
		get
		{
			return _HardConstraintCustomFieldId;
		}
		set
		{
			_HardConstraintCustomFieldId = value;
			OnPropertyChanged("HardConstraintCustomFieldId");
		}
	}

	public string HardConstraintCustomFieldName
	{
		get
		{
			return _HardConstraintCustomFieldName;
		}
		set
		{
			_HardConstraintCustomFieldName = value;
			OnPropertyChanged("HardConstraintCustomFieldName");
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

	public DateTime? PlanningHorizonEndDate
	{
		get
		{
			return _PlanningHorizonEndDate;
		}
		set
		{
			_PlanningHorizonEndDate = value;
			OnPropertyChanged("PlanningHorizonEndDate");
		}
	}

	public DateTime? PlanningHorizonStartDate
	{
		get
		{
			return _PlanningHorizonStartDate;
		}
		set
		{
			_PlanningHorizonStartDate = value;
			OnPropertyChanged("PlanningHorizonStartDate");
		}
	}

	public Guid? PrioritizationId
	{
		get
		{
			return _PrioritizationId;
		}
		set
		{
			_PrioritizationId = value;
			OnPropertyChanged("PrioritizationId");
		}
	}

	public string PrioritizationName
	{
		get
		{
			return _PrioritizationName;
		}
		set
		{
			_PrioritizationName = value;
			OnPropertyChanged("PrioritizationName");
		}
	}

	public int PrioritizationType
	{
		get
		{
			return _PrioritizationType;
		}
		set
		{
			_PrioritizationType = value;
			OnPropertyChanged("PrioritizationType");
		}
	}

	public Guid? RoleCustomFieldId
	{
		get
		{
			return _RoleCustomFieldId;
		}
		set
		{
			_RoleCustomFieldId = value;
			OnPropertyChanged("RoleCustomFieldId");
		}
	}

	public string RoleCustomFieldName
	{
		get
		{
			return _RoleCustomFieldName;
		}
		set
		{
			_RoleCustomFieldName = value;
			OnPropertyChanged("RoleCustomFieldName");
		}
	}

	public byte TimeScale
	{
		get
		{
			return _TimeScale;
		}
		set
		{
			_TimeScale = value;
			OnPropertyChanged("TimeScale");
		}
	}

	public bool? UseAlternateProjectDatesForResourcePlans
	{
		get
		{
			return _UseAlternateProjectDatesForResourcePlans;
		}
		set
		{
			_UseAlternateProjectDatesForResourcePlans = value;
			OnPropertyChanged("UseAlternateProjectDatesForResourcePlans");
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

	public Prioritization Prioritization
	{
		get
		{
			return _Prioritization;
		}
		set
		{
			_Prioritization = value;
			OnPropertyChanged("Prioritization");
		}
	}

	public DataServiceCollection<PortfolioAnalysisProject> AnalysisProjects
	{
		get
		{
			return _AnalysisProjects;
		}
		set
		{
			_AnalysisProjects = value;
			OnPropertyChanged("AnalysisProjects");
		}
	}

	public DataServiceCollection<CostConstraintScenario> CostConstraintScenarios
	{
		get
		{
			return _CostConstraintScenarios;
		}
		set
		{
			_CostConstraintScenarios = value;
			OnPropertyChanged("CostConstraintScenarios");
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

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged(string property)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(property));
		}
	}
}
