using System;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "88E665C2-924F-4DA3-A217-9A361272CA7E", ObjectIdentityPropertyName = "ObjectId", ObjectVersionPropertyName = "ObjectVersion", FactoryType = typeof(DraftAssignmentObjectFactory), ObjectUrlPathPropertyName = "UrlPath", ExpandoFieldsPropertyName = "CustomFieldNames", GetExpandoFieldValueMethodName = "GetCustomFieldValue", PutUpdateMethodClientName = "RESTfulUpdate", PatchUpdateMethodClientName = "RESTfulUpdate", DeleteMethodClientName = "DeleteObject", SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Draft/Assignments('{assignmentid}')")]
public class DraftAssignment : Assignment
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Draft/Assignments('{assignmentid}')";

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredForHttpPutRequest = false, ExcludeFromDefaultRetrieve = true)]
	internal Guid TaskId => default(Guid);

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredForHttpPutRequest = false, ExcludeFromDefaultRetrieve = true)]
	internal Guid ResourceId => default(Guid);

	[ClientCallableProperty]
	public DraftProjectResource Resource => ((DraftProject)base.Collection.ProjectEntity).ProjectResources.GetByGuid(base.AssignmentRow.RES_UID);

	[ClientCallableProperty]
	public SPUser Owner
	{
		get
		{
			return base.OwnerImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.OwnerImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public DraftTask Task => ((DraftProject)base.Collection.ProjectEntity).Tasks.GetByGuid(base.AssignmentRow.TASK_UID);

	[ClientCallableProperty]
	public DraftAssignment Parent
	{
		get
		{
			if (!base.AssignmentRow.IsASSN_PARENT_UIDNull())
			{
				return ((DraftAssignmentCollection)base.Collection).GetByGuid(base.AssignmentRow.ASSN_PARENT_UID);
			}
			return null;
		}
	}

	[ClientCallableProperty]
	public double ResourceCapacity
	{
		get
		{
			return base.ResourceCapacityImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.ResourceCapacityImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public BookingType DefaultBookingType
	{
		get
		{
			return base.DefaultBookingTypeImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			ULS.SendTraceTag(19752545u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "User tried to set read-only property DefaultBookingType.");
		}
	}

	[ClientCallableProperty]
	public bool IsWorkResource
	{
		get
		{
			return base.IsWorkResourceImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			ULS.SendTraceTag(19752546u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "User tried to set read-only property IsWorkResource.");
		}
	}

	[ClientCallableProperty]
	public double ActualCost
	{
		get
		{
			return base.ActualCostImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.ActualCostImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public DateTime ActualFinish
	{
		get
		{
			return base.ActualFinishImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.ActualFinishImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan ActualOvertimeWorkTimeSpan
	{
		get
		{
			return base.ActualOvertimeWorkTimeSpanImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.ActualOvertimeWorkTimeSpanImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int ActualOvertimeWorkMilliseconds
	{
		get
		{
			return base.ActualOvertimeWorkMillisecondsImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.ActualOvertimeWorkMillisecondsImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public string ActualOvertimeWork
	{
		get
		{
			return base.ActualOvertimeWorkImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.ActualOvertimeWorkImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public DateTime ActualStart
	{
		get
		{
			return base.ActualStartImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.ActualStartImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan ActualWorkTimeSpan
	{
		get
		{
			return base.ActualWorkTimeSpanImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.ActualWorkTimeSpanImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int ActualWorkMilliseconds
	{
		get
		{
			return base.ActualWorkMillisecondsImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.ActualWorkMillisecondsImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public string ActualWork
	{
		get
		{
			return base.ActualWorkImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.ActualWorkImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public double BudgetedCost
	{
		get
		{
			return base.BudgetedCostImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.BudgetedCostImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan BudgetedWorkTimeSpan
	{
		get
		{
			return base.BudgetedWorkTimeSpanImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.BudgetedWorkTimeSpanImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int BudgetedWorkMilliseconds
	{
		get
		{
			return base.BudgetedWorkMillisecondsImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.BudgetedWorkMillisecondsImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public string BudgetedWork
	{
		get
		{
			return base.BudgetedWorkImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.BudgetedWorkImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public double Cost
	{
		get
		{
			return base.CostImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.CostImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public CostRateTableName CostRateTable
	{
		get
		{
			return base.CostRateTableImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.CostRateTableImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan DelayTimeSpan
	{
		get
		{
			return base.DelayTimeSpanImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.DelayTimeSpanImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int DelayMilliseconds
	{
		get
		{
			return base.DelayMillisecondsImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.DelayMillisecondsImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public string Delay
	{
		get
		{
			return base.DelayImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.DelayImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan OvertimeWorkTimeSpan
	{
		get
		{
			return base.OvertimeWorkTimeSpanImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.OvertimeWorkTimeSpanImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int OvertimeWorkMilliseconds
	{
		get
		{
			return base.OvertimeWorkMillisecondsImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.OvertimeWorkMillisecondsImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public string OvertimeWork
	{
		get
		{
			return base.OvertimeWorkImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.OvertimeWorkImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public int PercentWorkComplete
	{
		get
		{
			return base.PercentWorkCompleteImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.PercentWorkCompleteImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan RegularWorkTimeSpan
	{
		get
		{
			return base.RegularWorkTimeSpanImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.RegularWorkTimeSpanImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int RegularWorkMilliseconds
	{
		get
		{
			return base.RegularWorkMillisecondsImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.RegularWorkMillisecondsImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public string RegularWork
	{
		get
		{
			return base.RegularWorkImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.RegularWorkImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan RemainingOvertimeWorkTimeSpan
	{
		get
		{
			return base.RemainingOvertimeWorkTimeSpanImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.RemainingOvertimeWorkTimeSpanImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int RemainingOvertimeWorkMilliseconds
	{
		get
		{
			return base.RemainingOvertimeWorkMillisecondsImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.RemainingOvertimeWorkMillisecondsImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public string RemainingOvertimeWork
	{
		get
		{
			return base.RemainingOvertimeWorkImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.RemainingOvertimeWorkImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan RemainingWorkTimeSpan
	{
		get
		{
			return base.RemainingWorkTimeSpanImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.RemainingWorkTimeSpanImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int RemainingWorkMilliseconds
	{
		get
		{
			return base.RemainingWorkMillisecondsImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.RemainingWorkMillisecondsImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public string RemainingWork
	{
		get
		{
			return base.RemainingWorkImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.RemainingWorkImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan WorkTimeSpan
	{
		get
		{
			return base.WorkTimeSpanImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.WorkTimeSpanImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int WorkMilliseconds
	{
		get
		{
			return base.WorkMillisecondsImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.WorkMillisecondsImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public string Work
	{
		get
		{
			return base.WorkImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.WorkImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public bool IsLockedByManager
	{
		get
		{
			return base.IsLockedByManagerImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.IsLockedByManagerImpl = value;
			SnapshotUpdate();
		}
	}

	internal DraftAssignment()
	{
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
	[ClientCallableMethod(SetExpandoFieldValueIndexer = true)]
	public void SetCustomFieldValue(string fieldName, object value)
	{
		if (CustomField.TryParseName(fieldName, out var id) || LocalCustomField.TryParseName(fieldName, out id))
		{
			SetCustomFieldById(id, value);
		}
	}

	public void SetCustomFieldById(Guid fieldId, object value)
	{
		_customFieldsProvider.Value[fieldId].Value = value;
		SnapshotUpdate();
	}

	private void SnapshotUpdate()
	{
		GetDraftProject().Snapshot(DraftProject.SnapshotType.Update);
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal void RESTfulUpdate()
	{
		GetDraftProject().Update();
	}

	private IDraftProject GetDraftProject()
	{
		return (IDraftProject)base.Collection.ProjectEntity;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveThisObjectFromParentCollection = true)]
	public void DeleteObject()
	{
		if (((DraftAssignmentCollection)base.Collection).Remove(this) && RESTfulOperationContext.Current != null)
		{
			RESTfulUpdate();
		}
	}
}
