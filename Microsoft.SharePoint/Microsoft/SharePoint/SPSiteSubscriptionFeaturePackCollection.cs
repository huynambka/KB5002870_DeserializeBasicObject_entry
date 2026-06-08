using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001F0B RID: 7947
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSiteSubscriptionFeaturePackCollection : SPBaseCollection, IEnumerable<SPSiteSubscriptionFeaturePack>, IEnumerable
	{
		// Token: 0x06013B24 RID: 80676 RVA: 0x007A2618 File Offset: 0x007A0818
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
				ULS.SendTraceTag(36501187U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePackCollection - ShouldSkipProxy() is TRUE: Ignoring subs-settings proxy");
			}
			this.m_applicationProxy = applicationProxy;
			this.m_UseTenantStore = false;
			this.m_UseTenantStoreForFeaturePacks = false;
			try
			{
				ULS.SendTraceTag(4747264U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionFeaturePackCollection: Checking TenantStore flight to decide whether to store FeaturePacks in the Farm directly...");
				if (SPTenantStore.UseTenantStoreForTenantMetadata)
				{
					this.m_UseTenantStore = true;
					this.m_UseTenantStoreForFeaturePacks = SPTenantStore.UseTenantStoreForFeaturePacks;
					ULS.SendTraceTag(4747265U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionFeaturePackCollection: Flight is on for TenantStore. UseTenantStoreForFeaturePacks is '{0}'.", new object[] { this.m_UseTenantStoreForFeaturePacks });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4747266U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSiteSubscriptionFeaturePackCollection: Error checking flight for TenantStore, not using Farm store for FeaturePacks. Exception '{0}'. Reverting to SiteSubscriptionService...", new object[] { ex.ToString() });
				this.m_UseTenantStore = false;
				this.m_UseTenantStoreForFeaturePacks = false;
			}
		}

		// Token: 0x17005F33 RID: 24371
		// (get) Token: 0x06013B25 RID: 80677 RVA: 0x007A271C File Offset: 0x007A091C
		internal override bool IsDirty
		{
			get
			{
				return !this.m_featurePacksInitialized;
			}
		}

		// Token: 0x17005F34 RID: 24372
		// (get) Token: 0x06013B26 RID: 80678 RVA: 0x007A2727 File Offset: 0x007A0927
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.Initialize();
				return this.m_featurePacks.Count;
			}
		}

		// Token: 0x06013B27 RID: 80679 RVA: 0x007A273A File Offset: 0x007A093A
		internal override object ItemAtIndex(int iIndex)
		{
			this.Initialize();
			if (iIndex < 0 || iIndex >= this.Count)
			{
				throw new ArgumentOutOfRangeException("iIndex");
			}
			return this.m_featurePacks[iIndex];
		}

		// Token: 0x06013B28 RID: 80680 RVA: 0x007A2766 File Offset: 0x007A0966
		internal override void Undirty()
		{
			this.Initialize();
		}

		// Token: 0x17005F35 RID: 24373
		public SPSiteSubscriptionFeaturePack this[Guid featurePackId]
		{
			get
			{
				this.Initialize();
				SPSiteSubscriptionFeaturePack spsiteSubscriptionFeaturePack = null;
				foreach (SPSiteSubscriptionFeaturePack spsiteSubscriptionFeaturePack2 in this.m_featurePacks)
				{
					if (featurePackId == spsiteSubscriptionFeaturePack2.Id)
					{
						spsiteSubscriptionFeaturePack = spsiteSubscriptionFeaturePack2;
						break;
					}
				}
				return spsiteSubscriptionFeaturePack;
			}
		}

		// Token: 0x06013B2A RID: 80682 RVA: 0x007A27D8 File Offset: 0x007A09D8
		private void Initialize()
		{
			if (!this.m_featurePacksInitialized)
			{
				if (this.m_UseTenantStore && this.m_UseTenantStoreForFeaturePacks)
				{
					List<SPSiteSubscriptionFeaturePack> list = new List<SPSiteSubscriptionFeaturePack>();
					if (this.m_applicationProxy == null || SPSiteSubscriptionPropertyCollection.ShouldSkipProxy(Guid.Empty))
					{
						ULS.SendTraceTag(36501188U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePackCollection: Initialize: Using SPOFeaturePack since ShouldSkipProxy is ON.");
						list.Add(SPSiteSubscriptionFeaturePack.GetSpoFeaturePack(this.m_applicationProxy));
					}
					else
					{
						ULS.SendTraceTag(4747267U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePackCollection: Initialize: Entering.");
						if (this.m_applicationProxy.Farm.Properties.ContainsKey("AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"))
						{
							string text = (string)this.m_applicationProxy.Farm.Properties["AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"];
							Dictionary<string, object> dictionary = SPSiteSubscriptionPropertyCollection.PropertiesFromXml(text);
							ULS.SendTraceTag(4747268U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePackCollection: Initialize: all feature pack data found in this.ApplicationProxy.Farm: processing " + dictionary.Keys.Count + " feature packs...");
							if (dictionary == null)
							{
								goto IL_01DC;
							}
							ULS.SendTraceTag(4747269U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePackCollection: feature pack data found in this.ApplicationProxy.Farm: processing " + dictionary.Keys.Count + " feature packs...");
							using (Dictionary<string, object>.KeyCollection.Enumerator enumerator = dictionary.Keys.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									string text2 = enumerator.Current;
									string text3 = (string)dictionary[text2];
									ULS.SendTraceTag(4747270U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePackCollection: feature pack data for Id '{0}', value '{1}'.", new object[] { text2, text3 });
									SPSiteSubscriptionFeaturePack spsiteSubscriptionFeaturePack = SPSiteSubscriptionFeaturePack.CreateExisting(this.m_applicationProxy, new Guid(text2), SPTenantStore.DefaultVersion, text3);
									list.Add(spsiteSubscriptionFeaturePack);
								}
								goto IL_01DC;
							}
						}
						ULS.SendTraceTag(25256591U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSiteSubscriptionFeaturePackCollection: no feature pack data in this.ApplicationProxy.Farm. Getting from Settings Service...");
						list = this.m_applicationProxy.GetAllFeaturePacks();
					}
					IL_01DC:
					this.m_featurePacks = list;
					if (list.Count <= 0)
					{
						ULS.SendTraceTag(4747271U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSiteSubscriptionFeaturePackCollection: no feature pack data in this.ApplicationProxy.Farm. Using empty list...");
					}
				}
				else
				{
					ULS.SendTraceTag(25256592U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSiteSubscriptionFeaturePackCollection: not using SPFarm for feature packs. Getting from Settings Service.");
					this.m_featurePacks = this.m_applicationProxy.GetAllFeaturePacks();
				}
				this.m_featurePacksInitialized = true;
			}
		}

		// Token: 0x06013B2B RID: 80683 RVA: 0x007A2A28 File Offset: 0x007A0C28
		public void CopyTo(SPSiteSubscriptionFeaturePack[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x06013B2C RID: 80684 RVA: 0x007A2A34 File Offset: 0x007A0C34
		internal void SaveToFarm()
		{
			if (this.m_applicationProxy == null || SPSiteSubscriptionPropertyCollection.ShouldSkipProxy(Guid.Empty))
			{
				ULS.SendTraceTag(36501189U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePackCollection: SaveToFarm: NO need to persist the constant SPOFeaturePack since ShouldSkipProxy is ON.");
				return;
			}
			Dictionary<string, object> dictionary = null;
			if (this.m_applicationProxy.Farm.Properties.ContainsKey("AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"))
			{
				string text = (string)this.m_applicationProxy.Farm.Properties["AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"];
				dictionary = SPSiteSubscriptionPropertyCollection.PropertiesFromXml(text);
			}
			else
			{
				dictionary = new Dictionary<string, object>();
			}
			this.Initialize();
			if (this.m_featurePacks == null || this.m_featurePacks.Count <= 0)
			{
				ULS.SendTraceTag(4747272U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePackCollection: SaveToFarm: no feature pack data in this.ApplicationProxy.Farm. Copying empty data for flighting to work...");
			}
			else
			{
				foreach (SPSiteSubscriptionFeaturePack spsiteSubscriptionFeaturePack in this.m_featurePacks)
				{
					string text2 = spsiteSubscriptionFeaturePack.Id.ToString();
					string xml = spsiteSubscriptionFeaturePack.GetXml();
					if (dictionary.ContainsKey(text2))
					{
						dictionary[text2] = xml;
					}
					else
					{
						dictionary.Add(text2, xml);
					}
				}
			}
			string text3 = SPSiteSubscriptionPropertyCollection.XmlFromProperties(dictionary);
			ULS.SendTraceTag(4747273U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePackCollection: CopyTo: Copying All Feature Pack Data '{0}' into the Farm property '{1}'", new object[] { text3, "AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127" });
			try
			{
				if (!this.m_applicationProxy.Farm.Properties.ContainsKey("AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"))
				{
					this.m_applicationProxy.Farm.Properties.Add("AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127", text3);
				}
				else
				{
					this.m_applicationProxy.Farm.Properties["AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"] = text3;
				}
				this.m_applicationProxy.Farm.Update();
			}
			catch (SPUpdatedConcurrencyException ex)
			{
				ULS.SendTraceTag(4747274U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSiteSubscriptionFeaturePackCollection: CopyTo: concurrency exception while updating this.ApplicationProxy.Farm. Trying again... Exception: {0}", new object[] { ex.ToString() });
				if (!this.m_applicationProxy.Farm.Properties.ContainsKey("AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"))
				{
					this.m_applicationProxy.Farm.Properties.Add("AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127", text3);
				}
				else
				{
					this.m_applicationProxy.Farm.Properties["AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"] = text3;
				}
				this.m_applicationProxy.Farm.Update();
			}
		}

		// Token: 0x06013B2D RID: 80685 RVA: 0x007A2CB4 File Offset: 0x007A0EB4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator<SPSiteSubscriptionFeaturePack> IEnumerable<SPSiteSubscriptionFeaturePack>.GetEnumerator()
		{
			return base.GetTypedEnumerator<SPSiteSubscriptionFeaturePack>();
		}

		// Token: 0x0400CDDA RID: 52698
		private SPSubscriptionSettingsServiceApplicationProxy m_applicationProxy;

		// Token: 0x0400CDDB RID: 52699
		private bool m_UseTenantStore;

		// Token: 0x0400CDDC RID: 52700
		private bool m_UseTenantStoreForFeaturePacks;

		// Token: 0x0400CDDD RID: 52701
		private List<SPSiteSubscriptionFeaturePack> m_featurePacks;

		// Token: 0x0400CDDE RID: 52702
		private bool m_featurePacksInitialized;
	}
}
