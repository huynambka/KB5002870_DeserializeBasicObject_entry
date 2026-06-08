using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "BC48B6F5-3436-4E16-8D29-F1F8872B878B", ObjectIdentityPropertyName = "ObjectId", FactoryType = typeof(ResourcePlanObjectFactory), ObjectUrlPathPropertyName = "UrlPath", DeleteMethodClientName = "DeleteObject", PutUpdateMethodClientName = "Update", PatchUpdateMethodClientName = "Update", SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/GetResourcePlanByUrl(start='{yyyy-MM-dd}',end='{yyyy-MM-dd}',scale='{timescale}')")]
public class ResourcePlan : PJClientCallable
{
	internal const string UrlSegment = "GetResourcePlanByUrl";

	internal const string StartArgument = "start";

	internal const string EndArgument = "end";

	internal const string TimeScaleArgument = "scale";

	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/GetResourcePlanByUrl(start='{yyyy-MM-dd}',end='{yyyy-MM-dd}',scale='{timescale}')";

	private Lazy<Uri> _urlPath;

	private Lazy<Microsoft.Office.Project.Server.Library.ResourcePlan.ResPlanStatus> _planStatus;

	private Lazy<ResourcePlanDataSet> _planData;

	private Lazy<PlanAssignmentCollection> _assignments;

	private Lazy<ResourcePlanDataSet.UtilizationRow> _utilizationRow;

	private static Lazy<Dictionary<string, string>> _dataSetColumnMap = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>(4)
	{
		{ "RESPLAN_FINISH_DATE", "Finish" },
		{ "RESPLAN_START_DATE", "Start" },
		{ "RESPLAN_UTILIZATION_DATE", "UtilizationDate" },
		{ "RESPLAN_UTILIZATION_TYPE", "UtilizationType" }
	});

	internal Project ProjectEntity { get; set; }

	internal DateTime StartParam { get; set; }

	internal DateTime EndParam { get; set; }

	internal TimeScaleClass.TimeScale TimeScaleParam { get; set; }

	private ResourcePlanDataSet PlanData => _planData.Value;

	private Microsoft.Office.Project.Server.Library.ResourcePlan.ResPlanStatus PlanStatus => _planStatus.Value;

	private ResourcePlanDataSet.UtilizationRow UtilizationRow => _utilizationRow.Value;

	internal Uri UrlPath => _urlPath.Value;

	internal string ObjectId => PJClientCallable<UpdateTracker>.MergeIds(base.ClientId, StartParam, EndParam, (int)TimeScaleParam);

	[ClientCallableProperty]
	public Guid Id => base.ClientId;

	[ClientCallableProperty]
	public PlanAssignmentCollection Assignments => _assignments.Value;

	[ClientCallableProperty]
	public DateTime Finish
	{
		get
		{
			if (!UtilizationRow.IsRESPLAN_FINISH_DATENull())
			{
				return UtilizationRow.RESPLAN_FINISH_DATE;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public DateTime Start
	{
		get
		{
			if (!UtilizationRow.IsRESPLAN_START_DATENull())
			{
				return UtilizationRow.RESPLAN_START_DATE;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public DateTime UtilizationDate
	{
		get
		{
			if (!UtilizationRow.IsRESPLAN_UTILIZATION_DATENull())
			{
				return UtilizationRow.RESPLAN_UTILIZATION_DATE;
			}
			return default(DateTime);
		}
		set
		{
			UtilizationRow.RESPLAN_UTILIZATION_DATE = value;
		}
	}

	[ClientCallableProperty]
	public Microsoft.Office.Project.Server.Library.ResourcePlan.UtilizationType UtilizationType
	{
		get
		{
			return (Microsoft.Office.Project.Server.Library.ResourcePlan.UtilizationType)UtilizationRow.RESPLAN_UTILIZATION_TYPE;
		}
		set
		{
			UtilizationRow.RESPLAN_UTILIZATION_TYPE = (int)value;
		}
	}

	public static Dictionary<string, string> DataSetColumnMap => _dataSetColumnMap.Value;

	internal ResourcePlan()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/{1}({2}='{3}',{4}='{5}',{6}='{7}')", ProjectEntity.UrlPath, "GetResourcePlanByUrl", "start", PJClientCallable<UpdateTracker>.DateToString(StartParam), "end", PJClientCallable<UpdateTracker>.DateToString(EndParam), "scale", TimeScaleParam), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
		string caller = PJClientCallable<UpdateTracker>.CurrentMethod;
		_planStatus = new Lazy<Microsoft.Office.Project.Server.Library.ResourcePlan.ResPlanStatus>(() => CallPSITag(1967296u, caller, (PSI psi) => psi.CSOMWebService.ReadResourcePlanStatus(base.ClientId)));
		caller = PJClientCallable<UpdateTracker>.CurrentMethod;
		_planData = new Lazy<ResourcePlanDataSet>(delegate
		{
			ResourcePlanDataSet resourcePlanDataSet = CallPSITag(1967297u, caller, (PSI psi) => psi.CSOMWebService.ReadResourcePlan(null, base.ClientId, StartParam, EndParam, (short)TimeScaleParam, timephasedFTE: false, autoCheckOut: false));
			if (PlanStatus != Microsoft.Office.Project.Server.Library.ResourcePlan.ResPlanStatus.Absent)
			{
				resourcePlanDataSet.AcceptChanges();
			}
			return resourcePlanDataSet;
		});
		_utilizationRow = new Lazy<ResourcePlanDataSet.UtilizationRow>(() => PlanData.Utilization.OfType<ResourcePlanDataSet.UtilizationRow>().First((ResourcePlanDataSet.UtilizationRow r) => r.RowState != DataRowState.Deleted && r.PROJ_UID == base.ClientId));
		_assignments = new Lazy<PlanAssignmentCollection>(() => new PlanAssignmentCollection
		{
			ClientId = base.ClientId,
			ResourcePlanEntity = this,
			PlanData = PlanData
		});
	}

	protected override void ConfigureConverter(TextConverter converter)
	{
		base.ConfigureConverter(converter);
		ProjectEntity.OverrideCurrency(converter);
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify the resource plan.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod]
	public QueueJob Update()
	{
		ProjectCollection.CheckBasicProjectAppPermission(write: true, base.ClientId);
		QueueJob lastJob = null;
		if (PlanStatus == Microsoft.Office.Project.Server.Library.ResourcePlan.ResPlanStatus.Absent || (_planData.IsValueCreated && _planData.Value.HasChanges()))
		{
			bool checkedOut = false;
			Guid[] projectIds = new Guid[1] { base.ClientId };
			CallPSITag(1967298u, delegate(PSI psi)
			{
				Guid guid = PSUtility.NewSequentialUid();
				if (PlanStatus == Microsoft.Office.Project.Server.Library.ResourcePlan.ResPlanStatus.Absent)
				{
					psi.CSOMWebService.QueueCreateResourcePlan(base.ClientId, PlanData, timephasedFTE: false, autoCheckIn: true, guid);
				}
				else
				{
					psi.CSOMWebService.CheckOutResourcePlans(projectIds);
					checkedOut = true;
					psi.CSOMWebService.QueueUpdateResourcePlan(base.ClientId, PlanData, timephasedFTE: false, autoCheckIn: true, guid);
					checkedOut = false;
				}
				PlanData.AcceptChanges();
				lastJob = ProjectEntity.QueueJobs.OnJobQueued(guid);
			}, delegate(PSI psi, PSClientError error)
			{
				if (checkedOut)
				{
					psi.CSOMWebService.QueueCheckInResourcePlans(projectIds, force: false, new Guid[1] { PSUtility.NewSequentialUid() });
				}
			});
		}
		return lastJob ?? ProjectEntity.QueueJobs.DemandByGuid(Guid.Empty, addToCollection: false);
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify the resource plan.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "You must call Update and wait for the QueueJob to finish before calling Publish.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10000)]
	[ClientCallableMethod]
	public QueueJob Publish()
	{
		ProjectCollection.CheckBasicProjectAppPermission(write: true, base.ClientId);
		if (PlanStatus == Microsoft.Office.Project.Server.Library.ResourcePlan.ResPlanStatus.Absent)
		{
			throw new PJClientCallableException(PSErrorID.GeneralItemDoesNotExist);
		}
		QueueJob lastJob = null;
		bool checkedOut = false;
		Guid[] projectIds = new Guid[1] { base.ClientId };
		CallPSITag(2369056u, delegate(PSI psi)
		{
			psi.CSOMWebService.CheckOutResourcePlans(projectIds);
			checkedOut = true;
			Guid guid = PSUtility.NewSequentialUid();
			psi.CSOMWebService.QueuePublishResourcePlan(base.ClientId, guid);
			lastJob = ProjectEntity.QueueJobs.OnJobQueued(guid);
			guid = PSUtility.NewSequentialUid();
			psi.CSOMWebService.QueueCheckInResourcePlans(projectIds, force: false, new Guid[1] { guid });
			checkedOut = false;
			lastJob = ProjectEntity.QueueJobs.OnJobQueued(guid);
		}, delegate(PSI psi, PSClientError error)
		{
			if (checkedOut)
			{
				psi.CSOMWebService.QueueCheckInResourcePlans(projectIds, force: false, new Guid[1] { PSUtility.NewSequentialUid() });
			}
		});
		return lastJob ?? ProjectEntity.QueueJobs.DemandByGuid(Guid.Empty, addToCollection: false);
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify the resource plan.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod]
	public QueueJob ForceCheckIn()
	{
		ProjectCollection.CheckBasicProjectAppPermission(write: true, base.ClientId);
		QueueJob queueJob = null;
		if (PlanStatus != Microsoft.Office.Project.Server.Library.ResourcePlan.ResPlanStatus.Absent)
		{
			Guid jobId = PSUtility.NewSequentialUid();
			CallPSITag(2369057u, delegate(PSI psi)
			{
				psi.CSOMWebService.QueueCheckInResourcePlans(new Guid[1] { base.ClientId }, force: true, new Guid[1] { jobId });
			});
			queueJob = ProjectEntity.QueueJobs.OnJobQueued(jobId);
		}
		return queueJob ?? ProjectEntity.QueueJobs.DemandByGuid(Guid.Empty, addToCollection: false);
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod]
	public QueueJob DeleteObject()
	{
		ProjectCollection.CheckBasicProjectAppPermission(write: true, base.ClientId);
		QueueJob lastJob = null;
		CallPSITag(1967299u, delegate(PSI psi)
		{
			Guid[] projectUids = new Guid[1] { base.ClientId };
			psi.CSOMWebService.CheckOutResourcePlans(projectUids);
			Guid guid = PSUtility.NewSequentialUid();
			psi.CSOMWebService.QueueDeleteResourcePlan(projectUids, new Guid[1] { guid });
			lastJob = ProjectEntity.QueueJobs.OnJobQueued(guid);
		});
		return lastJob ?? ProjectEntity.QueueJobs.DemandByGuid(Guid.Empty, addToCollection: false);
	}
}
