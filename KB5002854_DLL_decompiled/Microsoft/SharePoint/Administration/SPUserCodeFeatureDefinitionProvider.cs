using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal abstract class SPUserCodeFeatureDefinitionProvider : SPPersistedObject, ISPPersistedStoreProvider
{
	private Dictionary<Guid, SPFeatureDefinition> m_backingList;

	private Dictionary<Guid, SPFeatureDefinition> m_delayLoadList;

	private SPFeatureDefinitionCollection m_featDefs;

	protected abstract int SiteCompatibilityLevel { get; }

	internal SPFeatureDefinitionCollection FeatureDefinitions
	{
		get
		{
			if (m_featDefs == null)
			{
				SPFeatureDefinitionCollection featDefs = new SPFeatureDefinitionCollection(this);
				m_featDefs = featDefs;
			}
			return m_featDefs;
		}
	}

	SPFarm ISPPersistedStoreProvider.Farm => null;

	SPConfigurationDatabase ISPPersistedStoreProvider.ConfigurationDatabase => null;

	string ISPPersistedStoreProvider.Name => string.Empty;

	internal SPUserCodeFeatureDefinitionProvider()
		: base(null)
	{
	}

	protected abstract IEnumerable GetSolutions();

	protected abstract SPUserSolution GetUserSolutionForDelayLoad(SPFeature feature);

	internal SPFeatureDefinition GetDelayLoadSolutionFeatureDefinition(SPFeature feature, int compatibilityLevel)
	{
		SPFeatureDefinition value = null;
		if (feature.SolutionDelayLoadInformation == null)
		{
			ULS.SendTraceTag(2238419u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Attempt to get a delayLoad feature definition without proper data {0}", feature.DefinitionId);
			throw new ArgumentOutOfRangeException("feature");
		}
		if (m_backingList != null)
		{
			if (!m_backingList.TryGetValue(feature.DefinitionId, out value))
			{
				value = null;
			}
			return value;
		}
		if (m_delayLoadList == null)
		{
			m_delayLoadList = new Dictionary<Guid, SPFeatureDefinition>();
		}
		if (m_delayLoadList.TryGetValue(feature.DefinitionId, out value))
		{
			return value;
		}
		SPUserSolution userSolutionForDelayLoad = GetUserSolutionForDelayLoad(feature);
		if (userSolutionForDelayLoad == null)
		{
			ULS.SendTraceTag(2238420u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "null Delay load solution was returned for feature {0}", feature.DefinitionId);
			return null;
		}
		if (userSolutionForDelayLoad.FeatureDefinitionContext == null)
		{
			ULS.SendTraceTag(2238421u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "Delay load solution for feature {0} has no featureDefinitionContext.", feature.DefinitionId);
			return null;
		}
		SPUserCodeFeatureDefinitionContext featureDefinitionContext = userSolutionForDelayLoad.FeatureDefinitionContext;
		List<string> features = featureDefinitionContext.GetFeatures();
		if (features != null)
		{
			foreach (string item in features)
			{
				SPFeatureDefinition sPFeatureDefinition = new SPFeatureDefinition(this, item, compatibilityLevel, feature.SolutionId, featureDefinitionContext);
				m_delayLoadList[sPFeatureDefinition.Id] = sPFeatureDefinition;
			}
		}
		if (m_delayLoadList.TryGetValue(feature.DefinitionId, out value))
		{
			return value;
		}
		ULS.SendTraceTag(2238422u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "The featureDefintion {0} was found for delay load solution {1}.", feature.DefinitionId, userSolutionForDelayLoad.SolutionId);
		return null;
	}

	internal void CheckIfAllowedToRemove(SPFeatureDefinition featdef)
	{
		SPUserCodeFeatureDefinitionContext sPUserCodeFeatureDefinitionContext = null;
		if (null != featdef)
		{
			sPUserCodeFeatureDefinitionContext = featdef.SPFeatureDefinitionContext as SPUserCodeFeatureDefinitionContext;
		}
		if (sPUserCodeFeatureDefinitionContext != null && !sPUserCodeFeatureDefinitionContext.AllowRemove)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "UserCodeFeatureDefinitionsCannotBeRemoved", featdef.DisplayName));
		}
	}

	private void EnsureBackingList()
	{
		if (m_backingList != null)
		{
			return;
		}
		Dictionary<Guid, SPFeatureDefinition> dictionary = new Dictionary<Guid, SPFeatureDefinition>();
		IEnumerable solutions = GetSolutions();
		if (solutions != null)
		{
			int siteCompatibilityLevel = SiteCompatibilityLevel;
			foreach (SPUserSolution item in solutions)
			{
				AddSolutionFeatureDefinitionsToList(dictionary, item, siteCompatibilityLevel);
			}
		}
		m_backingList = dictionary;
	}

	private void AddSolutionFeatureDefinitionsToList(Dictionary<Guid, SPFeatureDefinition> featdefs, SPUserSolution solution, int compatibilityLevel)
	{
		if (SPUserSolutionStatus.Installing == solution.Status || !solution.Flags.HasFlag(SPUserSolutionFlags.HasFeatureDefinitions))
		{
			return;
		}
		SPUserCodeFeatureDefinitionContext featureDefinitionContext = solution.FeatureDefinitionContext;
		List<string> features = featureDefinitionContext.GetFeatures();
		if (features == null)
		{
			return;
		}
		foreach (string item in features)
		{
			SPFeatureDefinition sPFeatureDefinition = null;
			if (m_delayLoadList != null)
			{
				foreach (SPFeatureDefinition value in m_delayLoadList.Values)
				{
					if (string.Compare(item, value.ManifestPath, StringComparison.OrdinalIgnoreCase) == 0)
					{
						sPFeatureDefinition = value;
						break;
					}
				}
			}
			if (null == sPFeatureDefinition)
			{
				sPFeatureDefinition = new SPFeatureDefinition(this, item, compatibilityLevel, solution.SolutionId, featureDefinitionContext);
			}
			featdefs[sPFeatureDefinition.Id] = sPFeatureDefinition;
		}
	}

	SPPersistedObject ISPPersistedStoreProvider.GetParent(SPPersistedObject persistedObject)
	{
		return null;
	}

	SPPersistedObject ISPPersistedStoreProvider.GetObject(Guid id)
	{
		EnsureBackingList();
		if (m_backingList != null && m_backingList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	SPPersistedObject ISPPersistedStoreProvider.GetObject(string name, Guid parentId, Type type)
	{
		EnsureBackingList();
		if (m_backingList != null)
		{
			foreach (SPFeatureDefinition value in m_backingList.Values)
			{
				if (!string.IsNullOrEmpty(value.DisplayName) && string.Compare(value.DisplayName, name, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return value;
				}
			}
		}
		return null;
	}

	long ISPPersistedStoreProvider.PutObject(SPPersistedObject persistedObject, bool ensure)
	{
		SPFeatureDefinition sPFeatureDefinition = persistedObject as SPFeatureDefinition;
		if (null == sPFeatureDefinition)
		{
			throw SPUtility.GetStandardArgumentException("persistedObject");
		}
		EnsureBackingList();
		if (((ISPPersistedStoreProvider)this).GetObject(sPFeatureDefinition.Id) != null)
		{
			throw new ArgumentException("persistedObject already exists", "persistedObject");
		}
		m_backingList[sPFeatureDefinition.Id] = sPFeatureDefinition;
		return 1L;
	}

	object ISPPersistedStoreProvider.CloneObject(SPPersistedObject persistedObject)
	{
		return null;
	}

	void ISPPersistedStoreProvider.DeleteObject(SPPersistedObject persistedObject)
	{
		SPFeatureDefinition sPFeatureDefinition = persistedObject as SPFeatureDefinition;
		if (sPFeatureDefinition != null)
		{
			CheckIfAllowedToRemove(sPFeatureDefinition);
			EnsureBackingList();
			m_backingList.Remove(sPFeatureDefinition.Id);
		}
	}

	void ISPPersistedStoreProvider.InvalidateCache(SPPersistedObject persistedObject)
	{
		m_backingList = null;
	}

	void ISPPersistedStoreProvider.InvalidateCollectionCache(Guid objectId, Type objectType, SPPersistedObjectChangeEvent changeType)
	{
	}

	ICollection<Guid> ISPPersistedStoreProvider.GetBackingList<U>(SPPersistedObjectCollection<U> feat)
	{
		if (feat is SPPersistedObjectCollection<SPFeatureDefinition>)
		{
			EnsureBackingList();
			return m_backingList.Keys;
		}
		return null;
	}

	bool ISPPersistedStoreProvider.DoesCurrentUserHaveWritePermission(SPPersistedObject persistedObject)
	{
		return true;
	}
}
