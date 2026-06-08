using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001825 RID: 6181
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPImportContext
	{
		// Token: 0x0600FF77 RID: 65399 RVA: 0x006490B5 File Offset: 0x006472B5
		private SPImportContext()
		{
		}

		// Token: 0x17004E52 RID: 20050
		// (get) Token: 0x0600FF78 RID: 65400 RVA: 0x006490C0 File Offset: 0x006472C0
		public static SPImportContext Current
		{
			get
			{
				SPImportContext spimportContext = SPThreadContext.GetWithoutCreating<SPImportContext>();
				if (spimportContext == null)
				{
					spimportContext = new SPImportContext();
					SPThreadContext.Set<SPImportContext>(spimportContext);
				}
				return spimportContext;
			}
		}

		// Token: 0x17004E53 RID: 20051
		// (get) Token: 0x0600FF79 RID: 65401 RVA: 0x006490E3 File Offset: 0x006472E3
		// (set) Token: 0x0600FF7A RID: 65402 RVA: 0x006490EB File Offset: 0x006472EB
		public SPDeploymentStatus Status
		{
			get
			{
				return this.m_DeploymentStatus;
			}
			internal set
			{
				this.m_DeploymentStatus = value;
			}
		}

		// Token: 0x17004E54 RID: 20052
		// (get) Token: 0x0600FF7B RID: 65403 RVA: 0x006490F4 File Offset: 0x006472F4
		// (set) Token: 0x0600FF7C RID: 65404 RVA: 0x006490FC File Offset: 0x006472FC
		public bool IsRunning
		{
			get
			{
				return this.m_IsRunning;
			}
			internal set
			{
				this.m_IsRunning = value;
			}
		}

		// Token: 0x17004E55 RID: 20053
		// (get) Token: 0x0600FF7D RID: 65405 RVA: 0x00649105 File Offset: 0x00647305
		// (set) Token: 0x0600FF7E RID: 65406 RVA: 0x0064910D File Offset: 0x0064730D
		public bool FixingBrokenLookups
		{
			get
			{
				return this.m_FixingBrokenLookups;
			}
			internal set
			{
				this.m_FixingBrokenLookups = value;
			}
		}

		// Token: 0x17004E56 RID: 20054
		// (get) Token: 0x0600FF7F RID: 65407 RVA: 0x00649116 File Offset: 0x00647316
		// (set) Token: 0x0600FF80 RID: 65408 RVA: 0x0064911E File Offset: 0x0064731E
		public bool RetainObjectIdentity
		{
			get
			{
				return this.m_RetainObjectIdentity;
			}
			internal set
			{
				this.m_RetainObjectIdentity = value;
			}
		}

		// Token: 0x04009D8B RID: 40331
		private const string s_CallContextCache = "SP_CALL_MIGRATION_CONTEXT_CACHE";

		// Token: 0x04009D8C RID: 40332
		private SPDeploymentStatus m_DeploymentStatus;

		// Token: 0x04009D8D RID: 40333
		private bool m_IsRunning;

		// Token: 0x04009D8E RID: 40334
		private bool m_FixingBrokenLookups;

		// Token: 0x04009D8F RID: 40335
		private bool m_RetainObjectIdentity;
	}
}
