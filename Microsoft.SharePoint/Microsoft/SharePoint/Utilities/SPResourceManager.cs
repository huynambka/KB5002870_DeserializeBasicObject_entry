using System;
using System.Reflection;
using System.Resources;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020A5 RID: 8357
	public class SPResourceManager : ResourceManager
	{
		// Token: 0x0601488B RID: 84107 RVA: 0x007F3B95 File Offset: 0x007F1D95
		public SPResourceManager(string baseName, Assembly assembly)
			: base(baseName, assembly)
		{
		}
	}
}
