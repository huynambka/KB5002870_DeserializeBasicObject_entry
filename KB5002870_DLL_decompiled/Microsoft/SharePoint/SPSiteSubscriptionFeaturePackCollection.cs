using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSiteSubscriptionFeaturePackCollection : SPBaseCollection, IEnumerable<SPSiteSubscriptionFeaturePack>, IEnumerable
{
	private SPSubscriptionSettingsServiceApplicationProxy m_applicationProxy;

	private bool m_UseTenantStore;

	private bool m_UseTenantStoreForFeaturePacks;

	private List<SPSiteSubscriptionFeaturePack> m_featurePacks;

	private bool m_featurePacksInitialized;

	internal override bool IsDirty => !m_featurePacksInitialized;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			Initialize();
			return m_featurePacks.Count;
		}
	}

	public SPSiteSubscriptionFeaturePack this[Guid featurePackId]
	{
		get
		{
			Initialize();
			SPSiteSubscriptionFeaturePack result = null;
			foreach (SPSiteSubscriptionFeaturePack featurePack in m_featurePacks)
			{
				if (featurePackId == featurePack.Id)
				{
					result = featurePack;
					break;
				}
			}
			return result;
		}
	}

	internal SPSiteSubscriptionFeaturePackCollection(SPSubscriptionSettingsServiceApplicationProxy applicationProxy)
	{
		if (!SPSiteSubscriptionPropertyCollection.ShouldSkipProxy(Guid.Empty))
		{
			if (null == applicationProxy)
			{
				throw new ArgumentNullException("applicationProxy");
			}
		}
		else
		{
			ULS.SendTraceTag(36501187u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePackCollection - ShouldSkipProxy() is TRUE: Ignoring subs-settings proxy");
		}
		m_applicationProxy = applicationProxy;
		m_UseTenantStore = false;
		m_UseTenantStoreForFeaturePacks = false;
		try
		{
			ULS.SendTraceTag(4747264u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionFeaturePackCollection: Checking TenantStore flight to decide whether to store FeaturePacks in the Farm directly...");
			if (SPTenantStore.UseTenantStoreForTenantMetadata)
			{
				m_UseTenantStore = true;
				m_UseTenantStoreForFeaturePacks = SPTenantStore.UseTenantStoreForFeaturePacks;
				ULS.SendTraceTag(4747265u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionFeaturePackCollection: Flight is on for TenantStore. UseTenantStoreForFeaturePacks is '{0}'.", m_UseTenantStoreForFeaturePacks);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4747266u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSiteSubscriptionFeaturePackCollection: Error checking flight for TenantStore, not using Farm store for FeaturePacks. Exception '{0}'. Reverting to SiteSubscriptionService...", ex.ToString());
			m_UseTenantStore = false;
			m_UseTenantStoreForFeaturePacks = false;
		}
	}

	internal override object ItemAtIndex(int iIndex)
	{
		Initialize();
		if (iIndex < 0 || iIndex >= Count)
		{
			throw new ArgumentOutOfRangeException("iIndex");
		}
		return m_featurePacks[iIndex];
	}

	internal override void Undirty()
	{
		Initialize();
	}

	private void Initialize()
	{
		if (m_featurePacksInitialized)
		{
			return;
		}
		if (m_UseTenantStore && m_UseTenantStoreForFeaturePacks)
		{
			List<SPSiteSubscriptionFeaturePack> list = new List<SPSiteSubscriptionFeaturePack>();
			if (m_applicationProxy == null || SPSiteSubscriptionPropertyCollection.ShouldSkipProxy(Guid.Empty))
			{
				ULS.SendTraceTag(36501188u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePackCollection: Initialize: Using SPOFeaturePack since ShouldSkipProxy is ON.");
				list.Add(SPSiteSubscriptionFeaturePack.GetSpoFeaturePack(m_applicationProxy));
			}
			else
			{
				ULS.SendTraceTag(4747267u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePackCollection: Initialize: Entering.");
				if (m_applicationProxy.Farm.Properties.ContainsKey("AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"))
				{
					string xmlData = (string)m_applicationProxy.Farm.Properties["AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"];
					Dictionary<string, object> dictionary = SPSiteSubscriptionPropertyCollection.PropertiesFromXml(xmlData);
					ULS.SendTraceTag(4747268u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePackCollection: Initialize: all feature pack data found in this.ApplicationProxy.Farm: processing " + dictionary.Keys.Count + " feature packs...");
					if (dictionary != null)
					{
						ULS.SendTraceTag(4747269u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePackCollection: feature pack data found in this.ApplicationProxy.Farm: processing " + dictionary.Keys.Count + " feature packs...");
						foreach (string key in dictionary.Keys)
						{
							string text = (string)dictionary[key];
							ULS.SendTraceTag(4747270u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePackCollection: feature pack data for Id '{0}', value '{1}'.", key, text);
							SPSiteSubscriptionFeaturePack item = SPSiteSubscriptionFeaturePack.CreateExisting(m_applicationProxy, new Guid(key), SPTenantStore.DefaultVersion, text);
							list.Add(item);
						}
					}
				}
				else
				{
					ULS.SendTraceTag(25256591u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSiteSubscriptionFeaturePackCollection: no feature pack data in this.ApplicationProxy.Farm. Getting from Settings Service...");
					list = m_applicationProxy.GetAllFeaturePacks();
				}
			}
			m_featurePacks = list;
			if (list.Count <= 0)
			{
				ULS.SendTraceTag(4747271u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSiteSubscriptionFeaturePackCollection: no feature pack data in this.ApplicationProxy.Farm. Using empty list...");
			}
		}
		else
		{
			ULS.SendTraceTag(25256592u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSiteSubscriptionFeaturePackCollection: not using SPFarm for feature packs. Getting from Settings Service.");
			m_featurePacks = m_applicationProxy.GetAllFeaturePacks();
		}
		m_featurePacksInitialized = true;
	}

	public void CopyTo(SPSiteSubscriptionFeaturePack[] array, int index)
	{
		((ICollection)this).CopyTo((Array)array, index);
	}

	internal void SaveToFarm()
	{
		if (m_applicationProxy == null || SPSiteSubscriptionPropertyCollection.ShouldSkipProxy(Guid.Empty))
		{
			ULS.SendTraceTag(36501189u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePackCollection: SaveToFarm: NO need to persist the constant SPOFeaturePack since ShouldSkipProxy is ON.");
			return;
		}
		Dictionary<string, object> dictionary = null;
		if (m_applicationProxy.Farm.Properties.ContainsKey("AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"))
		{
			string xmlData = (string)m_applicationProxy.Farm.Properties["AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"];
			dictionary = SPSiteSubscriptionPropertyCollection.PropertiesFromXml(xmlData);
		}
		else
		{
			dictionary = new Dictionary<string, object>();
		}
		Initialize();
		if (m_featurePacks == null || m_featurePacks.Count <= 0)
		{
			ULS.SendTraceTag(4747272u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePackCollection: SaveToFarm: no feature pack data in this.ApplicationProxy.Farm. Copying empty data for flighting to work...");
		}
		else
		{
			foreach (SPSiteSubscriptionFeaturePack featurePack in m_featurePacks)
			{
				string key = featurePack.Id.ToString();
				string xml = featurePack.GetXml();
				if (dictionary.ContainsKey(key))
				{
					dictionary[key] = xml;
				}
				else
				{
					dictionary.Add(key, xml);
				}
			}
		}
		string text = SPSiteSubscriptionPropertyCollection.XmlFromProperties(dictionary);
		ULS.SendTraceTag(4747273u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePackCollection: CopyTo: Copying All Feature Pack Data '{0}' into the Farm property '{1}'", text, "AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127");
		try
		{
			if (!m_applicationProxy.Farm.Properties.ContainsKey("AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"))
			{
				m_applicationProxy.Farm.Properties.Add("AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127", text);
			}
			else
			{
				m_applicationProxy.Farm.Properties["AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"] = text;
			}
			m_applicationProxy.Farm.Update();
		}
		catch (SPUpdatedConcurrencyException ex)
		{
			ULS.SendTraceTag(4747274u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSiteSubscriptionFeaturePackCollection: CopyTo: concurrency exception while updating this.ApplicationProxy.Farm. Trying again... Exception: {0}", ex.ToString());
			if (!m_applicationProxy.Farm.Properties.ContainsKey("AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"))
			{
				m_applicationProxy.Farm.Properties.Add("AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127", text);
			}
			else
			{
				m_applicationProxy.Farm.Properties["AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"] = text;
			}
			m_applicationProxy.Farm.Update();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator<SPSiteSubscriptionFeaturePack> IEnumerable<SPSiteSubscriptionFeaturePack>.GetEnumerator()
	{
		return GetTypedEnumerator<SPSiteSubscriptionFeaturePack>();
	}
}
