using System;
using System.Linq.Expressions;
using System.Threading;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

public class ProjectContext : ClientContext
{
	private const int _queuePollInterval = 2;

	private ProjectServer _server;

	private ServiceStatus _serviceStatus;

	private PageSizes _pageSizes;

	private static ProjectContext s_current;

	public static ProjectContext Current
	{
		get
		{
			if (s_current == null && ClientContext.Current != null)
			{
				ProjectContext projectContext = new ProjectContext(((ClientRuntimeContext)ClientContext.Current).Url);
				s_current = projectContext;
			}
			return s_current;
		}
	}

	public WorkflowActivities WorkflowActivities => _server.WorkflowActivities;

	public WorkflowDesigner WorkflowDesigner => _server.WorkflowDesigner;

	public EntityTypes EntityTypes => _server.EntityTypes;

	public ProjectCollection Projects => _server.Projects;

	public CustomFieldCollection CustomFields => _server.CustomFields;

	public LookupTableCollection LookupTables => _server.LookupTables;

	public EnterpriseProjectTypeCollection EnterpriseProjectTypes => _server.EnterpriseProjectTypes;

	public PhaseCollection Phases => _server.Phases;

	public StageCollection Stages => _server.Stages;

	public ProjectDetailPageCollection ProjectDetailPages => _server.ProjectDetailPages;

	public EnterpriseResourceCollection EnterpriseResources => _server.EnterpriseResources;

	public EventCollection Events => _server.Events;

	public EventHandlerCollection EventHandlers => _server.EventHandlers;

	public TimeSheetPeriodCollection TimeSheetPeriods => _server.TimeSheetPeriods;

	public CalendarCollection Calendars => _server.Calendars;

	public ServiceStatus ServiceStatus => _serviceStatus;

	public PageSizes PageSizes => _pageSizes;

	public ProjectContext(string url)
		: base(url)
	{
		_server = new ProjectServer((ClientRuntimeContext)(object)this);
		_serviceStatus = new ServiceStatus((ClientRuntimeContext)(object)this, _server);
		_pageSizes = new PageSizes((ClientRuntimeContext)(object)this, _server);
	}

	public DeletedPublishedAssignmentCollection GetDeletedPublishedAssignments(DateTime deletedDate)
	{
		return _server.GetDeletedPublishedAssignments(deletedDate);
	}

	private static bool IsPendingJob(QueueJob job, out JobState state)
	{
		state = JobState.Unknown;
		if (!((ClientObject)job).ServerObjectIsNull.HasValue)
		{
			return true;
		}
		if (((ClientObject)job).ServerObjectIsNull == false)
		{
			state = job.JobState;
			switch (state)
			{
			case JobState.Unknown:
			case JobState.ReadyForProcessing:
			case JobState.SendIncomplete:
			case JobState.Processing:
			case JobState.ProcessingDeferred:
			case JobState.OnHold:
			case JobState.Sleeping:
			case JobState.ReadyForLaunch:
				Thread.Sleep(new TimeSpan(0, 0, 2));
				return true;
			}
		}
		state = JobState.Success;
		return false;
	}

	public void WaitForQueueAsync(QueueJob job, int timeoutSeconds, Action<JobState> callback)
	{
		QueueJobLoaded(job, timeoutSeconds, callback);
	}

	private void ReloadQueueJob(QueueJob job, int timeoutSeconds, Action<JobState> callback)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_0060: Expected O, but got Unknown
		timeoutSeconds -= 2;
		((ClientRuntimeContext)this).Load<QueueJob>(job, new Expression<Func<QueueJob, object>>[0]);
		((ClientRuntimeContext)this).ExecuteQueryAsync((ClientRequestSucceededEventHandler)delegate
		{
			QueueJobLoaded(job, timeoutSeconds, callback);
		}, (ClientRequestFailedEventHandler)delegate
		{
			QueueJobFailed(callback);
		});
	}

	private void QueueJobLoaded(QueueJob job, int timeoutSeconds, Action<JobState> callback)
	{
		if (IsPendingJob(job, out var state) && timeoutSeconds > 0)
		{
			ReloadQueueJob(job, timeoutSeconds, callback);
		}
		else
		{
			callback(state);
		}
	}

	private void QueueJobFailed(Action<JobState> callback)
	{
		callback(JobState.Unknown);
	}
}
