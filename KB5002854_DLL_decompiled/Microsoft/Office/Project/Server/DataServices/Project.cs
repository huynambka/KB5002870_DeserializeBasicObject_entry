using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Services.Client;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey("ProjectId")]
[EntitySet("Projects")]
public class Project : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private string _EnterpriseProjectTypeDescription;

	private Guid? _EnterpriseProjectTypeId;

	private bool? _EnterpriseProjectTypeIsDefault;

	private string _EnterpriseProjectTypeName;

	private DateTime? _OptimizerCommitDate;

	private Guid? _OptimizerDecisionAliasLookupTableId;

	private Guid? _OptimizerDecisionAliasLookupTableValueId;

	private byte? _OptimizerDecisionID;

	private string _OptimizerDecisionName;

	private string _OptimizerSolutionName;

	private Guid? _ParentProjectId;

	private DateTime? _PlannerCommitDate;

	private Guid? _PlannerDecisionAliasLookupTableId;

	private Guid? _PlannerDecisionAliasLookupTableValueId;

	private byte? _PlannerDecisionID;

	private string _PlannerDecisionName;

	private DateTime? _PlannerEndDate;

	private string _PlannerSolutionName;

	private DateTime? _PlannerStartDate;

	private decimal? _ProjectActualCost;

	private decimal? _ProjectActualDuration;

	private DateTime? _ProjectActualFinishDate;

	private decimal? _ProjectActualOvertimeCost;

	private decimal? _ProjectActualOvertimeWork;

	private decimal? _ProjectActualRegularCost;

	private decimal? _ProjectActualRegularWork;

	private DateTime? _ProjectActualStartDate;

	private decimal? _ProjectActualWork;

	private decimal? _ProjectACWP;

	private string _ProjectAuthorName;

	private decimal? _ProjectBCWP;

	private decimal? _ProjectBCWS;

	private decimal? _ProjectBudgetCost;

	private decimal? _ProjectBudgetWork;

	private bool _ProjectCalculationsAreStale;

	private int? _ProjectCalendarDuration;

	private string _ProjectCategoryName;

	private string _ProjectCompanyName;

	private decimal? _ProjectCost;

	private decimal? _ProjectCostVariance;

	private decimal? _ProjectCPI;

	private DateTime _ProjectCreatedDate;

	private string _ProjectCurrency;

	private decimal? _ProjectCV;

	private decimal? _ProjectCVP;

	private string _ProjectDescription;

	private decimal? _ProjectDuration;

	private decimal? _ProjectDurationVariance;

	private decimal? _ProjectEAC;

	private DateTime? _ProjectEarlyFinish;

	private DateTime? _ProjectEarlyStart;

	private bool _ProjectEarnedValueIsStale;

	private bool _ProjectEnterpriseFeatures;

	private DateTime? _ProjectFinishDate;

	private decimal? _ProjectFinishVariance;

	private decimal? _ProjectFixedCost;

	private Guid _ProjectId;

	private string _ProjectIdentifier;

	private string _ProjectKeywords;

	private DateTime? _ProjectLateFinish;

	private DateTime? _ProjectLateStart;

	private DateTime? _ProjectLastPublishedDate;

	private string _ProjectManagerName;

	private DateTime _ProjectModifiedDate;

	private string _ProjectName;

	private decimal? _ProjectOvertimeCost;

	private decimal? _ProjectOvertimeWork;

	private Guid _ProjectOwnerId;

	private string _ProjectOwnerName;

	private short? _ProjectPercentCompleted;

	private short? _ProjectPercentWorkCompleted;

	private decimal? _ProjectRegularCost;

	private decimal? _ProjectRegularWork;

	private decimal? _ProjectRemainingCost;

	private decimal? _ProjectRemainingDuration;

	private decimal? _ProjectRemainingOvertimeCost;

	private decimal? _ProjectRemainingOvertimeWork;

	private decimal? _ProjectRemainingRegularCost;

	private decimal? _ProjectRemainingRegularWork;

	private decimal? _ProjectRemainingWork;

	private decimal? _ProjectResourcePlanWork;

	private decimal? _ProjectSPI;

	private DateTime? _ProjectStartDate;

	private decimal? _ProjectStartVariance;

	private DateTime? _ProjectStatusDate;

	private string _ProjectSubject;

	private decimal? _ProjectSV;

	private decimal? _ProjectSVP;

	private decimal? _ProjectTCPI;

	private string _ProjectTimephased;

	private string _ProjectTitle;

	private int _ProjectType;

	private decimal? _ProjectVAC;

	private decimal? _ProjectWork;

	private string _ProjectWorkspaceInternalUrl;

	private decimal? _ProjectWorkVariance;

	private DateTime? _ResourcePlanUtilizationDate;

	private short? _ResourcePlanUtilizationType;

	private DateTime? _WorkflowCreatedDate;

	private string _WorkflowError;

	private short? _WorkflowErrorResponseCode;

	private Guid? _WorkflowInstanceId;

	private Guid? _WorkflowOwnerId;

	private string _WorkflowOwnerName;

	private DataServiceCollection<AssignmentBaseline> _AssignmentBaselines = new DataServiceCollection<AssignmentBaseline>((IEnumerable<AssignmentBaseline>)null, (TrackingMode)0);

	private DataServiceCollection<Assignment> _Assignments = new DataServiceCollection<Assignment>((IEnumerable<Assignment>)null, (TrackingMode)0);

	private DataServiceCollection<Deliverable> _Deliverables = new DataServiceCollection<Deliverable>((IEnumerable<Deliverable>)null, (TrackingMode)0);

	private DataServiceCollection<Deliverable> _Dependencies = new DataServiceCollection<Deliverable>((IEnumerable<Deliverable>)null, (TrackingMode)0);

	private DataServiceCollection<Issue> _Issues = new DataServiceCollection<Issue>((IEnumerable<Issue>)null, (TrackingMode)0);

	private DataServiceCollection<Risk> _Risks = new DataServiceCollection<Risk>((IEnumerable<Risk>)null, (TrackingMode)0);

	private DataServiceCollection<ProjectWorkflowStageData> _StagesInfo = new DataServiceCollection<ProjectWorkflowStageData>((IEnumerable<ProjectWorkflowStageData>)null, (TrackingMode)0);

	private DataServiceCollection<Task> _Tasks = new DataServiceCollection<Task>((IEnumerable<Task>)null, (TrackingMode)0);

	public string EnterpriseProjectTypeDescription
	{
		get
		{
			return _EnterpriseProjectTypeDescription;
		}
		set
		{
			_EnterpriseProjectTypeDescription = value;
			OnPropertyChanged("EnterpriseProjectTypeDescription");
		}
	}

	public Guid? EnterpriseProjectTypeId
	{
		get
		{
			return _EnterpriseProjectTypeId;
		}
		set
		{
			_EnterpriseProjectTypeId = value;
			OnPropertyChanged("EnterpriseProjectTypeId");
		}
	}

	public bool? EnterpriseProjectTypeIsDefault
	{
		get
		{
			return _EnterpriseProjectTypeIsDefault;
		}
		set
		{
			_EnterpriseProjectTypeIsDefault = value;
			OnPropertyChanged("EnterpriseProjectTypeIsDefault");
		}
	}

	public string EnterpriseProjectTypeName
	{
		get
		{
			return _EnterpriseProjectTypeName;
		}
		set
		{
			_EnterpriseProjectTypeName = value;
			OnPropertyChanged("EnterpriseProjectTypeName");
		}
	}

	public DateTime? OptimizerCommitDate
	{
		get
		{
			return _OptimizerCommitDate;
		}
		set
		{
			_OptimizerCommitDate = value;
			OnPropertyChanged("OptimizerCommitDate");
		}
	}

	public Guid? OptimizerDecisionAliasLookupTableId
	{
		get
		{
			return _OptimizerDecisionAliasLookupTableId;
		}
		set
		{
			_OptimizerDecisionAliasLookupTableId = value;
			OnPropertyChanged("OptimizerDecisionAliasLookupTableId");
		}
	}

	public Guid? OptimizerDecisionAliasLookupTableValueId
	{
		get
		{
			return _OptimizerDecisionAliasLookupTableValueId;
		}
		set
		{
			_OptimizerDecisionAliasLookupTableValueId = value;
			OnPropertyChanged("OptimizerDecisionAliasLookupTableValueId");
		}
	}

	public byte? OptimizerDecisionID
	{
		get
		{
			return _OptimizerDecisionID;
		}
		set
		{
			_OptimizerDecisionID = value;
			OnPropertyChanged("OptimizerDecisionID");
		}
	}

	public string OptimizerDecisionName
	{
		get
		{
			return _OptimizerDecisionName;
		}
		set
		{
			_OptimizerDecisionName = value;
			OnPropertyChanged("OptimizerDecisionName");
		}
	}

	public string OptimizerSolutionName
	{
		get
		{
			return _OptimizerSolutionName;
		}
		set
		{
			_OptimizerSolutionName = value;
			OnPropertyChanged("OptimizerSolutionName");
		}
	}

	public Guid? ParentProjectId
	{
		get
		{
			return _ParentProjectId;
		}
		set
		{
			_ParentProjectId = value;
			OnPropertyChanged("ParentProjectId");
		}
	}

	public DateTime? PlannerCommitDate
	{
		get
		{
			return _PlannerCommitDate;
		}
		set
		{
			_PlannerCommitDate = value;
			OnPropertyChanged("PlannerCommitDate");
		}
	}

	public Guid? PlannerDecisionAliasLookupTableId
	{
		get
		{
			return _PlannerDecisionAliasLookupTableId;
		}
		set
		{
			_PlannerDecisionAliasLookupTableId = value;
			OnPropertyChanged("PlannerDecisionAliasLookupTableId");
		}
	}

	public Guid? PlannerDecisionAliasLookupTableValueId
	{
		get
		{
			return _PlannerDecisionAliasLookupTableValueId;
		}
		set
		{
			_PlannerDecisionAliasLookupTableValueId = value;
			OnPropertyChanged("PlannerDecisionAliasLookupTableValueId");
		}
	}

	public byte? PlannerDecisionID
	{
		get
		{
			return _PlannerDecisionID;
		}
		set
		{
			_PlannerDecisionID = value;
			OnPropertyChanged("PlannerDecisionID");
		}
	}

	public string PlannerDecisionName
	{
		get
		{
			return _PlannerDecisionName;
		}
		set
		{
			_PlannerDecisionName = value;
			OnPropertyChanged("PlannerDecisionName");
		}
	}

	public DateTime? PlannerEndDate
	{
		get
		{
			return _PlannerEndDate;
		}
		set
		{
			_PlannerEndDate = value;
			OnPropertyChanged("PlannerEndDate");
		}
	}

	public string PlannerSolutionName
	{
		get
		{
			return _PlannerSolutionName;
		}
		set
		{
			_PlannerSolutionName = value;
			OnPropertyChanged("PlannerSolutionName");
		}
	}

	public DateTime? PlannerStartDate
	{
		get
		{
			return _PlannerStartDate;
		}
		set
		{
			_PlannerStartDate = value;
			OnPropertyChanged("PlannerStartDate");
		}
	}

	public decimal? ProjectActualCost
	{
		get
		{
			return _ProjectActualCost;
		}
		set
		{
			_ProjectActualCost = value;
			OnPropertyChanged("ProjectActualCost");
		}
	}

	public decimal? ProjectActualDuration
	{
		get
		{
			return _ProjectActualDuration;
		}
		set
		{
			_ProjectActualDuration = value;
			OnPropertyChanged("ProjectActualDuration");
		}
	}

	public DateTime? ProjectActualFinishDate
	{
		get
		{
			return _ProjectActualFinishDate;
		}
		set
		{
			_ProjectActualFinishDate = value;
			OnPropertyChanged("ProjectActualFinishDate");
		}
	}

	public decimal? ProjectActualOvertimeCost
	{
		get
		{
			return _ProjectActualOvertimeCost;
		}
		set
		{
			_ProjectActualOvertimeCost = value;
			OnPropertyChanged("ProjectActualOvertimeCost");
		}
	}

	public decimal? ProjectActualOvertimeWork
	{
		get
		{
			return _ProjectActualOvertimeWork;
		}
		set
		{
			_ProjectActualOvertimeWork = value;
			OnPropertyChanged("ProjectActualOvertimeWork");
		}
	}

	public decimal? ProjectActualRegularCost
	{
		get
		{
			return _ProjectActualRegularCost;
		}
		set
		{
			_ProjectActualRegularCost = value;
			OnPropertyChanged("ProjectActualRegularCost");
		}
	}

	public decimal? ProjectActualRegularWork
	{
		get
		{
			return _ProjectActualRegularWork;
		}
		set
		{
			_ProjectActualRegularWork = value;
			OnPropertyChanged("ProjectActualRegularWork");
		}
	}

	public DateTime? ProjectActualStartDate
	{
		get
		{
			return _ProjectActualStartDate;
		}
		set
		{
			_ProjectActualStartDate = value;
			OnPropertyChanged("ProjectActualStartDate");
		}
	}

	public decimal? ProjectActualWork
	{
		get
		{
			return _ProjectActualWork;
		}
		set
		{
			_ProjectActualWork = value;
			OnPropertyChanged("ProjectActualWork");
		}
	}

	public decimal? ProjectACWP
	{
		get
		{
			return _ProjectACWP;
		}
		set
		{
			_ProjectACWP = value;
			OnPropertyChanged("ProjectACWP");
		}
	}

	public string ProjectAuthorName
	{
		get
		{
			return _ProjectAuthorName;
		}
		set
		{
			_ProjectAuthorName = value;
			OnPropertyChanged("ProjectAuthorName");
		}
	}

	public decimal? ProjectBCWP
	{
		get
		{
			return _ProjectBCWP;
		}
		set
		{
			_ProjectBCWP = value;
			OnPropertyChanged("ProjectBCWP");
		}
	}

	public decimal? ProjectBCWS
	{
		get
		{
			return _ProjectBCWS;
		}
		set
		{
			_ProjectBCWS = value;
			OnPropertyChanged("ProjectBCWS");
		}
	}

	public decimal? ProjectBudgetCost
	{
		get
		{
			return _ProjectBudgetCost;
		}
		set
		{
			_ProjectBudgetCost = value;
			OnPropertyChanged("ProjectBudgetCost");
		}
	}

	public decimal? ProjectBudgetWork
	{
		get
		{
			return _ProjectBudgetWork;
		}
		set
		{
			_ProjectBudgetWork = value;
			OnPropertyChanged("ProjectBudgetWork");
		}
	}

	public bool ProjectCalculationsAreStale
	{
		get
		{
			return _ProjectCalculationsAreStale;
		}
		set
		{
			_ProjectCalculationsAreStale = value;
			OnPropertyChanged("ProjectCalculationsAreStale");
		}
	}

	public int? ProjectCalendarDuration
	{
		get
		{
			return _ProjectCalendarDuration;
		}
		set
		{
			_ProjectCalendarDuration = value;
			OnPropertyChanged("ProjectCalendarDuration");
		}
	}

	public string ProjectCategoryName
	{
		get
		{
			return _ProjectCategoryName;
		}
		set
		{
			_ProjectCategoryName = value;
			OnPropertyChanged("ProjectCategoryName");
		}
	}

	public string ProjectCompanyName
	{
		get
		{
			return _ProjectCompanyName;
		}
		set
		{
			_ProjectCompanyName = value;
			OnPropertyChanged("ProjectCompanyName");
		}
	}

	public decimal? ProjectCost
	{
		get
		{
			return _ProjectCost;
		}
		set
		{
			_ProjectCost = value;
			OnPropertyChanged("ProjectCost");
		}
	}

	public decimal? ProjectCostVariance
	{
		get
		{
			return _ProjectCostVariance;
		}
		set
		{
			_ProjectCostVariance = value;
			OnPropertyChanged("ProjectCostVariance");
		}
	}

	public decimal? ProjectCPI
	{
		get
		{
			return _ProjectCPI;
		}
		set
		{
			_ProjectCPI = value;
			OnPropertyChanged("ProjectCPI");
		}
	}

	public DateTime ProjectCreatedDate
	{
		get
		{
			return _ProjectCreatedDate;
		}
		set
		{
			_ProjectCreatedDate = value;
			OnPropertyChanged("ProjectCreatedDate");
		}
	}

	public string ProjectCurrency
	{
		get
		{
			return _ProjectCurrency;
		}
		set
		{
			_ProjectCurrency = value;
			OnPropertyChanged("ProjectCurrency");
		}
	}

	public decimal? ProjectCV
	{
		get
		{
			return _ProjectCV;
		}
		set
		{
			_ProjectCV = value;
			OnPropertyChanged("ProjectCV");
		}
	}

	public decimal? ProjectCVP
	{
		get
		{
			return _ProjectCVP;
		}
		set
		{
			_ProjectCVP = value;
			OnPropertyChanged("ProjectCVP");
		}
	}

	public string ProjectDescription
	{
		get
		{
			return _ProjectDescription;
		}
		set
		{
			_ProjectDescription = value;
			OnPropertyChanged("ProjectDescription");
		}
	}

	public decimal? ProjectDuration
	{
		get
		{
			return _ProjectDuration;
		}
		set
		{
			_ProjectDuration = value;
			OnPropertyChanged("ProjectDuration");
		}
	}

	public decimal? ProjectDurationVariance
	{
		get
		{
			return _ProjectDurationVariance;
		}
		set
		{
			_ProjectDurationVariance = value;
			OnPropertyChanged("ProjectDurationVariance");
		}
	}

	public decimal? ProjectEAC
	{
		get
		{
			return _ProjectEAC;
		}
		set
		{
			_ProjectEAC = value;
			OnPropertyChanged("ProjectEAC");
		}
	}

	public DateTime? ProjectEarlyFinish
	{
		get
		{
			return _ProjectEarlyFinish;
		}
		set
		{
			_ProjectEarlyFinish = value;
			OnPropertyChanged("ProjectEarlyFinish");
		}
	}

	public DateTime? ProjectEarlyStart
	{
		get
		{
			return _ProjectEarlyStart;
		}
		set
		{
			_ProjectEarlyStart = value;
			OnPropertyChanged("ProjectEarlyStart");
		}
	}

	public bool ProjectEarnedValueIsStale
	{
		get
		{
			return _ProjectEarnedValueIsStale;
		}
		set
		{
			_ProjectEarnedValueIsStale = value;
			OnPropertyChanged("ProjectEarnedValueIsStale");
		}
	}

	public bool ProjectEnterpriseFeatures
	{
		get
		{
			return _ProjectEnterpriseFeatures;
		}
		set
		{
			_ProjectEnterpriseFeatures = value;
			OnPropertyChanged("ProjectEnterpriseFeatures");
		}
	}

	public DateTime? ProjectFinishDate
	{
		get
		{
			return _ProjectFinishDate;
		}
		set
		{
			_ProjectFinishDate = value;
			OnPropertyChanged("ProjectFinishDate");
		}
	}

	public decimal? ProjectFinishVariance
	{
		get
		{
			return _ProjectFinishVariance;
		}
		set
		{
			_ProjectFinishVariance = value;
			OnPropertyChanged("ProjectFinishVariance");
		}
	}

	public decimal? ProjectFixedCost
	{
		get
		{
			return _ProjectFixedCost;
		}
		set
		{
			_ProjectFixedCost = value;
			OnPropertyChanged("ProjectFixedCost");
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

	public string ProjectIdentifier
	{
		get
		{
			return _ProjectIdentifier;
		}
		set
		{
			_ProjectIdentifier = value;
			OnPropertyChanged("ProjectIdentifier");
		}
	}

	public string ProjectKeywords
	{
		get
		{
			return _ProjectKeywords;
		}
		set
		{
			_ProjectKeywords = value;
			OnPropertyChanged("ProjectKeywords");
		}
	}

	public DateTime? ProjectLateFinish
	{
		get
		{
			return _ProjectLateFinish;
		}
		set
		{
			_ProjectLateFinish = value;
			OnPropertyChanged("ProjectLateFinish");
		}
	}

	public DateTime? ProjectLateStart
	{
		get
		{
			return _ProjectLateStart;
		}
		set
		{
			_ProjectLateStart = value;
			OnPropertyChanged("ProjectLateStart");
		}
	}

	public DateTime? ProjectLastPublishedDate
	{
		get
		{
			return _ProjectLastPublishedDate;
		}
		set
		{
			_ProjectLastPublishedDate = value;
			OnPropertyChanged("ProjectLastPublishedDate");
		}
	}

	public string ProjectManagerName
	{
		get
		{
			return _ProjectManagerName;
		}
		set
		{
			_ProjectManagerName = value;
			OnPropertyChanged("ProjectManagerName");
		}
	}

	public DateTime ProjectModifiedDate
	{
		get
		{
			return _ProjectModifiedDate;
		}
		set
		{
			_ProjectModifiedDate = value;
			OnPropertyChanged("ProjectModifiedDate");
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

	public decimal? ProjectOvertimeCost
	{
		get
		{
			return _ProjectOvertimeCost;
		}
		set
		{
			_ProjectOvertimeCost = value;
			OnPropertyChanged("ProjectOvertimeCost");
		}
	}

	public decimal? ProjectOvertimeWork
	{
		get
		{
			return _ProjectOvertimeWork;
		}
		set
		{
			_ProjectOvertimeWork = value;
			OnPropertyChanged("ProjectOvertimeWork");
		}
	}

	public Guid ProjectOwnerId
	{
		get
		{
			return _ProjectOwnerId;
		}
		set
		{
			_ProjectOwnerId = value;
			OnPropertyChanged("ProjectOwnerId");
		}
	}

	public string ProjectOwnerName
	{
		get
		{
			return _ProjectOwnerName;
		}
		set
		{
			_ProjectOwnerName = value;
			OnPropertyChanged("ProjectOwnerName");
		}
	}

	public short? ProjectPercentCompleted
	{
		get
		{
			return _ProjectPercentCompleted;
		}
		set
		{
			_ProjectPercentCompleted = value;
			OnPropertyChanged("ProjectPercentCompleted");
		}
	}

	public short? ProjectPercentWorkCompleted
	{
		get
		{
			return _ProjectPercentWorkCompleted;
		}
		set
		{
			_ProjectPercentWorkCompleted = value;
			OnPropertyChanged("ProjectPercentWorkCompleted");
		}
	}

	public decimal? ProjectRegularCost
	{
		get
		{
			return _ProjectRegularCost;
		}
		set
		{
			_ProjectRegularCost = value;
			OnPropertyChanged("ProjectRegularCost");
		}
	}

	public decimal? ProjectRegularWork
	{
		get
		{
			return _ProjectRegularWork;
		}
		set
		{
			_ProjectRegularWork = value;
			OnPropertyChanged("ProjectRegularWork");
		}
	}

	public decimal? ProjectRemainingCost
	{
		get
		{
			return _ProjectRemainingCost;
		}
		set
		{
			_ProjectRemainingCost = value;
			OnPropertyChanged("ProjectRemainingCost");
		}
	}

	public decimal? ProjectRemainingDuration
	{
		get
		{
			return _ProjectRemainingDuration;
		}
		set
		{
			_ProjectRemainingDuration = value;
			OnPropertyChanged("ProjectRemainingDuration");
		}
	}

	public decimal? ProjectRemainingOvertimeCost
	{
		get
		{
			return _ProjectRemainingOvertimeCost;
		}
		set
		{
			_ProjectRemainingOvertimeCost = value;
			OnPropertyChanged("ProjectRemainingOvertimeCost");
		}
	}

	public decimal? ProjectRemainingOvertimeWork
	{
		get
		{
			return _ProjectRemainingOvertimeWork;
		}
		set
		{
			_ProjectRemainingOvertimeWork = value;
			OnPropertyChanged("ProjectRemainingOvertimeWork");
		}
	}

	public decimal? ProjectRemainingRegularCost
	{
		get
		{
			return _ProjectRemainingRegularCost;
		}
		set
		{
			_ProjectRemainingRegularCost = value;
			OnPropertyChanged("ProjectRemainingRegularCost");
		}
	}

	public decimal? ProjectRemainingRegularWork
	{
		get
		{
			return _ProjectRemainingRegularWork;
		}
		set
		{
			_ProjectRemainingRegularWork = value;
			OnPropertyChanged("ProjectRemainingRegularWork");
		}
	}

	public decimal? ProjectRemainingWork
	{
		get
		{
			return _ProjectRemainingWork;
		}
		set
		{
			_ProjectRemainingWork = value;
			OnPropertyChanged("ProjectRemainingWork");
		}
	}

	public decimal? ProjectResourcePlanWork
	{
		get
		{
			return _ProjectResourcePlanWork;
		}
		set
		{
			_ProjectResourcePlanWork = value;
			OnPropertyChanged("ProjectResourcePlanWork");
		}
	}

	public decimal? ProjectSPI
	{
		get
		{
			return _ProjectSPI;
		}
		set
		{
			_ProjectSPI = value;
			OnPropertyChanged("ProjectSPI");
		}
	}

	public DateTime? ProjectStartDate
	{
		get
		{
			return _ProjectStartDate;
		}
		set
		{
			_ProjectStartDate = value;
			OnPropertyChanged("ProjectStartDate");
		}
	}

	public decimal? ProjectStartVariance
	{
		get
		{
			return _ProjectStartVariance;
		}
		set
		{
			_ProjectStartVariance = value;
			OnPropertyChanged("ProjectStartVariance");
		}
	}

	public DateTime? ProjectStatusDate
	{
		get
		{
			return _ProjectStatusDate;
		}
		set
		{
			_ProjectStatusDate = value;
			OnPropertyChanged("ProjectStatusDate");
		}
	}

	public string ProjectSubject
	{
		get
		{
			return _ProjectSubject;
		}
		set
		{
			_ProjectSubject = value;
			OnPropertyChanged("ProjectSubject");
		}
	}

	public decimal? ProjectSV
	{
		get
		{
			return _ProjectSV;
		}
		set
		{
			_ProjectSV = value;
			OnPropertyChanged("ProjectSV");
		}
	}

	public decimal? ProjectSVP
	{
		get
		{
			return _ProjectSVP;
		}
		set
		{
			_ProjectSVP = value;
			OnPropertyChanged("ProjectSVP");
		}
	}

	public decimal? ProjectTCPI
	{
		get
		{
			return _ProjectTCPI;
		}
		set
		{
			_ProjectTCPI = value;
			OnPropertyChanged("ProjectTCPI");
		}
	}

	public string ProjectTimephased
	{
		get
		{
			return _ProjectTimephased;
		}
		set
		{
			_ProjectTimephased = value;
			OnPropertyChanged("ProjectTimephased");
		}
	}

	public string ProjectTitle
	{
		get
		{
			return _ProjectTitle;
		}
		set
		{
			_ProjectTitle = value;
			OnPropertyChanged("ProjectTitle");
		}
	}

	public int ProjectType
	{
		get
		{
			return _ProjectType;
		}
		set
		{
			_ProjectType = value;
			OnPropertyChanged("ProjectType");
		}
	}

	public decimal? ProjectVAC
	{
		get
		{
			return _ProjectVAC;
		}
		set
		{
			_ProjectVAC = value;
			OnPropertyChanged("ProjectVAC");
		}
	}

	public decimal? ProjectWork
	{
		get
		{
			return _ProjectWork;
		}
		set
		{
			_ProjectWork = value;
			OnPropertyChanged("ProjectWork");
		}
	}

	public string ProjectWorkspaceInternalUrl
	{
		get
		{
			return _ProjectWorkspaceInternalUrl;
		}
		set
		{
			_ProjectWorkspaceInternalUrl = value;
			OnPropertyChanged("ProjectWorkspaceInternalUrl");
		}
	}

	public decimal? ProjectWorkVariance
	{
		get
		{
			return _ProjectWorkVariance;
		}
		set
		{
			_ProjectWorkVariance = value;
			OnPropertyChanged("ProjectWorkVariance");
		}
	}

	public DateTime? ResourcePlanUtilizationDate
	{
		get
		{
			return _ResourcePlanUtilizationDate;
		}
		set
		{
			_ResourcePlanUtilizationDate = value;
			OnPropertyChanged("ResourcePlanUtilizationDate");
		}
	}

	public short? ResourcePlanUtilizationType
	{
		get
		{
			return _ResourcePlanUtilizationType;
		}
		set
		{
			_ResourcePlanUtilizationType = value;
			OnPropertyChanged("ResourcePlanUtilizationType");
		}
	}

	public DateTime? WorkflowCreatedDate
	{
		get
		{
			return _WorkflowCreatedDate;
		}
		set
		{
			_WorkflowCreatedDate = value;
			OnPropertyChanged("WorkflowCreatedDate");
		}
	}

	public string WorkflowError
	{
		get
		{
			return _WorkflowError;
		}
		set
		{
			_WorkflowError = value;
			OnPropertyChanged("WorkflowError");
		}
	}

	public short? WorkflowErrorResponseCode
	{
		get
		{
			return _WorkflowErrorResponseCode;
		}
		set
		{
			_WorkflowErrorResponseCode = value;
			OnPropertyChanged("WorkflowErrorResponseCode");
		}
	}

	public Guid? WorkflowInstanceId
	{
		get
		{
			return _WorkflowInstanceId;
		}
		set
		{
			_WorkflowInstanceId = value;
			OnPropertyChanged("WorkflowInstanceId");
		}
	}

	public Guid? WorkflowOwnerId
	{
		get
		{
			return _WorkflowOwnerId;
		}
		set
		{
			_WorkflowOwnerId = value;
			OnPropertyChanged("WorkflowOwnerId");
		}
	}

	public string WorkflowOwnerName
	{
		get
		{
			return _WorkflowOwnerName;
		}
		set
		{
			_WorkflowOwnerName = value;
			OnPropertyChanged("WorkflowOwnerName");
		}
	}

	public DataServiceCollection<AssignmentBaseline> AssignmentBaselines
	{
		get
		{
			return _AssignmentBaselines;
		}
		set
		{
			_AssignmentBaselines = value;
			OnPropertyChanged("AssignmentBaselines");
		}
	}

	public DataServiceCollection<Assignment> Assignments
	{
		get
		{
			return _Assignments;
		}
		set
		{
			_Assignments = value;
			OnPropertyChanged("Assignments");
		}
	}

	public DataServiceCollection<Deliverable> Deliverables
	{
		get
		{
			return _Deliverables;
		}
		set
		{
			_Deliverables = value;
			OnPropertyChanged("Deliverables");
		}
	}

	public DataServiceCollection<Deliverable> Dependencies
	{
		get
		{
			return _Dependencies;
		}
		set
		{
			_Dependencies = value;
			OnPropertyChanged("Dependencies");
		}
	}

	public DataServiceCollection<Issue> Issues
	{
		get
		{
			return _Issues;
		}
		set
		{
			_Issues = value;
			OnPropertyChanged("Issues");
		}
	}

	public DataServiceCollection<Risk> Risks
	{
		get
		{
			return _Risks;
		}
		set
		{
			_Risks = value;
			OnPropertyChanged("Risks");
		}
	}

	public DataServiceCollection<ProjectWorkflowStageData> StagesInfo
	{
		get
		{
			return _StagesInfo;
		}
		set
		{
			_StagesInfo = value;
			OnPropertyChanged("StagesInfo");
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

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged(string property)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(property));
		}
	}
}
