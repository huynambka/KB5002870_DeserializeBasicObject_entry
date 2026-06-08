using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ClientSideComponent;

public class SPClientSideComponentQueryResultCollection
{
	private static readonly Guid ClearAllSatisfiedVersionsKillSwitch = new Guid("{9F6383CE-160A-4E56-8D64-B15E14DDFF6A}");

	[Obsolete("Use components instead")]
	private Dictionary<Guid, SPClientSideComponentQueryResult> manifests;

	private Dictionary<Guid, HashSet<SPClientSideComponentQueryResult>> componentsById;

	private HashSet<SPClientSideComponentQueryResult> components;

	internal SPClientSideComponentQueryResult this[Guid id]
	{
		get
		{
			if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
			{
				if (!ContainsKey(id))
				{
					return null;
				}
				return componentsById[id].FirstOrDefault();
			}
			return manifests[id];
		}
	}

	public IEnumerable<SPClientSideComponentQueryResult> Items
	{
		get
		{
			if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
			{
				return components;
			}
			return manifests.Values;
		}
	}

	public IEnumerable<Guid> NotFoundComponents
	{
		get
		{
			if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
			{
				foreach (SPClientSideComponentQueryResult qr in components)
				{
					if (qr.Status == SPClientSideQueryStatus.ErrorNotFound)
					{
						yield return qr.IdGuid;
					}
				}
				yield break;
			}
			foreach (SPClientSideComponentQueryResult manifest in manifests.Values)
			{
				if (manifest.Status == SPClientSideQueryStatus.ErrorNotFound)
				{
					yield return manifest.IdGuid;
				}
			}
		}
	}

	internal IEnumerable<SPClientSideComponentQueryResult> NotFoundQueryResults => components.Where((SPClientSideComponentQueryResult qr) => qr.Status == SPClientSideQueryStatus.ErrorNotFound);

	internal bool HasNotFoundComponents
	{
		get
		{
			if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
			{
				foreach (SPClientSideComponentQueryResult component in components)
				{
					if (component.Status == SPClientSideQueryStatus.ErrorNotFound)
					{
						return true;
					}
				}
				return false;
			}
			foreach (SPClientSideComponentQueryResult value in manifests.Values)
			{
				if (value.Status == SPClientSideQueryStatus.ErrorNotFound)
				{
					return true;
				}
			}
			return false;
		}
	}

	internal int Count
	{
		get
		{
			if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
			{
				return components.Count;
			}
			return manifests.Count;
		}
	}

	internal SPClientSideComponentQueryResultCollection()
	{
		if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
		{
			Initialize();
		}
		else
		{
			manifests = new Dictionary<Guid, SPClientSideComponentQueryResult>();
		}
	}

	internal SPClientSideComponentQueryResultCollection(Guid[] componentIds)
	{
		if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
		{
			Initialize(componentIds.Select((Guid id) => new SPClientSideComponentIdentifier(id.ToString())));
			return;
		}
		manifests = new Dictionary<Guid, SPClientSideComponentQueryResult>(componentIds.Length);
		for (int num = 0; num < componentIds.Length; num++)
		{
			Add(componentIds[num]);
		}
	}

	internal SPClientSideComponentQueryResultCollection(IEnumerable<SPClientSideComponentIdentifier> ids)
	{
		Initialize(ids);
	}

	private void Initialize(IEnumerable<SPClientSideComponentIdentifier> ids = null)
	{
		if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
		{
			componentsById = new Dictionary<Guid, HashSet<SPClientSideComponentQueryResult>>();
			components = new HashSet<SPClientSideComponentQueryResult>();
		}
		else
		{
			manifests = new Dictionary<Guid, SPClientSideComponentQueryResult>();
		}
		if (ids == null)
		{
			return;
		}
		foreach (SPClientSideComponentIdentifier id in ids)
		{
			Add(new Guid(id.Id), string.IsNullOrEmpty(id.Version) ? null : new Version(id.Version));
		}
	}

	internal void Add(SPClientSideComponentQueryResultCollection queryResults)
	{
		if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
		{
			foreach (SPClientSideComponentQueryResult component in queryResults.components)
			{
				AddComponent(component.IdGuid, component);
			}
			return;
		}
		foreach (KeyValuePair<Guid, SPClientSideComponentQueryResult> manifest in queryResults.manifests)
		{
			AddComponent(manifest.Key, manifest.Value);
		}
	}

	internal void Add(IEnumerable<SPClientSideComponentQueryResult> queryResults)
	{
		foreach (SPClientSideComponentQueryResult queryResult in queryResults)
		{
			AddComponent(queryResult.IdGuid, queryResult);
		}
	}

	private void AddComponent(Guid id, SPClientSideComponentQueryResult qr, bool overrideExisting = false)
	{
		if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
		{
			if (!componentsById.ContainsKey(id))
			{
				componentsById.Add(id, new HashSet<SPClientSideComponentQueryResult>());
				componentsById[id].Add(qr);
				components.Add(qr);
				return;
			}
			if (overrideExisting)
			{
				if (!SPKillSwitch.IsActivated(ClearAllSatisfiedVersionsKillSwitch, "02/26/2018", "Ensure that all satisfied versions of a manifest are removed"))
				{
					new HashSet<SPClientSideComponentQueryResult>();
					List<SPClientSideComponentQueryResult> list = componentsById[id].Where((SPClientSideComponentQueryResult c) => VersionUtility.Satisfies(c.Version, qr.Version)).ToList();
					foreach (SPClientSideComponentQueryResult item in list)
					{
						componentsById[id].Remove(item);
						components.Remove(item);
					}
					componentsById[id].Add(qr);
					components.Add(qr);
					return;
				}
				SPClientSideComponentQueryResult sPClientSideComponentQueryResult = componentsById[id].Where((SPClientSideComponentQueryResult c) => VersionUtility.Satisfies(c.Version, qr.Version)).FirstOrDefault();
				if (sPClientSideComponentQueryResult != null)
				{
					componentsById[id].Remove(sPClientSideComponentQueryResult);
					components.Remove(sPClientSideComponentQueryResult);
					componentsById[id].Add(qr);
					components.Add(qr);
					return;
				}
			}
			if (!componentsById[id].Where((SPClientSideComponentQueryResult c) => VersionUtility.Satisfies(qr.Version, c.Version)).Any())
			{
				componentsById[id].Add(qr);
				components.Add(qr);
			}
			else
			{
				ULS.SendTraceTag(25228825u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[SPClientSideComponentQueryResultCollection.AddComponent] Trying to add multiple times component with id '{0}' and version '{1}'", id, qr.Version);
			}
		}
		else if (!manifests.ContainsKey(id))
		{
			manifests.Add(id, qr);
		}
		else
		{
			ULS.SendTraceTag(20755157u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideComponentQueryResultCollection.AddComponent] Trying to add multiple times component with id '{0}'", id);
		}
	}

	internal void Add(Guid componentId, Version version = null)
	{
		if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
		{
			SPClientSideComponentQueryResult sPClientSideComponentQueryResult = new SPClientSideComponentQueryResult();
			sPClientSideComponentQueryResult.IdGuid = componentId;
			sPClientSideComponentQueryResult.Version = version;
			sPClientSideComponentQueryResult.Status = SPClientSideQueryStatus.ErrorNotFound;
			AddComponent(componentId, sPClientSideComponentQueryResult);
		}
		else if (manifests.ContainsKey(componentId))
		{
			ULS.SendTraceTag(22069660u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[SPClientSideComponentQueryResultCollection.Add] Adding a Guid that already exists: '{0}'", componentId);
		}
		else
		{
			SPClientSideComponentQueryResult sPClientSideComponentQueryResult2 = new SPClientSideComponentQueryResult();
			sPClientSideComponentQueryResult2.IdGuid = componentId;
			sPClientSideComponentQueryResult2.Status = SPClientSideQueryStatus.ErrorNotFound;
			manifests[sPClientSideComponentQueryResult2.IdGuid] = sPClientSideComponentQueryResult2;
		}
	}

	[Obsolete("Use ContainsComponent instead. This method should be private")]
	internal bool ContainsKey(Guid id)
	{
		if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
		{
			return componentsById.ContainsKey(id);
		}
		return manifests.ContainsKey(id);
	}

	internal bool ContainsComponent(Guid id, Version version = null)
	{
		if (version == null)
		{
			return ContainsKey(id);
		}
		if (!ContainsKey(id))
		{
			return false;
		}
		return componentsById[id].Select((SPClientSideComponentQueryResult c) => c.Version).Any((Version v) => VersionUtility.Satisfies(version, v));
	}

	internal bool TryGetValue(Guid id, out SPClientSideComponentQueryResult result)
	{
		if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
		{
			if (!componentsById.ContainsKey(id))
			{
				result = null;
				return false;
			}
			result = componentsById[id].FirstOrDefault();
			return result != null;
		}
		return manifests.TryGetValue(id, out result);
	}

	internal bool TryGetValue(Guid id, Version version, out SPClientSideComponentQueryResult result)
	{
		result = null;
		if (!ContainsKey(id))
		{
			return false;
		}
		result = componentsById[id].Where((SPClientSideComponentQueryResult c) => VersionUtility.Satisfies(c.Version, version)).FirstOrDefault();
		return result != null;
	}

	public bool SetQueryResult(SPClientSideComponentQueryResult result)
	{
		if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
		{
			bool result2 = false;
			if (TryGetValue(result.IdGuid, result.Version, out var result3))
			{
				if (result3.Status == SPClientSideQueryStatus.ErrorNotFound)
				{
					AddComponent(result.IdGuid, result, overrideExisting: true);
					result2 = true;
				}
			}
			else
			{
				ULS.SendTraceTag(17925594u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Found unexpected SPClientSideComponentQueryResult: {0}", result.IdGuid);
			}
			return result2;
		}
		bool result4 = false;
		if (manifests.TryGetValue(result.IdGuid, out var value))
		{
			if (value.Status == SPClientSideQueryStatus.ErrorNotFound)
			{
				manifests[result.IdGuid] = result;
				result4 = true;
			}
		}
		else
		{
			ULS.SendTraceTag(25228826u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Found unexpected SPClientSideComponentQueryResult: {0}", result.IdGuid);
		}
		return result4;
	}
}
