using System;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration.Topology;

[Guid("3882e797-dfd2-4234-8858-e751b8d892ad")]
internal class SearchSynchronizationInfo : SPPersistedObject, ISearchTopologyActivationInfo, IRepartitionInfo, ISearchTopologyOperationStatus
{
	private const string constObjectName = "SearchSynchronizationInfo";

	[Persisted]
	private SearchTopologyActivationMarkers _failurePoint;

	[Persisted]
	private Guid _activatingTopologyId;

	[Persisted]
	private Guid _previousTopologyId;

	[Persisted]
	private Guid _applicationId;

	[Persisted]
	private bool _cancelingRepartitioning;

	[Persisted]
	private bool _ongoingRepartitioning;

	[Persisted]
	private Guid _operationId;

	[Persisted]
	private TopologyOperationState _operationState;

	[Persisted]
	private DateTime _operationLastChangeUtc;

	private SearchServiceApplication application;

	private SearchServiceApplication SearchApplication => application ?? (application = ((SPPersistedObject)this).Farm.GetObject(_applicationId) as SearchServiceApplication);

	public SearchTopologyActivationMarkers ActivationFailurePoint
	{
		get
		{
			SearchSynchronizationInfo searchSynchronizationInfo = (SearchSynchronizationInfo)((SPPersistedObject)this).Clone();
			return searchSynchronizationInfo._failurePoint;
		}
	}

	public ISearchTopology ActivatingTopology => SearchApplication.GetTopology(_activatingTopologyId);

	public ISearchTopology PreviousTopology => SearchApplication.GetTopology(_previousTopologyId);

	public bool IsRepartitioningCanceling => _cancelingRepartitioning;

	public bool IsRepartitioningOngoing => _ongoingRepartitioning;

	public TopologyOperationState OperationState => _operationState;

	public DateTime OperationLastChangeUtc => _operationLastChangeUtc;

	public Guid OperationId => _operationId;

	private SearchSynchronizationInfo(SPPersistedObject parent, string objectName)
		: base(objectName, parent)
	{
		_applicationId = parent.Id;
		_failurePoint = SearchTopologyActivationMarkers.None;
		_cancelingRepartitioning = false;
		_ongoingRepartitioning = false;
		_operationState = TopologyOperationState.None;
	}

	public SearchSynchronizationInfo()
	{
	}

	public static SearchSynchronizationInfo GetInstance(SearchServiceApplication searchServiceApplication, string constellationName)
	{
		SPPersistedObject parent = (SPPersistedObject)(object)searchServiceApplication;
		string fullObjectName = GetFullObjectName(constellationName);
		SearchSynchronizationInfo synchronizationInfo = null;
		SearchServiceApplication.CreateOrFetchIgnoreSPDuplicateObjectException($"Creating or fetching {fullObjectName} object from configDb", delegate
		{
			synchronizationInfo = parent.GetChild<SearchSynchronizationInfo>(fullObjectName);
			if ((SPPersistedObject)(object)synchronizationInfo == (SPPersistedObject)null)
			{
				synchronizationInfo = new SearchSynchronizationInfo(parent, fullObjectName);
				((SPPersistedObject)synchronizationInfo).Update();
			}
			else
			{
				synchronizationInfo = ((SPPersistedObject)synchronizationInfo).Clone() as SearchSynchronizationInfo;
			}
		}, null, 4);
		ULS.SendTraceTag(20739094u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "({0}) fetched with Version: {1}", ((SPPersistedObject)synchronizationInfo).Name, ((SPPersistedObject)synchronizationInfo).Version);
		return synchronizationInfo;
	}

	private static string GetFullObjectName(string constellationName)
	{
		return string.Format("{0}-{1}", "SearchSynchronizationInfo", constellationName);
	}

	public void SetTopologyRollBackInfo(Guid previousTopologyId, Guid activatingTopologyId)
	{
		_previousTopologyId = previousTopologyId;
		_activatingTopologyId = activatingTopologyId;
		((SPPersistedObject)this).Update();
	}

	public void SetActivationMarker(SearchTopologyActivationMarkers activationMarker)
	{
		SearchTopologyActivationMarkers failurePoint = _failurePoint;
		_failurePoint = activationMarker;
		try
		{
			((SPPersistedObject)this).Update();
		}
		catch (Exception)
		{
			_failurePoint = failurePoint;
			throw;
		}
	}

	public void Clear()
	{
		_failurePoint = SearchTopologyActivationMarkers.None;
		_activatingTopologyId = Guid.Empty;
		_previousTopologyId = Guid.Empty;
		((SPPersistedObject)this).Update();
	}

	public void SetCancelingRepartitioning()
	{
		_cancelingRepartitioning = true;
		((SPPersistedObject)this).Update();
	}

	public void ResetCancelingRepartitioning()
	{
		_cancelingRepartitioning = false;
		((SPPersistedObject)this).Update();
	}

	public void SetOngoingRepartitioning()
	{
		_ongoingRepartitioning = true;
		((SPPersistedObject)this).Update();
	}

	public void ResetOngoingRepartitioning()
	{
		_ongoingRepartitioning = false;
		((SPPersistedObject)this).Update();
	}

	public void ClearOperation()
	{
		_operationState = TopologyOperationState.None;
		_operationLastChangeUtc = default(DateTime);
		_operationId = Guid.Empty;
		((SPPersistedObject)this).Update();
	}

	public void UpdateOperationState(TopologyOperationState state, Guid operationId, bool force = false)
	{
		if (_operationId != operationId && _operationId != Guid.Empty && !force)
		{
			string message = $"{((SPPersistedObject)this).Name}: Cannot update state for operation: {operationId} while there is another existing operation: {_operationId} which was last time updated at: {_operationLastChangeUtc:u}";
			throw new InvalidOperationException(message);
		}
		_operationId = operationId;
		_operationLastChangeUtc = DateTime.UtcNow;
		_operationState = state;
		((SPPersistedObject)this).Update();
	}
}
