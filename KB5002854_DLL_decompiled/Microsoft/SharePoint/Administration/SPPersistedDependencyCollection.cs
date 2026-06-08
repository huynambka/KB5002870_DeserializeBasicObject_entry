using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPPersistedDependencyCollection<T> : SPPersistedObjectCollection<T> where T : SPPersistedObject
{
	internal override SPPersistedObjectCollectionType CollectionType => SPPersistedObjectCollectionType.Dependency;

	public SPPersistedDependencyCollection(SPPersistedObject dependee)
		: base(dependee)
	{
		if (SPPersistedObjectCollectionCache.WebAppCachingEnabled && (typeof(T).GUID == typeof(SPWebApplication).GUID || typeof(T).IsSubclassOf(typeof(SPWebApplication))) && dependee.GetType().GUID != typeof(SPContentDatabase).GUID)
		{
			ULS.SendTraceTag(17872017u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "A dependency collection returning webapplication with a source object that is not content database is getting created. We need to start refreshing Contentdb-to-WebApplication collections. Exception is thrown to prevent the collection from getting created.");
			throw new InvalidOperationException("Caching DB-To-WA collection will not work. Set SPPersistedObjectCollectionCache.r_webAppCachingEnabled to false to disable cache.");
		}
	}

	internal override SqlDataReader InitializeFromDatabase()
	{
		Type typeFromHandle = typeof(T);
		SPPersistedObjectCollectionCache.s_CollectionCacheProvider.IncrementDBReadCounter();
		using SPSqlCommand sPSqlCommand = (SPPersistedObjectCollectionCache.UseGetCollectionQueriesCTE ? SPStoredProceduresConfig.proc_getDependentObjectsByBaseClass_CTE(typeFromHandle.GUID, base.Parent.Id) : SPStoredProceduresConfig.proc_getDependentObjectsByBaseClass(typeFromHandle.GUID, base.Parent.Id));
		using SqlQueryData monitoringData = new SqlQueryData();
		return base.Parent.ConfigurationDatabase.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection, monitoringData, retryForDeadLock: true);
	}
}
