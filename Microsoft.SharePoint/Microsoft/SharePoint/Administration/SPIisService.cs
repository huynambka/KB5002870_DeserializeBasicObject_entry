using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000912 RID: 2322
	internal class SPIisService : SPMetabaseObject
	{
		// Token: 0x17001B24 RID: 6948
		// (get) Token: 0x06006086 RID: 24710 RVA: 0x002DC504 File Offset: 0x002DA704
		public SPIisApplicationPoolCollection ApplicationPools
		{
			get
			{
				return new SPIisApplicationPoolCollection(this);
			}
		}

		// Token: 0x06006087 RID: 24711 RVA: 0x002DC50C File Offset: 0x002DA70C
		public SPIisService()
			: base(null, SPMetabaseObject.s_W3SVC)
		{
			base.ParentIsDisposable = false;
		}

		// Token: 0x17001B25 RID: 6949
		// (get) Token: 0x06006088 RID: 24712 RVA: 0x002DC521 File Offset: 0x002DA721
		protected override string SchemaClassName
		{
			get
			{
				throw new NotSupportedException();
			}
		}
	}
}
