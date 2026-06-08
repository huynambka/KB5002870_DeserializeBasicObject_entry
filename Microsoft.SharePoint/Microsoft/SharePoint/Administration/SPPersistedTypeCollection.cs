using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000794 RID: 1940
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPPersistedTypeCollection : IEnumerable
	{
		// Token: 0x170014B9 RID: 5305
		// (get) Token: 0x06004B7D RID: 19325 RVA: 0x0024C2B4 File Offset: 0x0024A4B4
		protected SPFarm Farm
		{
			get
			{
				return this.m_Farm;
			}
		}

		// Token: 0x170014BA RID: 5306
		// (get) Token: 0x06004B7E RID: 19326 RVA: 0x0024C2BC File Offset: 0x0024A4BC
		protected Guid TypeId
		{
			get
			{
				return this.m_TypeId;
			}
		}

		// Token: 0x06004B7F RID: 19327 RVA: 0x0024C2C4 File Offset: 0x0024A4C4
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
			this.m_Farm = farm;
			this.m_TypeId = type.GUID;
		}

		// Token: 0x06004B80 RID: 19328 RVA: 0x0024C568 File Offset: 0x0024A768
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public IEnumerator GetEnumerator()
		{
			List<Guid> containerCacheItems = null;
			if (SPPersistedObjectCollectionCache.TrustDerivedCollectionCacheEnabled(this.m_Farm.ConfigurationDatabase))
			{
				containerCacheItems = SPPersistedObjectCollectionCache.GetFromContainerCache(this.m_Farm.ConfigurationDatabase, SPPersistedObjectCollectionType.Children, Guid.Empty, this.m_TypeId);
			}
			if (containerCacheItems != null)
			{
				foreach (Guid g in containerCacheItems)
				{
					yield return this.m_Farm.GetObject(g);
				}
			}
			else
			{
				using (SqlDataReader dr = this.InitializeFromDatabase())
				{
					while (dr.Read())
					{
						yield return this.m_Farm.GetObject(dr.GetGuid(0));
					}
				}
			}
			yield break;
		}

		// Token: 0x06004B81 RID: 19329 RVA: 0x0024C584 File Offset: 0x0024A784
		protected SqlDataReader InitializeFromDatabase()
		{
			SPPersistedObjectCollectionCache.s_CollectionCacheProvider.IncrementDBReadCounter();
			SqlDataReader sqlDataReader;
			using (SPSqlCommand spsqlCommand = (SPPersistedObjectCollectionCache.UseGetCollectionQueriesCTE ? SPStoredProceduresConfig.proc_getObjectsByBaseClass_CTE(new Guid?(this.m_TypeId), null) : SPStoredProceduresConfig.proc_getObjectsByBaseClass(new Guid?(this.m_TypeId), null)))
			{
				using (SqlQueryData sqlQueryData = new SqlQueryData())
				{
					sqlDataReader = this.m_Farm.ConfigurationDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection, sqlQueryData, true);
				}
			}
			return sqlDataReader;
		}

		// Token: 0x04002EAA RID: 11946
		private SPFarm m_Farm;

		// Token: 0x04002EAB RID: 11947
		private Guid m_TypeId;
	}
}
