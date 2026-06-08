using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.TopologyExport;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("927FF0D2-DD72-4e56-A6A1-7832FF586BF9")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class TopologyCommitJobStatus : SPPersistedObject
{
	internal delegate void SetPropertyDelegate(TopologyCommitJobStatus status);

	[Persisted]
	private TopologyCommitJobState state;

	[Persisted]
	private string topologySettingsXml;

	[Persisted]
	private TopologyCommitJobStage stage;

	[Persisted]
	private Guid newQueryTopologyId;

	[Persisted]
	private Guid newCrawlTopologyId;

	[Persisted]
	private int stageProgress;

	[Persisted]
	private string failureMessage;

	[Persisted]
	private string exceptionStackTrace;

	[Persisted]
	private List<Guid> createdPropertyStores;

	[Persisted]
	private List<Guid> createdCrawlStores;

	[Persisted]
	private List<Guid> createdLinksStores;

	[Persisted]
	private List<Guid> createdAnalyticsReportingStores;

	public TopologyCommitJobState State
	{
		get
		{
			return state;
		}
		set
		{
			ULS.SendTraceTag(1684762418u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "TopologyCommitJobStatus: Changing state from {0} to {1}.", state.ToString(), value.ToString());
			switch (value)
			{
			case TopologyCommitJobState.Running:
				if (state != TopologyCommitJobState.Inactive && state != TopologyCommitJobState.Failed && state != TopologyCommitJobState.Canceled && state != TopologyCommitJobState.Finished)
				{
					string message2 = StringResourceManager.GetString(LocStringId.TopologyCommitJob_ActivationInProgress);
					throw new InvalidOperationException(message2);
				}
				break;
			case TopologyCommitJobState.Finished:
				if (state != TopologyCommitJobState.Running)
				{
					string message4 = StringResourceManager.GetString(LocStringId.TopologyCommitJob_InvalidStateChange);
					throw new InvalidOperationException(message4);
				}
				break;
			case TopologyCommitJobState.Failed:
				if (state != TopologyCommitJobState.Running)
				{
					string message6 = StringResourceManager.GetString(LocStringId.TopologyCommitJob_InvalidStateChange);
					throw new InvalidOperationException(message6);
				}
				break;
			case TopologyCommitJobState.Canceling:
				if (state != TopologyCommitJobState.Running && state != TopologyCommitJobState.Failed && state != TopologyCommitJobState.FailedCancel)
				{
					string message5 = StringResourceManager.GetString(LocStringId.TopologyCommitJob_CannotCancelTopologyActivation);
					throw new InvalidOperationException(message5);
				}
				break;
			case TopologyCommitJobState.Canceled:
				if (state != TopologyCommitJobState.Canceling)
				{
					string message3 = StringResourceManager.GetString(LocStringId.TopologyCommitJob_InvalidStateChange);
					throw new InvalidOperationException(message3);
				}
				break;
			case TopologyCommitJobState.FailedCancel:
				if (state != TopologyCommitJobState.Canceling)
				{
					string message = StringResourceManager.GetString(LocStringId.TopologyCommitJob_InvalidStateChange);
					throw new InvalidOperationException(message);
				}
				break;
			}
			state = value;
		}
	}

	public string TopologySettingsXml
	{
		get
		{
			return topologySettingsXml;
		}
		set
		{
			topologySettingsXml = value;
		}
	}

	public TopologyCommitJobStage Stage
	{
		get
		{
			return stage;
		}
		set
		{
			stage = value;
		}
	}

	public Guid NewQueryTopologyId
	{
		get
		{
			return newQueryTopologyId;
		}
		set
		{
			newQueryTopologyId = value;
		}
	}

	public Guid NewCrawlTopologyId
	{
		get
		{
			return newCrawlTopologyId;
		}
		set
		{
			newCrawlTopologyId = value;
		}
	}

	public int StageProgress
	{
		get
		{
			return stageProgress;
		}
		set
		{
			stageProgress = value;
		}
	}

	public string FailureMessage
	{
		get
		{
			return failureMessage;
		}
		set
		{
			failureMessage = value;
		}
	}

	public string ExceptionStackTrace
	{
		get
		{
			return exceptionStackTrace;
		}
		set
		{
			exceptionStackTrace = value;
		}
	}

	public List<Guid> CreatedPropertyStores
	{
		get
		{
			if (createdPropertyStores == null)
			{
				createdPropertyStores = new List<Guid>();
			}
			return createdPropertyStores;
		}
	}

	public List<Guid> CreatedCrawlStores
	{
		get
		{
			if (createdCrawlStores == null)
			{
				createdCrawlStores = new List<Guid>();
			}
			return createdCrawlStores;
		}
	}

	public List<Guid> CreatedLinksStores
	{
		get
		{
			if (createdLinksStores == null)
			{
				createdLinksStores = new List<Guid>();
			}
			return createdLinksStores;
		}
	}

	public List<Guid> CreatedAnalyticsReportingStores
	{
		get
		{
			if (createdAnalyticsReportingStores == null)
			{
				createdAnalyticsReportingStores = new List<Guid>();
			}
			return createdAnalyticsReportingStores;
		}
	}

	public TopologyCommitJobStatus()
	{
	}

	internal TopologyCommitJobStatus(SearchServiceApplication searchApp)
		: base("", (SPPersistedObject)(object)searchApp)
	{
		stage = TopologyCommitJobStage.None;
		state = TopologyCommitJobState.Inactive;
	}

	internal static TopologyCommitJobStatus GetStatusObject(SearchServiceApplication searchApp)
	{
		TopologyCommitJobStatus topologyCommitJobStatus = ((SPPersistedObject)searchApp).Farm.GetObject("", ((SPPersistedObject)searchApp).Id, typeof(TopologyCommitJobStatus)) as TopologyCommitJobStatus;
		if ((SPPersistedObject)(object)topologyCommitJobStatus == (SPPersistedObject)null)
		{
			topologyCommitJobStatus = new TopologyCommitJobStatus(searchApp);
			((SPPersistedObject)topologyCommitJobStatus).Update();
		}
		return topologyCommitJobStatus;
	}

	internal void Reset(TopologySettings topology)
	{
		TopologySettingsXml = topology.ToXml(TopologySettingsXmlOptions.None);
		NewQueryTopologyId = Guid.Empty;
		NewCrawlTopologyId = Guid.Empty;
		createdPropertyStores = null;
		createdCrawlStores = null;
		stage = TopologyCommitJobStage.None;
		failureMessage = null;
		exceptionStackTrace = null;
	}

	internal static void SetProperty(SearchServiceApplication searchApp, SetPropertyDelegate func)
	{
		bool flag = true;
		while (flag)
		{
			try
			{
				TopologyCommitJobStatus topologyCommitJobStatus = ((SPPersistedObject)searchApp).Farm.GetObject("", ((SPPersistedObject)searchApp).Id, typeof(TopologyCommitJobStatus)) as TopologyCommitJobStatus;
				func(topologyCommitJobStatus);
				((SPPersistedObject)topologyCommitJobStatus).Update();
				flag = false;
			}
			catch (SPUpdatedConcurrencyException)
			{
				ULS.SendTraceTag(1684762419u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "TopologyCommitJobStatus.SetProperty cought SPUpdatedConcurrencyException exception. Retrying");
			}
		}
	}

	internal static void SetState(SearchServiceApplication searchApp, TopologyCommitJobState state)
	{
		SetProperty(searchApp, delegate(TopologyCommitJobStatus status)
		{
			status.State = state;
		});
	}
}
