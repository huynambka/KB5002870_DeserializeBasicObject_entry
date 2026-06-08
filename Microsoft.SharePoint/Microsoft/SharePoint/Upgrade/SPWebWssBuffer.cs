using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003368 RID: 13160
	[Upgradable]
	internal sealed class SPWebWssBuffer : IUpgradable, ISPTreeGraft
	{
		// Token: 0x17009F8D RID: 40845
		// (get) Token: 0x0601EDB9 RID: 126393 RVA: 0x00AA112D File Offset: 0x00A9F32D
		// (set) Token: 0x0601EDBA RID: 126394 RVA: 0x00AA1135 File Offset: 0x00A9F335
		private int BufferLimit { get; set; }

		// Token: 0x17009F8E RID: 40846
		// (get) Token: 0x0601EDBB RID: 126395 RVA: 0x00AA113E File Offset: 0x00A9F33E
		// (set) Token: 0x0601EDBC RID: 126396 RVA: 0x00AA1146 File Offset: 0x00A9F346
		private SPSiteWssSequence Parent { get; set; }

		// Token: 0x17009F8F RID: 40847
		// (get) Token: 0x0601EDBD RID: 126397 RVA: 0x00AA114F File Offset: 0x00A9F34F
		// (set) Token: 0x0601EDBE RID: 126398 RVA: 0x00AA1157 File Offset: 0x00A9F357
		private SPUpgradeSession Session { get; set; }

		// Token: 0x17009F90 RID: 40848
		// (get) Token: 0x0601EDBF RID: 126399 RVA: 0x00AA1160 File Offset: 0x00A9F360
		private SPSite Site
		{
			get
			{
				return this.Parent.Site;
			}
		}

		// Token: 0x17009F91 RID: 40849
		// (get) Token: 0x0601EDC0 RID: 126400 RVA: 0x00AA116D File Offset: 0x00A9F36D
		private SPLog Log
		{
			get
			{
				return this.Parent.Log;
			}
		}

		// Token: 0x17009F92 RID: 40850
		// (get) Token: 0x0601EDC1 RID: 126401 RVA: 0x00AA117C File Offset: 0x00A9F37C
		private bool Initialized
		{
			get
			{
				if (this.m_Initialized)
				{
					return true;
				}
				foreach (ISPTreeGraft isptreeGraft in this.Session.HierarchyManager.Grafts)
				{
					SPWebWssBuffer spwebWssBuffer = isptreeGraft as SPWebWssBuffer;
					if (spwebWssBuffer != null && spwebWssBuffer.Equals(this))
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x0601EDC2 RID: 126402 RVA: 0x00AA11F0 File Offset: 0x00A9F3F0
		public SPWebWssBuffer(SPSiteWssSequence siteSequence, SPUpgradeSession session)
		{
			this.Parent = siteSequence;
			this.Session = session;
			this.BufferLimit = SPWebService.ContentService.WebUpgradeBatchSize;
		}

		// Token: 0x17009F93 RID: 40851
		// (get) Token: 0x0601EDC3 RID: 126403 RVA: 0x00AA122C File Offset: 0x00A9F42C
		// (set) Token: 0x0601EDC4 RID: 126404 RVA: 0x00AA1234 File Offset: 0x00A9F434
		bool IUpgradable.NeedsUpgrade { get; set; }

		// Token: 0x17009F94 RID: 40852
		// (get) Token: 0x0601EDC5 RID: 126405 RVA: 0x00AA123D File Offset: 0x00A9F43D
		SPUpgradeContext IUpgradable.UpgradeContext
		{
			get
			{
				return this.Site.UpgradeContext;
			}
		}

		// Token: 0x17009F95 RID: 40853
		// (get) Token: 0x0601EDC6 RID: 126406 RVA: 0x00AA124A File Offset: 0x00A9F44A
		bool IUpgradable.CanUpgrade
		{
			get
			{
				return this.m_WebsNeedUpgrade.Count > 0;
			}
		}

		// Token: 0x0601EDC7 RID: 126407 RVA: 0x00AA125A File Offset: 0x00A9F45A
		void IUpgradable.Upgrade()
		{
		}

		// Token: 0x0601EDC8 RID: 126408 RVA: 0x00AA125C File Offset: 0x00A9F45C
		void IUpgradable.Upgrade(bool includeChildren)
		{
		}

		// Token: 0x0601EDC9 RID: 126409 RVA: 0x00AA125E File Offset: 0x00A9F45E
		void IUpgradable.Invalidate()
		{
		}

		// Token: 0x17009F96 RID: 40854
		// (get) Token: 0x0601EDCA RID: 126410 RVA: 0x00AA1260 File Offset: 0x00A9F460
		bool ISPTreeGraft.CanGraft
		{
			get
			{
				return this.m_WebsNeedUpgrade.Count > 0;
			}
		}

		// Token: 0x17009F97 RID: 40855
		// (get) Token: 0x0601EDCB RID: 126411 RVA: 0x00AA1270 File Offset: 0x00A9F470
		int ISPTreeGraft.Count
		{
			get
			{
				return this.m_WebsNeedUpgrade.Count + this.m_WebsProcessed.Count;
			}
		}

		// Token: 0x0601EDCC RID: 126412 RVA: 0x00AA128C File Offset: 0x00A9F48C
		void ISPTreeGraft.Graft()
		{
			List<Guid> list = new List<Guid>();
			this.m_WebCountInUpgradeTree = 0;
			int num = 0;
			foreach (Guid guid in this.m_WebsNeedUpgrade.Keys)
			{
				if (this.AddWebToUpgrade(guid, this.m_WebsNeedUpgrade[guid]))
				{
					list.Add(guid);
					num++;
				}
				if (num >= this.BufferLimit)
				{
					break;
				}
			}
			if (list.Count > 0)
			{
				foreach (Guid guid2 in list)
				{
					this.m_WebsNeedUpgrade.Remove(guid2);
				}
			}
		}

		// Token: 0x0601EDCD RID: 126413 RVA: 0x00AA1364 File Offset: 0x00A9F564
		public void AddNextLevelObjects()
		{
			this.Initialize();
		}

		// Token: 0x0601EDCE RID: 126414 RVA: 0x00AA136C File Offset: 0x00A9F56C
		private void Initialize()
		{
			if (this.Initialized)
			{
				return;
			}
			Dictionary<Guid, bool> dictionary;
			Dictionary<Guid, bool> dictionary2;
			Dictionary<Guid, bool> dictionary3;
			SPWebWssBuffer.GetWebNeedsUpgrade(this.Session, this.Site, out dictionary, out dictionary2, out dictionary3);
			if (dictionary.Count == 0 && dictionary2.Count == 0 && dictionary3.Count == 0)
			{
				this.Log.DebugTag(8935044U, string.Format(CultureInfo.InvariantCulture, "All SPWeb(s) in [{0}] have up-to-date Schema versions. No need to add them to the upgrade tree.", new object[] { this.Site }));
				return;
			}
			this.Log.DebugTag(8935045U, string.Format(CultureInfo.InvariantCulture, "[{0}] needs to process {1} web(s) in regular upgrade, {2} site(s) in feature upgrade, and {3} web(s) in template upgrade.", new object[] { this.Site, dictionary.Count, dictionary2.Count, dictionary3.Count }));
			Guid id = this.Site.RootWeb.ID;
			if (dictionary.ContainsKey(id) || dictionary2.ContainsKey(id) || dictionary3.ContainsKey(id))
			{
				this.AddWebToUpgrade(id, "Root");
			}
			foreach (KeyValuePair<Guid, bool> keyValuePair in dictionary)
			{
				this.AddWebToUpgrade(keyValuePair.Key, "action sequence");
			}
			foreach (KeyValuePair<Guid, bool> keyValuePair2 in dictionary2)
			{
				this.AddWebToUpgrade(keyValuePair2.Key, "feature");
			}
			foreach (KeyValuePair<Guid, bool> keyValuePair3 in dictionary3)
			{
				this.AddWebToUpgrade(keyValuePair3.Key, "template");
			}
			if (this.m_WebsNeedUpgrade.Count > 0)
			{
				this.Session.HierarchyManager.AddNextLevelObject(this.Site, this);
			}
			int num = this.m_WebsNeedUpgrade.Count + this.m_WebsProcessed.Count;
			this.Log.DebugTag(8935056U, string.Format(CultureInfo.InvariantCulture, "{0} out of total {1} webs from the site [{2}] are added to the upgrade tree.", new object[]
			{
				num,
				this.Site.AllWebs.WebsInfo.Count,
				this.Site
			}));
			this.m_Initialized = true;
		}

		// Token: 0x0601EDCF RID: 126415 RVA: 0x00AA1604 File Offset: 0x00A9F804
		private bool AddWebToUpgrade(Guid webId, string upgradeType)
		{
			if (this.m_WebsProcessed.ContainsKey(webId))
			{
				this.Log.DebugTag(8978830U, string.Format(CultureInfo.InvariantCulture, "Not adding web with ID {0} for site {1} to upgrade hierarchy for because it was already added for another sequence.", new object[] { webId, this.Site }));
				return false;
			}
			if (this.m_WebCountInUpgradeTree >= this.BufferLimit)
			{
				if (!this.m_WebsNeedUpgrade.ContainsKey(webId))
				{
					this.m_WebsNeedUpgrade.Add(webId, upgradeType);
				}
				return false;
			}
			SPWeb spweb = null;
			bool flag = this.Site.RootWeb.ID == webId;
			try
			{
				spweb = this.Site.OpenWeb(webId);
				this.Log.DebugTag(flag ? 8978831U : 2454485U, string.Format(CultureInfo.InvariantCulture, "Adding {0} web with Id {1} for site {2} to upgrade hierarchy{3}.", new object[]
				{
					flag ? "root" : "sub",
					webId,
					this.Site,
					flag ? string.Empty : (" for " + upgradeType + " upgrade")
				}));
				this.CheckWebProvisioned(spweb);
			}
			catch (Exception ex)
			{
				if (flag)
				{
					this.Log.DebugTag(8935047U, string.Format(CultureInfo.InvariantCulture, "Root web with Id = {0} needs upgrade, but is not added. {1}", new object[] { webId, ex.Message }));
				}
				else
				{
					this.Log.DebugTag(8978832U, string.Format(CultureInfo.InvariantCulture, "Web with Id = {0} is contained in {1} list, but is not added. {2}", new object[] { webId, upgradeType, ex.Message }));
				}
			}
			if (spweb != null)
			{
				this.m_WebCountInUpgradeTree++;
				this.Session.HierarchyManager.AddNextLevelObject(this.Site, spweb);
			}
			this.m_WebsProcessed.Add(webId, false);
			return true;
		}

		// Token: 0x0601EDD0 RID: 126416 RVA: 0x00AA17FC File Offset: 0x00A9F9FC
		private static void GetWebNeedsUpgrade(SPUpgradeSession session, SPSite site, out Dictionary<Guid, bool> dictWebsNeedUpgrade, out Dictionary<Guid, bool> dictWebsNeedFeatureUpgrade, out Dictionary<Guid, bool> dictWebsNeedTemplateUpgrade)
		{
			Guid id = site.ID;
			dictWebsNeedUpgrade = new Dictionary<Guid, bool>();
			dictWebsNeedFeatureUpgrade = new Dictionary<Guid, bool>();
			dictWebsNeedTemplateUpgrade = new Dictionary<Guid, bool>();
			try
			{
				using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(session.ConstructSiteNeedsUpgradeQuery(id)))
				{
					using (SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
					{
						while (sqlDataReader.Read())
						{
							Guid guid = sqlDataReader.GetGuid(0);
							if (!(guid == Guid.Empty))
							{
								dictWebsNeedUpgrade[guid] = true;
							}
						}
						if (sqlDataReader.NextResult())
						{
							while (sqlDataReader.Read())
							{
								Guid guid = sqlDataReader.GetGuid(0);
								if (!(guid == Guid.Empty))
								{
									dictWebsNeedUpgrade[guid] = true;
								}
							}
						}
						if (sqlDataReader.NextResult())
						{
							while (sqlDataReader.Read())
							{
								Guid guid = sqlDataReader.GetGuid(0);
								if (!(guid == Guid.Empty))
								{
									dictWebsNeedFeatureUpgrade[guid] = true;
								}
							}
						}
						if (sqlDataReader.NextResult())
						{
							while (sqlDataReader.Read())
							{
								Guid guid = sqlDataReader.GetGuid(0);
								if (!(guid == Guid.Empty))
								{
									dictWebsNeedTemplateUpgrade[guid] = true;
								}
							}
						}
					}
				}
			}
			catch (SqlException)
			{
				if (!session.HierarchyManager.ForceGrowBranches)
				{
					throw;
				}
			}
		}

		// Token: 0x0601EDD1 RID: 126417 RVA: 0x00AA1950 File Offset: 0x00A9FB50
		private void CheckWebProvisioned(SPWeb web)
		{
			try
			{
				if (!web.Provisioned)
				{
					if (web.WebTemplateId == 1 && web.Configuration == -1)
					{
						this.Log.InfoTag(8935057U, "SPWeb [{0}] [{1}] is blank and does not have a web template applied to it.", new object[] { web.Url, web.Title });
					}
					else
					{
						this.Log.WarningTag(8935058U, "SPWeb [{0}] [{1}] is in a partially provisioned state.", new object[] { web.Url, web.Title });
					}
				}
				else
				{
					this.Log.DebugTag(8935059U, "SPWeb [{0}] [{1}] appears to have completed primary site provisioning.", new object[] { web.Url, web.Title });
				}
			}
			catch (Exception ex)
			{
				this.Log.WarningTag(8935060U, "Encountered exception while checking provisioning state of web: {0}", ex);
			}
		}

		// Token: 0x0601EDD2 RID: 126418 RVA: 0x00AA1A34 File Offset: 0x00A9FC34
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "SPWebBuffer Processed={0} Count={1}", new object[]
			{
				this.m_WebsProcessed.Count,
				this.m_WebsNeedUpgrade.Count
			});
		}

		// Token: 0x0601EDD3 RID: 126419 RVA: 0x00AA1A7E File Offset: 0x00A9FC7E
		public override int GetHashCode()
		{
			return this.Site.Url.GetHashCode();
		}

		// Token: 0x0601EDD4 RID: 126420 RVA: 0x00AA1A90 File Offset: 0x00A9FC90
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			SPWebWssBuffer spwebWssBuffer = obj as SPWebWssBuffer;
			return spwebWssBuffer != null && spwebWssBuffer.Site.Url.Equals(this.Site.Url, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x040195F9 RID: 103929
		private bool m_Initialized;

		// Token: 0x040195FA RID: 103930
		private int m_WebCountInUpgradeTree;

		// Token: 0x040195FB RID: 103931
		private Dictionary<Guid, string> m_WebsNeedUpgrade = new Dictionary<Guid, string>();

		// Token: 0x040195FC RID: 103932
		private Dictionary<Guid, bool> m_WebsProcessed = new Dictionary<Guid, bool>();
	}
}
