using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200090A RID: 2314
	internal class SPIisApplicationPoolCollection : SPMetabaseObject, IEnumerable<SPIisApplicationPool>, IEnumerable
	{
		// Token: 0x0600601F RID: 24607 RVA: 0x002D9E33 File Offset: 0x002D8033
		public SPIisApplicationPoolCollection(SPIisService parent)
			: base(parent, "AppPools")
		{
		}

		// Token: 0x17001AF5 RID: 6901
		// (get) Token: 0x06006020 RID: 24608 RVA: 0x002D9E41 File Offset: 0x002D8041
		protected override string SchemaClassName
		{
			get
			{
				return "IIsApplicationPools";
			}
		}

		// Token: 0x06006021 RID: 24609 RVA: 0x002D9F88 File Offset: 0x002D8188
		public IEnumerator<SPIisApplicationPool> GetEnumerator()
		{
			foreach (ApplicationPool pool in base.CurrentServerManager.ApplicationPools)
			{
				yield return new SPIisApplicationPool(pool.Name);
			}
			yield break;
		}

		// Token: 0x06006022 RID: 24610 RVA: 0x002DA0E4 File Offset: 0x002D82E4
		IEnumerator IEnumerable.GetEnumerator()
		{
			foreach (ApplicationPool pool in base.CurrentServerManager.ApplicationPools)
			{
				yield return new SPIisApplicationPool(pool.Name);
			}
			yield break;
		}
	}
}
