using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration.Topology;

[Guid("7B7F0FEC-4F84-45C3-9EA7-FCBF67CB5755")]
internal class SearchTopologyActivationInfo : SPPersistedObject, ISearchTopologyActivationInfo
{
	private const string ObjectName = "SearchTopologyActivationInfo";

	[Persisted]
	private SearchTopologyActivationMarkers failurePoint;

	[Persisted]
	private Guid activatingTopologyId;

	[Persisted]
	private Guid previousTopologyId;

	[Persisted]
	private Guid applicationId;

	private SearchServiceApplication application;

	private SearchServiceApplication SearchApplication => application ?? (application = ((SPPersistedObject)this).Farm.GetObject(applicationId) as SearchServiceApplication);

	public SearchTopologyActivationMarkers ActivationFailurePoint
	{
		get
		{
			SearchTopologyActivationInfo searchTopologyActivationInfo = (SearchTopologyActivationInfo)((SPPersistedObject)this).Clone();
			return searchTopologyActivationInfo.failurePoint;
		}
	}

	public ISearchTopology ActivatingTopology => SearchApplication.GetTopology(activatingTopologyId);

	public ISearchTopology PreviousTopology => SearchApplication.GetTopology(previousTopologyId);

	public SearchTopologyActivationInfo()
	{
	}

	private SearchTopologyActivationInfo(SPPersistedObject parent)
		: base("SearchTopologyActivationInfo", parent)
	{
		applicationId = parent.Id;
		failurePoint = SearchTopologyActivationMarkers.None;
	}

	public static SearchTopologyActivationInfo GetInstance(SearchServiceApplication searchServiceApplication)
	{
		SPPersistedObject parent = (SPPersistedObject)(object)searchServiceApplication;
		SearchTopologyActivationInfo topologyActivationInfo = null;
		SearchServiceApplication.CreateOrFetchIgnoreSPDuplicateObjectException(string.Format("Creating or fetching {0} object from configDb", "SearchTopologyActivationInfo"), delegate
		{
			topologyActivationInfo = parent.GetChild<SearchTopologyActivationInfo>("SearchTopologyActivationInfo");
			if ((SPPersistedObject)(object)topologyActivationInfo == (SPPersistedObject)null)
			{
				topologyActivationInfo = new SearchTopologyActivationInfo(parent);
				((SPPersistedObject)topologyActivationInfo).Update();
			}
			else
			{
				topologyActivationInfo = ((SPPersistedObject)topologyActivationInfo).Clone() as SearchTopologyActivationInfo;
			}
		}, null, 4);
		ULS.SendTraceTag(20739104u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "({0}) fetched with Version: {1}", ((SPPersistedObject)topologyActivationInfo).Name, ((SPPersistedObject)topologyActivationInfo).Version);
		return topologyActivationInfo;
	}

	public void SetTopologyRollBackInfo(Guid previousTopologyId, Guid activatingTopologyId)
	{
		this.previousTopologyId = previousTopologyId;
		this.activatingTopologyId = activatingTopologyId;
		((SPPersistedObject)this).Update();
	}

	public void SetActivationMarker(SearchTopologyActivationMarkers activationMarker)
	{
		SearchTopologyActivationMarkers searchTopologyActivationMarkers = failurePoint;
		failurePoint = activationMarker;
		TimeSpan timeSpan = TimeSpan.FromMinutes(5.0);
		TimeSpan timeout = TimeSpan.FromSeconds(30.0);
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		while (true)
		{
			try
			{
				((SPPersistedObject)this).Update();
				break;
			}
			catch (ThreadAbortException)
			{
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception)
			{
				if ((double)stopwatch.ElapsedMilliseconds > timeSpan.TotalMilliseconds)
				{
					failurePoint = searchTopologyActivationMarkers;
					throw;
				}
			}
			Thread.Sleep(timeout);
		}
	}

	public void Clear()
	{
		failurePoint = SearchTopologyActivationMarkers.None;
		activatingTopologyId = Guid.Empty;
		previousTopologyId = Guid.Empty;
		((SPPersistedObject)this).Update();
	}
}
