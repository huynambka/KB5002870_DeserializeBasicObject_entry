using System;
using System.Data.Services.Client;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
public class ProjectServerODataService : ProjectServerODataServiceBase
{
	private DataServiceQuery<Project> _Projects;

	private DataServiceQuery<ProjectBaseline> _ProjectBaselines;

	private DataServiceQuery<AssignmentBaseline> _AssignmentBaselines;

	private DataServiceQuery<AssignmentBaselineTimephasedData> _AssignmentBaselineTimephasedDataSet;

	private DataServiceQuery<AssignmentTimephasedData> _AssignmentTimephasedDataSet;

	private DataServiceQuery<Deliverable> _Deliverables;

	private DataServiceQuery<Issue> _Issues;

	private DataServiceQuery<IssueTaskAssociation> _IssueTaskAssociations;

	private DataServiceQuery<RiskTaskAssociation> _RiskTaskAssociations;

	private DataServiceQuery<ProjectWorkflowStageData> _ProjectWorkflowStageDataSet;

	private DataServiceQuery<ResourceTimephasedData> _ResourceTimephasedDataSet;

	private DataServiceQuery<Risk> _Risks;

	private DataServiceQuery<TaskBaseline> _TaskBaselines;

	private DataServiceQuery<TaskBaselineTimephasedData> _TaskBaselineTimephasedDataSet;

	private DataServiceQuery<TaskTimephasedData> _TaskTimephasedDataSet;

	private DataServiceQuery<FiscalPeriod> _FiscalPeriods;

	private DataServiceQuery<Time> _TimeSet;

	private DataServiceQuery<TimesheetLine> _TimesheetLines;

	private DataServiceQuery<TimesheetLineActualData> _TimesheetLineActualDataSet;

	private DataServiceQuery<Assignment> _Assignments;

	private DataServiceQuery<Resource> _Resources;

	private DataServiceQuery<Timesheet> _Timesheets;

	private DataServiceQuery<TimesheetClass> _TimesheetClasses;

	private DataServiceQuery<TimesheetPeriod> _TimesheetPeriods;

	private DataServiceQuery<Task> _Tasks;

	private DataServiceQuery<BusinessDriver> _BusinessDrivers;

	private DataServiceQuery<BusinessDriverDepartment> _BusinessDriverDepartments;

	private DataServiceQuery<Prioritization> _Prioritizations;

	private DataServiceQuery<PrioritizationDriver> _PrioritizationDrivers;

	private DataServiceQuery<PrioritizationDriverRelation> _PrioritizationDriverRelations;

	private DataServiceQuery<PortfolioAnalysis> _PortfolioAnalyses;

	private DataServiceQuery<PortfolioAnalysisProject> _PortfolioAnalysisProjects;

	private DataServiceQuery<CostConstraintScenario> _CostConstraintScenarios;

	private DataServiceQuery<ResourceConstraintScenario> _ResourceConstraintScenarios;

	private DataServiceQuery<CostScenarioProject> _CostScenarioProjects;

	private DataServiceQuery<ResourceScenarioProject> _ResourceScenarioProjects;

	private DataServiceQuery<Engagement> _Engagements;

	private DataServiceQuery<EngagementsTimephasedData> _EngagementsTimephasedDataSet;

	private DataServiceQuery<EngagementsComment> _EngagementsComments;

	private DataServiceQuery<ResourceDemandTimephasedData> _ResourceDemandTimephasedDataSet;

	public DataServiceQuery<Project> Projects
	{
		get
		{
			if (_Projects == null)
			{
				_Projects = ((DataServiceContext)this).CreateQuery<Project>("Projects");
			}
			return _Projects;
		}
	}

	public DataServiceQuery<ProjectBaseline> ProjectBaselines
	{
		get
		{
			if (_ProjectBaselines == null)
			{
				_ProjectBaselines = ((DataServiceContext)this).CreateQuery<ProjectBaseline>("ProjectBaselines");
			}
			return _ProjectBaselines;
		}
	}

	public DataServiceQuery<AssignmentBaseline> AssignmentBaselines
	{
		get
		{
			if (_AssignmentBaselines == null)
			{
				_AssignmentBaselines = ((DataServiceContext)this).CreateQuery<AssignmentBaseline>("AssignmentBaselines");
			}
			return _AssignmentBaselines;
		}
	}

	public DataServiceQuery<AssignmentBaselineTimephasedData> AssignmentBaselineTimephasedDataSet
	{
		get
		{
			if (_AssignmentBaselineTimephasedDataSet == null)
			{
				_AssignmentBaselineTimephasedDataSet = ((DataServiceContext)this).CreateQuery<AssignmentBaselineTimephasedData>("AssignmentBaselineTimephasedDataSet");
			}
			return _AssignmentBaselineTimephasedDataSet;
		}
	}

	public DataServiceQuery<AssignmentTimephasedData> AssignmentTimephasedDataSet
	{
		get
		{
			if (_AssignmentTimephasedDataSet == null)
			{
				_AssignmentTimephasedDataSet = ((DataServiceContext)this).CreateQuery<AssignmentTimephasedData>("AssignmentTimephasedDataSet");
			}
			return _AssignmentTimephasedDataSet;
		}
	}

	public DataServiceQuery<Deliverable> Deliverables
	{
		get
		{
			if (_Deliverables == null)
			{
				_Deliverables = ((DataServiceContext)this).CreateQuery<Deliverable>("Deliverables");
			}
			return _Deliverables;
		}
	}

	public DataServiceQuery<Issue> Issues
	{
		get
		{
			if (_Issues == null)
			{
				_Issues = ((DataServiceContext)this).CreateQuery<Issue>("Issues");
			}
			return _Issues;
		}
	}

	public DataServiceQuery<IssueTaskAssociation> IssueTaskAssociations
	{
		get
		{
			if (_IssueTaskAssociations == null)
			{
				_IssueTaskAssociations = ((DataServiceContext)this).CreateQuery<IssueTaskAssociation>("IssueTaskAssociations");
			}
			return _IssueTaskAssociations;
		}
	}

	public DataServiceQuery<RiskTaskAssociation> RiskTaskAssociations
	{
		get
		{
			if (_RiskTaskAssociations == null)
			{
				_RiskTaskAssociations = ((DataServiceContext)this).CreateQuery<RiskTaskAssociation>("RiskTaskAssociations");
			}
			return _RiskTaskAssociations;
		}
	}

	public DataServiceQuery<ProjectWorkflowStageData> ProjectWorkflowStageDataSet
	{
		get
		{
			if (_ProjectWorkflowStageDataSet == null)
			{
				_ProjectWorkflowStageDataSet = ((DataServiceContext)this).CreateQuery<ProjectWorkflowStageData>("ProjectWorkflowStageDataSet");
			}
			return _ProjectWorkflowStageDataSet;
		}
	}

	public DataServiceQuery<ResourceTimephasedData> ResourceTimephasedDataSet
	{
		get
		{
			if (_ResourceTimephasedDataSet == null)
			{
				_ResourceTimephasedDataSet = ((DataServiceContext)this).CreateQuery<ResourceTimephasedData>("ResourceTimephasedDataSet");
			}
			return _ResourceTimephasedDataSet;
		}
	}

	public DataServiceQuery<Risk> Risks
	{
		get
		{
			if (_Risks == null)
			{
				_Risks = ((DataServiceContext)this).CreateQuery<Risk>("Risks");
			}
			return _Risks;
		}
	}

	public DataServiceQuery<TaskBaseline> TaskBaselines
	{
		get
		{
			if (_TaskBaselines == null)
			{
				_TaskBaselines = ((DataServiceContext)this).CreateQuery<TaskBaseline>("TaskBaselines");
			}
			return _TaskBaselines;
		}
	}

	public DataServiceQuery<TaskBaselineTimephasedData> TaskBaselineTimephasedDataSet
	{
		get
		{
			if (_TaskBaselineTimephasedDataSet == null)
			{
				_TaskBaselineTimephasedDataSet = ((DataServiceContext)this).CreateQuery<TaskBaselineTimephasedData>("TaskBaselineTimephasedDataSet");
			}
			return _TaskBaselineTimephasedDataSet;
		}
	}

	public DataServiceQuery<TaskTimephasedData> TaskTimephasedDataSet
	{
		get
		{
			if (_TaskTimephasedDataSet == null)
			{
				_TaskTimephasedDataSet = ((DataServiceContext)this).CreateQuery<TaskTimephasedData>("TaskTimephasedDataSet");
			}
			return _TaskTimephasedDataSet;
		}
	}

	public DataServiceQuery<FiscalPeriod> FiscalPeriods
	{
		get
		{
			if (_FiscalPeriods == null)
			{
				_FiscalPeriods = ((DataServiceContext)this).CreateQuery<FiscalPeriod>("FiscalPeriods");
			}
			return _FiscalPeriods;
		}
	}

	public DataServiceQuery<Time> TimeSet
	{
		get
		{
			if (_TimeSet == null)
			{
				_TimeSet = ((DataServiceContext)this).CreateQuery<Time>("TimeSet");
			}
			return _TimeSet;
		}
	}

	public DataServiceQuery<TimesheetLine> TimesheetLines
	{
		get
		{
			if (_TimesheetLines == null)
			{
				_TimesheetLines = ((DataServiceContext)this).CreateQuery<TimesheetLine>("TimesheetLines");
			}
			return _TimesheetLines;
		}
	}

	public DataServiceQuery<TimesheetLineActualData> TimesheetLineActualDataSet
	{
		get
		{
			if (_TimesheetLineActualDataSet == null)
			{
				_TimesheetLineActualDataSet = ((DataServiceContext)this).CreateQuery<TimesheetLineActualData>("TimesheetLineActualDataSet");
			}
			return _TimesheetLineActualDataSet;
		}
	}

	public DataServiceQuery<Assignment> Assignments
	{
		get
		{
			if (_Assignments == null)
			{
				_Assignments = ((DataServiceContext)this).CreateQuery<Assignment>("Assignments");
			}
			return _Assignments;
		}
	}

	public DataServiceQuery<Resource> Resources
	{
		get
		{
			if (_Resources == null)
			{
				_Resources = ((DataServiceContext)this).CreateQuery<Resource>("Resources");
			}
			return _Resources;
		}
	}

	public DataServiceQuery<Timesheet> Timesheets
	{
		get
		{
			if (_Timesheets == null)
			{
				_Timesheets = ((DataServiceContext)this).CreateQuery<Timesheet>("Timesheets");
			}
			return _Timesheets;
		}
	}

	public DataServiceQuery<TimesheetClass> TimesheetClasses
	{
		get
		{
			if (_TimesheetClasses == null)
			{
				_TimesheetClasses = ((DataServiceContext)this).CreateQuery<TimesheetClass>("TimesheetClasses");
			}
			return _TimesheetClasses;
		}
	}

	public DataServiceQuery<TimesheetPeriod> TimesheetPeriods
	{
		get
		{
			if (_TimesheetPeriods == null)
			{
				_TimesheetPeriods = ((DataServiceContext)this).CreateQuery<TimesheetPeriod>("TimesheetPeriods");
			}
			return _TimesheetPeriods;
		}
	}

	public DataServiceQuery<Task> Tasks
	{
		get
		{
			if (_Tasks == null)
			{
				_Tasks = ((DataServiceContext)this).CreateQuery<Task>("Tasks");
			}
			return _Tasks;
		}
	}

	public DataServiceQuery<BusinessDriver> BusinessDrivers
	{
		get
		{
			if (_BusinessDrivers == null)
			{
				_BusinessDrivers = ((DataServiceContext)this).CreateQuery<BusinessDriver>("BusinessDrivers");
			}
			return _BusinessDrivers;
		}
	}

	public DataServiceQuery<BusinessDriverDepartment> BusinessDriverDepartments
	{
		get
		{
			if (_BusinessDriverDepartments == null)
			{
				_BusinessDriverDepartments = ((DataServiceContext)this).CreateQuery<BusinessDriverDepartment>("BusinessDriverDepartments");
			}
			return _BusinessDriverDepartments;
		}
	}

	public DataServiceQuery<Prioritization> Prioritizations
	{
		get
		{
			if (_Prioritizations == null)
			{
				_Prioritizations = ((DataServiceContext)this).CreateQuery<Prioritization>("Prioritizations");
			}
			return _Prioritizations;
		}
	}

	public DataServiceQuery<PrioritizationDriver> PrioritizationDrivers
	{
		get
		{
			if (_PrioritizationDrivers == null)
			{
				_PrioritizationDrivers = ((DataServiceContext)this).CreateQuery<PrioritizationDriver>("PrioritizationDrivers");
			}
			return _PrioritizationDrivers;
		}
	}

	public DataServiceQuery<PrioritizationDriverRelation> PrioritizationDriverRelations
	{
		get
		{
			if (_PrioritizationDriverRelations == null)
			{
				_PrioritizationDriverRelations = ((DataServiceContext)this).CreateQuery<PrioritizationDriverRelation>("PrioritizationDriverRelations");
			}
			return _PrioritizationDriverRelations;
		}
	}

	public DataServiceQuery<PortfolioAnalysis> PortfolioAnalyses
	{
		get
		{
			if (_PortfolioAnalyses == null)
			{
				_PortfolioAnalyses = ((DataServiceContext)this).CreateQuery<PortfolioAnalysis>("PortfolioAnalyses");
			}
			return _PortfolioAnalyses;
		}
	}

	public DataServiceQuery<PortfolioAnalysisProject> PortfolioAnalysisProjects
	{
		get
		{
			if (_PortfolioAnalysisProjects == null)
			{
				_PortfolioAnalysisProjects = ((DataServiceContext)this).CreateQuery<PortfolioAnalysisProject>("PortfolioAnalysisProjects");
			}
			return _PortfolioAnalysisProjects;
		}
	}

	public DataServiceQuery<CostConstraintScenario> CostConstraintScenarios
	{
		get
		{
			if (_CostConstraintScenarios == null)
			{
				_CostConstraintScenarios = ((DataServiceContext)this).CreateQuery<CostConstraintScenario>("CostConstraintScenarios");
			}
			return _CostConstraintScenarios;
		}
	}

	public DataServiceQuery<ResourceConstraintScenario> ResourceConstraintScenarios
	{
		get
		{
			if (_ResourceConstraintScenarios == null)
			{
				_ResourceConstraintScenarios = ((DataServiceContext)this).CreateQuery<ResourceConstraintScenario>("ResourceConstraintScenarios");
			}
			return _ResourceConstraintScenarios;
		}
	}

	public DataServiceQuery<CostScenarioProject> CostScenarioProjects
	{
		get
		{
			if (_CostScenarioProjects == null)
			{
				_CostScenarioProjects = ((DataServiceContext)this).CreateQuery<CostScenarioProject>("CostScenarioProjects");
			}
			return _CostScenarioProjects;
		}
	}

	public DataServiceQuery<ResourceScenarioProject> ResourceScenarioProjects
	{
		get
		{
			if (_ResourceScenarioProjects == null)
			{
				_ResourceScenarioProjects = ((DataServiceContext)this).CreateQuery<ResourceScenarioProject>("ResourceScenarioProjects");
			}
			return _ResourceScenarioProjects;
		}
	}

	public DataServiceQuery<Engagement> Engagements
	{
		get
		{
			if (_Engagements == null)
			{
				_Engagements = ((DataServiceContext)this).CreateQuery<Engagement>("Engagements");
			}
			return _Engagements;
		}
	}

	public DataServiceQuery<EngagementsTimephasedData> EngagementsTimephasedDataSet
	{
		get
		{
			if (_EngagementsTimephasedDataSet == null)
			{
				_EngagementsTimephasedDataSet = ((DataServiceContext)this).CreateQuery<EngagementsTimephasedData>("EngagementsTimephasedDataSet");
			}
			return _EngagementsTimephasedDataSet;
		}
	}

	public DataServiceQuery<EngagementsComment> EngagementsComments
	{
		get
		{
			if (_EngagementsComments == null)
			{
				_EngagementsComments = ((DataServiceContext)this).CreateQuery<EngagementsComment>("EngagementsComments");
			}
			return _EngagementsComments;
		}
	}

	public DataServiceQuery<ResourceDemandTimephasedData> ResourceDemandTimephasedDataSet
	{
		get
		{
			if (_ResourceDemandTimephasedDataSet == null)
			{
				_ResourceDemandTimephasedDataSet = ((DataServiceContext)this).CreateQuery<ResourceDemandTimephasedData>("ResourceDemandTimephasedDataSet");
			}
			return _ResourceDemandTimephasedDataSet;
		}
	}

	public ProjectServerODataService(Uri serviceRoot)
		: base(serviceRoot, (DataServiceProtocolVersion)2)
	{
		((DataServiceContext)this).ResolveName = ResolveNameFromType;
		((DataServiceContext)this).ResolveType = ResolveTypeFromName;
		AddReadingEntityEvent();
	}

	protected Type ResolveTypeFromName(string typeName)
	{
		if (typeName.StartsWith("ProjectServerODataService", StringComparison.Ordinal))
		{
			return ((object)this).GetType().Assembly.GetType("Microsoft.Office.Project.Server.DataServices" + typeName.Substring(25), throwOnError: false);
		}
		return null;
	}

	protected string ResolveNameFromType(Type clientType)
	{
		if (clientType.Namespace.Equals("Microsoft.Office.Project.Server.DataServices", StringComparison.Ordinal))
		{
			return "ProjectServerODataService." + clientType.Name;
		}
		return null;
	}
}
