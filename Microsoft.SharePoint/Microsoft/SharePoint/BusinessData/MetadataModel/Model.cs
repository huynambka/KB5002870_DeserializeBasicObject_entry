using System;

namespace Microsoft.SharePoint.BusinessData.MetadataModel
{
	// Token: 0x02003635 RID: 13877
	internal class Model
	{
		// Token: 0x060203EF RID: 132079 RVA: 0x00B2D71D File Offset: 0x00B2B91D
		public Model(string name)
		{
			this.name = name;
		}

		// Token: 0x1700A50C RID: 42252
		// (get) Token: 0x060203F0 RID: 132080 RVA: 0x00B2D72C File Offset: 0x00B2B92C
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x0401A56A RID: 107882
		public static RuntimeTypeHandle TypeHandle = typeof(Model).TypeHandle;

		// Token: 0x0401A56B RID: 107883
		private string name;
	}
}
