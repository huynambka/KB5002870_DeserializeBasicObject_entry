using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009E3 RID: 2531
	internal abstract class SPUserCodeFeatureDefinitionProvider : SPPersistedObject, ISPPersistedStoreProvider
	{
		// Token: 0x0600698F RID: 27023 RVA: 0x0031FA28 File Offset: 0x0031DC28
		internal SPUserCodeFeatureDefinitionProvider()
			: base(null)
		{
		}

		// Token: 0x06006990 RID: 27024
		protected abstract IEnumerable GetSolutions();

		// Token: 0x06006991 RID: 27025
		protected abstract SPUserSolution GetUserSolutionForDelayLoad(SPFeature feature);

		// Token: 0x17001DDF RID: 7647
		// (get) Token: 0x06006992 RID: 27026
		protected abstract int SiteCompatibilityLevel { get; }

		// Token: 0x17001DE0 RID: 7648
		// (get) Token: 0x06006993 RID: 27027 RVA: 0x0031FA34 File Offset: 0x0031DC34
		internal SPFeatureDefinitionCollection FeatureDefinitions
		{
			get
			{
				if (this.m_featDefs == null)
				{
					SPFeatureDefinitionCollection spfeatureDefinitionCollection = new SPFeatureDefinitionCollection(this);
					this.m_featDefs = spfeatureDefinitionCollection;
				}
				return this.m_featDefs;
			}
		}

		// Token: 0x06006994 RID: 27028 RVA: 0x0031FA60 File Offset: 0x0031DC60
		internal SPFeatureDefinition GetDelayLoadSolutionFeatureDefinition(SPFeature feature, int compatibilityLevel)
		{
			SPFeatureDefinition spfeatureDefinition = null;
			if (feature.SolutionDelayLoadInformation == null)
			{
				ULS.SendTraceTag(2238419U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Attempt to get a delayLoad feature definition without proper data {0}", new object[] { feature.DefinitionId });
				throw new ArgumentOutOfRangeException("feature");
			}
			if (this.m_backingList != null)
			{
				if (!this.m_backingList.TryGetValue(feature.DefinitionId, out spfeatureDefinition))
				{
					spfeatureDefinition = null;
				}
				return spfeatureDefinition;
			}
			if (this.m_delayLoadList == null)
			{
				this.m_delayLoadList = new Dictionary<Guid, SPFeatureDefinition>();
			}
			if (this.m_delayLoadList.TryGetValue(feature.DefinitionId, out spfeatureDefinition))
			{
				return spfeatureDefinition;
			}
			SPUserSolution userSolutionForDelayLoad = this.GetUserSolutionForDelayLoad(feature);
			if (userSolutionForDelayLoad == null)
			{
				ULS.SendTraceTag(2238420U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "null Delay load solution was returned for feature {0}", new object[] { feature.DefinitionId });
				return null;
			}
			if (userSolutionForDelayLoad.FeatureDefinitionContext == null)
			{
				ULS.SendTraceTag(2238421U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "Delay load solution for feature {0} has no featureDefinitionContext.", new object[] { feature.DefinitionId });
				return null;
			}
			SPUserCodeFeatureDefinitionContext featureDefinitionContext = userSolutionForDelayLoad.FeatureDefinitionContext;
			List<string> features = featureDefinitionContext.GetFeatures();
			if (features != null)
			{
				foreach (string text in features)
				{
					SPFeatureDefinition spfeatureDefinition2 = new SPFeatureDefinition(this, text, compatibilityLevel, feature.SolutionId, featureDefinitionContext);
					this.m_delayLoadList[spfeatureDefinition2.Id] = spfeatureDefinition2;
				}
			}
			if (this.m_delayLoadList.TryGetValue(feature.DefinitionId, out spfeatureDefinition))
			{
				return spfeatureDefinition;
			}
			ULS.SendTraceTag(2238422U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "The featureDefintion {0} was found for delay load solution {1}.", new object[] { feature.DefinitionId, userSolutionForDelayLoad.SolutionId });
			return null;
		}

		// Token: 0x06006995 RID: 27029 RVA: 0x0031FC3C File Offset: 0x0031DE3C
		internal void CheckIfAllowedToRemove(SPFeatureDefinition featdef)
		{
			SPUserCodeFeatureDefinitionContext spuserCodeFeatureDefinitionContext = null;
			if (null != featdef)
			{
				spuserCodeFeatureDefinitionContext = featdef.SPFeatureDefinitionContext as SPUserCodeFeatureDefinitionContext;
			}
			if (spuserCodeFeatureDefinitionContext != null && !spuserCodeFeatureDefinitionContext.AllowRemove)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "UserCodeFeatureDefinitionsCannotBeRemoved", new object[] { featdef.DisplayName }));
			}
		}

		// Token: 0x06006996 RID: 27030 RVA: 0x0031FC94 File Offset: 0x0031DE94
		private void EnsureBackingList()
		{
			if (this.m_backingList == null)
			{
				Dictionary<Guid, SPFeatureDefinition> dictionary = new Dictionary<Guid, SPFeatureDefinition>();
				IEnumerable solutions = this.GetSolutions();
				if (solutions != null)
				{
					int siteCompatibilityLevel = this.SiteCompatibilityLevel;
					foreach (object obj in solutions)
					{
						SPUserSolution spuserSolution = (SPUserSolution)obj;
						this.AddSolutionFeatureDefinitionsToList(dictionary, spuserSolution, siteCompatibilityLevel);
					}
				}
				this.m_backingList = dictionary;
			}
		}

		// Token: 0x06006997 RID: 27031 RVA: 0x0031FD18 File Offset: 0x0031DF18
		private void AddSolutionFeatureDefinitionsToList(Dictionary<Guid, SPFeatureDefinition> featdefs, SPUserSolution solution, int compatibilityLevel)
		{
			if (SPUserSolutionStatus.Installing == solution.Status || !solution.Flags.HasFlag(SPUserSolutionFlags.HasFeatureDefinitions))
			{
				return;
			}
			SPUserCodeFeatureDefinitionContext featureDefinitionContext = solution.FeatureDefinitionContext;
			List<string> features = featureDefinitionContext.GetFeatures();
			if (features != null)
			{
				foreach (string text in features)
				{
					SPFeatureDefinition spfeatureDefinition = null;
					if (this.m_delayLoadList != null)
					{
						foreach (SPFeatureDefinition spfeatureDefinition2 in this.m_delayLoadList.Values)
						{
							if (string.Compare(text, spfeatureDefinition2.ManifestPath, StringComparison.OrdinalIgnoreCase) == 0)
							{
								spfeatureDefinition = spfeatureDefinition2;
								break;
							}
						}
					}
					if (null == spfeatureDefinition)
					{
						spfeatureDefinition = new SPFeatureDefinition(this, text, compatibilityLevel, solution.SolutionId, featureDefinitionContext);
					}
					featdefs[spfeatureDefinition.Id] = spfeatureDefinition;
				}
			}
		}

		// Token: 0x06006998 RID: 27032 RVA: 0x0031FE24 File Offset: 0x0031E024
		SPPersistedObject ISPPersistedStoreProvider.GetParent(SPPersistedObject persistedObject)
		{
			return null;
		}

		// Token: 0x06006999 RID: 27033 RVA: 0x0031FE28 File Offset: 0x0031E028
		SPPersistedObject ISPPersistedStoreProvider.GetObject(Guid id)
		{
			this.EnsureBackingList();
			SPFeatureDefinition spfeatureDefinition;
			if (this.m_backingList != null && this.m_backingList.TryGetValue(id, out spfeatureDefinition))
			{
				return spfeatureDefinition;
			}
			return null;
		}

		// Token: 0x0600699A RID: 27034 RVA: 0x0031FE58 File Offset: 0x0031E058
		SPPersistedObject ISPPersistedStoreProvider.GetObject(string name, Guid parentId, Type type)
		{
			this.EnsureBackingList();
			if (this.m_backingList != null)
			{
				foreach (SPFeatureDefinition spfeatureDefinition in this.m_backingList.Values)
				{
					if (!string.IsNullOrEmpty(spfeatureDefinition.DisplayName) && string.Compare(spfeatureDefinition.DisplayName, name, StringComparison.OrdinalIgnoreCase) == 0)
					{
						return spfeatureDefinition;
					}
				}
			}
			return null;
		}

		// Token: 0x0600699B RID: 27035 RVA: 0x0031FEDC File Offset: 0x0031E0DC
		long ISPPersistedStoreProvider.PutObject(SPPersistedObject persistedObject, bool ensure)
		{
			SPFeatureDefinition spfeatureDefinition = persistedObject as SPFeatureDefinition;
			if (null == spfeatureDefinition)
			{
				throw SPUtility.GetStandardArgumentException("persistedObject");
			}
			this.EnsureBackingList();
			if (((ISPPersistedStoreProvider)this).GetObject(spfeatureDefinition.Id) != null)
			{
				throw new ArgumentException("persistedObject already exists", "persistedObject");
			}
			this.m_backingList[spfeatureDefinition.Id] = spfeatureDefinition;
			return 1L;
		}

		// Token: 0x0600699C RID: 27036 RVA: 0x0031FF42 File Offset: 0x0031E142
		object ISPPersistedStoreProvider.CloneObject(SPPersistedObject persistedObject)
		{
			return null;
		}

		// Token: 0x0600699D RID: 27037 RVA: 0x0031FF48 File Offset: 0x0031E148
		void ISPPersistedStoreProvider.DeleteObject(SPPersistedObject persistedObject)
		{
			SPFeatureDefinition spfeatureDefinition = persistedObject as SPFeatureDefinition;
			if (spfeatureDefinition != null)
			{
				this.CheckIfAllowedToRemove(spfeatureDefinition);
				this.EnsureBackingList();
				this.m_backingList.Remove(spfeatureDefinition.Id);
			}
		}

		// Token: 0x0600699E RID: 27038 RVA: 0x0031FF84 File Offset: 0x0031E184
		void ISPPersistedStoreProvider.InvalidateCache(SPPersistedObject persistedObject)
		{
			this.m_backingList = null;
		}

		// Token: 0x0600699F RID: 27039 RVA: 0x0031FF8D File Offset: 0x0031E18D
		void ISPPersistedStoreProvider.InvalidateCollectionCache(Guid objectId, Type objectType, SPPersistedObjectChangeEvent changeType)
		{
		}

		// Token: 0x060069A0 RID: 27040 RVA: 0x0031FF8F File Offset: 0x0031E18F
		ICollection<Guid> ISPPersistedStoreProvider.GetBackingList<U>(SPPersistedObjectCollection<U> feat)
		{
			if (feat is SPPersistedObjectCollection<SPFeatureDefinition>)
			{
				this.EnsureBackingList();
				return this.m_backingList.Keys;
			}
			return null;
		}

		// Token: 0x060069A1 RID: 27041 RVA: 0x0031FFAC File Offset: 0x0031E1AC
		bool ISPPersistedStoreProvider.DoesCurrentUserHaveWritePermission(SPPersistedObject persistedObject)
		{
			return true;
		}

		// Token: 0x17001DE1 RID: 7649
		// (get) Token: 0x060069A2 RID: 27042 RVA: 0x0031FFAF File Offset: 0x0031E1AF
		SPFarm ISPPersistedStoreProvider.Farm
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001DE2 RID: 7650
		// (get) Token: 0x060069A3 RID: 27043 RVA: 0x0031FFB2 File Offset: 0x0031E1B2
		SPConfigurationDatabase ISPPersistedStoreProvider.ConfigurationDatabase
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001DE3 RID: 7651
		// (get) Token: 0x060069A4 RID: 27044 RVA: 0x0031FFB5 File Offset: 0x0031E1B5
		string ISPPersistedStoreProvider.Name
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x04003E3E RID: 15934
		private Dictionary<Guid, SPFeatureDefinition> m_backingList;

		// Token: 0x04003E3F RID: 15935
		private Dictionary<Guid, SPFeatureDefinition> m_delayLoadList;

		// Token: 0x04003E40 RID: 15936
		private SPFeatureDefinitionCollection m_featDefs;
	}
}
