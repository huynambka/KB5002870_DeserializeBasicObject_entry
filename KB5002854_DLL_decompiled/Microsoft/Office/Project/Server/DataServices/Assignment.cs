using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Services.Client;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey(new string[] { "ProjectId", "AssignmentId" })]
[EntitySet("Assignments")]
public class Assignment : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private decimal? _AssignmentActualCost;

	private DateTime? _AssignmentActualFinishDate;

	private decimal? _AssignmentActualOvertimeCost;

	private decimal? _AssignmentActualOvertimeWork;

	private decimal _AssignmentActualRegularCost;

	private decimal _AssignmentActualRegularWork;

	private DateTime? _AssignmentActualStartDate;

	private decimal? _AssignmentActualWork;

	private decimal? _AssignmentACWP;

	private bool? _AssignmentAllUpdatesApplied;

	private decimal? _AssignmentBCWP;

	private decimal? _AssignmentBCWS;

	private string _AssignmentBookingDescription;

	private int _AssignmentBookingId;

	private string _AssignmentBookingName;

	private decimal _AssignmentBudgetCost;

	private decimal _AssignmentBudgetMaterialWork;

	private decimal _AssignmentBudgetWork;

	private decimal? _AssignmentCost;

	private decimal? _AssignmentCostVariance;

	private DateTime _AssignmentCreatedDate;

	private int _AssignmentCreatedRevisionCounter;

	private decimal? _AssignmentCV;

	private decimal? _AssignmentDelay;

	private DateTime? _AssignmentFinishDate;

	private decimal? _AssignmentFinishVariance;

	private Guid _AssignmentId;

	private bool _AssignmentIsOverallocated;

	private bool _AssignmentIsPublished;

	private decimal? _AssignmentMaterialActualWork;

	private decimal? _AssignmentMaterialWork;

	private DateTime _AssignmentModifiedDate;

	private int _AssignmentModifiedRevisionCounter;

	private decimal? _AssignmentOvertimeCost;

	private decimal? _AssignmentOvertimeWork;

	private decimal? _AssignmentPeakUnits;

	private short? _AssignmentPercentWorkCompleted;

	private decimal _AssignmentRegularCost;

	private decimal _AssignmentRegularWork;

	private decimal _AssignmentRemainingCost;

	private decimal _AssignmentRemainingOvertimeCost;

	private decimal _AssignmentRemainingOvertimeWork;

	private decimal _AssignmentRemainingRegularCost;

	private decimal _AssignmentRemainingRegularWork;

	private decimal _AssignmentRemainingWork;

	private decimal _AssignmentResourcePlanWork;

	private short? _AssignmentResourceType;

	private DateTime? _AssignmentStartDate;

	private decimal? _AssignmentStartVariance;

	private decimal? _AssignmentSV;

	private int _AssignmentType;

	private DateTime? _AssignmentUpdatesAppliedDate;

	private decimal? _AssignmentVAC;

	private decimal? _AssignmentWork;

	private decimal? _AssignmentWorkVariance;

	private bool _IsPublic;

	private Guid _ProjectId;

	private string _ProjectName;

	private Guid _ResourceId;

	private string _ResourceName;

	private Guid _TaskId;

	private bool _TaskIsActive;

	private string _TaskName;

	private Guid? _TimesheetClassId;

	private string _TypeDescription;

	private string _TypeName;

	private DataServiceCollection<AssignmentBaseline> _Baseline = new DataServiceCollection<AssignmentBaseline>((IEnumerable<AssignmentBaseline>)null, (TrackingMode)0);

	private Project _Project;

	private Resource _Resource;

	private Task _Task;

	private DataServiceCollection<AssignmentTimephasedData> _TimephasedData = new DataServiceCollection<AssignmentTimephasedData>((IEnumerable<AssignmentTimephasedData>)null, (TrackingMode)0);

	public decimal? AssignmentActualCost
	{
		get
		{
			return _AssignmentActualCost;
		}
		set
		{
			_AssignmentActualCost = value;
			OnPropertyChanged("AssignmentActualCost");
		}
	}

	public DateTime? AssignmentActualFinishDate
	{
		get
		{
			return _AssignmentActualFinishDate;
		}
		set
		{
			_AssignmentActualFinishDate = value;
			OnPropertyChanged("AssignmentActualFinishDate");
		}
	}

	public decimal? AssignmentActualOvertimeCost
	{
		get
		{
			return _AssignmentActualOvertimeCost;
		}
		set
		{
			_AssignmentActualOvertimeCost = value;
			OnPropertyChanged("AssignmentActualOvertimeCost");
		}
	}

	public decimal? AssignmentActualOvertimeWork
	{
		get
		{
			return _AssignmentActualOvertimeWork;
		}
		set
		{
			_AssignmentActualOvertimeWork = value;
			OnPropertyChanged("AssignmentActualOvertimeWork");
		}
	}

	public decimal AssignmentActualRegularCost
	{
		get
		{
			return _AssignmentActualRegularCost;
		}
		set
		{
			_AssignmentActualRegularCost = value;
			OnPropertyChanged("AssignmentActualRegularCost");
		}
	}

	public decimal AssignmentActualRegularWork
	{
		get
		{
			return _AssignmentActualRegularWork;
		}
		set
		{
			_AssignmentActualRegularWork = value;
			OnPropertyChanged("AssignmentActualRegularWork");
		}
	}

	public DateTime? AssignmentActualStartDate
	{
		get
		{
			return _AssignmentActualStartDate;
		}
		set
		{
			_AssignmentActualStartDate = value;
			OnPropertyChanged("AssignmentActualStartDate");
		}
	}

	public decimal? AssignmentActualWork
	{
		get
		{
			return _AssignmentActualWork;
		}
		set
		{
			_AssignmentActualWork = value;
			OnPropertyChanged("AssignmentActualWork");
		}
	}

	public decimal? AssignmentACWP
	{
		get
		{
			return _AssignmentACWP;
		}
		set
		{
			_AssignmentACWP = value;
			OnPropertyChanged("AssignmentACWP");
		}
	}

	public bool? AssignmentAllUpdatesApplied
	{
		get
		{
			return _AssignmentAllUpdatesApplied;
		}
		set
		{
			_AssignmentAllUpdatesApplied = value;
			OnPropertyChanged("AssignmentAllUpdatesApplied");
		}
	}

	public decimal? AssignmentBCWP
	{
		get
		{
			return _AssignmentBCWP;
		}
		set
		{
			_AssignmentBCWP = value;
			OnPropertyChanged("AssignmentBCWP");
		}
	}

	public decimal? AssignmentBCWS
	{
		get
		{
			return _AssignmentBCWS;
		}
		set
		{
			_AssignmentBCWS = value;
			OnPropertyChanged("AssignmentBCWS");
		}
	}

	public string AssignmentBookingDescription
	{
		get
		{
			return _AssignmentBookingDescription;
		}
		set
		{
			_AssignmentBookingDescription = value;
			OnPropertyChanged("AssignmentBookingDescription");
		}
	}

	public int AssignmentBookingId
	{
		get
		{
			return _AssignmentBookingId;
		}
		set
		{
			_AssignmentBookingId = value;
			OnPropertyChanged("AssignmentBookingId");
		}
	}

	public string AssignmentBookingName
	{
		get
		{
			return _AssignmentBookingName;
		}
		set
		{
			_AssignmentBookingName = value;
			OnPropertyChanged("AssignmentBookingName");
		}
	}

	public decimal AssignmentBudgetCost
	{
		get
		{
			return _AssignmentBudgetCost;
		}
		set
		{
			_AssignmentBudgetCost = value;
			OnPropertyChanged("AssignmentBudgetCost");
		}
	}

	public decimal AssignmentBudgetMaterialWork
	{
		get
		{
			return _AssignmentBudgetMaterialWork;
		}
		set
		{
			_AssignmentBudgetMaterialWork = value;
			OnPropertyChanged("AssignmentBudgetMaterialWork");
		}
	}

	public decimal AssignmentBudgetWork
	{
		get
		{
			return _AssignmentBudgetWork;
		}
		set
		{
			_AssignmentBudgetWork = value;
			OnPropertyChanged("AssignmentBudgetWork");
		}
	}

	public decimal? AssignmentCost
	{
		get
		{
			return _AssignmentCost;
		}
		set
		{
			_AssignmentCost = value;
			OnPropertyChanged("AssignmentCost");
		}
	}

	public decimal? AssignmentCostVariance
	{
		get
		{
			return _AssignmentCostVariance;
		}
		set
		{
			_AssignmentCostVariance = value;
			OnPropertyChanged("AssignmentCostVariance");
		}
	}

	public DateTime AssignmentCreatedDate
	{
		get
		{
			return _AssignmentCreatedDate;
		}
		set
		{
			_AssignmentCreatedDate = value;
			OnPropertyChanged("AssignmentCreatedDate");
		}
	}

	public int AssignmentCreatedRevisionCounter
	{
		get
		{
			return _AssignmentCreatedRevisionCounter;
		}
		set
		{
			_AssignmentCreatedRevisionCounter = value;
			OnPropertyChanged("AssignmentCreatedRevisionCounter");
		}
	}

	public decimal? AssignmentCV
	{
		get
		{
			return _AssignmentCV;
		}
		set
		{
			_AssignmentCV = value;
			OnPropertyChanged("AssignmentCV");
		}
	}

	public decimal? AssignmentDelay
	{
		get
		{
			return _AssignmentDelay;
		}
		set
		{
			_AssignmentDelay = value;
			OnPropertyChanged("AssignmentDelay");
		}
	}

	public DateTime? AssignmentFinishDate
	{
		get
		{
			return _AssignmentFinishDate;
		}
		set
		{
			_AssignmentFinishDate = value;
			OnPropertyChanged("AssignmentFinishDate");
		}
	}

	public decimal? AssignmentFinishVariance
	{
		get
		{
			return _AssignmentFinishVariance;
		}
		set
		{
			_AssignmentFinishVariance = value;
			OnPropertyChanged("AssignmentFinishVariance");
		}
	}

	public Guid AssignmentId
	{
		get
		{
			return _AssignmentId;
		}
		set
		{
			_AssignmentId = value;
			OnPropertyChanged("AssignmentId");
		}
	}

	public bool AssignmentIsOverallocated
	{
		get
		{
			return _AssignmentIsOverallocated;
		}
		set
		{
			_AssignmentIsOverallocated = value;
			OnPropertyChanged("AssignmentIsOverallocated");
		}
	}

	public bool AssignmentIsPublished
	{
		get
		{
			return _AssignmentIsPublished;
		}
		set
		{
			_AssignmentIsPublished = value;
			OnPropertyChanged("AssignmentIsPublished");
		}
	}

	public decimal? AssignmentMaterialActualWork
	{
		get
		{
			return _AssignmentMaterialActualWork;
		}
		set
		{
			_AssignmentMaterialActualWork = value;
			OnPropertyChanged("AssignmentMaterialActualWork");
		}
	}

	public decimal? AssignmentMaterialWork
	{
		get
		{
			return _AssignmentMaterialWork;
		}
		set
		{
			_AssignmentMaterialWork = value;
			OnPropertyChanged("AssignmentMaterialWork");
		}
	}

	public DateTime AssignmentModifiedDate
	{
		get
		{
			return _AssignmentModifiedDate;
		}
		set
		{
			_AssignmentModifiedDate = value;
			OnPropertyChanged("AssignmentModifiedDate");
		}
	}

	public int AssignmentModifiedRevisionCounter
	{
		get
		{
			return _AssignmentModifiedRevisionCounter;
		}
		set
		{
			_AssignmentModifiedRevisionCounter = value;
			OnPropertyChanged("AssignmentModifiedRevisionCounter");
		}
	}

	public decimal? AssignmentOvertimeCost
	{
		get
		{
			return _AssignmentOvertimeCost;
		}
		set
		{
			_AssignmentOvertimeCost = value;
			OnPropertyChanged("AssignmentOvertimeCost");
		}
	}

	public decimal? AssignmentOvertimeWork
	{
		get
		{
			return _AssignmentOvertimeWork;
		}
		set
		{
			_AssignmentOvertimeWork = value;
			OnPropertyChanged("AssignmentOvertimeWork");
		}
	}

	public decimal? AssignmentPeakUnits
	{
		get
		{
			return _AssignmentPeakUnits;
		}
		set
		{
			_AssignmentPeakUnits = value;
			OnPropertyChanged("AssignmentPeakUnits");
		}
	}

	public short? AssignmentPercentWorkCompleted
	{
		get
		{
			return _AssignmentPercentWorkCompleted;
		}
		set
		{
			_AssignmentPercentWorkCompleted = value;
			OnPropertyChanged("AssignmentPercentWorkCompleted");
		}
	}

	public decimal AssignmentRegularCost
	{
		get
		{
			return _AssignmentRegularCost;
		}
		set
		{
			_AssignmentRegularCost = value;
			OnPropertyChanged("AssignmentRegularCost");
		}
	}

	public decimal AssignmentRegularWork
	{
		get
		{
			return _AssignmentRegularWork;
		}
		set
		{
			_AssignmentRegularWork = value;
			OnPropertyChanged("AssignmentRegularWork");
		}
	}

	public decimal AssignmentRemainingCost
	{
		get
		{
			return _AssignmentRemainingCost;
		}
		set
		{
			_AssignmentRemainingCost = value;
			OnPropertyChanged("AssignmentRemainingCost");
		}
	}

	public decimal AssignmentRemainingOvertimeCost
	{
		get
		{
			return _AssignmentRemainingOvertimeCost;
		}
		set
		{
			_AssignmentRemainingOvertimeCost = value;
			OnPropertyChanged("AssignmentRemainingOvertimeCost");
		}
	}

	public decimal AssignmentRemainingOvertimeWork
	{
		get
		{
			return _AssignmentRemainingOvertimeWork;
		}
		set
		{
			_AssignmentRemainingOvertimeWork = value;
			OnPropertyChanged("AssignmentRemainingOvertimeWork");
		}
	}

	public decimal AssignmentRemainingRegularCost
	{
		get
		{
			return _AssignmentRemainingRegularCost;
		}
		set
		{
			_AssignmentRemainingRegularCost = value;
			OnPropertyChanged("AssignmentRemainingRegularCost");
		}
	}

	public decimal AssignmentRemainingRegularWork
	{
		get
		{
			return _AssignmentRemainingRegularWork;
		}
		set
		{
			_AssignmentRemainingRegularWork = value;
			OnPropertyChanged("AssignmentRemainingRegularWork");
		}
	}

	public decimal AssignmentRemainingWork
	{
		get
		{
			return _AssignmentRemainingWork;
		}
		set
		{
			_AssignmentRemainingWork = value;
			OnPropertyChanged("AssignmentRemainingWork");
		}
	}

	public decimal AssignmentResourcePlanWork
	{
		get
		{
			return _AssignmentResourcePlanWork;
		}
		set
		{
			_AssignmentResourcePlanWork = value;
			OnPropertyChanged("AssignmentResourcePlanWork");
		}
	}

	public short? AssignmentResourceType
	{
		get
		{
			return _AssignmentResourceType;
		}
		set
		{
			_AssignmentResourceType = value;
			OnPropertyChanged("AssignmentResourceType");
		}
	}

	public DateTime? AssignmentStartDate
	{
		get
		{
			return _AssignmentStartDate;
		}
		set
		{
			_AssignmentStartDate = value;
			OnPropertyChanged("AssignmentStartDate");
		}
	}

	public decimal? AssignmentStartVariance
	{
		get
		{
			return _AssignmentStartVariance;
		}
		set
		{
			_AssignmentStartVariance = value;
			OnPropertyChanged("AssignmentStartVariance");
		}
	}

	public decimal? AssignmentSV
	{
		get
		{
			return _AssignmentSV;
		}
		set
		{
			_AssignmentSV = value;
			OnPropertyChanged("AssignmentSV");
		}
	}

	public int AssignmentType
	{
		get
		{
			return _AssignmentType;
		}
		set
		{
			_AssignmentType = value;
			OnPropertyChanged("AssignmentType");
		}
	}

	public DateTime? AssignmentUpdatesAppliedDate
	{
		get
		{
			return _AssignmentUpdatesAppliedDate;
		}
		set
		{
			_AssignmentUpdatesAppliedDate = value;
			OnPropertyChanged("AssignmentUpdatesAppliedDate");
		}
	}

	public decimal? AssignmentVAC
	{
		get
		{
			return _AssignmentVAC;
		}
		set
		{
			_AssignmentVAC = value;
			OnPropertyChanged("AssignmentVAC");
		}
	}

	public decimal? AssignmentWork
	{
		get
		{
			return _AssignmentWork;
		}
		set
		{
			_AssignmentWork = value;
			OnPropertyChanged("AssignmentWork");
		}
	}

	public decimal? AssignmentWorkVariance
	{
		get
		{
			return _AssignmentWorkVariance;
		}
		set
		{
			_AssignmentWorkVariance = value;
			OnPropertyChanged("AssignmentWorkVariance");
		}
	}

	public bool IsPublic
	{
		get
		{
			return _IsPublic;
		}
		set
		{
			_IsPublic = value;
			OnPropertyChanged("IsPublic");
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

	public Guid ResourceId
	{
		get
		{
			return _ResourceId;
		}
		set
		{
			_ResourceId = value;
			OnPropertyChanged("ResourceId");
		}
	}

	public string ResourceName
	{
		get
		{
			return _ResourceName;
		}
		set
		{
			_ResourceName = value;
			OnPropertyChanged("ResourceName");
		}
	}

	public Guid TaskId
	{
		get
		{
			return _TaskId;
		}
		set
		{
			_TaskId = value;
			OnPropertyChanged("TaskId");
		}
	}

	public bool TaskIsActive
	{
		get
		{
			return _TaskIsActive;
		}
		set
		{
			_TaskIsActive = value;
			OnPropertyChanged("TaskIsActive");
		}
	}

	public string TaskName
	{
		get
		{
			return _TaskName;
		}
		set
		{
			_TaskName = value;
			OnPropertyChanged("TaskName");
		}
	}

	public Guid? TimesheetClassId
	{
		get
		{
			return _TimesheetClassId;
		}
		set
		{
			_TimesheetClassId = value;
			OnPropertyChanged("TimesheetClassId");
		}
	}

	public string TypeDescription
	{
		get
		{
			return _TypeDescription;
		}
		set
		{
			_TypeDescription = value;
			OnPropertyChanged("TypeDescription");
		}
	}

	public string TypeName
	{
		get
		{
			return _TypeName;
		}
		set
		{
			_TypeName = value;
			OnPropertyChanged("TypeName");
		}
	}

	public DataServiceCollection<AssignmentBaseline> Baseline
	{
		get
		{
			return _Baseline;
		}
		set
		{
			_Baseline = value;
			OnPropertyChanged("Baseline");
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

	public Resource Resource
	{
		get
		{
			return _Resource;
		}
		set
		{
			_Resource = value;
			OnPropertyChanged("Resource");
		}
	}

	public Task Task
	{
		get
		{
			return _Task;
		}
		set
		{
			_Task = value;
			OnPropertyChanged("Task");
		}
	}

	public DataServiceCollection<AssignmentTimephasedData> TimephasedData
	{
		get
		{
			return _TimephasedData;
		}
		set
		{
			_TimephasedData = value;
			OnPropertyChanged("TimephasedData");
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
