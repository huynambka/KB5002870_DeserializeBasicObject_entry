using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure.Collections
{
	// Token: 0x020035EF RID: 13807
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public class ReadOnlyCollection<T> : MarshalByRefObject, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
	{
		// Token: 0x060201CC RID: 131532 RVA: 0x00B1E870 File Offset: 0x00B1CA70
		public ReadOnlyCollection()
		{
			this.list = new List<T>(5);
		}

		// Token: 0x060201CD RID: 131533 RVA: 0x00B1E884 File Offset: 0x00B1CA84
		public ReadOnlyCollection(int size)
		{
			this.list = new List<T>(size);
		}

		// Token: 0x060201CE RID: 131534 RVA: 0x00B1E898 File Offset: 0x00B1CA98
		internal void Add(T t)
		{
			this.list.Add(t);
		}

		// Token: 0x060201CF RID: 131535 RVA: 0x00B1E8A6 File Offset: 0x00B1CAA6
		internal void Clear()
		{
			this.list.Clear();
		}

		// Token: 0x060201D0 RID: 131536 RVA: 0x00B1E8B3 File Offset: 0x00B1CAB3
		public bool Contains(T item)
		{
			return this.list.Contains(item);
		}

		// Token: 0x060201D1 RID: 131537 RVA: 0x00B1E8C1 File Offset: 0x00B1CAC1
		public void CopyTo(T[] array, int arrayIndex)
		{
			this.list.CopyTo(array, arrayIndex);
		}

		// Token: 0x1700A4B8 RID: 42168
		// (get) Token: 0x060201D2 RID: 131538 RVA: 0x00B1E8D0 File Offset: 0x00B1CAD0
		public int Count
		{
			get
			{
				return this.list.Count;
			}
		}

		// Token: 0x1700A4B9 RID: 42169
		public T this[int index]
		{
			get
			{
				return this.list[index];
			}
		}

		// Token: 0x060201D4 RID: 131540 RVA: 0x00B1E8EB File Offset: 0x00B1CAEB
		public IEnumerator<T> GetEnumerator()
		{
			return this.list.GetEnumerator();
		}

		// Token: 0x060201D5 RID: 131541 RVA: 0x00B1E8F8 File Offset: 0x00B1CAF8
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.list.GetEnumerator();
		}

		// Token: 0x0401A46E RID: 107630
		private IList<T> list;
	}
}
