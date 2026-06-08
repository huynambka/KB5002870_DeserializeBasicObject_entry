using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal class SearchSynchronizationProxy : ISearchTopologyActivationInfo, IRepartitionInfo, ISearchTopologyOperationStatus
{
	private SearchTopologyContext _searchTopoContextCache;

	private SearchTopologyActivationInfo _activationInfoCache;

	private RepartitionInfo _repartitionInfoCache;

	private static SearchSynchronizationProxy _proxy;

	public SearchTopologyActivationMarkers ActivationFailurePoint
	{
		get
		{
			if (SearchTopologyUtils.IsTopologySynchronizationInfoEnabled)
			{
				return _searchTopoContextCache.ActivationFailurePoint;
			}
			return _activationInfoCache.ActivationFailurePoint;
		}
	}

	public ISearchTopology ActivatingTopology
	{
		get
		{
			if (SearchTopologyUtils.IsTopologySynchronizationInfoEnabled)
			{
				return _searchTopoContextCache.ActivatingTopology;
			}
			return _activationInfoCache.ActivatingTopology;
		}
	}

	public ISearchTopology PreviousTopology
	{
		get
		{
			if (SearchTopologyUtils.IsTopologySynchronizationInfoEnabled)
			{
				return _searchTopoContextCache.PreviousTopology;
			}
			return _activationInfoCache.PreviousTopology;
		}
	}

	public bool IsRepartitioningCanceling
	{
		get
		{
			if (SearchTopologyUtils.IsTopologySynchronizationInfoEnabled)
			{
				return _searchTopoContextCache.IsRepartitioningCanceling;
			}
			return _repartitionInfoCache.IsRepartitioningCanceling;
		}
	}

	public bool IsRepartitioningOngoing
	{
		get
		{
			if (SearchTopologyUtils.IsTopologySynchronizationInfoEnabled)
			{
				return _searchTopoContextCache.IsRepartitioningOngoing;
			}
			return _repartitionInfoCache.IsRepartitioningOngoing;
		}
	}

	public Guid OperationId => _searchTopoContextCache.OperationId;

	public TopologyOperationState OperationState => _searchTopoContextCache.OperationState;

	public DateTime OperationLastChangeUtc => _searchTopoContextCache.OperationLastChangeUtc;

	private SearchSynchronizationProxy(SearchServiceApplication searchServiceApplication, string constellationName)
	{
		if (!SearchTopologyUtils.IsSearchTopologyMainJobEnabled)
		{
			_activationInfoCache = SearchTopologyActivationInfo.GetInstance(searchServiceApplication);
			_repartitionInfoCache = RepartitionInfo.GetInstance(searchServiceApplication);
		}
		_searchTopoContextCache = SearchTopologyContext.GetInstance(searchServiceApplication, constellationName);
		ULS.SendTraceTag(20739095u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchSynchronizationProxy initialized for constellationName: {0}", constellationName);
	}

	public static SearchSynchronizationProxy GetInstance(SearchServiceApplication searchServiceApplication, string constellationName)
	{
		return new SearchSynchronizationProxy(searchServiceApplication, constellationName);
	}

	public static SearchSynchronizationProxy GetInstanceFromCache(SearchServiceApplication searchServiceApplication, string constellationName)
	{
		if (_proxy == null)
		{
			_proxy = new SearchSynchronizationProxy(searchServiceApplication, constellationName);
		}
		return _proxy;
	}

	public bool IsTopologyRollbackAllowed(string constellationName)
	{
		if (SearchTopologyUtils.IsTopologySynchronizationInfoEnabled)
		{
			return true;
		}
		if (_activationInfoCache.ActivatingTopology == null)
		{
			return true;
		}
		return _activationInfoCache.ActivatingTopology.ConstellationName == constellationName;
	}

	public void DeleteSyncObject()
	{
		if ((SPPersistedObject)(object)_searchTopoContextCache != (SPPersistedObject)null)
		{
			((SPPersistedObject)(object)_searchTopoContextCache).DeleteExistingObject();
		}
	}

	public void SetTopologyRollBackInfo(Guid previousTopologyId, Guid activatingTopologyId)
	{
		if ((SPPersistedObject)(object)_activationInfoCache != (SPPersistedObject)null)
		{
			_activationInfoCache.SetTopologyRollBackInfo(previousTopologyId, activatingTopologyId);
		}
		_searchTopoContextCache.SetTopologyRollBackInfo(previousTopologyId, activatingTopologyId);
	}

	public void SetActivationMarker(SearchTopologyActivationMarkers activationMarker)
	{
		if ((SPPersistedObject)(object)_activationInfoCache != (SPPersistedObject)null)
		{
			_activationInfoCache.SetActivationMarker(activationMarker);
		}
		_searchTopoContextCache.SetActivationMarker(activationMarker);
	}

	public void Clear()
	{
		if ((SPPersistedObject)(object)_activationInfoCache != (SPPersistedObject)null)
		{
			_activationInfoCache.Clear();
		}
		_searchTopoContextCache.Clear();
	}

	public void SetCancelingRepartitioning()
	{
		if ((SPPersistedObject)(object)_repartitionInfoCache != (SPPersistedObject)null)
		{
			_repartitionInfoCache.SetCancelingRepartitioning();
		}
		_searchTopoContextCache.SetCancelingRepartitioning();
	}

	public void ResetCancelingRepartitioning()
	{
		if ((SPPersistedObject)(object)_repartitionInfoCache != (SPPersistedObject)null)
		{
			_repartitionInfoCache.ResetCancelingRepartitioning();
		}
		_searchTopoContextCache.ResetCancelingRepartitioning();
	}

	public void SetOngoingRepartitioning()
	{
		if ((SPPersistedObject)(object)_repartitionInfoCache != (SPPersistedObject)null)
		{
			_repartitionInfoCache.SetOngoingRepartitioning();
		}
		_searchTopoContextCache.SetOngoingRepartitioning();
	}

	public void ResetOngoingRepartitioning()
	{
		if ((SPPersistedObject)(object)_repartitionInfoCache != (SPPersistedObject)null)
		{
			_repartitionInfoCache.ResetOngoingRepartitioning();
		}
		_searchTopoContextCache.ResetOngoingRepartitioning();
	}

	public void ClearOperation()
	{
		_searchTopoContextCache.ClearOperation();
	}

	public void UpdateOperationState(TopologyOperationState state, Guid operationId, bool force = false)
	{
		ULS.SendTraceTag(20739096u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "UpdateOperationState with (operationId {0} state {1}) invocation tarted", operationId, state);
		_searchTopoContextCache.UpdateOperationState(state, operationId, force);
		ULS.SendTraceTag(20739097u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "UpdateOperationState with (operationId {0} state {1}) invocation finished", operationId, state);
	}
}
