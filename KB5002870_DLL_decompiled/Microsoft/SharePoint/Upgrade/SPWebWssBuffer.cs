using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[Upgradable]
internal sealed class SPWebWssBuffer : IUpgradable, ISPTreeGraft
{
	private bool m_Initialized;

	private int m_WebCountInUpgradeTree;

	private Dictionary<Guid, string> m_WebsNeedUpgrade = new Dictionary<Guid, string>();

	private Dictionary<Guid, bool> m_WebsProcessed = new Dictionary<Guid, bool>();

	private int BufferLimit { get; set; }

	private SPSiteWssSequence Parent { get; set; }

	private SPUpgradeSession Session { get; set; }

	private SPSite Site => Parent.Site;

	private SPLog Log => Parent.Log;

	private bool Initialized
	{
		get
		{
			if (m_Initialized)
			{
				return true;
			}
			foreach (ISPTreeGraft graft in Session.HierarchyManager.Grafts)
			{
				if (graft is SPWebWssBuffer sPWebWssBuffer && sPWebWssBuffer.Equals(this))
				{
					return true;
				}
			}
			return false;
		}
	}

	bool IUpgradable.NeedsUpgrade { get; set; }

	SPUpgradeContext IUpgradable.UpgradeContext => Site.UpgradeContext;

	bool IUpgradable.CanUpgrade => m_WebsNeedUpgrade.Count > 0;

	bool ISPTreeGraft.CanGraft => m_WebsNeedUpgrade.Count > 0;

	int ISPTreeGraft.Count => m_WebsNeedUpgrade.Count + m_WebsProcessed.Count;

	public SPWebWssBuffer(SPSiteWssSequence siteSequence, SPUpgradeSession session)
	{
		Parent = siteSequence;
		Session = session;
		BufferLimit = SPWebService.ContentService.WebUpgradeBatchSize;
	}

	void IUpgradable.Upgrade()
	{
	}

	void IUpgradable.Upgrade(bool includeChildren)
	{
	}

	void IUpgradable.Invalidate()
	{
	}

	void ISPTreeGraft.Graft()
	{
		List<Guid> list = new List<Guid>();
		m_WebCountInUpgradeTree = 0;
		int num = 0;
		foreach (Guid key in m_WebsNeedUpgrade.Keys)
		{
			if (AddWebToUpgrade(key, m_WebsNeedUpgrade[key]))
			{
				list.Add(key);
				num++;
			}
			if (num >= BufferLimit)
			{
				break;
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		foreach (Guid item in list)
		{
			m_WebsNeedUpgrade.Remove(item);
		}
	}

	public void AddNextLevelObjects()
	{
		Initialize();
	}

	private void Initialize()
	{
		if (Initialized)
		{
			return;
		}
		GetWebNeedsUpgrade(Session, Site, out var dictWebsNeedUpgrade, out var dictWebsNeedFeatureUpgrade, out var dictWebsNeedTemplateUpgrade);
		if (dictWebsNeedUpgrade.Count == 0 && dictWebsNeedFeatureUpgrade.Count == 0 && dictWebsNeedTemplateUpgrade.Count == 0)
		{
			Log.DebugTag(8935044u, string.Format(CultureInfo.InvariantCulture, "All SPWeb(s) in [{0}] have up-to-date Schema versions. No need to add them to the upgrade tree.", new object[1] { Site }));
			return;
		}
		Log.DebugTag(8935045u, string.Format(CultureInfo.InvariantCulture, "[{0}] needs to process {1} web(s) in regular upgrade, {2} site(s) in feature upgrade, and {3} web(s) in template upgrade.", Site, dictWebsNeedUpgrade.Count, dictWebsNeedFeatureUpgrade.Count, dictWebsNeedTemplateUpgrade.Count));
		Guid iD = Site.RootWeb.ID;
		if (dictWebsNeedUpgrade.ContainsKey(iD) || dictWebsNeedFeatureUpgrade.ContainsKey(iD) || dictWebsNeedTemplateUpgrade.ContainsKey(iD))
		{
			AddWebToUpgrade(iD, "Root");
		}
		foreach (KeyValuePair<Guid, bool> item in dictWebsNeedUpgrade)
		{
			AddWebToUpgrade(item.Key, "action sequence");
		}
		foreach (KeyValuePair<Guid, bool> item2 in dictWebsNeedFeatureUpgrade)
		{
			AddWebToUpgrade(item2.Key, "feature");
		}
		foreach (KeyValuePair<Guid, bool> item3 in dictWebsNeedTemplateUpgrade)
		{
			AddWebToUpgrade(item3.Key, "template");
		}
		if (m_WebsNeedUpgrade.Count > 0)
		{
			Session.HierarchyManager.AddNextLevelObject(Site, this);
		}
		int num = m_WebsNeedUpgrade.Count + m_WebsProcessed.Count;
		Log.DebugTag(8935056u, string.Format(CultureInfo.InvariantCulture, "{0} out of total {1} webs from the site [{2}] are added to the upgrade tree.", new object[3]
		{
			num,
			Site.AllWebs.WebsInfo.Count,
			Site
		}));
		m_Initialized = true;
	}

	private bool AddWebToUpgrade(Guid webId, string upgradeType)
	{
		if (m_WebsProcessed.ContainsKey(webId))
		{
			Log.DebugTag(8978830u, string.Format(CultureInfo.InvariantCulture, "Not adding web with ID {0} for site {1} to upgrade hierarchy for because it was already added for another sequence.", new object[2] { webId, Site }));
			return false;
		}
		if (m_WebCountInUpgradeTree >= BufferLimit)
		{
			if (!m_WebsNeedUpgrade.ContainsKey(webId))
			{
				m_WebsNeedUpgrade.Add(webId, upgradeType);
			}
			return false;
		}
		SPWeb sPWeb = null;
		bool flag = Site.RootWeb.ID == webId;
		try
		{
			sPWeb = Site.OpenWeb(webId);
			Log.DebugTag(flag ? 8978831u : 2454485u, string.Format(CultureInfo.InvariantCulture, "Adding {0} web with Id {1} for site {2} to upgrade hierarchy{3}.", flag ? "root" : "sub", webId, Site, flag ? string.Empty : (" for " + upgradeType + " upgrade")));
			CheckWebProvisioned(sPWeb);
		}
		catch (Exception ex)
		{
			if (flag)
			{
				Log.DebugTag(8935047u, string.Format(CultureInfo.InvariantCulture, "Root web with Id = {0} needs upgrade, but is not added. {1}", new object[2] { webId, ex.Message }));
			}
			else
			{
				Log.DebugTag(8978832u, string.Format(CultureInfo.InvariantCulture, "Web with Id = {0} is contained in {1} list, but is not added. {2}", new object[3] { webId, upgradeType, ex.Message }));
			}
		}
		if (sPWeb != null)
		{
			m_WebCountInUpgradeTree++;
			Session.HierarchyManager.AddNextLevelObject(Site, sPWeb);
		}
		m_WebsProcessed.Add(webId, value: false);
		return true;
	}

	private static void GetWebNeedsUpgrade(SPUpgradeSession session, SPSite site, out Dictionary<Guid, bool> dictWebsNeedUpgrade, out Dictionary<Guid, bool> dictWebsNeedFeatureUpgrade, out Dictionary<Guid, bool> dictWebsNeedTemplateUpgrade)
	{
		Guid iD = site.ID;
		dictWebsNeedUpgrade = new Dictionary<Guid, bool>();
		dictWebsNeedFeatureUpgrade = new Dictionary<Guid, bool>();
		dictWebsNeedTemplateUpgrade = new Dictionary<Guid, bool>();
		try
		{
			using SqlCommand command = SPSqlCommandFactory.Make(session.ConstructSiteNeedsUpgradeQuery(iD));
			using SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(command, CommandBehavior.CloseConnection);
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
			if (!sqlDataReader.NextResult())
			{
				return;
			}
			while (sqlDataReader.Read())
			{
				Guid guid = sqlDataReader.GetGuid(0);
				if (!(guid == Guid.Empty))
				{
					dictWebsNeedTemplateUpgrade[guid] = true;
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

	private void CheckWebProvisioned(SPWeb web)
	{
		try
		{
			if (!web.Provisioned)
			{
				if (web.WebTemplateId == 1 && web.Configuration == -1)
				{
					Log.InfoTag(8935057u, "SPWeb [{0}] [{1}] is blank and does not have a web template applied to it.", web.Url, web.Title);
				}
				else
				{
					Log.WarningTag(8935058u, "SPWeb [{0}] [{1}] is in a partially provisioned state.", web.Url, web.Title);
				}
			}
			else
			{
				Log.DebugTag(8935059u, "SPWeb [{0}] [{1}] appears to have completed primary site provisioning.", web.Url, web.Title);
			}
		}
		catch (Exception exception)
		{
			Log.WarningTag(8935060u, "Encountered exception while checking provisioning state of web: {0}", exception);
		}
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "SPWebBuffer Processed={0} Count={1}", new object[2] { m_WebsProcessed.Count, m_WebsNeedUpgrade.Count });
	}

	public override int GetHashCode()
	{
		return Site.Url.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (!(obj is SPWebWssBuffer sPWebWssBuffer))
		{
			return false;
		}
		return sPWebWssBuffer.Site.Url.Equals(Site.Url, StringComparison.OrdinalIgnoreCase);
	}
}
