using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal class SharedTermStore
{
	internal const string PartitionName = "partition";

	internal const string NewPartitionAttributeName = "new";

	internal const string ContentDbIdAttributeName = "contentDatabaseId";

	internal static Guid HashTagsTermSetId = new Guid("3CEB0050-69A1-40E7-A427-83E2FAC80C27");

	private Collection<int> offlineLanguageIds;

	private SPAcl<TaxonomyRights> acl;

	private readonly ISecurityProvider securityProvider;

	private int defaultLanguage;

	private List<int> groupIds;

	private bool isOnline = true;

	private bool isAccessDenied;

	private readonly bool isInitialized;

	private readonly bool loadedFromPersistedData;

	private bool isStatusAlreadyLogged;

	private bool inCache;

	private Guid keywordsTermSetId;

	private Guid orphanedTermSetId;

	private Guid systemGroupId;

	private readonly Guid termStoreId;

	private Collection<int> languageIds;

	private DateTime startingLastChangeTime;

	private Guid? contentDatabaseId;

	internal SPAcl<TaxonomyRights> Acl
	{
		get
		{
			RequireInitialized();
			if (acl == null)
			{
				acl = new SPAcl<TaxonomyRights>();
			}
			return acl;
		}
	}

	internal int DefaultLanguage
	{
		get
		{
			RequireInitialized();
			return defaultLanguage;
		}
		set
		{
			RequireItemNotInCache();
			AddLanguage(value);
			defaultLanguage = value;
		}
	}

	internal bool IsOnline => isOnline;

	internal bool IsInitialized => isInitialized;

	internal bool LoadedFromPersistedData => loadedFromPersistedData;

	internal bool IsAccessDenied => isAccessDenied;

	internal List<int> GroupIds
	{
		get
		{
			RequireInitialized();
			if (groupIds == null)
			{
				groupIds = new List<int>();
			}
			return groupIds;
		}
	}

	internal Guid KeywordsTermSetId
	{
		get
		{
			RequireInitialized();
			return keywordsTermSetId;
		}
		set
		{
			keywordsTermSetId = value;
		}
	}

	internal Collection<int> LanguageIds
	{
		get
		{
			RequireInitialized();
			if (languageIds == null)
			{
				languageIds = new Collection<int>();
			}
			return languageIds;
		}
	}

	internal Guid OrphanedTermSetId
	{
		get
		{
			RequireInitialized();
			return orphanedTermSetId;
		}
	}

	internal Guid SystemGroupId
	{
		get
		{
			RequireInitialized();
			return systemGroupId;
		}
	}

	internal Guid Id
	{
		get
		{
			RequireInitialized();
			return termStoreId;
		}
	}

	internal bool InCache
	{
		get
		{
			return inCache;
		}
		set
		{
			inCache = value;
		}
	}

	internal DateTime StartingLastChangeTime
	{
		get
		{
			RequireInitialized();
			return startingLastChangeTime;
		}
	}

	internal Collection<int> OfflineLanguageIds
	{
		get
		{
			if (offlineLanguageIds == null)
			{
				offlineLanguageIds = new Collection<int>();
			}
			return offlineLanguageIds;
		}
	}

	internal int OfflineDefaultLanguage { get; private set; }

	internal Guid OfflineTermStoreId { get; private set; }

	internal Guid? ContentDatabaseId => contentDatabaseId;

	internal SharedTermStore(IDataReader dataReader, Guid termStoreId, Guid partitionId, out bool partitionCreated)
	{
		isInitialized = true;
		loadedFromPersistedData = false;
		this.termStoreId = termStoreId;
		contentDatabaseId = Guid.Empty;
		securityProvider = SecurityProvider.CreateDefaultSecurityProvider(partitionId);
		DeserializeLanguages(dataReader);
		DeserializeGroupIds(dataReader);
		DeserializePermissions(dataReader);
		DeserializeSystemGroupId(dataReader);
		DeserializeKeyworkTermSetId(dataReader);
		DeserializeOrphanedTermTermSetId(dataReader);
		DeserializeLastChangeTime(dataReader);
		DeserializeTrailer(dataReader, out partitionCreated);
		SetIsOnlineAndIsAccessDeniedState(isOnlineValue: true, isAccessDeniedValue: false, string.Empty, doLogEvent: false);
	}

	private SharedTermStore(Guid partitionId, bool isUserDeniedAccess, string proxyName, bool doLogEvent)
	{
		isInitialized = false;
		loadedFromPersistedData = false;
		termStoreId = Guid.Empty;
		contentDatabaseId = null;
		securityProvider = SecurityProvider.CreateDefaultSecurityProvider(partitionId);
		SetIsOnlineAndIsAccessDeniedState(isOnlineValue: false, isUserDeniedAccess, proxyName, doLogEvent);
	}

	private SharedTermStore(IDataReader dataReader, Guid partitionId)
	{
		isInitialized = true;
		loadedFromPersistedData = true;
		termStoreId = Guid.Empty;
		contentDatabaseId = null;
		securityProvider = SecurityProvider.CreateDefaultSecurityProvider(partitionId);
		DeserializeLanguages(dataReader);
		DeserializeSystemGroupId(dataReader);
		DeserializeKeyworkTermSetId(dataReader);
		DeserializeOrphanedTermTermSetId(dataReader);
		DeserializeLastChangeTime(dataReader);
	}

	private SharedTermStore(SharedTermStore source)
	{
		source.RequireInitialized();
		isInitialized = true;
		loadedFromPersistedData = source.loadedFromPersistedData;
		termStoreId = source.termStoreId;
		securityProvider = source.securityProvider;
		contentDatabaseId = source.contentDatabaseId;
		groupIds = CommonUtilities.Clone(source.groupIds);
		defaultLanguage = source.defaultLanguage;
		orphanedTermSetId = source.orphanedTermSetId;
		systemGroupId = source.systemGroupId;
		keywordsTermSetId = source.keywordsTermSetId;
		languageIds = CommonUtilities.Clone(source.languageIds);
		acl = new SPAcl<TaxonomyRights>(source.Acl);
		isOnline = true;
		isAccessDenied = false;
		inCache = false;
		isStatusAlreadyLogged = false;
		startingLastChangeTime = default(DateTime);
		offlineLanguageIds = null;
	}

	internal static SharedTermStore CreateUninitializedTermStore(Guid partitionId, bool isUserDeniedAccess, string proxyName, bool doLogEvent)
	{
		return new SharedTermStore(partitionId, isUserDeniedAccess, proxyName, doLogEvent);
	}

	internal static SharedTermStore CreatePersistedTermStore(IDataReader dataReader, Guid partitionId)
	{
		return new SharedTermStore(dataReader, partitionId);
	}

	internal SharedTermStore GetClone()
	{
		return new SharedTermStore(this);
	}

	internal void AddLanguage(int lcid)
	{
		RequireItemNotInCache();
		if (!LanguageIds.Contains(lcid))
		{
			LanguageIds.Add(lcid);
		}
	}

	internal void RemoveLanguage(int lcid)
	{
		RequireItemNotInCache();
		if (LanguageIds.Contains(lcid))
		{
			LanguageIds.Remove(lcid);
		}
	}

	internal void SetPermissions(string principalName, TaxonomyRights rights, bool doAppend)
	{
		RequireItemNotInCache();
		securityProvider.SetPermissions(principalName, rights, doAppend, Acl);
	}

	internal TaxonomyRights GetTaxonomyRights(SPAcl<TaxonomyRights> taxonomyAcl)
	{
		return securityProvider.GetTaxonomyRights(taxonomyAcl);
	}

	internal void LoadFromPersistedData(Guid persistedTermStoreId, SharedTermStore persistedTermStore)
	{
		if (!IsInitialized)
		{
			OfflineTermStoreId = persistedTermStoreId;
			OfflineLanguageIds.Clear();
			foreach (int languageId in persistedTermStore.LanguageIds)
			{
				OfflineLanguageIds.Add(languageId);
			}
			OfflineDefaultLanguage = persistedTermStore.DefaultLanguage;
		}
		else
		{
			ULS.SendTraceTag(1417929u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Skip loading from persisted term store data because the term store is initialized");
		}
	}

	internal void SetIsOnlineAndIsAccessDeniedState(bool isOnlineValue, bool isAccessDeniedValue, string proxyName, bool doLogEvent)
	{
		if (doLogEvent && (!isStatusAlreadyLogged || isOnlineValue != isOnline))
		{
			isStatusAlreadyLogged = true;
			if (isAccessDeniedValue)
			{
				ULSEvent.eventEcmMetadataServiceAccessDenied_s.Send(proxyName);
			}
			else if (!isOnlineValue)
			{
				ULSEvent.eventEcmMetadataServiceOfflineFailure_s.Send(proxyName);
			}
			else if (isOnlineValue)
			{
				ULSEvent.eventEcmMetadataServiceConnected_s.Send(proxyName);
			}
		}
		isOnline = isOnlineValue;
		isAccessDenied = isAccessDeniedValue;
	}

	private void DeserializeLanguages(IDataReader dataReader)
	{
		while (dataReader.Read())
		{
			string localName = dataReader.LocalName;
			if (localName.Equals("L", StringComparison.OrdinalIgnoreCase))
			{
				int item = dataReader.GetInt("a59");
				LanguageIds.Add(item);
				bool flag = false;
				if (dataReader.Contains("a58"))
				{
					flag = dataReader.GetBoolean("a58");
				}
				if (flag)
				{
					defaultLanguage = item;
				}
			}
		}
	}

	private void DeserializeGroupIds(IDataReader dataReader)
	{
		if (!dataReader.NextResult())
		{
			return;
		}
		while (dataReader.Read())
		{
			if (dataReader.LocalName.Equals("GIds", StringComparison.OrdinalIgnoreCase))
			{
				int item = dataReader.GetInt("a6");
				if (!GroupIds.Contains(item))
				{
					GroupIds.Add(item);
				}
			}
		}
	}

	private void DeserializeKeyworkTermSetId(IDataReader dataReader)
	{
		if (dataReader.NextResult() && dataReader.Read())
		{
			KeywordsTermSetId = dataReader.GetGuid("a9");
		}
	}

	private void DeserializeOrphanedTermTermSetId(IDataReader dataReader)
	{
		if (dataReader.NextResult() && dataReader.Read())
		{
			orphanedTermSetId = dataReader.GetGuid("a9");
		}
	}

	private void DeserializeSystemGroupId(IDataReader dataReader)
	{
		if (dataReader.NextResult() && dataReader.Read())
		{
			systemGroupId = dataReader.GetGuid("a9");
		}
	}

	private void DeserializePermissions(IDataReader dataReader)
	{
		acl = new SPAcl<TaxonomyRights>();
		securityProvider.DeserializePermissions(dataReader, acl);
	}

	private void DeserializeLastChangeTime(IDataReader dataReader)
	{
		if (dataReader.NextResult() && dataReader.Read())
		{
			try
			{
				startingLastChangeTime = dataReader.GetDateTime("a54");
			}
			catch (KeyNotFoundException)
			{
				startingLastChangeTime = DateTime.MinValue;
			}
		}
	}

	private void DeserializeTrailer(IDataReader dataReader, out bool partitionCreated)
	{
		partitionCreated = false;
		if (dataReader.Read() && dataReader.LocalName.Equals("partition", StringComparison.OrdinalIgnoreCase))
		{
			partitionCreated = dataReader.GetBoolean("new");
			if (dataReader.Contains("contentDatabaseId"))
			{
				contentDatabaseId = dataReader.GetGuid("contentDatabaseId");
			}
		}
	}

	private void RequireItemNotInCache()
	{
		if (inCache)
		{
			throw new InvalidOperationException(Resources.GetString("ErrorTryingToEditReadOnlyItem"));
		}
	}

	internal void RequireInitialized()
	{
		if (!IsInitialized)
		{
			throw new TermStoreOperationException(Resources.GetString("ErrorTermStoreNotInitialized"));
		}
	}

	internal void RequireOnline()
	{
		if (!IsOnline || !IsInitialized)
		{
			throw new InvalidOperationException(Resources.GetString("ErrorTermStoreNotOnline"));
		}
	}
}
