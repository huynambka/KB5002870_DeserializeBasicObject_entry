using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPPersistedTypeCollection : IEnumerable
{
	private SPFarm m_Farm;

	private Guid m_TypeId;

	protected SPFarm Farm => m_Farm;

	protected Guid TypeId => m_TypeId;

	public SPPersistedTypeCollection(SPFarm farm, Type type)
	{
		if (farm == null)
		{
			throw new ArgumentNullException("farm");
		}
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		m_Farm = farm;
		m_TypeId = type.GUID;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator GetEnumerator()
	{
		List<Guid> containerCacheItems = null;
		if (SPPersistedObjectCollectionCache.TrustDerivedCollectionCacheEnabled(m_Farm.ConfigurationDatabase))
		{
			containerCacheItems = SPPersistedObjectCollectionCache.GetFromContainerCache(m_Farm.ConfigurationDatabase, SPPersistedObjectCollectionType.Children, Guid.Empty, m_TypeId);
		}
		if (containerCacheItems != null)
		{
			foreach (Guid g in containerCacheItems)
			{
				yield return m_Farm.GetObject(g);
			}
			yield break;
		}
		using SqlDataReader dr = InitializeFromDatabase();
		while (dr.Read())
		{
			yield return m_Farm.GetObject(dr.GetGuid(0));
		}
	}

	protected SqlDataReader InitializeFromDatabase()
	{
		SPPersistedObjectCollectionCache.s_CollectionCacheProvider.IncrementDBReadCounter();
		using SPSqlCommand sPSqlCommand = (SPPersistedObjectCollectionCache.UseGetCollectionQueriesCTE ? SPStoredProceduresConfig.proc_getObjectsByBaseClass_CTE(m_TypeId, null) : SPStoredProceduresConfig.proc_getObjectsByBaseClass(m_TypeId, null));
		using SqlQueryData monitoringData = new SqlQueryData();
		return m_Farm.ConfigurationDatabase.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection, monitoringData, retryForDeadLock: true);
	}
}
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPPersistedTypeCollection<T> : SPPersistedTypeCollection, IEnumerable<T>, IEnumerable where T : SPPersistedObject, new()
{
	internal static readonly Guid s_SPEED_ConfigCache_typeCollectionUseConstructorGuidKillSwitch = new Guid("9409a87a-67d8-4d19-b564-4c577cfe43dc");

	public SPPersistedTypeCollection(SPFarm farm)
		: base(farm, typeof(T))
	{
	}

	public SPPersistedTypeCollection(SPFarm farm, Type subType)
		: base(farm, subType)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public new IEnumerator<T> GetEnumerator()
	{
		List<Guid> containerCacheItems = null;
		if (SPPersistedObjectCollectionCache.TrustDerivedCollectionCacheEnabled(base.Farm.ConfigurationDatabase))
		{
			containerCacheItems = (SPKillSwitch.IsActivated(s_SPEED_ConfigCache_typeCollectionUseConstructorGuidKillSwitch, "10/25/2017", "s_SPEED_ConfigCache_typeCollectionUseConstructorGuid") ? SPPersistedObjectCollectionCache.GetFromContainerCache(base.Farm.ConfigurationDatabase, SPPersistedObjectCollectionType.Children, Guid.Empty, typeof(T).GUID) : SPPersistedObjectCollectionCache.GetFromContainerCache(base.Farm.ConfigurationDatabase, SPPersistedObjectCollectionType.Children, Guid.Empty, base.TypeId));
		}
		if (containerCacheItems != null)
		{
			foreach (Guid g in containerCacheItems)
			{
				yield return (T)base.Farm.GetObject(g);
			}
			yield break;
		}
		using SqlDataReader dr = InitializeFromDatabase();
		while (dr.Read())
		{
			yield return (T)base.Farm.GetObject(dr.GetGuid(0));
		}
	}
}
