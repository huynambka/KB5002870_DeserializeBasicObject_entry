using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.IO;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal class SPSidMapping
{
	private readonly Dictionary<Guid, Guid> m_subscriptionToFunSite = new Dictionary<Guid, Guid>();

	public int WriteSidMapping(SecurityIdentifier source, Guid target, Guid subscriptionId)
	{
		Collection<SidMapData> collection = new Collection<SidMapData>();
		SidMapData item = new SidMapData(source, target, subscriptionId);
		collection.Add(item);
		return WriteSidMappings(collection);
	}

	public int WriteSidMappings(ICollection<SidMapData> mappingData)
	{
		if (mappingData == null)
		{
			ULS.SendTraceTag(20754513u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unexpected null in parameter mappingData.");
			throw new ArgumentNullException("mappingData");
		}
		int num = 0;
		ULS.SendTraceTag(20754514u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Checking funSite of {0} mappings.", mappingData.Count);
		Dictionary<Guid, Collection<SidMapData>> dictionary = new Dictionary<Guid, Collection<SidMapData>>();
		foreach (SidMapData mappingDatum in mappingData)
		{
			if (!dictionary.ContainsKey(mappingDatum.subscriptionId))
			{
				dictionary.Add(mappingDatum.subscriptionId, new Collection<SidMapData>());
			}
			dictionary[mappingDatum.subscriptionId].Add(mappingDatum);
		}
		ULS.SendTraceTag(20754515u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Checking state of {0} sites before attempting write.", dictionary.Keys.Count);
		foreach (Guid key in dictionary.Keys)
		{
			using SPSite sPSite = GetFunSite(key);
			if (sPSite.ReadOnly)
			{
				ULS.SendTraceTag(20754516u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Site {0} in subsciption {1} is in readonly mode.", sPSite.Url, key.ToString());
				throw new InvalidOperationException();
			}
		}
		ULS.SendTraceTag(20754517u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Adding sid mappings to {0} subscriptions.", dictionary.Keys.Count);
		foreach (Guid key2 in dictionary.Keys)
		{
			HashSet<string> hashSet = new HashSet<string>();
			Guid siteId = m_subscriptionToFunSite[key2];
			SqlCommand sqlCommand = SPStoredProceduresContent.proc_SetSidMapping(out var SidData);
			ULS.SendTraceTag(20754518u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Adding {0} source sid mappings to subscription {1}.", dictionary[key2].Count, key2.ToString());
			try
			{
				int num2 = 0;
				foreach (SidMapData item in dictionary[key2])
				{
					if (!hashSet.Add(item.source.ToString()))
					{
						ULS.SendTraceTag(22288529u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skipping duplicate source SID to object ID mapping. Source SID: '{0}'.", item.source.ToString());
						continue;
					}
					num2++;
					SidData.Add(siteId, item.source.ToString(), item.target.ToString());
					if (10000 < num2)
					{
						ULS.SendTraceTag(20754519u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Running batched data query for subscription {0}.", key2.ToString());
						num += ExecuteSiteCmd(key2, sqlCommand);
						sqlCommand.Dispose();
						sqlCommand = SPStoredProceduresContent.proc_SetSidMapping(out SidData);
						num2 = 0;
					}
				}
				if (0 < num2)
				{
					ULS.SendTraceTag(20754520u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Running remaining batched data query for {0}.", key2.ToString());
					num += ExecuteSiteCmd(key2, sqlCommand);
				}
			}
			finally
			{
				sqlCommand.Dispose();
			}
			sqlCommand = SPStoredProceduresContent.proc_SetSidMapping(out SidData);
			ULS.SendTraceTag(20754521u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Adding {0} target sid mappings to subscription {1}.", dictionary[key2].Count, key2.ToString());
			try
			{
				int num3 = 0;
				foreach (SidMapData item2 in dictionary[key2])
				{
					if (null == item2.targetSID)
					{
						continue;
					}
					if (!hashSet.Add(item2.targetSID.ToString()))
					{
						ULS.SendTraceTag(22288530u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skipping duplicate target SID to object ID mapping. Source SID: '{0}'.", item2.targetSID.ToString());
						continue;
					}
					num3++;
					SidData.Add(siteId, item2.targetSID.ToString(), item2.target.ToString());
					if (10000 < num3)
					{
						ULS.SendTraceTag(20754522u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Running batched data query for subscription {0}.", key2.ToString());
						num += ExecuteSiteCmd(key2, sqlCommand);
						sqlCommand.Dispose();
						sqlCommand = SPStoredProceduresContent.proc_SetSidMapping(out SidData);
						num3 = 0;
					}
				}
				if (0 < num3)
				{
					ULS.SendTraceTag(20754523u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Running remaining batched data query for {0}.", key2.ToString());
					num += ExecuteSiteCmd(key2, sqlCommand);
				}
			}
			finally
			{
				sqlCommand.Dispose();
			}
		}
		return num;
	}

	private int ExecuteSiteCmd(Guid subscriptionId, SqlCommand cmd)
	{
		int num = 0;
		using SPSite sPSite = GetFunSite(subscriptionId);
		if (sPSite.ReadOnly)
		{
			ULS.SendTraceTag(20754524u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Site {0} in subsciption {1} is in readonly mode.", sPSite.Url, subscriptionId.ToString());
			throw new InvalidOperationException();
		}
		return sPSite.ContentDatabase.SqlSession.ExecuteNonQuery(cmd);
	}

	public bool ReadSidMapping(SecurityIdentifier source, Guid subscriptionId, out Guid target)
	{
		if (null == source)
		{
			ULS.SendTraceTag(20754525u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unexpected null in source SecurityIdentifier.");
			throw new ArgumentNullException("source");
		}
		if (Guid.Empty == subscriptionId)
		{
			ULS.SendTraceTag(20754526u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unexpected empty subscription ID.");
			throw new ArgumentException(null, "subscriptionId");
		}
		bool result = false;
		target = Guid.Empty;
		using (SPSecurity.CreateAppPrincipalSuppressionScope())
		{
			using SPSite sPSite = GetFunSite(subscriptionId);
			SPContentDatabase contentDatabase = sPSite.ContentDatabase;
			using SqlCommand command = (SqlCommand)SPStoredProceduresContent.proc_GetSidMapping(sPSite.ID, source.ToString());
			using SqlDataReader sqlDataReader = contentDatabase.SqlSession.ExecuteReader(command);
			if (sqlDataReader.Read())
			{
				string g = (sqlDataReader.IsDBNull(0) ? null : sqlDataReader.GetString(0));
				target = new Guid(g);
				result = true;
			}
		}
		return result;
	}

	public bool ReadSidMapping(SecurityIdentifier source, Guid subscriptionId, out SecurityIdentifier target)
	{
		if (null == source)
		{
			ULS.SendTraceTag(20754527u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unexpected null in source SecurityIdentifier.");
			throw new ArgumentNullException("source");
		}
		if (Guid.Empty == subscriptionId)
		{
			ULS.SendTraceTag(20754528u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unexpected empty subscription ID.");
			throw new ArgumentException(null, "subscriptionId");
		}
		bool result = false;
		target = null;
		using (SPSecurity.CreateAppPrincipalSuppressionScope())
		{
			using SPSite sPSite = GetFunSite(subscriptionId);
			SPContentDatabase contentDatabase = sPSite.ContentDatabase;
			using SqlCommand command = (SqlCommand)SPStoredProceduresContent.proc_GetMostRecentSid(sPSite.ID, source.ToString());
			using SqlDataReader sqlDataReader = contentDatabase.SqlSession.ExecuteReader(command);
			if (sqlDataReader.Read())
			{
				string sddlForm = (sqlDataReader.IsDBNull(0) ? null : sqlDataReader.GetString(0));
				target = new SecurityIdentifier(sddlForm);
				result = true;
			}
		}
		return result;
	}

	private SPSite GetFunSite(Guid subscriptionId)
	{
		Guid guid = Guid.Empty;
		if (m_subscriptionToFunSite.ContainsKey(subscriptionId))
		{
			guid = m_subscriptionToFunSite[subscriptionId];
		}
		else
		{
			using SPTenantStore sPTenantStore = SPTenantStore.LoadFromSiteSubscriptionId(subscriptionId, useTenantStoreCache: true);
			if (sPTenantStore == null)
			{
				ULS.SendTraceTag(20754529u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unable to load tenant store for {0}.", subscriptionId.ToString());
				throw new ArgumentException(null, "subscriptionId");
			}
			guid = sPTenantStore.SiteId;
			if (Guid.Empty == guid)
			{
				ULS.SendTraceTag(20754530u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unable to get fun site for {0}.", subscriptionId.ToString());
				throw new ArgumentException(null, "subscriptionId");
			}
			m_subscriptionToFunSite.Add(subscriptionId, guid);
		}
		SPSite sPSite = null;
		try
		{
			sPSite = new SPSite(guid, SPUserToken.SystemAccount);
			_ = sPSite.Flags;
			ULS.SendTraceTag(20754531u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Got property from site {0}. No need to invalidate.", guid.ToString());
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(20754560u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "FileNotFoundException getting property from site {0}. Invalidating site cache.", guid.ToString());
			SPSite.InvalidateCacheEntry(new Uri(sPSite.Url), sPSite.ID);
			sPSite.Dispose();
			sPSite = new SPSite(guid, SPUserToken.SystemAccount);
		}
		return sPSite;
	}
}
