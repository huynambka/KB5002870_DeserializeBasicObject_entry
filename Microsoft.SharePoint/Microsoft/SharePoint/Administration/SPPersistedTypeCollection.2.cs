using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000795 RID: 1941
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPPersistedTypeCollection<T> : SPPersistedTypeCollection, IEnumerable<T>, IEnumerable where T : SPPersistedObject, new()
	{
		// Token: 0x06004B82 RID: 19330 RVA: 0x0024C634 File Offset: 0x0024A834
		public SPPersistedTypeCollection(SPFarm farm)
			: base(farm, typeof(T))
		{
		}

		// Token: 0x06004B83 RID: 19331 RVA: 0x0024C647 File Offset: 0x0024A847
		public SPPersistedTypeCollection(SPFarm farm, Type subType)
			: base(farm, subType)
		{
		}

		// Token: 0x06004B84 RID: 19332 RVA: 0x0024C8FC File Offset: 0x0024AAFC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public new IEnumerator<T> GetEnumerator()
		{
			List<Guid> containerCacheItems = null;
			if (SPPersistedObjectCollectionCache.TrustDerivedCollectionCacheEnabled(base.Farm.ConfigurationDatabase))
			{
				if (!SPKillSwitch.IsActivated(SPPersistedTypeCollection<T>.s_SPEED_ConfigCache_typeCollectionUseConstructorGuidKillSwitch, "10/25/2017", "s_SPEED_ConfigCache_typeCollectionUseConstructorGuid"))
				{
					containerCacheItems = SPPersistedObjectCollectionCache.GetFromContainerCache(base.Farm.ConfigurationDatabase, SPPersistedObjectCollectionType.Children, Guid.Empty, base.TypeId);
				}
				else
				{
					containerCacheItems = SPPersistedObjectCollectionCache.GetFromContainerCache(base.Farm.ConfigurationDatabase, SPPersistedObjectCollectionType.Children, Guid.Empty, typeof(T).GUID);
				}
			}
			if (containerCacheItems != null)
			{
				foreach (Guid g in containerCacheItems)
				{
					yield return (T)((object)base.Farm.GetObject(g));
				}
			}
			else
			{
				using (SqlDataReader dr = base.InitializeFromDatabase())
				{
					while (dr.Read())
					{
						yield return (T)((object)base.Farm.GetObject(dr.GetGuid(0)));
					}
				}
			}
			yield break;
		}

		// Token: 0x04002EAC RID: 11948
		internal static readonly Guid s_SPEED_ConfigCache_typeCollectionUseConstructorGuidKillSwitch = new Guid("9409a87a-67d8-4d19-b564-4c577cfe43dc");
	}
}
