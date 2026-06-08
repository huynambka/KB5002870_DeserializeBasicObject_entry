using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000716 RID: 1814
	[Guid("081935FA-0049-42a6-8060-572FA8B64B2E")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPPersistedChildCollection<T> : SPPersistedObjectCollection<T> where T : SPPersistedObject
	{
		// Token: 0x060046A2 RID: 18082 RVA: 0x0022E61C File Offset: 0x0022C81C
		public virtual T Add(T newObj)
		{
			return this.Add(newObj, false);
		}

		// Token: 0x060046A3 RID: 18083 RVA: 0x0022E626 File Offset: 0x0022C826
		public virtual T Ensure(T newObj)
		{
			return this.Add(newObj, true);
		}

		// Token: 0x060046A4 RID: 18084 RVA: 0x0022E630 File Offset: 0x0022C830
		public virtual void Remove(Guid id)
		{
			T t = base[id];
			if (t != null)
			{
				t.Delete();
			}
		}

		// Token: 0x060046A5 RID: 18085 RVA: 0x0022E660 File Offset: 0x0022C860
		protected SPPersistedChildCollection(SPPersistedObject parent)
			: base(parent)
		{
		}

		// Token: 0x060046A6 RID: 18086 RVA: 0x0022E669 File Offset: 0x0022C869
		protected SPPersistedChildCollection(SPPersistedObject parent, Comparison<T> comparison)
			: base(parent, comparison)
		{
		}

		// Token: 0x060046A7 RID: 18087 RVA: 0x0022E674 File Offset: 0x0022C874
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
					ULS.SendTraceTag(1651324982U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The SPPersistedObject, {0}, has a PersistedStoreProvider, {1}, that doesn't match the collection store provider, {2}.", new object[]
					{
						newObj.ToString(),
						(newObj.PersistedStoreProvider != null) ? newObj.PersistedStoreProvider.ToString() : "null",
						(base.Parent.PersistedStoreProvider != null) ? base.Parent.PersistedStoreProvider.ToString() : "null"
					});
					throw new ArgumentException("newObj");
				}
				newObj.PersistedStoreProvider = base.Parent.PersistedStoreProvider;
			}
			newObj.ParentId = base.Parent.Id;
			newObj.Update(ensure);
			return newObj;
		}

		// Token: 0x060046A8 RID: 18088 RVA: 0x0022E7BC File Offset: 0x0022C9BC
		internal override SqlDataReader InitializeFromDatabase()
		{
			Type typeFromHandle = typeof(T);
			SPPersistedObjectCollectionCache.s_CollectionCacheProvider.IncrementDBReadCounter();
			SqlDataReader sqlDataReader;
			using (SPSqlCommand spsqlCommand = (SPPersistedObjectCollectionCache.UseGetCollectionQueriesCTE ? SPStoredProceduresConfig.proc_getObjectsByBaseClass_CTE(new Guid?(typeFromHandle.GUID), new Guid?(base.Parent.Id)) : SPStoredProceduresConfig.proc_getObjectsByBaseClass(new Guid?(typeFromHandle.GUID), new Guid?(base.Parent.Id))))
			{
				using (SqlQueryData sqlQueryData = new SqlQueryData())
				{
					sqlDataReader = base.Parent.ConfigurationDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection, sqlQueryData, true);
				}
			}
			return sqlDataReader;
		}
	}
}
