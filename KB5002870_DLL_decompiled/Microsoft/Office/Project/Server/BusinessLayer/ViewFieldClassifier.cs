using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ViewFieldClassifier
{
	public interface IViewType
	{
		PWAViewType Type { get; }

		bool IsFieldInView(EnterpriseCustomViewField field);

		bool IsFieldInView(StaticViewFieldsData.StaticViewFieldData field);
	}

	internal abstract class ListFilteredViewType
	{
		private HashSet<Guid> _fieldsToFilter;

		private HashSet<Guid> FieldsToFilter
		{
			get
			{
				if (_fieldsToFilter == null)
				{
					_fieldsToFilter = new HashSet<Guid>(GetFieldsToFilter());
				}
				return _fieldsToFilter;
			}
		}

		protected abstract IEnumerable<Guid> GetFieldsToFilter();

		public virtual bool IsFieldInView(StaticViewFieldsData.StaticViewFieldData field)
		{
			return !FieldsToFilter.Contains(field.Uid);
		}

		public virtual bool IsFieldInView(EnterpriseCustomViewField field)
		{
			return !FieldsToFilter.Contains(field.Uid);
		}
	}

	internal class MyWorkViewType : ListFilteredViewType, IViewType
	{
		private HashSet<Guid> _builtinFieldsToInclude = new HashSet<Guid>
		{
			ViewFieldUid.TaskMode,
			ViewConstants.MyWorkTaskHierarchyUID,
			ViewFieldUid.TaskBaselineDeliverableStart,
			ViewFieldUid.TaskBaselineDeliverableFinish,
			ViewFieldUid.BaselineCost,
			ViewFieldUid.BaselineFinish,
			ViewFieldUid.BaselineStart,
			ViewFieldUid.BaselineWork
		};

		public PWAViewType Type => PWAViewType.MyWork;

		protected override IEnumerable<Guid> GetFieldsToFilter()
		{
			return new Guid[116]
			{
				ViewFieldUid.TPMAccept,
				ViewFieldUid.Baseline1Cost,
				ViewFieldUid.Baseline1Finish,
				ViewFieldUid.Baseline1Start,
				ViewFieldUid.Baseline2Cost,
				ViewFieldUid.Baseline2Finish,
				ViewFieldUid.Baseline2Start,
				ViewFieldUid.Baseline2Work,
				ViewFieldUid.Baseline3Cost,
				ViewFieldUid.Baseline3Finish,
				ViewFieldUid.Baseline3Start,
				ViewFieldUid.Baseline3Work,
				ViewFieldUid.Baseline4Cost,
				ViewFieldUid.Baseline4Finish,
				ViewFieldUid.Baseline4Start,
				ViewFieldUid.Baseline4Work,
				ViewFieldUid.Baseline5Cost,
				ViewFieldUid.Baseline5Finish,
				ViewFieldUid.Baseline5Start,
				ViewFieldUid.Baseline5Work,
				ViewFieldUid.Baseline6Cost,
				ViewFieldUid.Baseline6Finish,
				ViewFieldUid.Baseline6Start,
				ViewFieldUid.Baseline6Work,
				ViewFieldUid.Baseline7Cost,
				ViewFieldUid.Baseline7Finish,
				ViewFieldUid.Baseline7Start,
				ViewFieldUid.Baseline7Work,
				ViewFieldUid.Baseline8Cost,
				ViewFieldUid.Baseline8Finish,
				ViewFieldUid.Baseline8Start,
				ViewFieldUid.Baseline8Work,
				ViewFieldUid.Baseline9Cost,
				ViewFieldUid.Baseline9Finish,
				ViewFieldUid.Baseline9Start,
				ViewFieldUid.Baseline9Work,
				ViewFieldUid.Baseline1Work,
				ViewFieldUid.Baseline10Cost,
				ViewFieldUid.Baseline10Finish,
				ViewFieldUid.Baseline10Start,
				ViewFieldUid.Baseline10Work,
				ViewFieldUid.ResourceDefaultAssignmentOwner,
				ViewFieldUid.TaskNameAssignment,
				ViewFieldUid.TaskACWP,
				ViewFieldUid.TaskBCWP,
				ViewFieldUid.TaskBCWS,
				ViewFieldUid.TaskCostVariance,
				ViewFieldUid.TaskCV,
				ViewFieldUid.TaskHyperlinkAddress,
				ViewFieldUid.TaskOverallocated,
				ViewFieldUid.TaskPredecessors,
				ViewFieldUid.TaskRemainingCost,
				ViewFieldUid.TaskStartVariance,
				ViewFieldUid.TaskSuccessors,
				ViewFieldUid.TaskSV,
				ViewFieldUid.TaskVAC,
				ViewFieldUid.TaskWorkVariance,
				ViewFieldUid.ResCV,
				ViewFieldUid.ResACWP,
				ViewFieldUid.ResBCWP,
				ViewFieldUid.ResBCWS,
				ViewFieldUid.ResBookingType,
				ViewFieldUid.ResCostVariance,
				ViewFieldUid.ResHyperlink,
				ViewFieldUid.ResHyperlinkAddress,
				ViewFieldUid.ResOverallocated,
				ViewFieldUid.ResRemainingCost,
				ViewFieldUid.ResVAC,
				ViewFieldUid.ResSV,
				ViewFieldUid.ResWorkVariance,
				CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_OUTLINECODE1,
				CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_OUTLINECODE2,
				CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_OUTLINECODE3,
				CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_OUTLINECODE4,
				CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_OUTLINECODE5,
				CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_OUTLINECODE6,
				CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_OUTLINECODE7,
				CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_OUTLINECODE8,
				CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_OUTLINECODE9,
				CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_OUTLINECODE10,
				ViewConstants.ACWPAssignment,
				ViewConstants.AssignmentDelay,
				ViewConstants.AssignmentOwner,
				ViewConstants.BCWPAssignment,
				ViewConstants.BCWSAssignment,
				ViewConstants.AssignmentBookingType,
				ViewConstants.TaskConstraintDate,
				ViewConstants.TaskConstraintType,
				ViewConstants.CostVarianceAssignment,
				ViewConstants.CPITask,
				ViewConstants.CVAssignment,
				ViewConstants.CVPTask,
				ViewConstants.DurationVarianceTask,
				ViewConstants.EACTask,
				ViewConstants.EarlyFinishTask,
				ViewConstants.EarlyStartTask,
				ViewConstants.EarnedValueMethodTask,
				ViewConstants.FinishVarianceAssignment,
				ViewConstants.FinishVarianceTask,
				ViewConstants.FixedCostAccrualTask,
				ViewFieldUid.TaskFreeSlack,
				ViewConstants.HyperlinkAddressAssignment,
				ViewConstants.HyperlinkHRefAssignment,
				ViewConstants.ResourceId,
				ViewConstants.LateFinishTask,
				ViewConstants.LateStartTask,
				ViewConstants.OverAllocatedAssignment,
				ViewConstants.TaskSPI,
				ViewConstants.StartSlackTask,
				ViewConstants.StartVarianceAssignment,
				ViewConstants.SVAssignment,
				ViewConstants.SVPTask,
				ViewConstants.TCPITask,
				ViewConstants.TotalSlackTask,
				ViewConstants.VACAssignment,
				ViewConstants.WorkVarianceAssignment
			};
		}

		public override bool IsFieldInView(StaticViewFieldsData.StaticViewFieldData field)
		{
			if (!base.IsFieldInView(field) || field.InWebClientView != 1)
			{
				return _builtinFieldsToInclude.Contains(field.Uid);
			}
			return true;
		}

		public override bool IsFieldInView(EnterpriseCustomViewField field)
		{
			if (!(field.TableUid == ViewConstants.ViewResourceTableUid) && !(field.TableUid == ViewConstants.ViewProjectTableUid))
			{
				return !field.IsGraphicalIndicator;
			}
			return false;
		}
	}

	internal class ResourcePlanViewType : IViewType
	{
		public PWAViewType Type => PWAViewType.ResourcePlan;

		public bool IsFieldInView(StaticViewFieldsData.StaticViewFieldData field)
		{
			return field.InResPlanView == 1;
		}

		public bool IsFieldInView(EnterpriseCustomViewField field)
		{
			if (field.EntityType != CustomFieldEntityType.Project)
			{
				if (field.EntityType == CustomFieldEntityType.Resource)
				{
					return !field.IsFormula;
				}
				return true;
			}
			return false;
		}
	}

	internal class ProjectCenterViewType : IViewType
	{
		public PWAViewType Type => PWAViewType.ProjectCenter;

		public bool IsFieldInView(StaticViewFieldsData.StaticViewFieldData field)
		{
			return field.InPortfolioView == 1;
		}

		public bool IsFieldInView(EnterpriseCustomViewField field)
		{
			return field.EntityType == CustomFieldEntityType.Project;
		}
	}

	internal class ProjectDrilldownAssignmentViewType : IViewType
	{
		private HashSet<Guid> _builtinFieldsToInclude = new HashSet<Guid> { ViewFieldUid.ResourceIsTeam };

		public PWAViewType Type => PWAViewType.ProjectDrilldownAssignment;

		public bool IsFieldInView(StaticViewFieldsData.StaticViewFieldData field)
		{
			if (!(field.WtableUid == ViewConstants.ViewAssignmentTableUid) || field.InProjectView != 1)
			{
				return _builtinFieldsToInclude.Contains(field.Uid);
			}
			return true;
		}

		public bool IsFieldInView(EnterpriseCustomViewField field)
		{
			if (field.EntityType != CustomFieldEntityType.Resource || (!field.IsFormula && !field.IsGraphicalIndicator))
			{
				return field.EntityType != CustomFieldEntityType.Project;
			}
			return false;
		}
	}

	internal class ProjectDrilldownResourceViewType : IViewType
	{
		public PWAViewType Type => PWAViewType.ProjectDrilldownResource;

		public bool IsFieldInView(StaticViewFieldsData.StaticViewFieldData field)
		{
			if (field.WtableUid == ViewConstants.ViewResourceTableUid)
			{
				return field.InProjectView == 1;
			}
			return false;
		}

		public bool IsFieldInView(EnterpriseCustomViewField field)
		{
			if (field.EntityType == CustomFieldEntityType.Resource && !field.IsFormula)
			{
				return !field.IsGraphicalIndicator;
			}
			return false;
		}
	}

	internal class ProjectDrilldownTaskViewType : ListFilteredViewType, IViewType
	{
		private HashSet<Guid> _builtinFieldsToInclude = new HashSet<Guid>
		{
			ViewFieldUid.AssignmentStatusManagers,
			ViewFieldUid.ProjectProjectName
		};

		public PWAViewType Type => PWAViewType.ProjectDrilldownTask;

		protected override IEnumerable<Guid> GetFieldsToFilter()
		{
			return new Guid[26]
			{
				ViewConstants.Author,
				ViewConstants.Company,
				ViewConstants.Category,
				ViewConstants.Keywords,
				ViewConstants.Manager,
				ViewConstants.Revision,
				ViewConstants.Subject,
				ViewFieldUid.TaskSuccessors,
				ViewFieldUid.TaskResourceGroup,
				ViewFieldUid.TaskResourceNames,
				ViewFieldUid.TaskResourcePhonetics,
				ViewFieldUid.TaskResponsePending,
				ViewFieldUid.TaskWBSPredecessors,
				ViewFieldUid.TaskWBSSuccessors,
				ViewFieldUid.DurationEstimated1,
				ViewFieldUid.DurationEstimated2,
				ViewFieldUid.DurationEstimated3,
				ViewFieldUid.DurationEstimated4,
				ViewFieldUid.DurationEstimated5,
				ViewFieldUid.DurationEstimated6,
				ViewFieldUid.DurationEstimated7,
				ViewFieldUid.DurationEstimated8,
				ViewFieldUid.DurationEstimated9,
				ViewFieldUid.DurationEstimated10,
				ViewFieldUid.TaskCommitmentGuid,
				ViewFieldUid.TaskCommitmentType
			};
		}

		public override bool IsFieldInView(StaticViewFieldsData.StaticViewFieldData field)
		{
			if (base.IsFieldInView(field) && field.InProjectView == 1)
			{
				if (!(field.WtableUid == ViewConstants.ViewTaskTableUid))
				{
					return _builtinFieldsToInclude.Contains(field.Uid);
				}
				return true;
			}
			return false;
		}

		public override bool IsFieldInView(EnterpriseCustomViewField field)
		{
			return field.EntityType == CustomFieldEntityType.Task;
		}
	}

	internal class ProjectDrilldownViewType : IViewType
	{
		private IViewType[] subTypes = new IViewType[3]
		{
			new ProjectDrilldownAssignmentViewType(),
			new ProjectDrilldownResourceViewType(),
			new ProjectDrilldownTaskViewType()
		};

		public PWAViewType Type => PWAViewType.ProjectDrilldown;

		public static IEnumerable<IViewType> InitProjectDrilldownViews()
		{
			return new IViewType[4]
			{
				new ProjectDrilldownViewType(),
				new ProjectDrilldownAssignmentViewType(),
				new ProjectDrilldownResourceViewType(),
				new ProjectDrilldownTaskViewType()
			};
		}

		public bool IsFieldInView(StaticViewFieldsData.StaticViewFieldData field)
		{
			return subTypes.Any((IViewType subType) => subType.IsFieldInView(field));
		}

		public bool IsFieldInView(EnterpriseCustomViewField field)
		{
			return subTypes.Any((IViewType subType) => subType.IsFieldInView(field));
		}

		private ProjectDrilldownViewType()
		{
		}
	}

	internal class ResourceAssignmentViewType : ListFilteredViewType, IViewType
	{
		private HashSet<Guid> _builtInFieldsToInclude = new HashSet<Guid>
		{
			ViewFieldUid.ResourceIsTeam,
			ViewFieldUid.BaselineCost,
			ViewFieldUid.TaskBaselineDeliverableFinish,
			ViewFieldUid.TaskBaselineDeliverableStart,
			ViewFieldUid.BaselineFinish,
			ViewFieldUid.BaselineStart,
			ViewFieldUid.BaselineWork
		};

		private HashSet<Guid> _customFieldsToExclude = new HashSet<Guid> { CustomField.TASK_FLAG_STATUS_MD_PROP_UID };

		public PWAViewType Type => PWAViewType.ResourceAssignment;

		protected override IEnumerable<Guid> GetFieldsToFilter()
		{
			return new Guid[67]
			{
				ViewFieldUid.TaskID,
				ViewFieldUid.TaskAssignmentDelay,
				ViewFieldUid.TaskNameAssignment,
				ViewFieldUid.TaskACWP,
				ViewFieldUid.TaskBCWP,
				ViewFieldUid.TaskBCWS,
				ViewFieldUid.TaskCostVariance,
				ViewFieldUid.TaskCV,
				ViewFieldUid.TaskHyperlink,
				ViewFieldUid.TaskHyperlinkAddress,
				ViewFieldUid.TaskOverallocated,
				ViewFieldUid.TaskPredecessors,
				ViewFieldUid.TaskRemainingCost,
				ViewFieldUid.TaskSuccessors,
				ViewFieldUid.TaskSV,
				ViewFieldUid.TaskVAC,
				ViewFieldUid.TaskWorkVariance,
				ViewFieldUid.ResACWP,
				ViewFieldUid.ResBCWP,
				ViewFieldUid.ResBCWS,
				ViewFieldUid.ResCostVariance,
				ViewFieldUid.ResCV,
				ViewFieldUid.ResHyperlink,
				ViewFieldUid.ResHyperlinkAddress,
				ViewFieldUid.ResOverallocated,
				ViewFieldUid.ResRemainingCost,
				ViewFieldUid.ResSV,
				ViewFieldUid.ResVAC,
				ViewFieldUid.ResWorkVariance,
				ViewConstants.ACWPAssignment,
				ViewConstants.BCWPAssignment,
				ViewConstants.BCWSAssignment,
				ViewConstants.ResourceBookingType,
				ViewConstants.TaskConstraintDate,
				ViewConstants.TaskConstraintType,
				ViewConstants.CostVarianceAssignment,
				ViewConstants.CPITask,
				ViewConstants.CVAssignment,
				ViewConstants.CVPTask,
				ViewFieldUid.ResourceDefaultAssignmentOwner,
				ViewConstants.DurationVarianceTask,
				ViewConstants.EACTask,
				ViewConstants.EarlyFinishTask,
				ViewConstants.EarlyStartTask,
				ViewConstants.EarnedValueMethodTask,
				ViewConstants.FinishVarianceTask,
				ViewConstants.FinishVarianceAssignment,
				ViewConstants.FixedCostTask,
				ViewConstants.FixedCostAccrualTask,
				ViewConstants.FreeSlackTask,
				ViewConstants.HyperlinkHRefAssignment,
				ViewConstants.ResourceId,
				ViewConstants.LateFinishTask,
				ViewConstants.LateStartTask,
				ViewConstants.MarkedTask,
				ViewConstants.MilestoneTask,
				ViewConstants.RequrringTask,
				ViewConstants.TaskSPI,
				ViewConstants.StartSlackTask,
				ViewConstants.StartVarianceAssignment,
				ViewConstants.StartVarianceTask,
				ViewConstants.SVAssignment,
				ViewConstants.SVPTask,
				ViewConstants.TCPITask,
				ViewConstants.TotalSlackTask,
				ViewConstants.VACAssignment,
				ViewConstants.WorkVarianceAssignment
			};
		}

		public override bool IsFieldInView(StaticViewFieldsData.StaticViewFieldData field)
		{
			if (base.IsFieldInView(field))
			{
				if (field.InWebClientView != 1)
				{
					return _builtInFieldsToInclude.Contains(field.Uid);
				}
				return true;
			}
			return false;
		}

		public override bool IsFieldInView(EnterpriseCustomViewField field)
		{
			if (field.EntityType != CustomFieldEntityType.Project && !field.IsFormula && !field.IsGraphicalIndicator)
			{
				return !_customFieldsToExclude.Contains(field.Uid);
			}
			return false;
		}
	}

	internal class ResourceCenterViewType : ListFilteredViewType, IViewType
	{
		public PWAViewType Type => PWAViewType.ResourceCenter;

		protected override IEnumerable<Guid> GetFieldsToFilter()
		{
			return new Guid[1] { ViewFieldUid.ResourceCheckedOutBy };
		}

		public override bool IsFieldInView(StaticViewFieldsData.StaticViewFieldData field)
		{
			if (base.IsFieldInView(field) && field.IsEntresField == 1 && field.WtableUid == ViewConstants.ViewResourceTableUid)
			{
				return field.IsCustomField != 2;
			}
			return false;
		}

		public override bool IsFieldInView(EnterpriseCustomViewField field)
		{
			if (field.EntityType == CustomFieldEntityType.Resource && !field.IsFormula)
			{
				return !field.IsGraphicalIndicator;
			}
			return false;
		}
	}

	internal class TimesheetViewType : ListFilteredViewType, IViewType
	{
		private HashSet<Guid> myExcludedECF = new HashSet<Guid>
		{
			CustomField.TEAM_MD_PROP_UID_SECONDARY,
			CustomField.RESOURCE_DEPARTMENT_MD_PROP_UID,
			CustomField.RESOURCE_DEPARTMENT_MD_PROP_UID_SECONDARY
		};

		private HashSet<Guid> _builtInFieldsToInclude = new HashSet<Guid>
		{
			ViewConstants.TimeViewProjectNameUID,
			ViewConstants.TimeViewTaskNameUID,
			ViewConstants.TimeViewCommentUID,
			ViewConstants.TimeViewClassNameUID,
			ViewConstants.TimeViewLineStatusUID,
			ViewConstants.TimeViewLineStatusManagerUID,
			ViewConstants.TimeViewTaskHierarchyUID,
			ViewFieldUid.TaskMode
		};

		public PWAViewType Type => PWAViewType.Timesheet;

		protected override IEnumerable<Guid> GetFieldsToFilter()
		{
			return new Guid[67]
			{
				ViewConstants.ACWPAssignment,
				ViewConstants.ACWPResource,
				ViewConstants.ACWPTask,
				ViewConstants.AssignmentDelay,
				ViewConstants.AssignmentOwner,
				ViewConstants.BCWPAssignment,
				ViewConstants.BCWPResource,
				ViewConstants.BCWPTask,
				ViewConstants.BCWSAssignment,
				ViewConstants.BCWSResource,
				ViewConstants.BCWSTask,
				ViewConstants.AssignmentBookingType,
				ViewConstants.ResourceBookingType,
				ViewConstants.TaskConstraintDate,
				ViewConstants.TaskConstraintType,
				ViewConstants.CostVarianceAssignment,
				ViewConstants.CostVarianceResource,
				ViewConstants.CostVarianceTask,
				ViewConstants.CPITask,
				ViewConstants.CVAssignment,
				ViewConstants.CVResource,
				ViewConstants.CVTask,
				ViewConstants.CVPTask,
				ViewFieldUid.ResourceDefaultAssignmentOwner,
				ViewConstants.DurationVarianceTask,
				ViewConstants.EACTask,
				ViewConstants.EarlyFinishTask,
				ViewConstants.EarlyStartTask,
				ViewConstants.EarnedValueMethodTask,
				ViewConstants.FinishVarianceAssignment,
				ViewConstants.FinishVarianceTask,
				ViewConstants.FixedCostAccrualTask,
				ViewConstants.FreeSlackTask,
				ViewConstants.HyperlinkResource,
				ViewConstants.HyperlinkAddressResource,
				ViewConstants.HyperlinkHRefAssignment,
				ViewConstants.ResourceId,
				ViewConstants.LateFinishTask,
				ViewConstants.LateStartTask,
				ViewConstants.OverAllocatedAssignment,
				ViewConstants.OverAllocatedResource,
				ViewConstants.OverAllocatedTask,
				ViewConstants.TaskPhysicalPCTComplete,
				ViewConstants.TaskPredecessors,
				ViewFieldUid.TaskProjectName,
				ViewConstants.RemainingCostResource,
				ViewConstants.RemainingCostTask,
				ViewFieldUid.AssignmentResourceName,
				ViewConstants.TaskSPI,
				ViewConstants.StartSlackTask,
				ViewConstants.StartVarianceAssignment,
				ViewConstants.StartVarianceTask,
				ViewFieldUid.LineStatusManager,
				ViewConstants.TaskSuccessors,
				ViewConstants.SVAssignment,
				ViewConstants.SVResource,
				ViewConstants.SVTask,
				ViewConstants.SVPTask,
				ViewConstants.AssignmentTaskId,
				ViewConstants.TCPITask,
				ViewFieldUid.TaskTotalSlack,
				ViewConstants.VACAssignment,
				ViewConstants.VACResource,
				ViewConstants.VACTask,
				ViewConstants.WorkVarianceAssignment,
				ViewConstants.WorkVarianceResource,
				ViewConstants.WorkVarianceTask
			};
		}

		public override bool IsFieldInView(StaticViewFieldsData.StaticViewFieldData field)
		{
			if (CustomFields.IsLocalCustomField(field.Uid))
			{
				return false;
			}
			if (base.IsFieldInView(field))
			{
				if (field.InWebClientView != 1)
				{
					return _builtInFieldsToInclude.Contains(field.Uid);
				}
				return true;
			}
			return false;
		}

		public override bool IsFieldInView(EnterpriseCustomViewField field)
		{
			if (!myExcludedECF.Contains(field.Uid) && !field.IsGraphicalIndicator && (!field.IsMultiValue || !field.LookupTableUid.HasValue) && !field.IsFormula)
			{
				return field.EntityType != CustomFieldEntityType.Project;
			}
			return false;
		}
	}

	internal class EngagementViewType : IViewType
	{
		private HashSet<Guid> _builtinFieldsToInclude = new HashSet<Guid>
		{
			ViewConstants.AccrueAt,
			ViewConstants.Active,
			ViewConstants.BaseCalendar,
			ViewConstants.ResourceBookingType,
			ViewConstants.CostCenter,
			ViewConstants.CostPerUse,
			ViewConstants.EarlistAvailable,
			ViewConstants.Generic,
			ViewConstants.LatestAvailable,
			ViewConstants.MaxUnits,
			ViewConstants.OvertimeRate,
			ViewConstants.StandardRate,
			ViewFieldUid.ResourceIsTeam,
			ViewConstants.TimesheetManager,
			ViewConstants.ResourceEmailAddress
		};

		public PWAViewType Type => PWAViewType.Engagement;

		public bool IsFieldInView(StaticViewFieldsData.StaticViewFieldData field)
		{
			if (!(field.WtableUid == ViewConstants.ViewEngagementTableUid))
			{
				return _builtinFieldsToInclude.Contains(field.Uid);
			}
			return true;
		}

		public bool IsFieldInView(EnterpriseCustomViewField field)
		{
			return false;
		}
	}

	internal class ProjectEngagementViewType : IViewType
	{
		private HashSet<Guid> _builtinFieldsToInclude = new HashSet<Guid>
		{
			ViewConstants.AccrueAt,
			ViewConstants.Active,
			ViewConstants.BaseCalendar,
			ViewConstants.ResourceBookingType,
			ViewConstants.CostCenter,
			ViewConstants.CostPerUse,
			ViewConstants.EarlistAvailable,
			ViewConstants.Generic,
			ViewConstants.LatestAvailable,
			ViewConstants.MaxUnits,
			ViewConstants.OvertimeRate,
			ViewConstants.StandardRate,
			ViewFieldUid.ResourceIsTeam,
			ViewConstants.TimesheetManager,
			ViewConstants.ResourceEmailAddress
		};

		public PWAViewType Type => PWAViewType.ProjectEngagement;

		public bool IsFieldInView(StaticViewFieldsData.StaticViewFieldData field)
		{
			if (!(field.WtableUid == ViewConstants.ViewEngagementTableUid))
			{
				return _builtinFieldsToInclude.Contains(field.Uid);
			}
			return true;
		}

		public bool IsFieldInView(EnterpriseCustomViewField field)
		{
			return false;
		}
	}

	private static readonly IDictionary<PWAViewType, IViewType> _viewTypes = new IViewType[8]
	{
		new MyWorkViewType(),
		new ProjectCenterViewType(),
		new ResourceAssignmentViewType(),
		new ResourceCenterViewType(),
		new ResourcePlanViewType(),
		new TimesheetViewType(),
		new EngagementViewType(),
		new ProjectEngagementViewType()
	}.Concat(ProjectDrilldownViewType.InitProjectDrilldownViews()).ToDictionary((IViewType vt) => vt.Type);

	public static ISet<PWAViewType> GetViewTypes(StaticViewFieldsData.StaticViewFieldData field)
	{
		HashSet<PWAViewType> hashSet = new HashSet<PWAViewType>();
		foreach (IViewType value in _viewTypes.Values)
		{
			if (value.IsFieldInView(field))
			{
				hashSet.Add(value.Type);
			}
		}
		return hashSet;
	}

	public static ISet<PWAViewType> GetViewTypes(IViewField field)
	{
		HashSet<PWAViewType> hashSet = new HashSet<PWAViewType>();
		foreach (IViewType value in _viewTypes.Values)
		{
			bool flag;
			if (field is EnterpriseCustomViewField)
			{
				flag = !((EnterpriseCustomViewField)field).IsSecondaryField && value.IsFieldInView((EnterpriseCustomViewField)field);
			}
			else
			{
				if (!(field is StaticViewFieldsData.StaticViewFieldData))
				{
					throw new ApplicationException();
				}
				flag = value.IsFieldInView((StaticViewFieldsData.StaticViewFieldData)field);
			}
			if (flag)
			{
				hashSet.Add(value.Type);
			}
		}
		return hashSet;
	}
}
