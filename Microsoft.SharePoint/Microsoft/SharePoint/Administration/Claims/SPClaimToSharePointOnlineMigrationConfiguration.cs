using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B27 RID: 6951
	public sealed class SPClaimToSharePointOnlineMigrationConfiguration : SPFormsClaimMigrationConfiguration
	{
		// Token: 0x06011467 RID: 70759 RVA: 0x006B5ABA File Offset: 0x006B3CBA
		public SPClaimToSharePointOnlineMigrationConfiguration(Guid tenantId, Dictionary<Guid, Guid> farmIdMappings, HashSet<string> sourceEntitiesToSkip, Dictionary<string, SPMigrationMappingData> entityMappingData)
			: base("membership", "rolemanager", farmIdMappings, sourceEntitiesToSkip, entityMappingData)
		{
			if (Guid.Empty == tenantId)
			{
				throw new ArgumentException(null, "tenantId");
			}
			this.m_TenantId = tenantId;
			this.m_MigrateWindowsUsers = true;
		}

		// Token: 0x06011468 RID: 70760 RVA: 0x006B5AF8 File Offset: 0x006B3CF8
		public SPClaimToSharePointOnlineMigrationConfiguration(Guid tenantId, bool migrateWindowsUsers, string trustedLoginProviderNameForRegularUsers, string trustedLoginProviderNameForExternalUsers, Dictionary<Guid, Guid> farmIdMappings, HashSet<string> sourceEntitiesToSkip, Dictionary<string, SPMigrationMappingData> entityMappingData)
			: this(tenantId, farmIdMappings, sourceEntitiesToSkip, entityMappingData)
		{
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
			{
				ULS.SendTraceTag(8951075U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "This code is not enabled.");
				throw new InvalidOperationException();
			}
			this.m_MigrateWindowsUsers = migrateWindowsUsers;
			this.m_WindowsAllUserClaim = SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Windows, null);
			this.m_MigrateTrustedRegularUsers = !string.IsNullOrWhiteSpace(trustedLoginProviderNameForRegularUsers);
			this.m_TrustedLoginProviderNameForRegularUsers = trustedLoginProviderNameForRegularUsers;
			this.m_MigrateTrustedExternalUsers = !string.IsNullOrWhiteSpace(trustedLoginProviderNameForExternalUsers);
			this.m_TrustedLoginProviderNameForExternalUsers = trustedLoginProviderNameForExternalUsers;
		}

		// Token: 0x1700546A RID: 21610
		// (get) Token: 0x06011469 RID: 70761 RVA: 0x006B5B80 File Offset: 0x006B3D80
		public Guid TenantId
		{
			get
			{
				return this.m_TenantId;
			}
		}

		// Token: 0x1700546B RID: 21611
		// (get) Token: 0x0601146A RID: 70762 RVA: 0x006B5B88 File Offset: 0x006B3D88
		public bool MigrateWindowsEntities
		{
			get
			{
				if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
				{
					ULS.SendTraceTag(8951104U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "This code is not enabled.");
					throw new InvalidOperationException();
				}
				return this.m_MigrateWindowsUsers;
			}
		}

		// Token: 0x1700546C RID: 21612
		// (get) Token: 0x0601146B RID: 70763 RVA: 0x006B5BB8 File Offset: 0x006B3DB8
		internal SPClaim WindowsAllUserClaim
		{
			get
			{
				if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
				{
					ULS.SendTraceTag(8951105U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "This code is not enabled.");
					throw new InvalidOperationException();
				}
				SPClaim spclaim;
				if (this.m_WindowsAllUserClaim == null)
				{
					this.m_WindowsAllUserClaim = SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Windows, null);
					spclaim = this.m_WindowsAllUserClaim;
				}
				else
				{
					spclaim = this.m_WindowsAllUserClaim;
				}
				return spclaim;
			}
		}

		// Token: 0x1700546D RID: 21613
		// (get) Token: 0x0601146C RID: 70764 RVA: 0x006B5C1C File Offset: 0x006B3E1C
		public bool MigrateTrustedEntities
		{
			get
			{
				if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
				{
					ULS.SendTraceTag(8951106U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "This code is not enabled.");
					throw new InvalidOperationException();
				}
				return this.m_MigrateTrustedRegularUsers || this.m_MigrateTrustedExternalUsers;
			}
		}

		// Token: 0x1700546E RID: 21614
		// (get) Token: 0x0601146D RID: 70765 RVA: 0x006B5C64 File Offset: 0x006B3E64
		public bool MigrateTrustedRegularUsers
		{
			get
			{
				if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
				{
					ULS.SendTraceTag(8951107U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "This code is not enabled.");
					throw new InvalidOperationException();
				}
				return this.m_MigrateTrustedRegularUsers;
			}
		}

		// Token: 0x1700546F RID: 21615
		// (get) Token: 0x0601146E RID: 70766 RVA: 0x006B5CA1 File Offset: 0x006B3EA1
		public string TrustedLoginProviderNameForRegularUsers
		{
			get
			{
				if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
				{
					ULS.SendTraceTag(8951108U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "This code is not enabled.");
					throw new InvalidOperationException();
				}
				return this.m_TrustedLoginProviderNameForRegularUsers;
			}
		}

		// Token: 0x17005470 RID: 21616
		// (get) Token: 0x0601146F RID: 70767 RVA: 0x006B5CD4 File Offset: 0x006B3ED4
		internal SPClaim TrustedRegularUsersAllUserClaim
		{
			get
			{
				if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
				{
					ULS.SendTraceTag(8951109U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "This code is not enabled.");
					throw new InvalidOperationException();
				}
				SPClaim spclaim = null;
				if (this.m_MigrateTrustedRegularUsers)
				{
					if (this.m_TrustedRegularUsersAllUserClaim == null)
					{
						this.m_TrustedRegularUsersAllUserClaim = SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Trusted, this.m_TrustedLoginProviderNameForRegularUsers);
						spclaim = this.m_TrustedRegularUsersAllUserClaim;
					}
					else
					{
						spclaim = this.m_TrustedRegularUsersAllUserClaim;
					}
				}
				return spclaim;
			}
		}

		// Token: 0x17005471 RID: 21617
		// (get) Token: 0x06011470 RID: 70768 RVA: 0x006B5D44 File Offset: 0x006B3F44
		public bool MigrateTrustedExternalUsers
		{
			get
			{
				if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
				{
					ULS.SendTraceTag(8951110U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "This code is not enabled.");
					throw new InvalidOperationException();
				}
				return this.m_MigrateTrustedExternalUsers;
			}
		}

		// Token: 0x17005472 RID: 21618
		// (get) Token: 0x06011471 RID: 70769 RVA: 0x006B5D81 File Offset: 0x006B3F81
		public string TrustedLoginProviderNameForExternalUsers
		{
			get
			{
				if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
				{
					ULS.SendTraceTag(8951111U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "This code is not enabled.");
					throw new InvalidOperationException();
				}
				return this.m_TrustedLoginProviderNameForExternalUsers;
			}
		}

		// Token: 0x17005473 RID: 21619
		// (get) Token: 0x06011472 RID: 70770 RVA: 0x006B5DB4 File Offset: 0x006B3FB4
		internal SPClaim TrustedExternalUsersAllUserClaim
		{
			get
			{
				if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
				{
					ULS.SendTraceTag(8951112U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "This code is not enabled.");
					throw new InvalidOperationException();
				}
				SPClaim spclaim = null;
				if (this.m_MigrateTrustedExternalUsers)
				{
					if (this.m_TrustedExternalUsersAllUserClaim == null)
					{
						this.m_TrustedExternalUsersAllUserClaim = SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Trusted, this.m_TrustedLoginProviderNameForExternalUsers);
						spclaim = this.m_TrustedExternalUsersAllUserClaim;
					}
					else
					{
						spclaim = this.m_TrustedExternalUsersAllUserClaim;
					}
				}
				return spclaim;
			}
		}

		// Token: 0x17005474 RID: 21620
		// (get) Token: 0x06011473 RID: 70771 RVA: 0x006B5E24 File Offset: 0x006B4024
		internal bool ObjectIdMode
		{
			get
			{
				return this.m_ObjectIdMode;
			}
		}

		// Token: 0x06011474 RID: 70772 RVA: 0x006B5E3C File Offset: 0x006B403C
		public override SPMigrationMappingData GetMappingDataForEntity(SPMigrationEntity entity)
		{
			if (entity == null)
			{
				ULS.SendTraceTag(8951114U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			SPMigrationMappingData spmigrationMappingData = null;
			bool flag = false;
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
			{
				spmigrationMappingData = base.GetMappingDataForEntity(entity);
			}
			else if (entity.IncludesKey)
			{
				if (base.MappingData.ContainsKey(entity.Key))
				{
					ULS.SendTraceTag(16798423U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "The found a mapping for entity key value.");
					spmigrationMappingData = base.MappingData[entity.Key];
				}
				else if (entity.KeyClaim != null && base.MappingData.ContainsKey(entity.KeyClaim.Value))
				{
					ULS.SendTraceTag(16798424U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "The found a mapping for entity key claim value.");
					spmigrationMappingData = base.MappingData[entity.KeyClaim.Value];
				}
				else
				{
					ULS.SendTraceTag(16798425U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Did not find a mapping for entity.");
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				if (base.MappingData.ContainsKey(entity.Name))
				{
					ULS.SendTraceTag(16798426U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "The found a mapping for entity name value.");
					spmigrationMappingData = base.MappingData[entity.Name];
				}
				else if (entity.NameClaim != null && base.MappingData.ContainsKey(entity.NameClaim.Value))
				{
					ULS.SendTraceTag(16798427U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "The found a mapping for entity name claim value.");
					spmigrationMappingData = base.MappingData[entity.NameClaim.Value];
				}
				else
				{
					ULS.SendTraceTag(16798428U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Did not find a mapping for entity.");
					spmigrationMappingData = null;
				}
			}
			return spmigrationMappingData;
		}

		// Token: 0x0400B701 RID: 46849
		private static readonly Guid AuthZenMigrationAllowObjectIdMigration = new Guid("38808DD9-E62A-46FB-9F69-5C15007BD28B");

		// Token: 0x0400B702 RID: 46850
		private Guid m_TenantId;

		// Token: 0x0400B703 RID: 46851
		private bool m_MigrateWindowsUsers;

		// Token: 0x0400B704 RID: 46852
		private SPClaim m_WindowsAllUserClaim;

		// Token: 0x0400B705 RID: 46853
		private string m_TrustedLoginProviderNameForRegularUsers;

		// Token: 0x0400B706 RID: 46854
		private bool m_MigrateTrustedRegularUsers;

		// Token: 0x0400B707 RID: 46855
		private SPClaim m_TrustedRegularUsersAllUserClaim;

		// Token: 0x0400B708 RID: 46856
		private string m_TrustedLoginProviderNameForExternalUsers;

		// Token: 0x0400B709 RID: 46857
		private bool m_MigrateTrustedExternalUsers;

		// Token: 0x0400B70A RID: 46858
		private SPClaim m_TrustedExternalUsersAllUserClaim;

		// Token: 0x0400B70B RID: 46859
		private bool m_ObjectIdMode;
	}
}
