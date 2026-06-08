using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "3BD6FAD2-F0F8-4F7C-9D38-F83F34C0B2D5", CollectionChildItemType = typeof(QueueJob), CollectionIndexerMethodClientName = "GetById", SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/QueueJobs")]
public class QueueJobCollection : PJClientCallable, IEnumerable<QueueJob>, IEnumerable
{
	internal const string UrlSegment = "QueueJobs";

	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/QueueJobs";

	private Lazy<Uri> _urlPath;

	private Lazy<Dictionary<Guid, QueueJob>> _jobs;

	private Lazy<Dictionary<Guid, QueueJob>> _allUnfilteredJobs;

	internal Project ProjectEntity { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	internal QueueJobCollection()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { ProjectEntity.UrlPath, "QueueJobs" }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
		string caller = PJClientCallable<UpdateTracker>.CurrentMethod;
		DateTime today = PJUtility.GetTodaysLocalDate();
		_jobs = new Lazy<Dictionary<Guid, QueueJob>>(delegate
		{
			QueueStatusDataSet queueStatusDataSet = CallPSITag(1667276u, caller, (PSI psi) => psi.CSOMWebService.ReadProjectJobStatus(new Guid[1] { ProjectEntity.Id }, new QueueConstants.QueueMsgType[9]
			{
				QueueConstants.QueueMsgType.ProjectCheckIn,
				QueueConstants.QueueMsgType.ProjectCreate,
				QueueConstants.QueueMsgType.ProjectDelete,
				QueueConstants.QueueMsgType.ProjectPublish,
				QueueConstants.QueueMsgType.ProjectUpdate,
				QueueConstants.QueueMsgType.ResourcePlanCheckIn,
				QueueConstants.QueueMsgType.ResourcePlanDelete,
				QueueConstants.QueueMsgType.ResourcePlanPublish,
				QueueConstants.QueueMsgType.ResourcePlanSave
			}, QueueConstants.PendingJobStates().Concat(new QueueConstants.JobState[1] { QueueConstants.JobState.Failed }).ToArray(), today.AddDays(-1.0), today.AddDays(2.0), -1, includeWaitTime: true, QueueConstants.SortColumn.QueueEntryTime, QueueConstants.SortOrder.Ascending));
			return (from r in queueStatusDataSet.Status.OfType<QueueStatusDataSet.StatusRow>()
				where r.RowState != DataRowState.Deleted
				select CreateJob(r)).Distinct((QueueJob j) => j.ClientId).ToDictionary((QueueJob j) => j.ClientId);
		});
		DateTime beginningOfTime = default(DateTime);
		ref DateTime reference = ref beginningOfTime;
		reference = new DateTime(1753, 1, 1);
		_allUnfilteredJobs = new Lazy<Dictionary<Guid, QueueJob>>(delegate
		{
			QueueStatusDataSet queueStatusDataSet = CallPSITag(0u, caller, (PSI psi) => psi.CSOMWebService.ReadProjectJobStatus(new Guid[1] { ProjectEntity.Id }, null, null, beginningOfTime, today.AddDays(2.0), -1, includeWaitTime: true, QueueConstants.SortColumn.QueueEntryTime, QueueConstants.SortOrder.Ascending));
			return (from r in queueStatusDataSet.Status.OfType<QueueStatusDataSet.StatusRow>()
				where r.RowState != DataRowState.Deleted
				select CreateJob(r)).Distinct((QueueJob j) => j.ClientId).ToDictionary((QueueJob j) => j.ClientId);
		});
	}

	private QueueJob CreateJob(QueueStatusDataSet.StatusRow row)
	{
		QueueJob queueJob = new QueueJob();
		queueJob.ClientId = row?.JobGUID ?? Guid.Empty;
		queueJob.JobCollection = this;
		queueJob.JobRow = row;
		return queueJob;
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public QueueJob GetById(string objectId)
	{
		if (Guid.TryParse(objectId, out var result))
		{
			return GetByGuid(result);
		}
		return null;
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public QueueJob GetByGuid(Guid uid)
	{
		_jobs.Value.TryGetValue(uid, out var value);
		return value;
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = false)]
	public IEnumerable<QueueJob> getAll()
	{
		if (_allUnfilteredJobs != null)
		{
			return _allUnfilteredJobs.Value.Values;
		}
		return null;
	}

	internal QueueJob DemandByGuid(Guid uid, bool addToCollection)
	{
		QueueJob queueJob = GetByGuid(uid);
		if (queueJob == null)
		{
			QueueStatusDataSet.StatusRow row = null;
			if (uid != Guid.Empty)
			{
				QueueStatusDataSet queueStatusDataSet = CallPSITag(1667277u, (PSI psi) => psi.CSOMWebService.ReadJobStatusSimple(new Guid[1] { uid }, includeWaitTime: true));
				row = queueStatusDataSet.Status.OfType<QueueStatusDataSet.StatusRow>().FirstOrDefault();
			}
			queueJob = CreateJob(row);
			if (addToCollection)
			{
				_jobs.Value.Add(uid, queueJob);
			}
		}
		return queueJob;
	}

	internal QueueJob OnJobQueued(Guid uid)
	{
		return DemandByGuid(uid, addToCollection: true);
	}

	public IEnumerator<QueueJob> GetEnumerator()
	{
		return (from j in _jobs.Value.Values
			orderby j.PercentComplete, j.WaitMilliseconds
			select j).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
