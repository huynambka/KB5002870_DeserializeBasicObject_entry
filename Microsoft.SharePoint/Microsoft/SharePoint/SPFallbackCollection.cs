using System;
using System.Collections.Concurrent;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020013BF RID: 5055
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPFallbackCollection<T> : SPBaseCollection
	{
		// Token: 0x0600CA01 RID: 51713 RVA: 0x0050CFA0 File Offset: 0x0050B1A0
		public SPFallbackCollection()
		{
			this.m_fallbackList = new ConcurrentDictionary<int, T>();
		}

		// Token: 0x0600CA02 RID: 51714 RVA: 0x0050CFB4 File Offset: 0x0050B1B4
		public bool TryGetFallbackIdentifier(T from, out T to)
		{
			object obj = from;
			if (this.m_fallbackList.TryGetValue(obj.GetHashCode(), out to))
			{
				return true;
			}
			to = default(T);
			return false;
		}

		// Token: 0x0600CA03 RID: 51715 RVA: 0x0050CFE8 File Offset: 0x0050B1E8
		public void AddFallback(T from, T to)
		{
			if (from == null)
			{
				throw new ArgumentNullException("from");
			}
			if (to == null)
			{
				throw new ArgumentNullException("to");
			}
			this.m_fallbackList[from.GetHashCode()] = to;
			this.m_isDirty = true;
		}

		// Token: 0x17003D09 RID: 15625
		// (get) Token: 0x0600CA04 RID: 51716 RVA: 0x0050D03B File Offset: 0x0050B23B
		internal override bool IsDirty
		{
			get
			{
				return this.m_isDirty;
			}
		}

		// Token: 0x17003D0A RID: 15626
		// (get) Token: 0x0600CA05 RID: 51717 RVA: 0x0050D043 File Offset: 0x0050B243
		public override int Count
		{
			get
			{
				return this.m_fallbackList.Count;
			}
		}

		// Token: 0x0600CA06 RID: 51718 RVA: 0x0050D050 File Offset: 0x0050B250
		internal override object ItemAtIndex(int iIndex)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600CA07 RID: 51719 RVA: 0x0050D057 File Offset: 0x0050B257
		internal override void Undirty()
		{
			this.m_isDirty = false;
		}

		// Token: 0x04008254 RID: 33364
		private ConcurrentDictionary<int, T> m_fallbackList;

		// Token: 0x04008255 RID: 33365
		private bool m_isDirty;
	}
}
