using System;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B2A RID: 6954
	internal sealed class SPClaimMigrationForTenantGroups : SPFormsClaimMigration
	{
		// Token: 0x0601148F RID: 70799 RVA: 0x006B78BA File Offset: 0x006B5ABA
		public SPClaimMigrationForTenantGroups(SPClaimMigrationForTenantGroupsConfiguration configuration)
			: base(configuration)
		{
		}

		// Token: 0x17005477 RID: 21623
		// (get) Token: 0x06011490 RID: 70800 RVA: 0x006B78C3 File Offset: 0x006B5AC3
		private new SPClaimMigrationForTenantGroupsConfiguration Configuration
		{
			get
			{
				return base.Configuration as SPClaimMigrationForTenantGroupsConfiguration;
			}
		}

		// Token: 0x06011491 RID: 70801 RVA: 0x006B78D0 File Offset: 0x006B5AD0
		private SPMigrateEntityCallbackResult ConvertSecurityGroupWithMappedValue2(SPClaimMigrationContext context, SPMigrationMappingData mappedValues, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(18695517U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (mappedValues == null)
			{
				ULS.SendTraceTag(18695518U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Mapping data is null.");
				throw new ArgumentNullException("mappedValues");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(18695519U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			if (!base.IsFormsClaimsRole(context, entity) && !this.IsGroupIdClaim(entity))
			{
				ULS.SendTraceTag(18695520U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The supplied 'entity' is not an expected type. Entity: '{0}'.", new object[] { entity.LogString() });
				throw new ArgumentException(null, "entity");
			}
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult;
			if (!this.IsValidMappingEntity(mappedValues))
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
				ULS.SendTraceTag(18695521U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Migration data for security group does not appear to be valid. {0}, {1}", new object[]
				{
					entity.LogString(),
					mappedValues.LogString()
				});
			}
			else if (mappedValues.MigratedNameClaim != null && mappedValues.IncludesKey && mappedValues.MigratedKeyClaim != null)
			{
				entity.MigratedName = mappedValues.MigratedName;
				if (entity.IncludesKey)
				{
					entity.MigratedKey = mappedValues.MigratedKey;
				}
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
				ULS.SendTraceTag(18695522U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Successfully migrated windows claim security group to sharepoint online role claim. {0}, {1}", new object[]
				{
					entity.LogString(),
					mappedValues.LogString()
				});
			}
			else if (mappedValues.MigratedNameClaim == null && mappedValues.IncludesKey && mappedValues.MigratedKeyClaim == null)
			{
				entity.MigratedName = this.GetEncodedGroupClaim(mappedValues.MigratedName);
				if (entity.IncludesKey)
				{
					entity.MigratedKey = this.GetEncodedGroupClaim(mappedValues.MigratedKey);
				}
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
				ULS.SendTraceTag(18695523U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Successfully migrated windows claim security group to sharepoint online role claim. {0}, {1}", new object[]
				{
					entity.LogString(),
					mappedValues.LogString()
				});
			}
			else
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
				ULS.SendTraceTag(18695552U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Migration data for security group does not appear to be valid. {0}, {1}", new object[]
				{
					entity.LogString(),
					mappedValues.LogString()
				});
			}
			return spmigrateEntityCallbackResult;
		}

		// Token: 0x06011492 RID: 70802 RVA: 0x006B7AFC File Offset: 0x006B5CFC
		private string GetEncodedGroupClaim(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				ULS.SendTraceTag(18695553U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Supplied value was null or empty. Input: '{0}'.", new object[] { value ?? "Null" });
				throw new ArgumentNullException("value");
			}
			Guid guid = default(Guid);
			string text;
			if (Guid.TryParse(value, out guid))
			{
				SPClaim spclaim = new SPClaim(SPClaimTypes.GroupObjectId, value, SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.ClaimProvider, SPClaimMigrationForTenantGroups.s_TenantClaimProviderIssuer));
				text = spclaim.ToEncodedString();
				ULS.SendTraceTag(18695554U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Created group ID claim from mapped value. Input: '{0}', Claim: '{1}'.", new object[] { value, text });
			}
			else
			{
				SPClaim spclaim2 = new SPClaim(SPFormsClaimProvider.FormsRoleClaimType, value, SPFormsClaimProvider.FormsRoleClaimValueType, this.FormsRoleOriginalIssuer);
				text = spclaim2.ToEncodedString();
				ULS.SendTraceTag(18695555U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Created group SID claim from mapped value. Input: '{0}', Claim: '{1}'.", new object[] { value, text });
			}
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(18695556U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Resulting encoded claim is null or empty. Input: '{0}', Result: '{1}'.", new object[]
				{
					value,
					text ?? "Null"
				});
				throw new InvalidOperationException("GetEncodedGroupClaim has a null or empty result.");
			}
			return text;
		}

		// Token: 0x06011493 RID: 70803 RVA: 0x006B7C3D File Offset: 0x006B5E3D
		internal static string GetTenantClaimProviderIssuerName()
		{
			return SPClaimMigrationForTenantGroups.s_TenantClaimProviderIssuer;
		}

		// Token: 0x06011494 RID: 70804 RVA: 0x006B7C44 File Offset: 0x006B5E44
		private bool IsGroupIdClaim(SPMigrationEntity entity)
		{
			if (entity == null)
			{
				ULS.SendTraceTag(18695557U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "'entity' is null.");
				throw new ArgumentNullException("entity");
			}
			bool flag = false;
			if (entity.NameClaim == null)
			{
				ULS.SendTraceTag(18695558U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Supplied 'entity' has a null NameClaim member. Entity: '{0}'.", new object[] { entity.LogString() });
			}
			else if (!SPClaimTypes.Equals(SPClaimTypes.GroupObjectId, entity.NameClaim.ClaimType))
			{
				ULS.SendTraceTag(18695559U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Supplied 'entity' NameClaim is not a group object ID. Entity: '{0}'.", new object[] { entity.LogString() });
			}
			else
			{
				ULS.SendTraceTag(18695560U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Supplied 'entity' NameClaim is a group object ID. Now checking key. Entity: '{0}'.", new object[] { entity.LogString() });
				if (entity.IncludesKey)
				{
					if (entity.KeyClaim == null)
					{
						ULS.SendTraceTag(18695561U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Supplied 'entity' has a null KeyClaim but non-null NameClaim!");
					}
					else if (!string.Equals(entity.Name, entity.Key, StringComparison.OrdinalIgnoreCase))
					{
						ULS.SendTraceTag(18695562U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Name and Key are not equal!");
					}
					else
					{
						flag = true;
						ULS.SendTraceTag(18695563U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Name and Key are both group object IDs.");
					}
				}
				else
				{
					flag = true;
					ULS.SendTraceTag(18695564U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Supplied 'entity' does not have a key, so entity is a group object ID.");
				}
			}
			return flag;
		}

		// Token: 0x06011495 RID: 70805 RVA: 0x006B7D9C File Offset: 0x006B5F9C
		private bool IsValidSharePointOnlineGroupIdentifier(string value)
		{
			bool flag = false;
			Guid guid;
			if (this.IsSecurityIdentifier(value) || Guid.TryParse(value, out guid))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x06011496 RID: 70806 RVA: 0x006B7DC4 File Offset: 0x006B5FC4
		private bool IsSecurityIdentifier(string value)
		{
			bool flag = false;
			try
			{
				new SecurityIdentifier(value);
				flag = true;
			}
			catch
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06011497 RID: 70807 RVA: 0x006B7DF4 File Offset: 0x006B5FF4
		private bool IsValidSecurityGroupClaim(SPClaim claim)
		{
			if (claim == null)
			{
				ULS.SendTraceTag(6961280U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The claim is null.");
				throw new ArgumentNullException("claim");
			}
			bool flag = false;
			if (SPClaimTypes.Equals(claim.ClaimType, SPFormsClaimProvider.FormsRoleClaimType) && SPClaimValueTypes.Equals(claim.ValueType, SPFormsClaimProvider.FormsRoleClaimValueType) && SPOriginalIssuers.Equals(claim.OriginalIssuer, this.FormsRoleOriginalIssuer) && this.IsValidSharePointOnlineGroupIdentifier(claim.Value))
			{
				flag = true;
			}
			else if (SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.GroupObjectId) && SPClaimValueTypes.Equals(claim.ValueType, SPClaimValueTypes.String) && SPOriginalIssuers.Equals(claim.OriginalIssuer, SPOriginalIssuers.Format(SPOriginalIssuerType.ClaimProvider, SPClaimMigrationForTenantGroups.s_TenantClaimProviderIssuer)) && this.IsValidSharePointOnlineGroupIdentifier(claim.Value))
			{
				flag = true;
				ULS.SendTraceTag(18695565U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "The claim is a group object ID. Claim: '{0}'.", new object[] { claim.ToEncodedString() });
			}
			return flag;
		}

		// Token: 0x06011498 RID: 70808 RVA: 0x006B7EE8 File Offset: 0x006B60E8
		private bool IsValidMappingEntity(SPMigrationMappingData mappingEntity)
		{
			if (mappingEntity == null)
			{
				throw new ArgumentNullException("mappingEntity");
			}
			return (mappingEntity.MigratedNameClaim != null && this.IsValidSecurityGroupClaim(mappingEntity.MigratedNameClaim) && mappingEntity.IncludesKey && mappingEntity.MigratedKeyClaim != null && this.IsValidSecurityGroupClaim(mappingEntity.MigratedKeyClaim)) || (mappingEntity.MigratedNameClaim == null && this.IsValidSharePointOnlineGroupIdentifier(mappingEntity.MigratedName) && mappingEntity.IncludesKey && mappingEntity.MigratedKeyClaim == null && this.IsValidSharePointOnlineGroupIdentifier(mappingEntity.MigratedKey));
		}

		// Token: 0x06011499 RID: 70809 RVA: 0x006B7F78 File Offset: 0x006B6178
		public override bool IntializaForWebApplication(SPWebApplication webApplication)
		{
			if (null == webApplication)
			{
				throw new ArgumentNullException("webApplication");
			}
			bool flag = true;
			if (!base.IntializaForWebApplication(webApplication))
			{
				ULS.SendTraceTag(6961281U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Migrator initialization failed. WebApplication: '{0}'.", new object[] { webApplication.Id });
			}
			else if (!webApplication.UseClaimsAuthentication)
			{
				ULS.SendTraceTag(6961282U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "WebApplication is not in claims mode. SPWebApplicaiton: '{0}'.", new object[] { webApplication.Id });
				flag = false;
			}
			else
			{
				ULS.SendTraceTag(6961283U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Successfully intialized for migration of web applicaiton. WebApplication: '{0}'", new object[] { webApplication.Id });
				flag = true;
				base.WebApplication = webApplication;
			}
			return flag;
		}

		// Token: 0x0601149A RID: 70810 RVA: 0x006B8040 File Offset: 0x006B6240
		protected override bool IsAlreadyMigrated(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6961284U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6961285U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			return base.IsFormsClaimsUser(context, entity) || (!base.IsFormsClaimsRole(context, entity) && !this.IsGroupIdClaim(entity));
		}

		// Token: 0x0601149B RID: 70811 RVA: 0x006B80C4 File Offset: 0x006B62C4
		protected override bool IsEntitySupportedForMigration(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			return false;
		}

		// Token: 0x0601149C RID: 70812 RVA: 0x006B80D4 File Offset: 0x006B62D4
		protected override bool IsEntityToBeIgnored(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6961286U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6961287U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			return base.IsFormsClaimsUser(context, entity) || !base.IsFormsClaimsRole(context, entity);
		}

		// Token: 0x0601149D RID: 70813 RVA: 0x006B814A File Offset: 0x006B634A
		protected override SPMigrateEntityCallbackResult ConvertSupportedEntity(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			ULS.SendTraceTag(6961288U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Called ConvertSupportedEntity but this migrator doesn't support migrating things.");
			throw new NotSupportedException();
		}

		// Token: 0x0601149E RID: 70814 RVA: 0x006B8168 File Offset: 0x006B6368
		protected override SPMigrateEntityCallbackResult ConvertAllUserClaim(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			return SPMigrateEntityCallbackResult.Skipped;
		}

		// Token: 0x0601149F RID: 70815 RVA: 0x006B8178 File Offset: 0x006B6378
		protected override SPMigrateEntityCallbackResult ConvertFarmClaim(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			return SPMigrateEntityCallbackResult.Skipped;
		}

		// Token: 0x060114A0 RID: 70816 RVA: 0x006B8188 File Offset: 0x006B6388
		private SPMigrateEntityCallbackResult ConvertSecurityGroupWithMappedValue(SPClaimMigrationContext context, SPMigrationMappingData mappedValues, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6961289U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6961290U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			if (mappedValues == null)
			{
				throw new ArgumentNullException("mappedValues");
			}
			if (!base.IsFormsClaimsRole(context, entity))
			{
				throw new ArgumentException(null, "entity");
			}
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult;
			if (!this.IsValidMappingEntity(mappedValues))
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
				ULS.SendTraceTag(6961291U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Migration data for security group does not appear to be valid. {0}, {1}", new object[]
				{
					entity.LogString(),
					mappedValues.LogString()
				});
			}
			else if (mappedValues.MigratedNameClaim != null && mappedValues.IncludesKey && mappedValues.MigratedKeyClaim != null)
			{
				entity.MigratedName = mappedValues.MigratedName;
				if (entity.IncludesKey)
				{
					entity.MigratedKey = mappedValues.MigratedKey;
				}
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
				ULS.SendTraceTag(6961292U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Successfully migrated windows claim security group to sharepoint online role claim. {0}, {1}", new object[]
				{
					entity.LogString(),
					mappedValues.LogString()
				});
			}
			else if (mappedValues.MigratedNameClaim == null && mappedValues.IncludesKey && mappedValues.MigratedKeyClaim == null)
			{
				SPClaim spclaim = new SPClaim(SPFormsClaimProvider.FormsRoleClaimType, mappedValues.MigratedName, SPFormsClaimProvider.FormsRoleClaimValueType, this.FormsRoleOriginalIssuer);
				entity.MigratedName = spclaim.ToEncodedString();
				if (entity.IncludesKey)
				{
					SPClaim spclaim2 = new SPClaim(SPFormsClaimProvider.FormsRoleClaimType, mappedValues.MigratedKey, SPFormsClaimProvider.FormsRoleClaimValueType, this.FormsRoleOriginalIssuer);
					entity.MigratedKey = spclaim2.ToEncodedString();
				}
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
				ULS.SendTraceTag(6961293U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Successfully migrated windows claim security group to sharepoint online role claim. {0}, {1}", new object[]
				{
					entity.LogString(),
					mappedValues.LogString()
				});
			}
			else
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
				ULS.SendTraceTag(6961294U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Migration data for security group does not appear to be valid. {0}, {1}", new object[]
				{
					entity.LogString(),
					mappedValues.LogString()
				});
			}
			return spmigrateEntityCallbackResult;
		}

		// Token: 0x060114A1 RID: 70817 RVA: 0x006B83A4 File Offset: 0x006B65A4
		protected override SPMigrateEntityCallbackResult ConvertMappedEntity(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6961295U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6961296U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			SPMigrationMappingData mappingDataForEntity = this.Configuration.GetMappingDataForEntity(entity);
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult;
			if (mappingDataForEntity == null)
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
				ULS.SendTraceTag(6961297U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Couldn't find mapping. {0}", new object[] { entity.LogString() });
			}
			else if (entity.NameClaim == null)
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
				ULS.SendTraceTag(6961298U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity name claim so failing. {0}", new object[] { entity.LogString() });
			}
			else if (entity.IncludesKey && entity.KeyClaim == null)
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
				ULS.SendTraceTag(6961299U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity key claim so failing. {0}", new object[] { entity.LogString() });
			}
			else if (entity.IncludesKey && entity.IncludesKey != mappingDataForEntity.IncludesKey)
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
				ULS.SendTraceTag(6961300U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Entity has key data but migration data does not so can't migrate entity. {0}, {1}", new object[]
				{
					entity.LogString(),
					mappingDataForEntity.LogString()
				});
			}
			else if (!base.IsFormsClaimsRole(context, entity) && !this.IsGroupIdClaim(entity))
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
				ULS.SendTraceTag(18695566U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Entity is neither a role nor a group ID claim. {0}, {1}", new object[]
				{
					entity.LogString(),
					mappingDataForEntity.LogString()
				});
			}
			else
			{
				spmigrateEntityCallbackResult = this.ConvertSecurityGroupWithMappedValue2(context, mappingDataForEntity, entity);
			}
			return spmigrateEntityCallbackResult;
		}

		// Token: 0x0400B711 RID: 46865
		private static readonly string s_TenantClaimProviderIssuer = "Tenant";
	}
}
