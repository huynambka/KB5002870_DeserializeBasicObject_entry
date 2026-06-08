using System;
using System.Resources;
using System.Security.Permissions;
using Microsoft.SharePoint;

namespace Microsoft.BusinessData
{
	// Token: 0x020037CA RID: 14282
	internal static class Resources
	{
		// Token: 0x1700A7BE RID: 42942
		// (get) Token: 0x060210F6 RID: 135414 RVA: 0x00B7B438 File Offset: 0x00B79638
		public static ResourceManager ResourceManager
		{
			[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
			get
			{
				if (Resources.resourceManager == null)
				{
					lock (Resources.syncRoot)
					{
						Resources.resourceManager = CoreResource._BusinessDataRM;
					}
				}
				return Resources.resourceManager;
			}
		}

		// Token: 0x0401ACA2 RID: 109730
		private static object syncRoot = new object();

		// Token: 0x0401ACA3 RID: 109731
		private static ResourceManager resourceManager;
	}
}
