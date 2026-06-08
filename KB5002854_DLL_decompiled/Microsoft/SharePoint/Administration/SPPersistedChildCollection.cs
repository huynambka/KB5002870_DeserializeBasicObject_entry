using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("081935FA-0049-42a6-8060-572FA8B64B2E")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPPersistedChildCollection<T> : SPPersistedObjectCollection<T> where T : SPPersistedObject
{
	public virtual T Add(T newObj)
	{
		return Add(newObj, ensure: false);
	}

	public virtual T Ensure(T newObj)
	{
		return Add(newObj, ensure: true);
	}

	public virtual void Remove(Guid id)
	{
		T val = base[id];
		if (val != null)
		{
			val.Delete();
		}
	}

	protected SPPersistedChildCollection(SPPersistedObject parent)
		: base(parent)
	{
	}

	protected SPPersistedChildCollection(SPPersistedObject parent, Comparison<T> comparison)
		: base(parent, comparison)
	{
	}

	private T Add(T newObj, bool ensure)
	{
		if (null == newObj)
		{
			throw new ArgumentNullException("newObj");
		}
		if (newObj.PersistedStoreProvider != base.Parent.PersistedStoreProvider)
		{
			if (!(base.Parent.PersistedStoreProvider is SPConfigurationDatabase) || (newObj.PersistedStoreProvider != null && !(newObj.PersistedStoreProvider is SPConfigurationDatabase)))
			{
				ULS.SendTraceTag(1651324982u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The SPPersistedObject, {0}, has a PersistedStoreProvider, {1}, that doesn't match the collection store provider, {2}.", newObj.ToString(), (newObj.PersistedStoreProvider != null) ? newObj.PersistedStoreProvider.ToString() : "null", (base.Parent.PersistedStoreProvider != null) ? base.Parent.PersistedStoreProvider.ToString() : "null");
				throw new ArgumentException("newObj");
			}
			ISPPersistedStoreProvider persistedStoreProvider = base.Parent.PersistedStoreProvider;
			newObj.PersistedStoreProvider = persistedStoreProvider;
		}
		Guid id = base.Parent.Id;
		newObj.ParentId = id;
		newObj.Update(ensure);
		return newObj;
	}

	internal override SqlDataReader InitializeFromDatabase()
	{
		Type typeFromHandle = typeof(T);
		SPPersistedObjectCollectionCache.s_CollectionCacheProvider.IncrementDBReadCounter();
		using SPSqlCommand sPSqlCommand = (SPPersistedObjectCollectionCache.UseGetCollectionQueriesCTE ? SPStoredProceduresConfig.proc_getObjectsByBaseClass_CTE(typeFromHandle.GUID, base.Parent.Id) : SPStoredProceduresConfig.proc_getObjectsByBaseClass(typeFromHandle.GUID, base.Parent.Id));
		using SqlQueryData monitoringData = new SqlQueryData();
		return base.Parent.ConfigurationDatabase.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection, monitoringData, retryForDeadLock: true);
	}
}
