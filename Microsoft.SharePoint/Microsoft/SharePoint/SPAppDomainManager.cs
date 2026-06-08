using System;
using System.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001262 RID: 4706
	internal class SPAppDomainManager : AppDomainManager
	{
		// Token: 0x170037B4 RID: 14260
		// (get) Token: 0x0600BA8F RID: 47759 RVA: 0x004BC1C7 File Offset: 0x004BA3C7
		public override HostSecurityManager HostSecurityManager
		{
			get
			{
				return this.hostSecurityManager;
			}
		}

		// Token: 0x04006DEF RID: 28143
		private SPHostSecurityManager hostSecurityManager = new SPHostSecurityManager();
	}
}
