using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001DD3 RID: 7635
	internal sealed class SPMigrationRecord : SPMigrationMappingData
	{
		// Token: 0x06012DFC RID: 77308 RVA: 0x00741A0C File Offset: 0x0073FC0C
		internal SPMigrationRecord(SPMigrationEntity entity)
			: base(entity.MigratedName)
		{
			if (entity == null)
			{
				ULS.SendTraceTag(20283781U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			if (entity.IncludesKey)
			{
				this.MigratedKey = entity.MigratedKey;
				this.IncludesKey = entity.IncludesKey;
				this.m_OldKey = entity.Key;
			}
			if (!SPPrincipalMigrator.AuthZenMigrationClaimsTitleUpdateKillSwitchEnabled() && !string.IsNullOrWhiteSpace(entity.MigratedTitle))
			{
				this.MigratedTitle = entity.MigratedTitle;
			}
			this.m_OldName = entity.Name;
			this.m_OldIsGroup = entity.IsGroup;
			if (!SPPrincipalMigrator.AuthZenMigrationMappingForEmailKillSwitchEnabled())
			{
				this.MigratedEmail = entity.MigratedEmail;
			}
		}

		// Token: 0x17005B25 RID: 23333
		// (get) Token: 0x06012DFD RID: 77309 RVA: 0x00741AC0 File Offset: 0x0073FCC0
		public string Name
		{
			get
			{
				return this.m_OldName;
			}
		}

		// Token: 0x17005B26 RID: 23334
		// (get) Token: 0x06012DFE RID: 77310 RVA: 0x00741AC8 File Offset: 0x0073FCC8
		public string Key
		{
			get
			{
				return this.m_OldKey;
			}
		}

		// Token: 0x17005B27 RID: 23335
		// (get) Token: 0x06012DFF RID: 77311 RVA: 0x00741AD0 File Offset: 0x0073FCD0
		internal bool IsGroup
		{
			get
			{
				return this.m_OldIsGroup;
			}
		}

		// Token: 0x0400C626 RID: 50726
		private bool m_OldIsGroup;

		// Token: 0x0400C627 RID: 50727
		private string m_OldName;

		// Token: 0x0400C628 RID: 50728
		private string m_OldKey;
	}
}
