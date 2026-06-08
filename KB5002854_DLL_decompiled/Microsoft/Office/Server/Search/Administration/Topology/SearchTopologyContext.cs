using System;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration.Topology;

[Guid("055e0092-3d1c-4778-abac-b498c3db075f")]
internal class SearchTopologyContext : SPPersistedObject, ISearchTopologyActivationInfo, IRepartitionInfo, ISearchTopologyOperationStatus
{
	private const string constObjectName = "SearchTopologyContext";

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
			SearchTopologyContext searchTopologyContext = (SearchTopologyContext)((SPPersistedObject)this).Clone();
			return searchTopologyContext._failurePoint;
		}
	}

	public ISearchTopology ActivatingTopology => SearchApplication.GetTopology(_activatingTopologyId);

	public ISearchTopology PreviousTopology => SearchApplication.GetTopology(_previousTopologyId);

	public bool IsRepartitioningCanceling => _cancelingRepartitioning;

	public bool IsRepartitioningOngoing => _ongoingRepartitioning;

	public TopologyOperationState OperationState => _operationState;

	public DateTime OperationLastChangeUtc => _operationLastChangeUtc;

	public Guid OperationId => _operationId;

	private SearchTopologyContext(SPPersistedObject parent, string objectName)
		: base(objectName, parent)
	{
		_applicationId = parent.Id;
		_failurePoint = SearchTopologyActivationMarkers.None;
		_cancelingRepartitioning = false;
		_ongoingRepartitioning = false;
		_operationState = TopologyOperationState.None;
	}

	public SearchTopologyContext()
	{
	}

	public static SearchTopologyContext GetInstance(SearchServiceApplication searchServiceApplication, string constellationName)
	{
		SPPersistedObject parent = (SPPersistedObject)(object)searchServiceApplication;
		string fullObjectName = GetFullObjectName(constellationName);
		SearchTopologyContext topologyContext = null;
		SearchServiceApplication.CreateOrFetchIgnoreSPDuplicateObjectException($"Creating or fetching {fullObjectName} object from configDb", delegate
		{
			topologyContext = parent.GetChild<SearchTopologyContext>(fullObjectName);
			if ((SPPersistedObject)(object)topologyContext == (SPPersistedObject)null)
			{
				topologyContext = new SearchTopologyContext(parent, fullObjectName);
				((SPPersistedObject)topologyContext).Update();
			}
			else
			{
				topologyContext = ((SPPersistedObject)topologyContext).Clone() as SearchTopologyContext;
			}
		}, null, 4);
		ULS.SendTraceTag(20739105u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "({0}) fetched with Version: {1}", ((SPPersistedObject)topologyContext).Name, ((SPPersistedObject)topologyContext).Version);
		return topologyContext;
	}

	private static string GetFullObjectName(string constellationName)
	{
		return string.Format("{0}-{1}", "SearchTopologyContext", constellationName);
	}

	public void SetTopologyRollBackInfo(Guid previousTopologyId, Guid activatingTopologyId)
	{
		long version = ((SPPersistedObject)this).Version;
		_previousTopologyId = previousTopologyId;
		_activatingTopologyId = activatingTopologyId;
		((SPPersistedObject)this).Update();
		ULS.SendTraceTag(20739106u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "({0}) SetTopologyRollBackInfo for prevTopoId: {1}/ activatingTopoId: {2} finished. VersionBefore: {3}/ VersionAfter: {4}", ((SPPersistedObject)this).Name, previousTopologyId, activatingTopologyId, version, ((SPPersistedObject)this).Version);
	}

	public void SetActivationMarker(SearchTopologyActivationMarkers activationMarker)
	{
		long version = ((SPPersistedObject)this).Version;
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
		ULS.SendTraceTag(20739107u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "({0}) SetActivationMarker with activationMarker {1} finished. VersionBefore: {2}/ VersionAfter: {3}", ((SPPersistedObject)this).Name, activationMarker, version, ((SPPersistedObject)this).Version);
	}

	public void Clear()
	{
		long version = ((SPPersistedObject)this).Version;
		_failurePoint = SearchTopologyActivationMarkers.None;
		_activatingTopologyId = Guid.Empty;
		_previousTopologyId = Guid.Empty;
		((SPPersistedObject)this).Update();
		ULS.SendTraceTag(20739136u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "({0}) Cleared. VersionBefore: {1}/ VersionAfter: {2}", ((SPPersistedObject)this).Name, version, ((SPPersistedObject)this).Version);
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
		long version = ((SPPersistedObject)this).Version;
		_operationState = TopologyOperationState.None;
		_operationLastChangeUtc = default(DateTime);
		_operationId = Guid.Empty;
		((SPPersistedObject)this).Update();
		ULS.SendTraceTag(20739137u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "({0}) ClearOperation. VersionBefore: {1}/ VersionAfter: {2}", ((SPPersistedObject)this).Name, version, ((SPPersistedObject)this).Version);
	}

	public void UpdateOperationState(TopologyOperationState state, Guid operationId, bool force = false)
	{
		if (_operationId != operationId && _operationId != Guid.Empty && !force)
		{
			string message = $"{((SPPersistedObject)this).Name}: Cannot update state for operation: {operationId} while there is another existing operation: {_operationId} which was last time updated at: {_operationLastChangeUtc:u}";
			throw new InvalidOperationException(message);
		}
		long version = ((SPPersistedObject)this).Version;
		_operationId = operationId;
		_operationLastChangeUtc = DateTime.UtcNow;
		_operationState = state;
		((SPPersistedObject)this).Update();
		ULS.SendTraceTag(20739138u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "({0}) UpdateOperationState with (operationId {1} state {2}) finished. VersionBefore: {3}/ VersionAfter: {4}", ((SPPersistedObject)this).Name, operationId, state, version, ((SPPersistedObject)this).Version);
	}
}
