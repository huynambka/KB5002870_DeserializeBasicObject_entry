using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200085C RID: 2140
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPDiagnosticsCollection<T> : IEnumerable<T>, IEnumerable where T : SPDiagnosticsItem
	{
		// Token: 0x060057C8 RID: 22472 RVA: 0x002A43CB File Offset: 0x002A25CB
		public SPDiagnosticsCollection(IEnumerable<T> items)
		{
			this.m_items = new List<T>(items);
		}

		// Token: 0x1700187E RID: 6270
		public T this[uint key]
		{
			get
			{
				if (this.m_itemsById == null)
				{
					Dictionary<uint, T> dictionary = new Dictionary<uint, T>();
					foreach (T t in this.m_items)
					{
						dictionary.Add(t.Id, t);
					}
					this.m_itemsById = dictionary;
				}
				if (this.m_itemsById.ContainsKey(key))
				{
					return this.m_itemsById[key];
				}
				return default(T);
			}
		}

		// Token: 0x1700187F RID: 6271
		public T this[string name]
		{
			get
			{
				if (this.m_itemsByName == null)
				{
					Dictionary<string, T> dictionary = new Dictionary<string, T>(StringComparer.OrdinalIgnoreCase);
					foreach (T t in this.m_items)
					{
						dictionary.Add(t.Name, t);
					}
					this.m_itemsByName = dictionary;
				}
				if (this.m_itemsByName.ContainsKey(name))
				{
					return this.m_itemsByName[name];
				}
				return default(T);
			}
		}

		// Token: 0x060057CB RID: 22475 RVA: 0x002A451C File Offset: 0x002A271C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public IEnumerator<T> GetEnumerator()
		{
			return this.m_items.GetEnumerator();
		}

		// Token: 0x060057CC RID: 22476 RVA: 0x002A452E File Offset: 0x002A272E
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.m_items.GetEnumerator();
		}

		// Token: 0x0400356D RID: 13677
		private List<T> m_items;

		// Token: 0x0400356E RID: 13678
		private Dictionary<uint, T> m_itemsById;

		// Token: 0x0400356F RID: 13679
		private Dictionary<string, T> m_itemsByName;
	}
}
