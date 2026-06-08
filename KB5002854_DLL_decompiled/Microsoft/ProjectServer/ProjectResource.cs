using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "2FAF36DF-9F78-4E6A-8438-D01689D9600D")]
public abstract class ProjectResource : PJClientCallable
{
	internal Lazy<ProjectResourceCustomFieldProvider> _customFieldsProvider;

	private Lazy<Uri> _urlPath;

	private static Lazy<Dictionary<string, string>> _dataSetColumnMap = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>(54)
	{
		{ "RES_MAX_UNITS", "MaximumCapacity" },
		{ "RES_NAME", "Name" },
		{ "CREATED_DATE", "Created" },
		{ "MOD_DATE", "Modified" },
		{ "RB_BASE_COST", "BaselineCost" },
		{ "RB_BASE_WORK", "BaselineWork" },
		{ "RES_ACCRUE_AT", "CostAccrual" },
		{ "RES_ACT_COST", "ActualCost" },
		{ "RES_ACT_OVT_COST", "ActualOvertimeCost" },
		{ "RES_ACT_OVT_WORK", "ActualOvertimeWork" },
		{ "RES_ACT_WORK", "ActualWork" },
		{ "RES_ACWP", "ActualCostWorkPerformed" },
		{ "RES_ASSN_FINISH", "Finish" },
		{ "RES_ASSN_START", "Start" },
		{ "RES_AVAIL_FROM", "AvailableFrom" },
		{ "RES_AVAIL_TO", "AvailableTo" },
		{ "RES_BCWP", "BudetCostWorkPerformed" },
		{ "RES_BCWS", "BudgetedCostWorkScheduled" },
		{ "RES_BOOKING_TYPE", "DefaultBookingType" },
		{ "RES_BUDGET_COST", "BudgetedCost" },
		{ "RES_BUDGET_WORK", "BudgetedWork" },
		{ "RES_CAN_LEVEL", "CanLevel" },
		{ "RES_CODE", "Code" },
		{ "RES_COST", "Cost" },
		{ "RES_COST_CENTER", "CostCenter" },
		{ "RES_COST_PER_USE", "CostPerUse" },
		{ "RES_COST_VAR", "CostVariance" },
		{ "RES_CV", "CurrentCostVariance" },
		{ "RES_GROUP", "Group" },
		{ "RES_INITIALS", "Initials" },
		{ "RES_IS_OVERALLOCATED", "IsOverAllocated" },
		{ "RES_MATERIAL_LABEL", "MaterialLabel" },
		{ "RES_NOTES", "Notes" },
		{ "RES_OVT_COST", "OvertimeCost" },
		{ "RES_OVT_RATE", "OvertimeRate" },
		{ "RES_OVT_RATE_FMT", "OvertimeRateUnits" },
		{ "RES_OVT_WORK", "OvertimeWork" },
		{ "RES_PCT_WORK_COMPLETE", "PercentWorkComplete" },
		{ "RES_PEAK", "PeakWork" },
		{ "RES_PHONETICS", "Phonetics" },
		{ "RES_REG_WORK", "RegularWork" },
		{ "RES_REM_COST", "RemainingCost" },
		{ "RES_REM_OVT_COST", "RemainingOvertimeCost" },
		{ "RES_REM_OVT_WORK", "RemainingOvertimeWork" },
		{ "RES_REM_WORK", "RemainingWork" },
		{ "RES_STD_RATE", "StandardRate" },
		{ "RES_STD_RATE_FMT", "StandardRateUnits" },
		{ "RES_SV", "ScheduleCostVariance" },
		{ "RES_VAC", "CostVarianceAtCompletion" },
		{ "RES_WORK", "Work" },
		{ "RES_WORK_VAR", "WorkVariance" },
		{ "ResourceIsBudget", "IsBudgeted" },
		{ "ResourceIsGeneric", "IsGenericResource" },
		{ "WRES_EMAIL", "Email" }
	});

	internal ProjectResourceCollection Collection { get; set; }

	internal ProjectDataSet ProjectData { get; set; }

	internal ProjectDataSet.ProjectResourceRow ProjectResourceRow { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	internal string ObjectId => PJClientCallable<UpdateTracker>.MergeIds(Collection.ProjectEntity.Id, base.ClientId);

	internal string ObjectVersion => Collection.ProjectEntity.ObjectVersion;

	[ClientCallableProperty]
	public Guid Id => base.ClientId;

	protected bool IsEnterpriseResource
	{
		get
		{
			if (!ProjectResourceRow.IsRES_IS_ENTERPRISE_RESOURCENull())
			{
				return ProjectResourceRow.RES_IS_ENTERPRISE_RESOURCE;
			}
			return false;
		}
	}

	[ClientCallableProperty]
	public EnterpriseResource EnterpriseResource
	{
		get
		{
			if (!IsEnterpriseResource)
			{
				return null;
			}
			return EnterpriseResourceCollection.Instance.GetByGuid(base.ClientId);
		}
	}

	protected SPUser DefaultAssignmentOwnerImpl
	{
		get
		{
			if (!ProjectResourceRow.IsRES_DEF_ASSN_OWNERNull())
			{
				return UsersCollection.Instance.GetSPUserByResourceUid(ProjectResourceRow.RES_DEF_ASSN_OWNER);
			}
			return null;
		}
		set
		{
			EnterpriseResource byUser = EnterpriseResourceCollection.Instance.GetByUser(value);
			if (byUser == null)
			{
				ProjectResourceRow.SetRES_DEF_ASSN_OWNERNull();
			}
			else
			{
				ProjectResourceRow.RES_DEF_ASSN_OWNER = byUser.Id;
			}
		}
	}

	protected double MaximumCapacityImpl
	{
		get
		{
			if (!ProjectResourceRow.IsRES_MAX_UNITSNull())
			{
				return ProjectResourceRow.RES_MAX_UNITS / 10000.0;
			}
			return 1.0;
		}
		set
		{
			ProjectResourceRow.RES_MAX_UNITS = value * 10000.0;
		}
	}

	public string[] CustomFieldNames => _customFieldsProvider.Value.FieldNames.ToArray();

	[ClientCallableProperty]
	public CustomFieldCollection CustomFields => _customFieldsProvider.Value.FieldCollection;

	protected string NameImpl
	{
		get
		{
			if (!ProjectResourceRow.IsRES_NAMENull())
			{
				return ProjectResourceRow.RES_NAME;
			}
			return null;
		}
		set
		{
			ProjectResourceRow.RES_NAME = value;
		}
	}

	[ClientCallableProperty]
	public DateTime Created
	{
		get
		{
			if (!ProjectResourceRow.IsCREATED_DATENull())
			{
				return ProjectResourceRow.CREATED_DATE;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public DateTime Modified
	{
		get
		{
			if (!ProjectResourceRow.IsMOD_DATENull())
			{
				return ProjectResourceRow.MOD_DATE;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public double BaselineCost
	{
		get
		{
			if (!ProjectResourceRow.IsRB_BASE_COSTNull())
			{
				return ProjectResourceRow.RB_BASE_COST;
			}
			return 0.0;
		}
	}

	protected IWork BaselineWorkBase
	{
		get
		{
			if (ProjectResourceRow.IsRB_BASE_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = ProjectResourceRow.RB_BASE_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan BaselineWorkTimeSpan
	{
		get
		{
			IWork baselineWorkBase = BaselineWorkBase;
			if (baselineWorkBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * baselineWorkBase.Value);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int BaselineWorkMilliseconds
	{
		get
		{
			TimeSpan baselineWorkTimeSpan = BaselineWorkTimeSpan;
			if (baselineWorkTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)baselineWorkTimeSpan.TotalMilliseconds;
		}
	}

	[ClientCallableProperty]
	public string BaselineWork => FormatWork(BaselineWorkBase);

	protected AccrueAt CostAccrualImpl
	{
		get
		{
			if (!ProjectResourceRow.IsRES_ACCRUE_ATNull())
			{
				return EnumConverter.ToEnumValue<AccrueAt>(ProjectResourceRow.RES_ACCRUE_AT);
			}
			return AccrueAt.NotSpecified;
		}
		set
		{
			if (value == AccrueAt.NotSpecified)
			{
				ProjectResourceRow.SetRES_ACCRUE_ATNull();
			}
			else
			{
				ProjectResourceRow.RES_ACCRUE_AT = (short)EnumConverter.ToInt(value);
			}
		}
	}

	[ClientCallableProperty]
	public double ActualCost
	{
		get
		{
			if (!ProjectResourceRow.IsRES_ACT_COSTNull())
			{
				return ProjectResourceRow.RES_ACT_COST;
			}
			return 0.0;
		}
	}

	[ClientCallableProperty]
	public double ActualOvertimeCost
	{
		get
		{
			if (!ProjectResourceRow.IsRES_ACT_OVT_COSTNull())
			{
				return ProjectResourceRow.RES_ACT_OVT_COST;
			}
			return 0.0;
		}
	}

	protected IWork ActualOvertimeWorkBase
	{
		get
		{
			if (ProjectResourceRow.IsRES_ACT_OVT_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = ProjectResourceRow.RES_ACT_OVT_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan ActualOvertimeWorkTimeSpan
	{
		get
		{
			IWork actualOvertimeWorkBase = ActualOvertimeWorkBase;
			if (actualOvertimeWorkBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * actualOvertimeWorkBase.Value);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int ActualOvertimeWorkMilliseconds
	{
		get
		{
			TimeSpan actualOvertimeWorkTimeSpan = ActualOvertimeWorkTimeSpan;
			if (actualOvertimeWorkTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)actualOvertimeWorkTimeSpan.TotalMilliseconds;
		}
	}

	[ClientCallableProperty]
	public string ActualOvertimeWork => FormatWork(ActualOvertimeWorkBase);

	protected IWork ActualWorkBase
	{
		get
		{
			if (ProjectResourceRow.IsRES_ACT_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = ProjectResourceRow.RES_ACT_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan ActualWorkTimeSpan
	{
		get
		{
			IWork actualWorkBase = ActualWorkBase;
			if (actualWorkBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * actualWorkBase.Value);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int ActualWorkMilliseconds
	{
		get
		{
			TimeSpan actualWorkTimeSpan = ActualWorkTimeSpan;
			if (actualWorkTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)actualWorkTimeSpan.TotalMilliseconds;
		}
	}

	[ClientCallableProperty]
	public string ActualWork => FormatWork(ActualWorkBase);

	protected IWork ActualCostWorkPerformedBase
	{
		get
		{
			if (ProjectResourceRow.IsRES_ACWPNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = ProjectResourceRow.RES_ACWP;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan ActualCostWorkPerformedTimeSpan
	{
		get
		{
			IWork actualCostWorkPerformedBase = ActualCostWorkPerformedBase;
			if (actualCostWorkPerformedBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * actualCostWorkPerformedBase.Value);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int ActualCostWorkPerformedMilliseconds
	{
		get
		{
			TimeSpan actualCostWorkPerformedTimeSpan = ActualCostWorkPerformedTimeSpan;
			if (actualCostWorkPerformedTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)actualCostWorkPerformedTimeSpan.TotalMilliseconds;
		}
	}

	[ClientCallableProperty]
	public string ActualCostWorkPerformed => FormatWork(ActualCostWorkPerformedBase);

	[ClientCallableProperty]
	public DateTime Finish
	{
		get
		{
			if (!ProjectResourceRow.IsRES_ASSN_FINISHNull())
			{
				return ProjectResourceRow.RES_ASSN_FINISH;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public DateTime Start
	{
		get
		{
			if (!ProjectResourceRow.IsRES_ASSN_STARTNull())
			{
				return ProjectResourceRow.RES_ASSN_START;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public DateTime AvailableFrom
	{
		get
		{
			if (!ProjectResourceRow.IsRES_AVAIL_FROMNull())
			{
				return ProjectResourceRow.RES_AVAIL_FROM;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public DateTime AvailableTo
	{
		get
		{
			if (!ProjectResourceRow.IsRES_AVAIL_TONull())
			{
				return ProjectResourceRow.RES_AVAIL_TO;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public double BudetCostWorkPerformed
	{
		get
		{
			if (!ProjectResourceRow.IsRES_BCWPNull())
			{
				return ProjectResourceRow.RES_BCWP;
			}
			return 0.0;
		}
	}

	[ClientCallableProperty]
	public double BudgetedCostWorkScheduled
	{
		get
		{
			if (!ProjectResourceRow.IsRES_BCWSNull())
			{
				return ProjectResourceRow.RES_BCWS;
			}
			return 0.0;
		}
	}

	protected BookingType DefaultBookingTypeImpl
	{
		get
		{
			if (!ProjectResourceRow.IsRES_BOOKING_TYPENull())
			{
				return EnumConverter.ToEnumValue<BookingType>(ProjectResourceRow.RES_BOOKING_TYPE);
			}
			return BookingType.NotSpecified;
		}
		set
		{
			if (value == BookingType.NotSpecified)
			{
				ProjectResourceRow.SetRES_BOOKING_TYPENull();
			}
			else
			{
				ProjectResourceRow.RES_BOOKING_TYPE = EnumConverter.ToInt(value);
			}
		}
	}

	[ClientCallableProperty]
	public double BudgetedCost
	{
		get
		{
			if (!ProjectResourceRow.IsRES_BUDGET_COSTNull())
			{
				return ProjectResourceRow.RES_BUDGET_COST;
			}
			return 0.0;
		}
	}

	protected IWork BudgetedWorkBase
	{
		get
		{
			if (ProjectResourceRow.IsRES_BUDGET_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = ProjectResourceRow.RES_BUDGET_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan BudgetedWorkTimeSpan
	{
		get
		{
			IWork budgetedWorkBase = BudgetedWorkBase;
			if (budgetedWorkBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * budgetedWorkBase.Value);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int BudgetedWorkMilliseconds
	{
		get
		{
			TimeSpan budgetedWorkTimeSpan = BudgetedWorkTimeSpan;
			if (budgetedWorkTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)budgetedWorkTimeSpan.TotalMilliseconds;
		}
	}

	[ClientCallableProperty]
	public string BudgetedWork => FormatWork(BudgetedWorkBase);

	protected bool CanLevelImpl
	{
		get
		{
			if (!ProjectResourceRow.IsRES_CAN_LEVELNull())
			{
				return ProjectResourceRow.RES_CAN_LEVEL;
			}
			return false;
		}
		set
		{
			ProjectResourceRow.RES_CAN_LEVEL = value;
		}
	}

	protected string CodeImpl
	{
		get
		{
			if (!ProjectResourceRow.IsRES_CODENull())
			{
				return ProjectResourceRow.RES_CODE;
			}
			return null;
		}
		set
		{
			ProjectResourceRow.RES_CODE = value;
		}
	}

	[ClientCallableProperty]
	public double Cost
	{
		get
		{
			if (!ProjectResourceRow.IsRES_COSTNull())
			{
				return ProjectResourceRow.RES_COST;
			}
			return 0.0;
		}
	}

	protected string CostCenterImpl
	{
		get
		{
			if (!ProjectResourceRow.IsRES_COST_CENTERNull())
			{
				return ProjectResourceRow.RES_COST_CENTER;
			}
			return null;
		}
		set
		{
			ProjectResourceRow.RES_COST_CENTER = value;
		}
	}

	protected double CostPerUseImpl
	{
		get
		{
			if (!ProjectResourceRow.IsRES_COST_PER_USENull())
			{
				return ProjectResourceRow.RES_COST_PER_USE;
			}
			return 0.0;
		}
		set
		{
			ProjectResourceRow.RES_COST_PER_USE = value;
		}
	}

	[ClientCallableProperty]
	public double CostVariance
	{
		get
		{
			if (!ProjectResourceRow.IsRES_COST_VARNull())
			{
				return ProjectResourceRow.RES_COST_VAR;
			}
			return 0.0;
		}
	}

	[ClientCallableProperty]
	public double CurrentCostVariance
	{
		get
		{
			if (!ProjectResourceRow.IsRES_CVNull())
			{
				return ProjectResourceRow.RES_CV;
			}
			return 0.0;
		}
	}

	protected string GroupImpl
	{
		get
		{
			if (!ProjectResourceRow.IsRES_GROUPNull())
			{
				return ProjectResourceRow.RES_GROUP;
			}
			return null;
		}
		set
		{
			ProjectResourceRow.RES_GROUP = value;
		}
	}

	protected string InitialsImpl
	{
		get
		{
			if (!ProjectResourceRow.IsRES_INITIALSNull())
			{
				return ProjectResourceRow.RES_INITIALS;
			}
			return null;
		}
		set
		{
			ProjectResourceRow.RES_INITIALS = value;
		}
	}

	[ClientCallableProperty]
	public bool IsOverAllocated
	{
		get
		{
			if (!ProjectResourceRow.IsRES_IS_OVERALLOCATEDNull())
			{
				return ProjectResourceRow.RES_IS_OVERALLOCATED;
			}
			return false;
		}
	}

	protected string MaterialLabelImpl
	{
		get
		{
			if (!ProjectResourceRow.IsRES_MATERIAL_LABELNull())
			{
				return ProjectResourceRow.RES_MATERIAL_LABEL;
			}
			return null;
		}
		set
		{
			ProjectResourceRow.RES_MATERIAL_LABEL = value;
		}
	}

	[ClientCallableProperty]
	public string Notes
	{
		get
		{
			if (!ProjectResourceRow.IsRES_NOTESNull())
			{
				return ProjectResourceRow.RES_NOTES;
			}
			return null;
		}
	}

	[ClientCallableProperty]
	public double OvertimeCost
	{
		get
		{
			if (!ProjectResourceRow.IsRES_OVT_COSTNull())
			{
				return ProjectResourceRow.RES_OVT_COST;
			}
			return 0.0;
		}
	}

	protected double OvertimeRateImpl
	{
		get
		{
			if (!ProjectResourceRow.IsRES_OVT_RATENull())
			{
				return ProjectResourceRow.RES_OVT_RATE;
			}
			return 0.0;
		}
		set
		{
			ProjectResourceRow.RES_OVT_RATE = value;
		}
	}

	protected Resource.OvertimeRateFormat OvertimeRateUnitsImpl
	{
		get
		{
			if (!ProjectResourceRow.IsRES_OVT_RATE_FMTNull())
			{
				return (Resource.OvertimeRateFormat)ProjectResourceRow.RES_OVT_RATE_FMT;
			}
			return Resource.OvertimeRateFormat.Hour;
		}
		set
		{
			if (value == Resource.OvertimeRateFormat.Hour)
			{
				ProjectResourceRow.SetRES_OVT_RATE_FMTNull();
			}
			else
			{
				ProjectResourceRow.RES_OVT_RATE_FMT = (int)value;
			}
		}
	}

	protected IWork OvertimeWorkBase
	{
		get
		{
			if (ProjectResourceRow.IsRES_OVT_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = ProjectResourceRow.RES_OVT_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan OvertimeWorkTimeSpan
	{
		get
		{
			IWork overtimeWorkBase = OvertimeWorkBase;
			if (overtimeWorkBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * overtimeWorkBase.Value);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int OvertimeWorkMilliseconds
	{
		get
		{
			TimeSpan overtimeWorkTimeSpan = OvertimeWorkTimeSpan;
			if (overtimeWorkTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)overtimeWorkTimeSpan.TotalMilliseconds;
		}
	}

	[ClientCallableProperty]
	public string OvertimeWork => FormatWork(OvertimeWorkBase);

	[ClientCallableProperty]
	public int PercentWorkComplete
	{
		get
		{
			if (!ProjectResourceRow.IsRES_PCT_WORK_COMPLETENull())
			{
				return ProjectResourceRow.RES_PCT_WORK_COMPLETE;
			}
			return 0;
		}
	}

	protected IWork PeakWorkBase
	{
		get
		{
			if (ProjectResourceRow.IsRES_PEAKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = ProjectResourceRow.RES_PEAK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan PeakWorkTimeSpan
	{
		get
		{
			IWork peakWorkBase = PeakWorkBase;
			if (peakWorkBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * peakWorkBase.Value);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int PeakWorkMilliseconds
	{
		get
		{
			TimeSpan peakWorkTimeSpan = PeakWorkTimeSpan;
			if (peakWorkTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)peakWorkTimeSpan.TotalMilliseconds;
		}
	}

	[ClientCallableProperty]
	public string PeakWork => FormatWork(PeakWorkBase);

	protected string PhoneticsImpl
	{
		get
		{
			if (!ProjectResourceRow.IsRES_PHONETICSNull())
			{
				return ProjectResourceRow.RES_PHONETICS;
			}
			return null;
		}
		set
		{
			ProjectResourceRow.RES_PHONETICS = value;
		}
	}

	protected IWork RegularWorkBase
	{
		get
		{
			if (ProjectResourceRow.IsRES_REG_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = ProjectResourceRow.RES_REG_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan RegularWorkTimeSpan
	{
		get
		{
			IWork regularWorkBase = RegularWorkBase;
			if (regularWorkBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * regularWorkBase.Value);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int RegularWorkMilliseconds
	{
		get
		{
			TimeSpan regularWorkTimeSpan = RegularWorkTimeSpan;
			if (regularWorkTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)regularWorkTimeSpan.TotalMilliseconds;
		}
	}

	[ClientCallableProperty]
	public string RegularWork => FormatWork(RegularWorkBase);

	[ClientCallableProperty]
	public double RemainingCost
	{
		get
		{
			if (!ProjectResourceRow.IsRES_REM_COSTNull())
			{
				return ProjectResourceRow.RES_REM_COST;
			}
			return 0.0;
		}
	}

	[ClientCallableProperty]
	public double RemainingOvertimeCost
	{
		get
		{
			if (!ProjectResourceRow.IsRES_REM_OVT_COSTNull())
			{
				return ProjectResourceRow.RES_REM_OVT_COST;
			}
			return 0.0;
		}
	}

	protected IWork RemainingOvertimeWorkBase
	{
		get
		{
			if (ProjectResourceRow.IsRES_REM_OVT_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = ProjectResourceRow.RES_REM_OVT_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan RemainingOvertimeWorkTimeSpan
	{
		get
		{
			IWork remainingOvertimeWorkBase = RemainingOvertimeWorkBase;
			if (remainingOvertimeWorkBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * remainingOvertimeWorkBase.Value);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int RemainingOvertimeWorkMilliseconds
	{
		get
		{
			TimeSpan remainingOvertimeWorkTimeSpan = RemainingOvertimeWorkTimeSpan;
			if (remainingOvertimeWorkTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)remainingOvertimeWorkTimeSpan.TotalMilliseconds;
		}
	}

	[ClientCallableProperty]
	public string RemainingOvertimeWork => FormatWork(RemainingOvertimeWorkBase);

	protected IWork RemainingWorkBase
	{
		get
		{
			if (ProjectResourceRow.IsRES_REM_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = ProjectResourceRow.RES_REM_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan RemainingWorkTimeSpan
	{
		get
		{
			IWork remainingWorkBase = RemainingWorkBase;
			if (remainingWorkBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * remainingWorkBase.Value);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int RemainingWorkMilliseconds
	{
		get
		{
			TimeSpan remainingWorkTimeSpan = RemainingWorkTimeSpan;
			if (remainingWorkTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)remainingWorkTimeSpan.TotalMilliseconds;
		}
	}

	[ClientCallableProperty]
	public string RemainingWork => FormatWork(RemainingWorkBase);

	protected double StandardRateImpl
	{
		get
		{
			if (!ProjectResourceRow.IsRES_STD_RATENull())
			{
				return ProjectResourceRow.RES_STD_RATE;
			}
			return 0.0;
		}
		set
		{
			ProjectResourceRow.RES_STD_RATE = value;
		}
	}

	protected Resource.StandardRateFormat StandardRateUnitsImpl
	{
		get
		{
			if (!ProjectResourceRow.IsRES_STD_RATE_FMTNull())
			{
				return (Resource.StandardRateFormat)ProjectResourceRow.RES_STD_RATE_FMT;
			}
			return Resource.StandardRateFormat.Hour;
		}
		set
		{
			if (value == Resource.StandardRateFormat.Hour)
			{
				ProjectResourceRow.SetRES_STD_RATE_FMTNull();
			}
			else
			{
				ProjectResourceRow.RES_STD_RATE_FMT = (int)value;
			}
		}
	}

	[ClientCallableProperty]
	public double ScheduleCostVariance
	{
		get
		{
			if (!ProjectResourceRow.IsRES_SVNull())
			{
				return ProjectResourceRow.RES_SV;
			}
			return 0.0;
		}
	}

	[ClientCallableProperty]
	public double CostVarianceAtCompletion
	{
		get
		{
			if (!ProjectResourceRow.IsRES_VACNull())
			{
				return ProjectResourceRow.RES_VAC;
			}
			return 0.0;
		}
	}

	protected IWork WorkBase
	{
		get
		{
			if (ProjectResourceRow.IsRES_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = ProjectResourceRow.RES_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan WorkTimeSpan
	{
		get
		{
			IWork workBase = WorkBase;
			if (workBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * workBase.Value);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int WorkMilliseconds
	{
		get
		{
			TimeSpan workTimeSpan = WorkTimeSpan;
			if (workTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)workTimeSpan.TotalMilliseconds;
		}
	}

	[ClientCallableProperty]
	public string Work => FormatWork(WorkBase);

	protected IWork WorkVarianceBase
	{
		get
		{
			if (ProjectResourceRow.IsRES_WORK_VARNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = ProjectResourceRow.RES_WORK_VAR;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan WorkVarianceTimeSpan
	{
		get
		{
			IWork workVarianceBase = WorkVarianceBase;
			if (workVarianceBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * workVarianceBase.Value);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int WorkVarianceMilliseconds
	{
		get
		{
			TimeSpan workVarianceTimeSpan = WorkVarianceTimeSpan;
			if (workVarianceTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)workVarianceTimeSpan.TotalMilliseconds;
		}
	}

	[ClientCallableProperty]
	public string WorkVariance => FormatWork(WorkVarianceBase);

	[ClientCallableProperty]
	public bool IsBudgeted
	{
		get
		{
			if (!ProjectResourceRow.IsResourceIsBudgetNull())
			{
				return ProjectResourceRow.ResourceIsBudget;
			}
			return false;
		}
	}

	[ClientCallableProperty]
	public bool IsGenericResource
	{
		get
		{
			if (!ProjectResourceRow.IsResourceIsGenericNull())
			{
				return ProjectResourceRow.ResourceIsGeneric;
			}
			return false;
		}
	}

	protected string EmailImpl
	{
		get
		{
			if (!ProjectResourceRow.IsWRES_EMAILNull())
			{
				return ProjectResourceRow.WRES_EMAIL;
			}
			return null;
		}
		set
		{
			ProjectResourceRow.WRES_EMAIL = value;
		}
	}

	public static Dictionary<string, string> DataSetColumnMap => _dataSetColumnMap.Value;

	protected ProjectResource()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')", new object[2] { Collection.UrlPath, base.ClientId }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
		_customFieldsProvider = new Lazy<ProjectResourceCustomFieldProvider>(() => new ProjectResourceCustomFieldProvider(base.ClientId, Collection.ProjectEntity.Id, ProjectData, this is DraftProjectResource));
	}

	protected override void ConfigureConverter(TextConverter converter)
	{
		base.ConfigureConverter(converter);
		Collection.ProjectEntity.OverrideCurrency(converter);
	}

	public object GetCustomFieldValue(string fieldName)
	{
		object result = null;
		if (CustomField.TryParseName(fieldName, out var id) || LocalCustomField.TryParseName(fieldName, out id))
		{
			result = GetCustomFieldById(id);
		}
		return result;
	}

	public object GetCustomFieldById(Guid fieldId)
	{
		return _customFieldsProvider.Value[fieldId]?.Value;
	}
}
