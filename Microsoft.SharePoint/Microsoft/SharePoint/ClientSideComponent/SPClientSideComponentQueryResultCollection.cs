using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001088 RID: 4232
	public class SPClientSideComponentQueryResultCollection
	{
		// Token: 0x0600AB0C RID: 43788 RVA: 0x0044C640 File Offset: 0x0044A840
		internal SPClientSideComponentQueryResultCollection()
		{
			if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
			{
				this.Initialize(null);
				return;
			}
			this.manifests = new Dictionary<Guid, SPClientSideComponentQueryResult>();
		}

		// Token: 0x0600AB0D RID: 43789 RVA: 0x0044C688 File Offset: 0x0044A888
		internal SPClientSideComponentQueryResultCollection(Guid[] componentIds)
		{
			if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
			{
				this.Initialize(componentIds.Select<Guid, SPClientSideComponentIdentifier>((Guid id) => new SPClientSideComponentIdentifier(id.ToString(), null)));
				return;
			}
			this.manifests = new Dictionary<Guid, SPClientSideComponentQueryResult>(componentIds.Length);
			for (int i = 0; i < componentIds.Length; i++)
			{
				this.Add(componentIds[i], null);
			}
		}

		// Token: 0x0600AB0E RID: 43790 RVA: 0x0044C70A File Offset: 0x0044A90A
		internal SPClientSideComponentQueryResultCollection(IEnumerable<SPClientSideComponentIdentifier> ids)
		{
			this.Initialize(ids);
		}

		// Token: 0x0600AB0F RID: 43791 RVA: 0x0044C71C File Offset: 0x0044A91C
		private void Initialize(IEnumerable<SPClientSideComponentIdentifier> ids = null)
		{
			if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
			{
				this.componentsById = new Dictionary<Guid, HashSet<SPClientSideComponentQueryResult>>();
				this.components = new HashSet<SPClientSideComponentQueryResult>();
			}
			else
			{
				this.manifests = new Dictionary<Guid, SPClientSideComponentQueryResult>();
			}
			if (ids != null)
			{
				foreach (SPClientSideComponentIdentifier spclientSideComponentIdentifier in ids)
				{
					this.Add(new Guid(spclientSideComponentIdentifier.Id), string.IsNullOrEmpty(spclientSideComponentIdentifier.Version) ? null : new Version(spclientSideComponentIdentifier.Version));
				}
			}
		}

		// Token: 0x0600AB10 RID: 43792 RVA: 0x0044C7C8 File Offset: 0x0044A9C8
		internal void Add(SPClientSideComponentQueryResultCollection queryResults)
		{
			if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
			{
				using (HashSet<SPClientSideComponentQueryResult>.Enumerator enumerator = queryResults.components.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SPClientSideComponentQueryResult spclientSideComponentQueryResult = enumerator.Current;
						this.AddComponent(spclientSideComponentQueryResult.IdGuid, spclientSideComponentQueryResult, false);
					}
					return;
				}
			}
			foreach (KeyValuePair<Guid, SPClientSideComponentQueryResult> keyValuePair in queryResults.manifests)
			{
				this.AddComponent(keyValuePair.Key, keyValuePair.Value, false);
			}
		}

		// Token: 0x0600AB11 RID: 43793 RVA: 0x0044C888 File Offset: 0x0044AA88
		internal void Add(IEnumerable<SPClientSideComponentQueryResult> queryResults)
		{
			foreach (SPClientSideComponentQueryResult spclientSideComponentQueryResult in queryResults)
			{
				this.AddComponent(spclientSideComponentQueryResult.IdGuid, spclientSideComponentQueryResult, false);
			}
		}

		// Token: 0x0600AB12 RID: 43794 RVA: 0x0044C928 File Offset: 0x0044AB28
		private void AddComponent(Guid id, SPClientSideComponentQueryResult qr, bool overrideExisting = false)
		{
			if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
			{
				if (!this.componentsById.ContainsKey(id))
				{
					this.componentsById.Add(id, new HashSet<SPClientSideComponentQueryResult>());
					this.componentsById[id].Add(qr);
					this.components.Add(qr);
					return;
				}
				if (overrideExisting)
				{
					if (!SPKillSwitch.IsActivated(SPClientSideComponentQueryResultCollection.ClearAllSatisfiedVersionsKillSwitch, "02/26/2018", "Ensure that all satisfied versions of a manifest are removed"))
					{
						new HashSet<SPClientSideComponentQueryResult>();
						List<SPClientSideComponentQueryResult> list = this.componentsById[id].Where<SPClientSideComponentQueryResult>((SPClientSideComponentQueryResult c) => VersionUtility.Satisfies(c.Version, qr.Version)).ToList<SPClientSideComponentQueryResult>();
						foreach (SPClientSideComponentQueryResult spclientSideComponentQueryResult in list)
						{
							this.componentsById[id].Remove(spclientSideComponentQueryResult);
							this.components.Remove(spclientSideComponentQueryResult);
						}
						this.componentsById[id].Add(qr);
						this.components.Add(qr);
						return;
					}
					SPClientSideComponentQueryResult spclientSideComponentQueryResult2 = this.componentsById[id].Where<SPClientSideComponentQueryResult>((SPClientSideComponentQueryResult c) => VersionUtility.Satisfies(c.Version, qr.Version)).FirstOrDefault<SPClientSideComponentQueryResult>();
					if (spclientSideComponentQueryResult2 != null)
					{
						this.componentsById[id].Remove(spclientSideComponentQueryResult2);
						this.components.Remove(spclientSideComponentQueryResult2);
						this.componentsById[id].Add(qr);
						this.components.Add(qr);
						return;
					}
				}
				if (!this.componentsById[id].Where<SPClientSideComponentQueryResult>((SPClientSideComponentQueryResult c) => VersionUtility.Satisfies(qr.Version, c.Version)).Any<SPClientSideComponentQueryResult>())
				{
					this.componentsById[id].Add(qr);
					this.components.Add(qr);
					return;
				}
				ULS.SendTraceTag(25228825U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[SPClientSideComponentQueryResultCollection.AddComponent] Trying to add multiple times component with id '{0}' and version '{1}'", new object[] { id, qr.Version });
				return;
			}
			else
			{
				if (!this.manifests.ContainsKey(id))
				{
					this.manifests.Add(id, qr);
					return;
				}
				ULS.SendTraceTag(20755157U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideComponentQueryResultCollection.AddComponent] Trying to add multiple times component with id '{0}'", new object[] { id });
				return;
			}
		}

		// Token: 0x0600AB13 RID: 43795 RVA: 0x0044CBE4 File Offset: 0x0044ADE4
		internal void Add(Guid componentId, Version version = null)
		{
			if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
			{
				this.AddComponent(componentId, new SPClientSideComponentQueryResult
				{
					IdGuid = componentId,
					Version = version,
					Status = SPClientSideQueryStatus.ErrorNotFound
				}, false);
				return;
			}
			if (this.manifests.ContainsKey(componentId))
			{
				ULS.SendTraceTag(22069660U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[SPClientSideComponentQueryResultCollection.Add] Adding a Guid that already exists: '{0}'", new object[] { componentId });
				return;
			}
			SPClientSideComponentQueryResult spclientSideComponentQueryResult = new SPClientSideComponentQueryResult();
			spclientSideComponentQueryResult.IdGuid = componentId;
			spclientSideComponentQueryResult.Status = SPClientSideQueryStatus.ErrorNotFound;
			this.manifests[spclientSideComponentQueryResult.IdGuid] = spclientSideComponentQueryResult;
		}

		// Token: 0x0600AB14 RID: 43796 RVA: 0x0044CC88 File Offset: 0x0044AE88
		[Obsolete("Use ContainsComponent instead. This method should be private")]
		internal bool ContainsKey(Guid id)
		{
			if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
			{
				return this.componentsById.ContainsKey(id);
			}
			return this.manifests.ContainsKey(id);
		}

		// Token: 0x0600AB15 RID: 43797 RVA: 0x0044CCD8 File Offset: 0x0044AED8
		internal bool ContainsComponent(Guid id, Version version = null)
		{
			if (version == null)
			{
				return this.ContainsKey(id);
			}
			if (!this.ContainsKey(id))
			{
				return false;
			}
			return this.componentsById[id].Select<SPClientSideComponentQueryResult, Version>((SPClientSideComponentQueryResult c) => c.Version).Any<Version>((Version v) => VersionUtility.Satisfies(version, v));
		}

		// Token: 0x0600AB16 RID: 43798 RVA: 0x0044CD54 File Offset: 0x0044AF54
		internal bool TryGetValue(Guid id, out SPClientSideComponentQueryResult result)
		{
			if (SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
			{
				return this.manifests.TryGetValue(id, out result);
			}
			if (!this.componentsById.ContainsKey(id))
			{
				result = null;
				return false;
			}
			result = this.componentsById[id].FirstOrDefault<SPClientSideComponentQueryResult>();
			return result != null;
		}

		// Token: 0x0600AB17 RID: 43799 RVA: 0x0044CDD0 File Offset: 0x0044AFD0
		internal bool TryGetValue(Guid id, Version version, out SPClientSideComponentQueryResult result)
		{
			result = null;
			if (!this.ContainsKey(id))
			{
				return false;
			}
			result = this.componentsById[id].Where<SPClientSideComponentQueryResult>((SPClientSideComponentQueryResult c) => VersionUtility.Satisfies(c.Version, version)).FirstOrDefault<SPClientSideComponentQueryResult>();
			return result != null;
		}

		// Token: 0x170033E6 RID: 13286
		internal SPClientSideComponentQueryResult this[Guid id]
		{
			get
			{
				if (SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
				{
					return this.manifests[id];
				}
				if (!this.ContainsKey(id))
				{
					return null;
				}
				return this.componentsById[id].FirstOrDefault<SPClientSideComponentQueryResult>();
			}
		}

		// Token: 0x170033E7 RID: 13287
		// (get) Token: 0x0600AB19 RID: 43801 RVA: 0x0044CE70 File Offset: 0x0044B070
		public IEnumerable<SPClientSideComponentQueryResult> Items
		{
			get
			{
				if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
				{
					return this.components;
				}
				return this.manifests.Values;
			}
		}

		// Token: 0x170033E8 RID: 13288
		// (get) Token: 0x0600AB1A RID: 43802 RVA: 0x0044D12C File Offset: 0x0044B32C
		public IEnumerable<Guid> NotFoundComponents
		{
			get
			{
				if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
				{
					foreach (SPClientSideComponentQueryResult qr in this.components)
					{
						if (qr.Status == SPClientSideQueryStatus.ErrorNotFound)
						{
							yield return qr.IdGuid;
						}
					}
				}
				else
				{
					foreach (SPClientSideComponentQueryResult manifest in this.manifests.Values)
					{
						if (manifest.Status == SPClientSideQueryStatus.ErrorNotFound)
						{
							yield return manifest.IdGuid;
						}
					}
				}
				yield break;
			}
		}

		// Token: 0x170033E9 RID: 13289
		// (get) Token: 0x0600AB1B RID: 43803 RVA: 0x0044D154 File Offset: 0x0044B354
		internal IEnumerable<SPClientSideComponentQueryResult> NotFoundQueryResults
		{
			get
			{
				return this.components.Where<SPClientSideComponentQueryResult>((SPClientSideComponentQueryResult qr) => qr.Status == SPClientSideQueryStatus.ErrorNotFound);
			}
		}

		// Token: 0x170033EA RID: 13290
		// (get) Token: 0x0600AB1C RID: 43804 RVA: 0x0044D180 File Offset: 0x0044B380
		internal bool HasNotFoundComponents
		{
			get
			{
				if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
				{
					foreach (SPClientSideComponentQueryResult spclientSideComponentQueryResult in this.components)
					{
						if (spclientSideComponentQueryResult.Status == SPClientSideQueryStatus.ErrorNotFound)
						{
							return true;
						}
					}
					return false;
				}
				foreach (SPClientSideComponentQueryResult spclientSideComponentQueryResult2 in this.manifests.Values)
				{
					if (spclientSideComponentQueryResult2.Status == SPClientSideQueryStatus.ErrorNotFound)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x0600AB1D RID: 43805 RVA: 0x0044D244 File Offset: 0x0044B444
		public bool SetQueryResult(SPClientSideComponentQueryResult result)
		{
			if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
			{
				bool flag = false;
				SPClientSideComponentQueryResult spclientSideComponentQueryResult;
				if (this.TryGetValue(result.IdGuid, result.Version, out spclientSideComponentQueryResult))
				{
					if (spclientSideComponentQueryResult.Status == SPClientSideQueryStatus.ErrorNotFound)
					{
						this.AddComponent(result.IdGuid, result, true);
						flag = true;
					}
				}
				else
				{
					ULS.SendTraceTag(17925594U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Found unexpected SPClientSideComponentQueryResult: {0}", new object[] { result.IdGuid });
				}
				return flag;
			}
			bool flag2 = false;
			SPClientSideComponentQueryResult spclientSideComponentQueryResult2;
			if (this.manifests.TryGetValue(result.IdGuid, out spclientSideComponentQueryResult2))
			{
				if (spclientSideComponentQueryResult2.Status == SPClientSideQueryStatus.ErrorNotFound)
				{
					this.manifests[result.IdGuid] = result;
					flag2 = true;
				}
			}
			else
			{
				ULS.SendTraceTag(25228826U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Found unexpected SPClientSideComponentQueryResult: {0}", new object[] { result.IdGuid });
			}
			return flag2;
		}

		// Token: 0x170033EB RID: 13291
		// (get) Token: 0x0600AB1E RID: 43806 RVA: 0x0044D331 File Offset: 0x0044B531
		internal int Count
		{
			get
			{
				if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
				{
					return this.components.Count;
				}
				return this.manifests.Count;
			}
		}

		// Token: 0x04006201 RID: 25089
		private static readonly Guid ClearAllSatisfiedVersionsKillSwitch = new Guid("{9F6383CE-160A-4E56-8D64-B15E14DDFF6A}");

		// Token: 0x04006202 RID: 25090
		[Obsolete("Use components instead")]
		private Dictionary<Guid, SPClientSideComponentQueryResult> manifests;

		// Token: 0x04006203 RID: 25091
		private Dictionary<Guid, HashSet<SPClientSideComponentQueryResult>> componentsById;

		// Token: 0x04006204 RID: 25092
		private HashSet<SPClientSideComponentQueryResult> components;
	}
}
