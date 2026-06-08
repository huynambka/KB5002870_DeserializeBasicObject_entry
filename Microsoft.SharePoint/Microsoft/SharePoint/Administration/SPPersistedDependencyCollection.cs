using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020007EE RID: 2030
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPPersistedDependencyCollection<T> : SPPersistedObjectCollection<T> where T : SPPersistedObject
	{
		// Token: 0x170016D1 RID: 5841
		// (get) Token: 0x060051D4 RID: 20948 RVA: 0x0027951A File Offset: 0x0027771A
		internal override SPPersistedObjectCollectionType CollectionType
		{
			get
			{
				return SPPersistedObjectCollectionType.Dependency;
			}
		}

		// Token: 0x060051D5 RID: 20949 RVA: 0x00279520 File Offset: 0x00277720
		public SPPersistedDependencyCollection(SPPersistedObject dependee)
			: base(dependee)
		{
			if (SPPersistedObjectCollectionCache.WebAppCachingEnabled && (typeof(T).GUID == typeof(SPWebApplication).GUID || typeof(T).IsSubclassOf(typeof(SPWebApplication))) && dependee.GetType().GUID != typeof(SPContentDatabase).GUID)
			{
				ULS.SendTraceTag(17872017U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "A dependency collection returning webapplication with a source object that is not content database is getting created. We need to start refreshing Contentdb-to-WebApplication collections. Exception is thrown to prevent the collection from getting created.");
				throw new InvalidOperationException("Caching DB-To-WA collection will not work. Set SPPersistedObjectCollectionCache.r_webAppCachingEnabled to false to disable cache.");
			}
		}

		// Token: 0x060051D6 RID: 20950 RVA: 0x002795C0 File Offset: 0x002777C0
		internal override SqlDataReader InitializeFromDatabase()
		{
			Type typeFromHandle = typeof(T);
			SPPersistedObjectCollectionCache.s_CollectionCacheProvider.IncrementDBReadCounter();
			SqlDataReader sqlDataReader;
			using (SPSqlCommand spsqlCommand = (SPPersistedObjectCollectionCache.UseGetCollectionQueriesCTE ? SPStoredProceduresConfig.proc_getDependentObjectsByBaseClass_CTE(new Guid?(typeFromHandle.GUID), new Guid?(base.Parent.Id)) : SPStoredProceduresConfig.proc_getDependentObjectsByBaseClass(new Guid?(typeFromHandle.GUID), new Guid?(base.Parent.Id))))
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
