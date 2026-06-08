using System;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "F59471B1-0085-49E1-A31D-7A7038523AB4", ObjectIdentityPropertyName = "ObjectId", ObjectVersionPropertyName = "ObjectVersion", FactoryType = typeof(PublishedAssignmentObjectFactory), ObjectUrlPathPropertyName = "UrlPath", ExpandoFieldsPropertyName = "CustomFieldNames", GetExpandoFieldValueMethodName = "GetCustomFieldValue", SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Assignments('{assignmentid}')")]
public class PublishedAssignment : Assignment
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Assignments('{assignmentid}')";

	[ClientCallableProperty]
	public PublishedProjectResource Resource => ((PublishedProject)base.Collection.ProjectEntity).ProjectResources.GetByGuid(base.AssignmentRow.RES_UID);

	[ClientCallableProperty]
	public SPUser Owner => base.OwnerImpl;

	[ClientCallableProperty]
	public PublishedTask Task => ((PublishedProject)base.Collection.ProjectEntity).Tasks.GetByGuid(base.AssignmentRow.TASK_UID);

	[ClientCallableProperty]
	public PublishedAssignment Parent
	{
		get
		{
			if (!base.AssignmentRow.IsASSN_PARENT_UIDNull())
			{
				return ((PublishedAssignmentCollection)base.Collection).GetByGuid(base.AssignmentRow.ASSN_PARENT_UID);
			}
			return null;
		}
	}

	[ClientCallableProperty]
	public double ResourceCapacity => base.ResourceCapacityImpl;

	[ClientCallableProperty]
	public BookingType DefaultBookingType => base.DefaultBookingTypeImpl;

	[ClientCallableProperty]
	public bool IsWorkResource => base.IsWorkResourceImpl;

	[ClientCallableProperty]
	public double ActualCost => base.ActualCostImpl;

	[ClientCallableProperty]
	public DateTime ActualFinish => base.ActualFinishImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan ActualOvertimeWorkTimeSpan => base.ActualOvertimeWorkTimeSpanImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int ActualOvertimeWorkMilliseconds => base.ActualOvertimeWorkMillisecondsImpl;

	[ClientCallableProperty]
	public string ActualOvertimeWork => base.ActualOvertimeWorkImpl;

	[ClientCallableProperty]
	public DateTime ActualStart => base.ActualStartImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan ActualWorkTimeSpan => base.ActualWorkTimeSpanImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int ActualWorkMilliseconds => base.ActualWorkMillisecondsImpl;

	[ClientCallableProperty]
	public string ActualWork => base.ActualWorkImpl;

	[ClientCallableProperty]
	public double BudgetedCost => base.BudgetedCostImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan BudgetedWorkTimeSpan => base.BudgetedWorkTimeSpanImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int BudgetedWorkMilliseconds => base.BudgetedWorkMillisecondsImpl;

	[ClientCallableProperty]
	public string BudgetedWork => base.BudgetedWorkImpl;

	[ClientCallableProperty]
	public double Cost => base.CostImpl;

	[ClientCallableProperty]
	public CostRateTableName CostRateTable => base.CostRateTableImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan DelayTimeSpan => base.DelayTimeSpanImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int DelayMilliseconds => base.DelayMillisecondsImpl;

	[ClientCallableProperty]
	public string Delay => base.DelayImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan OvertimeWorkTimeSpan => base.OvertimeWorkTimeSpanImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int OvertimeWorkMilliseconds => base.OvertimeWorkMillisecondsImpl;

	[ClientCallableProperty]
	public string OvertimeWork => base.OvertimeWorkImpl;

	[ClientCallableProperty]
	public int PercentWorkComplete => base.PercentWorkCompleteImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan RegularWorkTimeSpan => base.RegularWorkTimeSpanImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int RegularWorkMilliseconds => base.RegularWorkMillisecondsImpl;

	[ClientCallableProperty]
	public string RegularWork => base.RegularWorkImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan RemainingOvertimeWorkTimeSpan => base.RemainingOvertimeWorkTimeSpanImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int RemainingOvertimeWorkMilliseconds => base.RemainingOvertimeWorkMillisecondsImpl;

	[ClientCallableProperty]
	public string RemainingOvertimeWork => base.RemainingOvertimeWorkImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan RemainingWorkTimeSpan => base.RemainingWorkTimeSpanImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int RemainingWorkMilliseconds => base.RemainingWorkMillisecondsImpl;

	[ClientCallableProperty]
	public string RemainingWork => base.RemainingWorkImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan WorkTimeSpan => base.WorkTimeSpanImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int WorkMilliseconds => base.WorkMillisecondsImpl;

	[ClientCallableProperty]
	public string Work => base.WorkImpl;

	[ClientCallableProperty]
	public bool IsLockedByManager => base.IsLockedByManagerImpl;

	internal PublishedAssignment()
	{
	}
}
