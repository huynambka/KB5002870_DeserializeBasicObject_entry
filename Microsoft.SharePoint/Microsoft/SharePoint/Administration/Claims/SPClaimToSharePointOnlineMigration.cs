using System;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B28 RID: 6952
	public sealed class SPClaimToSharePointOnlineMigration : SPFormsClaimMigration
	{
		// Token: 0x06011476 RID: 70774 RVA: 0x006B600B File Offset: 0x006B420B
		public SPClaimToSharePointOnlineMigration(SPClaimToSharePointOnlineMigrationConfiguration configuration)
			: base(configuration)
		{
		}

		// Token: 0x17005475 RID: 21621
		// (get) Token: 0x06011477 RID: 70775 RVA: 0x006B6014 File Offset: 0x006B4214
		private new SPClaimToSharePointOnlineMigrationConfiguration Configuration
		{
			get
			{
				return base.Configuration as SPClaimToSharePointOnlineMigrationConfiguration;
			}
		}

		// Token: 0x17005476 RID: 21622
		// (get) Token: 0x06011478 RID: 70776 RVA: 0x006B6021 File Offset: 0x006B4221
		protected override bool UseUserKey
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06011479 RID: 70777 RVA: 0x006B6024 File Offset: 0x006B4224
		public override bool IntializaForWebApplication(SPWebApplication webApplication)
		{
			if (null == webApplication)
			{
				ULS.SendTraceTag(6943873U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The webApplication is null.");
				throw new ArgumentNullException("webApplication");
			}
			bool flag;
			if (!webApplication.UseClaimsAuthentication)
			{
				ULS.SendTraceTag(5325982U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "WebApplication is not in claims mode. SPWebApplicaiton: '{0}'.", new object[] { webApplication.Id });
				flag = false;
			}
			else
			{
				ULS.SendTraceTag(5325983U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Successfully intialized for migration of web applicaiton. WebApplication: '{0}'.", new object[] { webApplication.Id });
				flag = true;
				base.WebApplication = webApplication;
			}
			return flag;
		}

		// Token: 0x0601147A RID: 70778 RVA: 0x006B60CC File Offset: 0x006B42CC
		protected override bool IsAlreadyMigrated(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943874U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943875U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			bool flag;
			if (base.IsFormsClaimsUser(context, entity) || base.IsFormsClaimsRole(context, entity))
			{
				flag = true;
				ULS.SendTraceTag(8951115U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity is already migrated. {0}, AlreadyMigrated: '{1}'.", new object[]
				{
					entity.LogString(),
					flag
				});
			}
			else
			{
				flag = false;
				ULS.SendTraceTag(8951116U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity is NOT already migrated. {0}, AlreadyMigrated: '{1}'.", new object[]
				{
					entity.LogString(),
					flag
				});
			}
			return flag;
		}

		// Token: 0x0601147B RID: 70779 RVA: 0x006B61A4 File Offset: 0x006B43A4
		protected override bool IsEntitySupportedForMigration(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943876U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943877U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			return false;
		}

		// Token: 0x0601147C RID: 70780 RVA: 0x006B61FC File Offset: 0x006B43FC
		private bool IsMappedEntityV1(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943878U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943879U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			return this.IsWindowsClaimsEntity(entity) && base.IsMappedEntity(context, entity);
		}

		// Token: 0x0601147D RID: 70781 RVA: 0x006B626C File Offset: 0x006B446C
		protected override bool IsMappedEntity(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			bool flag;
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
			{
				flag = this.IsMappedEntityV1(context, entity);
			}
			else
			{
				flag = this.IsMappedEntityV2(context, entity);
			}
			return flag;
		}

		// Token: 0x0601147E RID: 70782 RVA: 0x006B629C File Offset: 0x006B449C
		protected override bool IsEntityAllUserClaim(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			bool flag;
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
			{
				flag = base.IsEntityAllUserClaim(context, entity);
			}
			else
			{
				flag = this.IsEntityAllUserClaimV2(context, entity);
			}
			return flag;
		}

		// Token: 0x0601147F RID: 70783 RVA: 0x006B62CC File Offset: 0x006B44CC
		protected override SPMigrateEntityCallbackResult ConvertSupportedEntity(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			ULS.SendTraceTag(5895395U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Called ConvertSupportedEntity which isn't supported for online migration. {0}.", new object[] { entity.LogString() });
			return spmigrateEntityCallbackResult;
		}

		// Token: 0x06011480 RID: 70784 RVA: 0x006B6304 File Offset: 0x006B4504
		private SPMigrateEntityCallbackResult ConvertWindowsUserToMappedValue(SPClaimMigrationContext context, SPMigrationMappingData mappedValues, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943880U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943881U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			if (mappedValues == null)
			{
				throw new ArgumentNullException("mappedValues");
			}
			if (!this.IsWindowsClaimsUser(entity))
			{
				throw new ArgumentException(null, "entity");
			}
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult;
			if (entity.NameClaim == null)
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
				ULS.SendTraceTag(5895424U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity name claim so failing. {0}.", new object[] { entity.LogString() });
			}
			else if (entity.IncludesKey && entity.KeyClaim == null)
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
				ULS.SendTraceTag(5895425U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity key claim so failing. {0}.", new object[] { entity.LogString() });
			}
			else
			{
				SPClaim spclaim = new SPClaim(SPFormsClaimProvider.FormsUserClaimType, mappedValues.MigratedName, SPFormsClaimProvider.FormsUserClaimValueType, this.FormsUserOriginalIssuer);
				entity.MigratedName = spclaim.ToEncodedString();
				if (entity.IncludesKey)
				{
					SPClaim spclaim2 = new SPClaim(SPClaimTypes.ProviderUserKey, mappedValues.MigratedKey, SPClaimValueTypes.String, this.FormsUserOriginalIssuer);
					string text = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(spclaim2.ClaimType, spclaim2.Value, spclaim2.ValueType, spclaim2.OriginalIssuer);
					entity.MigratedKey = SPUtility.FormatAccountName("i", text);
				}
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
				ULS.SendTraceTag(5325984U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Successfully migrated windows claim user to sharepoint online user. {0}, {1}.", new object[]
				{
					entity.LogString(),
					mappedValues.LogString()
				});
			}
			return spmigrateEntityCallbackResult;
		}

		// Token: 0x06011481 RID: 70785 RVA: 0x006B64B0 File Offset: 0x006B46B0
		private SPMigrateEntityCallbackResult ConvertWindowsSecurityGroupToMappedValue(SPClaimMigrationContext context, SPMigrationMappingData mappedValues, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943882U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943883U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			if (mappedValues == null)
			{
				ULS.SendTraceTag(8951117U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The mappedValues is null.");
				throw new ArgumentNullException("mappedValues");
			}
			if (!this.IsWindowsClaimsSecurityGroup(entity))
			{
				ULS.SendTraceTag(8951118U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is not a windows security group.");
				throw new ArgumentException(null, "entity");
			}
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			if (entity.NameClaim == null)
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
				ULS.SendTraceTag(5895426U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity name claim so failing. {0}.", new object[] { entity.LogString() });
			}
			else if (entity.IncludesKey && entity.KeyClaim == null)
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
				ULS.SendTraceTag(5895427U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity key claim so failing. {0}.", new object[] { entity.LogString() });
			}
			else if (SPKillSwitch.IsActivated(SPClaimToSharePointOnlineMigration.AuthZenMigrationAllowObjectIdMigration, "5/5/2018", "Auth migration to object id.") || (!SPKillSwitch.IsActivated(SPClaimToSharePointOnlineMigration.AuthZenMigrationAllowObjectIdMigration, "5/5/2018", "Auth migration to object id.") && !this.Configuration.ObjectIdMode))
			{
				bool flag = true;
				try
				{
					new SecurityIdentifier(mappedValues.MigratedName);
					if (mappedValues.IncludesKey)
					{
						new SecurityIdentifier(mappedValues.MigratedKey);
					}
				}
				catch (Exception)
				{
					ULS.SendTraceTag(5325985U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Migration data for security group does not appear to be a valid SID. {0}, {1}.", new object[]
					{
						entity.LogString(),
						mappedValues.LogString()
					});
					flag = false;
					spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
				}
				if (flag)
				{
					SPClaim spclaim = new SPClaim(SPFormsClaimProvider.FormsRoleClaimType, mappedValues.MigratedName, SPFormsClaimProvider.FormsRoleClaimValueType, this.FormsRoleOriginalIssuer);
					entity.MigratedName = spclaim.ToEncodedString();
					if (entity.IncludesKey)
					{
						SPClaim spclaim2 = new SPClaim(SPFormsClaimProvider.FormsRoleClaimType, mappedValues.MigratedKey, SPFormsClaimProvider.FormsRoleClaimValueType, this.FormsRoleOriginalIssuer);
						entity.MigratedKey = spclaim2.ToEncodedString();
					}
					spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
					ULS.SendTraceTag(5325986U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Successfully migrated windows claim security group to sharepoint online role claim. {0}, {1}.", new object[]
					{
						entity.LogString(),
						mappedValues.LogString()
					});
				}
			}
			else
			{
				bool flag2 = true;
				Guid empty = Guid.Empty;
				try
				{
					if (!Guid.TryParse(mappedValues.MigratedName, out empty))
					{
						flag2 = false;
					}
					if (mappedValues.IncludesKey && !Guid.TryParse(mappedValues.MigratedKey, out empty))
					{
						flag2 = false;
					}
				}
				catch (Exception)
				{
					ULS.SendTraceTag(37246535U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Migration data for security group does not appear to be a valid GUID. {0}, {1}.", new object[]
					{
						entity.LogString(),
						mappedValues.LogString()
					});
					flag2 = false;
					spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
				}
				if (flag2)
				{
					SPClaim spclaim3 = new SPClaim(SPClaimTypes.GroupObjectId, mappedValues.MigratedName.ToString(), SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.ClaimProvider, "Tenant"));
					entity.MigratedName = spclaim3.ToEncodedString();
					if (entity.IncludesKey)
					{
						SPClaim spclaim4 = new SPClaim(SPClaimTypes.GroupObjectId, mappedValues.MigratedKey.ToString(), SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.ClaimProvider, "Tenant"));
						entity.MigratedKey = spclaim4.ToEncodedString();
					}
					spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
					ULS.SendTraceTag(37246536U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Successfully migrated windows claim security group to sharepoint online role claim. {0}, {1}.", new object[]
					{
						entity.LogString(),
						mappedValues.LogString()
					});
				}
			}
			return spmigrateEntityCallbackResult;
		}

		// Token: 0x06011482 RID: 70786 RVA: 0x006B6850 File Offset: 0x006B4A50
		protected override SPMigrateEntityCallbackResult ConvertMappedEntity(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943884U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943885U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			SPMigrationMappingData mappingDataForEntity = this.Configuration.GetMappingDataForEntity(entity);
			string text = null;
			bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline);
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult;
			if (mappingDataForEntity == null)
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
				ULS.SendTraceTag(5325987U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Couldn't find mapping. {0}.", new object[] { entity.LogString() });
			}
			else if (entity.IncludesKey && entity.IncludesKey != mappingDataForEntity.IncludesKey)
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
				ULS.SendTraceTag(5632028U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Entity has key data but migration data does not so can't migrate entity. {0}, {1}.", new object[]
				{
					entity.LogString(),
					mappingDataForEntity.LogString()
				});
			}
			else if (this.IsWindowsClaimsSecurityGroup(entity))
			{
				spmigrateEntityCallbackResult = this.ConvertWindowsSecurityGroupToMappedValue(context, mappingDataForEntity, entity);
			}
			else if (this.IsWindowsClaimsUser(entity))
			{
				if (!flag)
				{
					spmigrateEntityCallbackResult = this.ConvertWindowsUserToMappedValue(context, mappingDataForEntity, entity);
				}
				else
				{
					spmigrateEntityCallbackResult = this.ConvertUserToMappedValue(context, mappingDataForEntity, entity);
				}
			}
			else if (flag && this.IsTrustedClaimsNonUser(entity, out text))
			{
				spmigrateEntityCallbackResult = this.ConvertTrustedNonUserToMappedValue(context, mappingDataForEntity, entity);
			}
			else if (flag && this.IsTrustedClaimsUser(entity, out text))
			{
				spmigrateEntityCallbackResult = this.ConvertUserToMappedValue(context, mappingDataForEntity, entity);
			}
			else
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
				ULS.SendTraceTag(5326016U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Mapped entity is of unknown type so we did not migrate it. {0}.", new object[] { entity.LogString() });
			}
			return spmigrateEntityCallbackResult;
		}

		// Token: 0x06011483 RID: 70787 RVA: 0x006B69E4 File Offset: 0x006B4BE4
		private SPMigrateEntityCallbackResult ConvertAllUserClaimV1(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943886U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943887U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			SPClaim spclaim = SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Windows, null);
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult;
			if (entity.IncludesKey && entity.KeyClaim == null)
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
				ULS.SendTraceTag(5326017U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity key claim so failing. {0}.", new object[] { entity.LogString() });
			}
			else if (entity.Name == null)
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
				ULS.SendTraceTag(5326018U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity name claim so failing. {0}.", new object[] { entity.LogString() });
			}
			else if (entity.IncludesKey && !entity.Name.Equals(entity.Key))
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
				ULS.SendTraceTag(5326019U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Configuration is incorect as key and name don't match. {0}.", new object[] { entity.LogString() });
			}
			else if (SPAllUserClaimProvider.IsAuthenticatedUserClaim(entity.NameClaim))
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.AlreadyMigrated;
				ULS.SendTraceTag(5326020U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "All authenticated users stays as is. {0}.", new object[] { entity.LogString() });
			}
			else if (spclaim.Equals(entity.NameClaim))
			{
				string text = SPUtility.FormatAccountName(this.Configuration.RoleProviderName, "SPO-GRID-ALL-USERS/" + this.Configuration.TenantId.ToString());
				SPClaim spclaim2 = SPFormsClaimProvider.CreateRoleClaim(text);
				string text2 = spclaim2.ToEncodedString();
				SPUser byLoginNoThrow = context.Site.RootWeb.SiteUsers.GetByLoginNoThrow(text2);
				if (byLoginNoThrow != null)
				{
					spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.AlreadyMigrated;
					ULS.SendTraceTag(18634442U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Entity is to be migrated to all authenticated tenant users but it already exists. {0}", new object[] { entity.LogString() });
				}
				else
				{
					entity.MigratedName = text2;
					if (entity.IncludesKey)
					{
						entity.MigratedKey = entity.MigratedName;
					}
					spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
					ULS.SendTraceTag(5895428U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "All authenticated windows users is being migrated to all authenticated tenant users. {0}.", new object[] { entity.LogString() });
				}
			}
			else
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
				ULS.SendTraceTag(5895429U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Unhandled all user claim. Not migrating. {0}.", new object[] { entity.LogString() });
			}
			return spmigrateEntityCallbackResult;
		}

		// Token: 0x06011484 RID: 70788 RVA: 0x006B6C64 File Offset: 0x006B4E64
		protected override SPMigrateEntityCallbackResult ConvertAllUserClaim(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult;
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
			{
				spmigrateEntityCallbackResult = this.ConvertAllUserClaimV1(context, entity);
			}
			else
			{
				spmigrateEntityCallbackResult = this.ConvertAllUserClaimV2(context, entity);
			}
			return spmigrateEntityCallbackResult;
		}

		// Token: 0x06011485 RID: 70789 RVA: 0x006B6C94 File Offset: 0x006B4E94
		private bool ValidateClaimsEntity(uint id, SPMigrationEntity entity)
		{
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult;
			return this.ValidateClaimsEntity(id, entity, out spmigrateEntityCallbackResult);
		}

		// Token: 0x06011486 RID: 70790 RVA: 0x006B6CB0 File Offset: 0x006B4EB0
		private bool ValidateClaimsEntity(uint id, SPMigrationEntity entity, out SPMigrateEntityCallbackResult status)
		{
			bool flag;
			if (entity != null && entity.AuthenticationType == SPWebApplication.AuthenticationMethod.Windows)
			{
				ULS.SendTraceTag(id, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "Entity is not a claims entity. {0}", new object[] { entity.LogString() });
				flag = false;
				status = SPMigrateEntityCallbackResult.UnmigratedNotInSourceFormat;
			}
			else
			{
				flag = this.ValidateEntity(id, entity, out status);
			}
			return flag;
		}

		// Token: 0x06011487 RID: 70791 RVA: 0x006B6D00 File Offset: 0x006B4F00
		private bool IsEntityAllUserClaimV2(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(8951119U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(8951120U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			bool flag;
			if (!this.ValidateClaimsEntity(TaggingUtilities.ReserveTag(8951121U), entity))
			{
				flag = false;
			}
			else if (!base.IsEntityAllUserClaim(context, entity))
			{
				flag = false;
			}
			else if (SPAllUserClaimProvider.IsAuthenticatedUserClaim(entity.NameClaim, true))
			{
				flag = true;
				ULS.SendTraceTag(8951122U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity is the all authenticed uers claim. {0}, SupportedForMigration: '{1}'.", new object[]
				{
					entity.LogString(),
					flag
				});
			}
			else if (this.Configuration.WindowsAllUserClaim.Equals(entity.NameClaim))
			{
				flag = this.Configuration.MigrateWindowsEntities;
				ULS.SendTraceTag(8951123U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity is the all windows uers claim. {0}, SupportedForMigration: '{1}'.", new object[]
				{
					entity.LogString(),
					flag
				});
			}
			else if (this.Configuration.MigrateTrustedRegularUsers && this.Configuration.TrustedRegularUsersAllUserClaim.Equals(entity.NameClaim))
			{
				flag = true;
				ULS.SendTraceTag(8951124U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity is the all trusted regular users. {0}, SupportedForMigration: '{1}'.", new object[]
				{
					entity.LogString(),
					flag
				});
			}
			else if (this.Configuration.MigrateTrustedExternalUsers && this.Configuration.TrustedExternalUsersAllUserClaim.Equals(entity.NameClaim))
			{
				flag = true;
				ULS.SendTraceTag(8951125U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity is the all trusted external users. {0}, SupportedForMigration: '{1}'.", new object[]
				{
					entity.LogString(),
					flag
				});
			}
			else if (SPClaimTypes.Equals(SPClaimTypes.IdentityProvider, entity.NameClaim.ClaimType) && SPClaimValueTypes.Equals(SPClaimValueTypes.String, entity.NameClaim.ValueType) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.SecurityTokenService, entity.NameClaim.OriginalIssuer))
			{
				flag = false;
				ULS.SendTraceTag(8951126U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "Entity is an identity provider claim but not one we support migrating. {0}, SupportedForMigration: '{1}'.", new object[]
				{
					entity.LogString(),
					flag
				});
			}
			else
			{
				flag = false;
				ULS.SendTraceTag(8951127U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity is not supported for automated migration without mapping file entry. {0}, SupportedForMigration: '{1}'.", new object[]
				{
					entity.LogString(),
					flag
				});
			}
			return flag;
		}

		// Token: 0x06011488 RID: 70792 RVA: 0x006B6F90 File Offset: 0x006B5190
		private bool IsMappedEntityV2(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(8951128U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(8951129U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			bool flag = false;
			string text = null;
			if (!this.ValidateClaimsEntity(TaggingUtilities.ReserveTag(8951130U), entity))
			{
				flag = false;
			}
			else if (this.IsWindowsClaimsEntity(entity))
			{
				if (this.Configuration.MigrateWindowsEntities)
				{
					flag = base.IsMappedEntity(context, entity);
					if (!flag)
					{
						ULS.SendTraceTag(8951131U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "Entity is windows claims entity but it is not mapped. {0}, IsMappedEntity: '{1}'.", new object[]
						{
							entity.LogString(),
							flag
						});
					}
				}
				else
				{
					flag = false;
					ULS.SendTraceTag(8951132U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity is windows claims entity but we aren't migrating that data. {0}, IsMappedEntity: '{1}'.", new object[]
					{
						entity.LogString(),
						flag
					});
				}
			}
			else if (this.IsTrustedClaimsNonUser(entity, out text) || this.IsTrustedClaimsUser(entity, out text))
			{
				if (!this.Configuration.MigrateTrustedEntities)
				{
					flag = false;
					ULS.SendTraceTag(8951133U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Entity is trusted claims entity but we aren't migrating that data. {0}, IsMappedEntity: '{1}'.", new object[]
					{
						entity.LogString(),
						flag
					});
				}
				else if (this.Configuration.MigrateTrustedRegularUsers && string.Equals(text, this.Configuration.TrustedLoginProviderNameForRegularUsers, StringComparison.OrdinalIgnoreCase))
				{
					flag = base.IsMappedEntity(context, entity);
					if (!flag)
					{
						ULS.SendTraceTag(8951134U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "Entity is regular trusted claims entity but it is not mapped. {0}, IsMappedEntity: '{1}'.", new object[]
						{
							entity.LogString(),
							flag
						});
					}
				}
				else if (this.Configuration.MigrateTrustedExternalUsers && string.Equals(text, this.Configuration.TrustedLoginProviderNameForExternalUsers, StringComparison.OrdinalIgnoreCase))
				{
					flag = base.IsMappedEntity(context, entity);
					if (!flag)
					{
						ULS.SendTraceTag(8951135U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "Entity is external trusted claims entity but it is not mapped. {0}, IsMappedEntity: '{1}'.", new object[]
						{
							entity.LogString(),
							flag
						});
					}
				}
				else
				{
					flag = false;
					ULS.SendTraceTag(8951136U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity is trusted claims entity but not one we are migrating. {0}, IsMappedEntity: '{1}'.", new object[]
					{
						entity.LogString(),
						flag
					});
				}
			}
			else
			{
				ULS.SendTraceTag(8951137U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity is not supported for mapping file migration. {0}, IsMappedEntity: '{1}'.", new object[]
				{
					entity.LogString(),
					flag
				});
				flag = false;
			}
			return flag;
		}

		// Token: 0x06011489 RID: 70793 RVA: 0x006B723C File Offset: 0x006B543C
		private SPMigrateEntityCallbackResult ConvertToAllTenantUsers(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(8951138U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(8951139U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			if (this.ValidateClaimsEntity(TaggingUtilities.ReserveTag(8951168U), entity, out spmigrateEntityCallbackResult))
			{
				string text = SPUtility.FormatAccountName(this.Configuration.RoleProviderName, "SPO-GRID-ALL-USERS/" + this.Configuration.TenantId.ToString());
				SPClaim spclaim = SPFormsClaimProvider.CreateRoleClaim(text);
				string text2 = spclaim.ToEncodedString();
				SPUser byLoginNoThrow = context.Site.RootWeb.SiteUsers.GetByLoginNoThrow(text2);
				if (byLoginNoThrow != null)
				{
					spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.AlreadyMigrated;
					ULS.SendTraceTag(18634443U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Entity is to be migrated to all authenticated tenant users but it already exists. {0}", new object[] { entity.LogString() });
				}
				else
				{
					entity.MigratedName = text2;
					if (!SPPrincipalMigrator.AuthZenMigrationClaimsTitleUpdateKillSwitchEnabled())
					{
						if (context.Site != null && context.Site.RootWeb != null)
						{
							entity.MigratedTitle = SPResource.GetString(context.Site.RootWeb.UICulture, "AllUsersExceptExternalClaimValue", new object[0]);
						}
						else
						{
							entity.MigratedTitle = SPResource.GetString("AllUsersExceptExternalClaimValue", new object[0]);
						}
					}
					if (entity.IncludesKey)
					{
						entity.MigratedKey = entity.MigratedName;
					}
					spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
					ULS.SendTraceTag(8951169U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Entity is being migrated to all authenticated tenant users. {0}", new object[] { entity.LogString() });
				}
			}
			return spmigrateEntityCallbackResult;
		}

		// Token: 0x0601148A RID: 70794 RVA: 0x006B73E0 File Offset: 0x006B55E0
		private SPMigrateEntityCallbackResult ConvertAllUserClaimV2(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(8951170U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(8951171U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			if (this.ValidateClaimsEntity(TaggingUtilities.ReserveTag(8951172U), entity, out spmigrateEntityCallbackResult))
			{
				if (!SPKillSwitch.IsActivated(SPClaimToSharePointOnlineMigration.AuthZenMigrationSkipEveryoneClaim, "10/31/2016", "SPIN_Auth_Migration") && SPGlobal.IsSPOSingleTenant && SPAllUserClaimProvider.IsClaimEveryone(entity.NameClaim))
				{
					ULS.SendTraceTag(19800129U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Do NOT migrate Everyone claim, skipping, Entity: '{0}'.", new object[] { entity.LogString() });
					spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Skipped;
				}
				else if (SPAllUserClaimProvider.IsAuthenticatedUserClaim(entity.NameClaim, true))
				{
					spmigrateEntityCallbackResult = this.ConvertToAllTenantUsers(context, entity);
				}
				else if (this.Configuration.MigrateWindowsEntities && this.Configuration.WindowsAllUserClaim.Equals(entity.NameClaim))
				{
					spmigrateEntityCallbackResult = this.ConvertToAllTenantUsers(context, entity);
				}
				else if (this.Configuration.MigrateTrustedRegularUsers && this.Configuration.TrustedRegularUsersAllUserClaim.Equals(entity.NameClaim))
				{
					spmigrateEntityCallbackResult = this.ConvertToAllTenantUsers(context, entity);
				}
				else if (this.Configuration.MigrateTrustedExternalUsers && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnlineSupportsAllExternalUsers) && this.Configuration.TrustedExternalUsersAllUserClaim.Equals(entity.NameClaim))
				{
					string text = SPUtility.FormatAccountName(this.Configuration.RoleProviderName, "SPO-GRID-ALL-EXTERNAL-USERS/" + this.Configuration.TenantId.ToString());
					SPClaim spclaim = SPFormsClaimProvider.CreateRoleClaim(text);
					entity.MigratedName = spclaim.ToEncodedString();
					if (entity.IncludesKey)
					{
						entity.MigratedKey = entity.MigratedName;
					}
					spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
					ULS.SendTraceTag(8951173U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "All authenticated windows users is being migrated to all authenticated tenant users. {0}", new object[] { entity.LogString() });
				}
				else
				{
					spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
					ULS.SendTraceTag(8951174U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Called ConvertSupportedEntity with entity that isn't supported for online migration. {0}", new object[] { entity.LogString() });
				}
			}
			return spmigrateEntityCallbackResult;
		}

		// Token: 0x0601148B RID: 70795 RVA: 0x006B761C File Offset: 0x006B581C
		private SPMigrateEntityCallbackResult ConvertUserToMappedValue(SPClaimMigrationContext context, SPMigrationMappingData mappedValues, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(8951175U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (mappedValues == null)
			{
				ULS.SendTraceTag(8951176U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The mappedValues is null.");
				throw new ArgumentNullException("mappedValues");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(8951177U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			if (this.ValidateClaimsEntity(TaggingUtilities.ReserveTag(8951178U), entity, out spmigrateEntityCallbackResult))
			{
				SPClaim spclaim = new SPClaim(SPFormsClaimProvider.FormsUserClaimType, mappedValues.MigratedName, SPFormsClaimProvider.FormsUserClaimValueType, this.FormsUserOriginalIssuer);
				entity.MigratedName = spclaim.ToEncodedString();
				if (entity.IncludesKey)
				{
					SPClaim spclaim2 = new SPClaim(SPClaimTypes.ProviderUserKey, mappedValues.MigratedKey, SPClaimValueTypes.String, this.FormsUserOriginalIssuer);
					string text = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(spclaim2.ClaimType, spclaim2.Value, spclaim2.ValueType, spclaim2.OriginalIssuer);
					entity.MigratedKey = SPUtility.FormatAccountName("i", text);
				}
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
				ULS.SendTraceTag(8951179U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Successfully migrated claim user to sharepoint online user. {0} {1}", new object[]
				{
					entity.LogString(),
					mappedValues.LogString()
				});
			}
			return spmigrateEntityCallbackResult;
		}

		// Token: 0x0601148C RID: 70796 RVA: 0x006B7764 File Offset: 0x006B5964
		private SPMigrateEntityCallbackResult ConvertTrustedNonUserToMappedValue(SPClaimMigrationContext context, SPMigrationMappingData mappedValues, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(8951180U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (mappedValues == null)
			{
				ULS.SendTraceTag(8951181U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The mappedValues is null.");
				throw new ArgumentNullException("mappedValues");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(8951182U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			if (this.ValidateClaimsEntity(TaggingUtilities.ReserveTag(8951183U), entity, out spmigrateEntityCallbackResult))
			{
				SPClaim spclaim = new SPClaim(SPFormsClaimProvider.FormsRoleClaimType, mappedValues.MigratedName, SPFormsClaimProvider.FormsRoleClaimValueType, this.FormsRoleOriginalIssuer);
				entity.MigratedName = spclaim.ToEncodedString();
				if (entity.IncludesKey)
				{
					SPClaim spclaim2 = new SPClaim(SPFormsClaimProvider.FormsRoleClaimType, mappedValues.MigratedKey, SPFormsClaimProvider.FormsRoleClaimValueType, this.FormsRoleOriginalIssuer);
					entity.MigratedKey = spclaim2.ToEncodedString();
				}
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
				ULS.SendTraceTag(8951184U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Successfully migrated trusted claims non-use to sharepoint online role claim. {0}, {1}", new object[]
				{
					entity.LogString(),
					mappedValues.LogString()
				});
			}
			return spmigrateEntityCallbackResult;
		}

		// Token: 0x0400B70C RID: 46860
		private const string AllUsersRolePrefix = "SPO-GRID-ALL-USERS";

		// Token: 0x0400B70D RID: 46861
		private const string AllExternalUsersRolePrefix = "SPO-GRID-ALL-EXTERNAL-USERS";

		// Token: 0x0400B70E RID: 46862
		private const string s_TenantClaimProviderIssuer = "Tenant";

		// Token: 0x0400B70F RID: 46863
		private static readonly Guid AuthZenMigrationSkipEveryoneClaim = new Guid("606bd1c6-5ddb-4d3f-b959-e788c72ffbbc");

		// Token: 0x0400B710 RID: 46864
		private static readonly Guid AuthZenMigrationAllowObjectIdMigration = new Guid("38808DD9-E62A-46FB-9F69-5C15007BD28B");
	}
}
