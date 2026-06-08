using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200079C RID: 1948
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPClientCallableProxyLibrary : SPAutoSerializingObject
	{
		// Token: 0x170014C3 RID: 5315
		// (get) Token: 0x06004BAB RID: 19371 RVA: 0x0024D170 File Offset: 0x0024B370
		// (set) Token: 0x06004BAC RID: 19372 RVA: 0x0024D178 File Offset: 0x0024B378
		public string AssemblyName
		{
			get
			{
				return this.m_assemblyName;
			}
			set
			{
				this.m_assemblyName = value;
			}
		}

		// Token: 0x170014C4 RID: 5316
		// (get) Token: 0x06004BAD RID: 19373 RVA: 0x0024D181 File Offset: 0x0024B381
		// (set) Token: 0x06004BAE RID: 19374 RVA: 0x0024D189 File Offset: 0x0024B389
		public bool SupportAppAuthentication
		{
			get
			{
				return this.m_supportAppAuth;
			}
			set
			{
				this.m_supportAppAuth = value;
			}
		}

		// Token: 0x04002EC1 RID: 11969
		[Persisted]
		private string m_assemblyName;

		// Token: 0x04002EC2 RID: 11970
		[Persisted]
		private bool m_supportAppAuth;
	}
}
