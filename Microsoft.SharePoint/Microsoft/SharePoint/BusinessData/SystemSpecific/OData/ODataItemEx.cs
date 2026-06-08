using System;
using System.Collections.Generic;
using Microsoft.Data.OData;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x0200378F RID: 14223
	internal abstract class ODataItemEx
	{
		// Token: 0x06020F56 RID: 134998 RVA: 0x00B6A568 File Offset: 0x00B68768
		public ODataItemEx(ODataItem item)
		{
			this.ThisItem = item;
			this.m_childItems = new List<ODataItemEx>();
		}

		// Token: 0x1700A78B RID: 42891
		// (get) Token: 0x06020F57 RID: 134999 RVA: 0x00B6A582 File Offset: 0x00B68782
		// (set) Token: 0x06020F58 RID: 135000 RVA: 0x00B6A58A File Offset: 0x00B6878A
		public ODataItem ThisItem { get; protected set; }

		// Token: 0x1700A78C RID: 42892
		// (get) Token: 0x06020F59 RID: 135001 RVA: 0x00B6A593 File Offset: 0x00B68793
		// (set) Token: 0x06020F5A RID: 135002 RVA: 0x00B6A59B File Offset: 0x00B6879B
		public ODataNavigationLink NavigationLink { get; internal set; }

		// Token: 0x1700A78D RID: 42893
		// (get) Token: 0x06020F5B RID: 135003 RVA: 0x00B6A5A4 File Offset: 0x00B687A4
		public IEnumerable<ODataItemEx> ChildItems
		{
			get
			{
				return this.m_childItems;
			}
		}

		// Token: 0x1700A78E RID: 42894
		// (get) Token: 0x06020F5C RID: 135004
		internal abstract PayloadKind Kind { get; }

		// Token: 0x06020F5D RID: 135005 RVA: 0x00B6A5AC File Offset: 0x00B687AC
		internal void AddChildItem(ODataItemEx item)
		{
			this.m_childItems.Add(item);
		}

		// Token: 0x06020F5E RID: 135006 RVA: 0x00B6A5BA File Offset: 0x00B687BA
		internal void RemoveChildItem(ODataItemEx item)
		{
			this.m_childItems.Remove(item);
		}

		// Token: 0x0401AB9F RID: 109471
		private List<ODataItemEx> m_childItems;
	}
}
