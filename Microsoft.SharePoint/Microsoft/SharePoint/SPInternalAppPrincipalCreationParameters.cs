using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020014C5 RID: 5317
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPInternalAppPrincipalCreationParameters
	{
		// Token: 0x0600D7D9 RID: 55257 RVA: 0x00551754 File Offset: 0x0054F954
		public SPInternalAppPrincipalCreationParameters(string appIdentifier, string displayName)
		{
			if (string.IsNullOrEmpty(appIdentifier))
			{
				throw new ArgumentNullException("appIdentifier");
			}
			if (string.IsNullOrEmpty(displayName))
			{
				throw new ArgumentNullException("displayName");
			}
			this.m_AppIdentifier = appIdentifier;
			this.m_DisplayName = displayName;
			this.m_ApplicationEndpointAuthorities = new List<string>();
			this.m_RedirectAddresses = new List<Uri>();
		}

		// Token: 0x17004216 RID: 16918
		// (get) Token: 0x0600D7DA RID: 55258 RVA: 0x005517B1 File Offset: 0x0054F9B1
		internal string AppIdentifier
		{
			get
			{
				return this.m_AppIdentifier;
			}
		}

		// Token: 0x17004217 RID: 16919
		// (get) Token: 0x0600D7DB RID: 55259 RVA: 0x005517B9 File Offset: 0x0054F9B9
		internal string DisplayName
		{
			get
			{
				return this.m_DisplayName;
			}
		}

		// Token: 0x17004218 RID: 16920
		// (get) Token: 0x0600D7DC RID: 55260 RVA: 0x005517C1 File Offset: 0x0054F9C1
		public List<string> ApplicationEndpointAuthorities
		{
			get
			{
				return this.m_ApplicationEndpointAuthorities;
			}
		}

		// Token: 0x17004219 RID: 16921
		// (get) Token: 0x0600D7DD RID: 55261 RVA: 0x005517C9 File Offset: 0x0054F9C9
		public List<Uri> RedirectAddresses
		{
			get
			{
				return this.m_RedirectAddresses;
			}
		}

		// Token: 0x04008821 RID: 34849
		private string m_AppIdentifier;

		// Token: 0x04008822 RID: 34850
		private string m_DisplayName;

		// Token: 0x04008823 RID: 34851
		private List<string> m_ApplicationEndpointAuthorities;

		// Token: 0x04008824 RID: 34852
		private List<Uri> m_RedirectAddresses;
	}
}
