using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000918 RID: 2328
	[Guid("E32AD5DE-8A47-45E9-9AB0-EA408B416F40")]
	internal sealed class SPInstallState : SPPersistedObject
	{
		// Token: 0x17001B41 RID: 6977
		// (get) Token: 0x060060CB RID: 24779 RVA: 0x002DD208 File Offset: 0x002DB408
		// (set) Token: 0x060060CC RID: 24780 RVA: 0x002DD225 File Offset: 0x002DB425
		internal IEnumerable<Guid> Products
		{
			get
			{
				foreach (Guid guid in this.m_ProductGuids)
				{
					yield return guid;
				}
				yield break;
			}
			set
			{
				this.m_ProductGuids.Clear();
				this.m_ProductGuids.AddRange(value);
			}
		}

		// Token: 0x060060CD RID: 24781 RVA: 0x002DD23E File Offset: 0x002DB43E
		public SPInstallState()
		{
		}

		// Token: 0x060060CE RID: 24782 RVA: 0x002DD246 File Offset: 0x002DB446
		internal SPInstallState(string name, SPFarm farm)
			: base(name, farm)
		{
			this.m_ProductGuids = new List<Guid>();
		}

		// Token: 0x040039DF RID: 14815
		[Persisted]
		private List<Guid> m_ProductGuids;
	}
}
