using System;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F55 RID: 8021
	[Serializable]
	internal class SPUserCodeRemoteExecutionContext : SPUserCodeExecutionContext
	{
		// Token: 0x17005FB7 RID: 24503
		// (get) Token: 0x06013D84 RID: 81284 RVA: 0x007B0E20 File Offset: 0x007AF020
		// (set) Token: 0x06013D85 RID: 81285 RVA: 0x007B0E28 File Offset: 0x007AF028
		public string AssemblyName
		{
			get
			{
				return this.assemblyName;
			}
			set
			{
				this.assemblyName = value;
			}
		}

		// Token: 0x17005FB8 RID: 24504
		// (get) Token: 0x06013D86 RID: 81286 RVA: 0x007B0E31 File Offset: 0x007AF031
		// (set) Token: 0x06013D87 RID: 81287 RVA: 0x007B0E39 File Offset: 0x007AF039
		public string TypeName
		{
			get
			{
				return this.typeName;
			}
			set
			{
				this.typeName = value;
			}
		}

		// Token: 0x0400CF9C RID: 53148
		private string assemblyName;

		// Token: 0x0400CF9D RID: 53149
		private string typeName;
	}
}
