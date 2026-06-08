using System;
using System.Collections;
using System.Collections.Generic;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200214A RID: 8522
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPReadOnlyCollection<T> : ICollection<T>, IEnumerable<T>, IEnumerable
	{
		// Token: 0x06014DBD RID: 85437 RVA: 0x00809E7A File Offset: 0x0080807A
		internal SPReadOnlyCollection(ICollection<T> collection)
		{
			this.m_collection = collection;
		}

		// Token: 0x06014DBE RID: 85438 RVA: 0x00809E89 File Offset: 0x00808089
		public virtual void Add(T contentType)
		{
			throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
		}

		// Token: 0x06014DBF RID: 85439 RVA: 0x00809EA0 File Offset: 0x008080A0
		void ICollection<T>.CopyTo(T[] array, int arrayIndex)
		{
			this.m_collection.CopyTo(array, arrayIndex);
		}

		// Token: 0x06014DC0 RID: 85440 RVA: 0x00809EAF File Offset: 0x008080AF
		void ICollection<T>.Clear()
		{
			throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
		}

		// Token: 0x06014DC1 RID: 85441 RVA: 0x00809EC6 File Offset: 0x008080C6
		public virtual bool Contains(T s)
		{
			return this.m_collection.Contains(s);
		}

		// Token: 0x06014DC2 RID: 85442 RVA: 0x00809ED4 File Offset: 0x008080D4
		public virtual bool Remove(T s)
		{
			throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
		}

		// Token: 0x06014DC3 RID: 85443 RVA: 0x00809EEC File Offset: 0x008080EC
		IEnumerator IEnumerable.GetEnumerator()
		{
			IEnumerable collection = this.m_collection;
			return collection.GetEnumerator();
		}

		// Token: 0x06014DC4 RID: 85444 RVA: 0x00809F06 File Offset: 0x00808106
		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return this.m_collection.GetEnumerator();
		}

		// Token: 0x17006412 RID: 25618
		// (get) Token: 0x06014DC5 RID: 85445 RVA: 0x00809F13 File Offset: 0x00808113
		bool ICollection<T>.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17006413 RID: 25619
		// (get) Token: 0x06014DC6 RID: 85446 RVA: 0x00809F16 File Offset: 0x00808116
		int ICollection<T>.Count
		{
			get
			{
				return this.m_collection.Count;
			}
		}

		// Token: 0x0400D948 RID: 55624
		private ICollection<T> m_collection;
	}
}
