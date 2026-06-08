using System;
using System.Collections.Generic;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B24 RID: 6948
	public abstract class SPClaimsMigration : IMigrateEntityForWebApplicationCallback, IMigrateEntityCallback
	{
		// Token: 0x0601143A RID: 70714 RVA: 0x006B3960 File Offset: 0x006B1B60
		protected SPClaimsMigration(SPClaimsMigrationConfiguration configuration)
		{
			if (configuration == null)
			{
				ULS.SendTraceTag(6943819U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The configuration is null.");
				throw new ArgumentNullException("configuration");
			}
			this.m_Configuration = configuration;
			this.m_MigrationCacheByName = new Dictionary<string, SPMigrationRecord>(StringComparer.OrdinalIgnoreCase);
			this.m_MigrationCacheByKey = new Dictionary<string, SPMigrationRecord>(StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x17005460 RID: 21600
		// (get) Token: 0x0601143B RID: 70715 RVA: 0x006B39C0 File Offset: 0x006B1BC0
		internal static bool EnforceMigrationConsistency
		{
			get
			{
				bool flag = false;
				try
				{
					if (SPClaimsMigration.s_EnforceMigrationConsistencyValue != null)
					{
						flag = SPClaimsMigration.s_EnforceMigrationConsistencyValue.Value;
					}
					else
					{
						lock (SPClaimsMigration.s_EnforceMigrationConsistencyLockObject)
						{
							if (SPClaimsMigration.s_EnforceMigrationConsistencyValue != null)
							{
								flag = SPClaimsMigration.s_EnforceMigrationConsistencyValue.Value;
							}
							else
							{
								SPClaimsMigration.s_EnforceMigrationConsistencyValue = new bool?(VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EnforceMigrationConsistency));
								flag = SPClaimsMigration.s_EnforceMigrationConsistencyValue.Value;
							}
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6961247U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Exception calculating update on feature EnforceMigrationConsistency. Exception: '{0}'.", new object[] { ex });
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x17005461 RID: 21601
		// (get) Token: 0x0601143C RID: 70716 RVA: 0x006B3A88 File Offset: 0x006B1C88
		protected SPClaimsMigrationConfiguration Configuration
		{
			get
			{
				return this.m_Configuration;
			}
		}

		// Token: 0x17005462 RID: 21602
		// (get) Token: 0x0601143D RID: 70717 RVA: 0x006B3A90 File Offset: 0x006B1C90
		// (set) Token: 0x0601143E RID: 70718 RVA: 0x006B3A98 File Offset: 0x006B1C98
		protected SPWebApplication WebApplication
		{
			get
			{
				return this.m_WebApplication;
			}
			set
			{
				if (null == value)
				{
					ULS.SendTraceTag(6943820U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The value is null.");
					throw new ArgumentNullException("value");
				}
				this.m_WebApplication = value;
			}
		}

		// Token: 0x17005463 RID: 21603
		// (get) Token: 0x0601143F RID: 70719 RVA: 0x006B3ACB File Offset: 0x006B1CCB
		internal Dictionary<string, SPMigrationRecord> KeyMigrationCache
		{
			get
			{
				return this.m_MigrationCacheByKey;
			}
		}

		// Token: 0x06011440 RID: 70720 RVA: 0x006B3AD4 File Offset: 0x006B1CD4
		protected virtual bool ValidateContext(SPClaimMigrationContext context)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943821U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			bool flag;
			if (null != context.WebApplication)
			{
				if (null == this.m_WebApplication)
				{
					ULS.SendTraceTag(5895368U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Context includes web application but migrator isn't intialized for web application work. Context Web App: '{0}'.", new object[] { context.WebApplication.Id });
					flag = false;
				}
				else if (this.m_WebApplication.Id == context.WebApplication.Id)
				{
					ULS.SendTraceTag(5895369U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Context web application does matched web applicaiton migrator is initialized for. Context Web App: '{0}', Migrator Web App: '{1}'.", new object[]
					{
						context.WebApplication.Id,
						this.m_WebApplication.Id
					});
					flag = true;
				}
				else
				{
					ULS.SendTraceTag(5895370U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Context web application does not match web applicaiton migrator is initialized for. Context Web App: '{0}', Migrator Web App: '{1}'.", new object[]
					{
						context.WebApplication.Id,
						this.m_WebApplication.Id
					});
					flag = false;
				}
			}
			else if (null != context.Service)
			{
				if (null == this.m_WebApplication)
				{
					ULS.SendTraceTag(5895371U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Context is asking for service work and migrator ready for it.");
					flag = true;
				}
				else
				{
					ULS.SendTraceTag(5895372U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Context is asking for service work but migrator is intialized for web application work. Migrator Web App: '{0}'.", new object[] { this.m_WebApplication.Id });
					flag = false;
				}
			}
			else
			{
				ULS.SendTraceTag(5895373U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Unknown state for context.");
				flag = false;
			}
			return flag;
		}

		// Token: 0x06011441 RID: 70721 RVA: 0x006B3C9E File Offset: 0x006B1E9E
		protected virtual bool ValidateEntity(SPMigrationEntity entity, out SPMigrateEntityCallbackResult status)
		{
			return this.ValidateEntity(TaggingUtilities.ReserveTag(6961248U), entity, out status);
		}

		// Token: 0x06011442 RID: 70722 RVA: 0x006B3CB4 File Offset: 0x006B1EB4
		protected virtual bool ValidateEntity(uint id, SPMigrationEntity entity, out SPMigrateEntityCallbackResult status)
		{
			if (entity == null)
			{
				ULS.SendTraceTag(id, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			bool flag = false;
			status = SPMigrateEntityCallbackResult.Failure;
			if (entity.AuthenticationType == SPWebApplication.AuthenticationMethod.Windows && this.IsValidWindowsLegacyAccount(entity))
			{
				ULS.SendTraceTag(id, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Entity is a windows legacy account that needs to remain for SharePoint functionality. {0}", new object[] { entity.LogString() });
				entity.IsAlreadyMigrated = true;
				status = SPMigrateEntityCallbackResult.AlreadyMigrated;
			}
			else if (SPWebApplication.AuthenticationMethod.Claims != entity.AuthenticationType)
			{
				ULS.SendTraceTag(id, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "Entity is not a claims user. {0}", new object[] { entity.LogString() });
				status = SPMigrateEntityCallbackResult.UnmigratedNotInSourceFormat;
			}
			else if (entity.NameClaim == null)
			{
				ULS.SendTraceTag(id, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity name claim so failing. {0}", new object[] { entity.LogString() });
				status = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			}
			else if (entity.IncludesKey && entity.KeyClaim == null)
			{
				ULS.SendTraceTag(id, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity key claim so failing. {0}", new object[] { entity.LogString() });
				status = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			}
			else if (entity.IsGroup && !string.Equals(entity.Name, entity.Key, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(id, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Entity is declared as group but name and key don't match. {0}", new object[] { entity.LogString() });
				status = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			}
			else
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x06011443 RID: 70723 RVA: 0x006B3E18 File Offset: 0x006B2018
		private bool ValidateMigratedEntity(SPMigrationEntity entity)
		{
			if (entity == null)
			{
				ULS.SendTraceTag(6961250U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			return entity.IsValidForMigration;
		}

		// Token: 0x06011444 RID: 70724 RVA: 0x006B3E54 File Offset: 0x006B2054
		protected virtual bool IsValidWindowsLegacyAccount(SPMigrationEntity entity)
		{
			if (entity == null)
			{
				ULS.SendTraceTag(6943822U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			bool flag = false;
			if (entity.Name == null)
			{
				ULS.SendTraceTag(5325907U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Windows user name is missing. '{0}'.", new object[] { entity.LogString() });
			}
			else if (!entity.IncludesKey)
			{
				flag = string.Equals("SHAREPOINT\\system", entity.Name, StringComparison.OrdinalIgnoreCase);
				if (!flag)
				{
					ULS.SendTraceTag(5895374U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Can't check for local service sid account as this entity doesn't include the key data. '{0}'.", new object[] { entity.LogString() });
				}
			}
			else if (entity.Key == null)
			{
				ULS.SendTraceTag(5325908U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Windows user key is missing. '{0}'.", new object[] { entity.LogString() });
				flag = false;
			}
			else
			{
				SecurityIdentifier securityIdentifier = new SecurityIdentifier(WellKnownSidType.LocalServiceSid, null);
				if (string.Equals(entity.Key, "S-1-0-0", StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(5895375U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Found Sharepint System Account. '{0}'.", new object[] { entity.LogString() });
					flag = true;
				}
				else if (string.Equals(entity.Key, securityIdentifier.Value, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(5895376U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Found LocalServiceSid Account. '{0}'.", new object[] { entity.LogString() });
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06011445 RID: 70725 RVA: 0x006B3FD4 File Offset: 0x006B21D4
		protected virtual bool IsWindowsClaimsUser(SPMigrationEntity entity)
		{
			if (entity == null)
			{
				ULS.SendTraceTag(6943823U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			bool flag = entity.NameClaim != null && SPActiveDirectoryClaimProvider.IsUserClaim(entity.NameClaim);
			if (flag)
			{
				if (!entity.IncludesKey)
				{
					ULS.SendTraceTag(5325909U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity does not have key so test name only for windows user status. '{0}'.", new object[] { entity.LogString() });
				}
				else if (entity.KeyClaim == null)
				{
					ULS.SendTraceTag(5325910U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Windows user name is claim but key is not. '{0}'.", new object[] { entity.LogString() });
					flag = false;
				}
				else if (!SPActiveDirectoryClaimProvider.IsUserKeyClaim(entity.KeyClaim))
				{
					ULS.SendTraceTag(5895377U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "User name claim is for windows user but key claim is not. '{0}'.", new object[] { entity.LogString() });
					flag = false;
				}
				else
				{
					ULS.SendTraceTag(5895378U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "User name claim and user key claim are for windows user. '{0}'.", new object[] { entity.LogString() });
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06011446 RID: 70726 RVA: 0x006B40F4 File Offset: 0x006B22F4
		protected virtual bool IsWindowsClaimsSecurityGroup(SPMigrationEntity entity)
		{
			if (entity == null)
			{
				ULS.SendTraceTag(6943824U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			bool flag = entity.NameClaim != null && SPActiveDirectoryClaimProvider.IsSecurityGroupClaim(entity.NameClaim);
			if (flag)
			{
				if (!entity.IncludesKey)
				{
					ULS.SendTraceTag(5325911U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity does not have key so test name only for windows security group status. '{0}'.", new object[] { entity.LogString() });
				}
				else if (entity.KeyClaim == null)
				{
					ULS.SendTraceTag(5325912U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Security group name is claim but key is not. '{0}'.", new object[] { entity.LogString() });
					flag = false;
				}
				else if (!string.Equals(entity.Name, entity.Key, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(5325913U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Security group name and key inconsistent. '{0}'.", new object[] { entity.LogString() });
					flag = false;
				}
				else if (!SPActiveDirectoryClaimProvider.IsSecurityGroupClaim(entity.KeyClaim))
				{
					ULS.SendTraceTag(5895379U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Group name claim is for security group but key claim is not. '{0}'.", new object[] { entity.LogString() });
					flag = false;
				}
				else
				{
					ULS.SendTraceTag(5895380U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Group name claim and key claim are for security group. '{0}'.", new object[] { entity.LogString() });
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06011447 RID: 70727 RVA: 0x006B425C File Offset: 0x006B245C
		protected virtual bool IsWindowsClaimsEntity(SPMigrationEntity entity)
		{
			if (entity == null)
			{
				ULS.SendTraceTag(6943825U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			bool flag = false;
			if (this.IsWindowsClaimsUser(entity) || this.IsWindowsClaimsSecurityGroup(entity))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x06011448 RID: 70728 RVA: 0x006B42A4 File Offset: 0x006B24A4
		protected virtual bool IsTrustedClaimsUser(SPMigrationEntity entity, out string providerName)
		{
			if (entity == null)
			{
				ULS.SendTraceTag(8951057U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			providerName = null;
			bool flag;
			if (string.IsNullOrEmpty(entity.Name))
			{
				ULS.SendTraceTag(8951058U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity name is missing. '{0}'.", new object[] { entity.LogString() });
				flag = false;
			}
			else if (entity.NameClaim == null)
			{
				ULS.SendTraceTag(8951059U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity is missing name claim. '{0}'.", new object[] { entity.LogString() });
				flag = false;
			}
			else if (entity.IncludesKey && entity.KeyClaim == null)
			{
				ULS.SendTraceTag(8951060U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity is missing key claim. '{0}'.", new object[] { entity.LogString() });
				flag = false;
			}
			else
			{
				string providerName2 = SPUtility.GetProviderName(entity.Name);
				SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(entity.NameClaim.OriginalIssuer);
				providerName = SPOriginalIssuers.GetIssuerIdentifier(entity.NameClaim.OriginalIssuer);
				if (string.IsNullOrEmpty(providerName2))
				{
					ULS.SendTraceTag(8951061U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity name is not claim. '{0}'.", new object[] { entity.LogString() });
					flag = false;
				}
				else if (!string.Equals(providerName2, "i", StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(8951062U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity is not a trusted claims user. '{0}'.", new object[] { entity.LogString() });
					flag = false;
				}
				else if (SPOriginalIssuerType.TrustedProvider != issuerType)
				{
					ULS.SendTraceTag(8951063U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity is not a trusted claims user. '{0}'.", new object[] { entity.LogString() });
					flag = false;
				}
				else
				{
					ULS.SendTraceTag(8951064U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity is trusted claims user. '{0}', TrustedProviderName: '{1}'.", new object[]
					{
						entity.LogString(),
						providerName
					});
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06011449 RID: 70729 RVA: 0x006B44A0 File Offset: 0x006B26A0
		protected virtual bool IsTrustedClaimsNonUser(SPMigrationEntity entity, out string providerName)
		{
			if (entity == null)
			{
				ULS.SendTraceTag(8951065U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			providerName = null;
			bool flag;
			if (string.IsNullOrEmpty(entity.Name))
			{
				ULS.SendTraceTag(8951066U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity name is missing. '{0}'.", new object[] { entity.LogString() });
				flag = false;
			}
			else if (entity.NameClaim == null)
			{
				ULS.SendTraceTag(8951067U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity is missing name claim. '{0}'.", new object[] { entity.LogString() });
				flag = false;
			}
			else if (entity.IncludesKey && entity.KeyClaim == null)
			{
				ULS.SendTraceTag(8951068U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity is missing key claim. '{0}'.", new object[] { entity.LogString() });
				flag = false;
			}
			else
			{
				string providerName2 = SPUtility.GetProviderName(entity.Name);
				SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(entity.NameClaim.OriginalIssuer);
				providerName = SPOriginalIssuers.GetIssuerIdentifier(entity.NameClaim.OriginalIssuer);
				if (string.IsNullOrEmpty(providerName2))
				{
					ULS.SendTraceTag(8951069U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity name is not claim. '{0}'.", new object[] { entity.LogString() });
					flag = false;
				}
				else if (!string.Equals(providerName2, "c", StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(8951070U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity is not a trusted claims non-user. '{0}'.", new object[] { entity.LogString() });
					flag = false;
				}
				else if (SPOriginalIssuerType.TrustedProvider != issuerType)
				{
					ULS.SendTraceTag(8951071U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity is not a trusted claims non-user. '{0}'.", new object[] { entity.LogString() });
					flag = false;
				}
				else
				{
					ULS.SendTraceTag(8951072U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity is trusted claims non-user. '{0}', TrustedProviderName: '{1}'.", new object[]
					{
						entity.LogString(),
						providerName
					});
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0601144A RID: 70730 RVA: 0x006B469C File Offset: 0x006B289C
		protected virtual bool IsEntityOnSourceSkipMigrationList(SPClaimMigrationContext context, SPMigrationEntity entity, ref SPMigrateEntityCallbackResult skipValue)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943826U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943827U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline) && this.Configuration.IsEntityOnSourceSkipMigrationList(entity, ref skipValue);
		}

		// Token: 0x0601144B RID: 70731 RVA: 0x006B4714 File Offset: 0x006B2914
		protected virtual bool IsEntityOnSourceSkipMigrationList(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(17690655U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(17690656U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			return !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline) && this.Configuration.IsEntityOnSourceSkipMigrationList(entity);
		}

		// Token: 0x0601144C RID: 70732
		protected abstract bool IsAlreadyMigrated(SPClaimMigrationContext context, SPMigrationEntity entity);

		// Token: 0x0601144D RID: 70733
		protected abstract bool IsEntitySupportedForMigration(SPClaimMigrationContext context, SPMigrationEntity entity);

		// Token: 0x0601144E RID: 70734 RVA: 0x006B478C File Offset: 0x006B298C
		protected virtual bool IsEntityAllUserClaim(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(8951073U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(8951074U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			return SPAllUserClaimProvider.IsClaimResolvable(entity.NameClaim);
		}

		// Token: 0x0601144F RID: 70735 RVA: 0x006B47F0 File Offset: 0x006B29F0
		protected virtual bool IsEntityToBeIgnored(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943828U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943829U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			bool flag = false;
			if (entity.NameClaim == null)
			{
				ULS.SendTraceTag(5895381U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity name claim so failing. {0}", new object[] { entity.LogString() });
				flag = false;
			}
			else if (SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.SecurityTokenService, entity.NameClaim.OriginalIssuer))
			{
				ULS.SendTraceTag(5895382U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Security token service claim so ignoring it. {0}", new object[] { entity.LogString() });
				flag = true;
			}
			else if (SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.ClaimProvider, entity.NameClaim.OriginalIssuer))
			{
				ULS.SendTraceTag(5895383U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Claim provider claim so ignoring it. {0}", new object[] { entity.LogString() });
				flag = true;
			}
			return flag;
		}

		// Token: 0x06011450 RID: 70736
		protected abstract SPMigrateEntityCallbackResult ConvertSupportedEntity(SPClaimMigrationContext context, SPMigrationEntity entity);

		// Token: 0x06011451 RID: 70737 RVA: 0x006B48F8 File Offset: 0x006B2AF8
		protected virtual bool IsMappedEntity(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943830U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943831U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			bool flag = false;
			SPMigrationMappingData mappingDataForEntity = this.Configuration.GetMappingDataForEntity(entity);
			if (mappingDataForEntity != null)
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x06011452 RID: 70738
		protected abstract SPMigrateEntityCallbackResult ConvertMappedEntity(SPClaimMigrationContext context, SPMigrationEntity entity);

		// Token: 0x06011453 RID: 70739
		protected abstract SPMigrateEntityCallbackResult ConvertAllUserClaim(SPClaimMigrationContext context, SPMigrationEntity entity);

		// Token: 0x06011454 RID: 70740 RVA: 0x006B4964 File Offset: 0x006B2B64
		protected virtual SPMigrateEntityCallbackResult ConvertFarmClaim(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943832U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943833U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			Guid empty = Guid.Empty;
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult;
			if (entity.IncludesKey && !entity.NameClaim.Equals(entity.KeyClaim))
			{
				ULS.SendTraceTag(5325914U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Farm claim isn't consistent. Farm Id: '{0}'.", new object[] { entity.NameClaim.Value });
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			}
			else if (!Guid.TryParse(entity.NameClaim.Value, out empty))
			{
				ULS.SendTraceTag(5325915U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Farm claim value doesn't seem to be Guid. Farm Id: '{0}'.", new object[] { entity.NameClaim.Value });
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			}
			else if (this.Configuration.FarmIdMappings.ContainsKey(empty))
			{
				ULS.SendTraceTag(5895384U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Found match for farm id claim. Farm Id: '{0}', Mapped Id: '{1}'.", new object[]
				{
					empty,
					this.Configuration.FarmIdMappings[empty]
				});
				SPClaim spclaim = SPSystemClaimProvider.CreateFarmClaim(this.Configuration.FarmIdMappings[empty]);
				entity.MigratedName = (entity.MigratedKey = spclaim.ToEncodedString());
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
			}
			else
			{
				ULS.SendTraceTag(5325916U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "We can't find a match for the farm id so we can't convert. Farm Id: '{0}'.", new object[] { empty });
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Skipped;
			}
			return spmigrateEntityCallbackResult;
		}

		// Token: 0x06011455 RID: 70741 RVA: 0x006B4B10 File Offset: 0x006B2D10
		public virtual SPMigrateEntityCallbackResult ConvertEntity(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943834U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943835U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			bool flag = false;
			try
			{
				if (!this.ValidateContext(context))
				{
					ULS.SendTraceTag(5325917U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Context is not valid.");
					spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureInvalidContext;
				}
				else if (this.ValidateEntity(entity, out spmigrateEntityCallbackResult))
				{
					if (this.IsEntityOnSourceSkipMigrationList(context, entity))
					{
						ULS.SendTraceTag(5325922U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Entity is on source skip list so skipping. {0}", new object[] { entity.LogString() });
						spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Skipped;
					}
					else if (this.IsEntityOnSourceSkipMigrationList(context, entity, ref spmigrateEntityCallbackResult))
					{
						ULS.SendTraceTag(17690657U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Entity is on source skip list so skipping. {0}", new object[] { entity.LogString() });
					}
					else if (this.IsAlreadyMigrated(context, entity))
					{
						ULS.SendTraceTag(5325923U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Entity is already a in destination format. {0}", new object[] { entity.LogString() });
						entity.IsAlreadyMigrated = true;
						spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.AlreadyMigrated;
					}
					else if (flag = this.IsCachedEntity(entity))
					{
						ULS.SendTraceTag(5325952U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Using cached value. {0}", new object[] { entity.LogString() });
						spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
					}
					else if (this.IsMappedEntity(context, entity))
					{
						ULS.SendTraceTag(5325953U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Starting to get mapped entity migration data. {0}", new object[] { entity.LogString() });
						spmigrateEntityCallbackResult = this.ConvertMappedEntity(context, entity);
						ULS.SendTraceTag(5325954U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Finished getting mapped entity migration data. {0}", new object[] { entity.LogString() });
					}
					else if (this.IsEntitySupportedForMigration(context, entity))
					{
						ULS.SendTraceTag(5325955U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Starting to get supported entity migration data. {0}", new object[] { entity.LogString() });
						spmigrateEntityCallbackResult = this.ConvertSupportedEntity(context, entity);
						ULS.SendTraceTag(5325956U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Finished getting supported entity migration data. {0}", new object[] { entity.LogString() });
					}
					else if (SPSystemClaimProvider.IsFarmClaim(entity.NameClaim))
					{
						ULS.SendTraceTag(5325957U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Starting to get farm entity migration data. {0}", new object[] { entity.LogString() });
						spmigrateEntityCallbackResult = this.ConvertFarmClaim(context, entity);
						ULS.SendTraceTag(5325958U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Finished getting farm entity migration data. {0}", new object[] { entity.LogString() });
					}
					else if (this.IsEntityAllUserClaim(context, entity))
					{
						ULS.SendTraceTag(5325959U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Starting to get all users entity migration data. {0}", new object[] { entity.LogString() });
						spmigrateEntityCallbackResult = this.ConvertAllUserClaim(context, entity);
						ULS.SendTraceTag(5325960U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Finished getting all users entity migration data. {0}", new object[] { entity.LogString() });
					}
					else if (this.IsEntityToBeIgnored(context, entity))
					{
						ULS.SendTraceTag(5895385U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Entity is being ignored. {0}", new object[] { entity.LogString() });
						spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.UnmigratedIgnored;
					}
					else
					{
						ULS.SendTraceTag(5895386U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "Entity not handled by any codepaths. {0}", new object[] { entity.LogString() });
						spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.UnmigratedUnhandledEntityData;
					}
				}
				if (SPMigrateEntityCallbackResult.Success == spmigrateEntityCallbackResult && SPClaimsMigration.EnforceMigrationConsistency && !this.ValidateMigratedEntity(entity))
				{
					ULS.SendTraceTag(6961251U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cancelling migration as the entity would be migrated to an invalid state. {0}", new object[] { entity.LogString() });
					spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
				}
				if (!flag && SPMigrateEntityCallbackResult.Success == spmigrateEntityCallbackResult)
				{
					this.CacheEntity(entity);
				}
			}
			catch (Exception ex)
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
				ULS.SendTraceTag(5325961U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Could not convert entity due to exception. {0}, Exception: '{1}'.", new object[]
				{
					entity.LogString(),
					ex.ToString()
				});
			}
			return spmigrateEntityCallbackResult;
		}

		// Token: 0x06011456 RID: 70742 RVA: 0x006B4F64 File Offset: 0x006B3164
		public virtual bool IntializaForWebApplication(SPWebApplication webApplication)
		{
			if (null == webApplication)
			{
				ULS.SendTraceTag(6943836U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The webApplication is null.");
				throw new ArgumentNullException("webApplication");
			}
			bool flag = true;
			this.m_WebApplication = webApplication;
			return flag;
		}

		// Token: 0x06011457 RID: 70743 RVA: 0x006B4FA8 File Offset: 0x006B31A8
		protected virtual bool CacheEntity(SPMigrationEntity entity)
		{
			if (entity == null)
			{
				ULS.SendTraceTag(6943837U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			Dictionary<string, SPMigrationRecord> dictionary = (entity.IncludesKey ? this.m_MigrationCacheByKey : this.m_MigrationCacheByName);
			string text = (entity.IncludesKey ? entity.Key : entity.Name);
			bool flag;
			if (!entity.IsReadyToMigrate)
			{
				ULS.SendTraceTag(5325962U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Trying to cache data for entity that is not ready to migrate. {0}", new object[] { entity.LogString() });
				flag = false;
			}
			else if (!dictionary.ContainsKey(text))
			{
				ULS.SendTraceTag(5325963U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Caching entity data. {0}", new object[] { entity.LogString() });
				SPMigrationRecord spmigrationRecord = new SPMigrationRecord(entity);
				dictionary.Add(text, spmigrationRecord);
				flag = true;
			}
			else if (dictionary[text] == null)
			{
				ULS.SendTraceTag(5325964U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Caching entity data. {0}", new object[] { entity.LogString() });
				SPMigrationRecord spmigrationRecord2 = new SPMigrationRecord(entity);
				dictionary[text] = spmigrationRecord2;
				flag = true;
			}
			else
			{
				ULS.SendTraceTag(5325965U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Entity is already cached so no operation. {0}", new object[] { entity.LogString() });
				flag = true;
			}
			return flag;
		}

		// Token: 0x06011458 RID: 70744 RVA: 0x006B5104 File Offset: 0x006B3304
		protected virtual bool IsCachedEntity(SPMigrationEntity entity)
		{
			if (entity == null)
			{
				ULS.SendTraceTag(6943838U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			bool flag = false;
			Dictionary<string, SPMigrationRecord> dictionary = (entity.IncludesKey ? this.m_MigrationCacheByKey : this.m_MigrationCacheByName);
			string text = (entity.IncludesKey ? entity.Key : entity.Name);
			SPMigrationRecord spmigrationRecord;
			if (dictionary == null)
			{
				ULS.SendTraceTag(5325966U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Missing cache data. {0}", new object[] { entity.LogString() });
			}
			else if (dictionary.Count == 0)
			{
				ULS.SendTraceTag(5325967U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "No cache data. {0}", new object[] { entity.LogString() });
			}
			else if (!dictionary.ContainsKey(text))
			{
				ULS.SendTraceTag(5325968U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "No cache data for entity. {0}", new object[] { entity.LogString() });
			}
			else if ((spmigrationRecord = dictionary[text]) == null)
			{
				ULS.SendTraceTag(5325969U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Null data cached. {0}", new object[] { entity.LogString() });
			}
			else
			{
				entity.MigratedName = spmigrationRecord.MigratedName;
				if (entity.IncludesKey)
				{
					entity.MigratedKey = spmigrationRecord.MigratedKey;
				}
				flag = true;
				ULS.SendTraceTag(5325970U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Found cache data. {0}", new object[] { entity.LogString() });
			}
			return flag;
		}

		// Token: 0x0400B6F9 RID: 46841
		private SPClaimsMigrationConfiguration m_Configuration;

		// Token: 0x0400B6FA RID: 46842
		private SPWebApplication m_WebApplication;

		// Token: 0x0400B6FB RID: 46843
		private Dictionary<string, SPMigrationRecord> m_MigrationCacheByKey;

		// Token: 0x0400B6FC RID: 46844
		private Dictionary<string, SPMigrationRecord> m_MigrationCacheByName;

		// Token: 0x0400B6FD RID: 46845
		private static readonly object s_EnforceMigrationConsistencyLockObject = new object();

		// Token: 0x0400B6FE RID: 46846
		private static bool? s_EnforceMigrationConsistencyValue;
	}
}
