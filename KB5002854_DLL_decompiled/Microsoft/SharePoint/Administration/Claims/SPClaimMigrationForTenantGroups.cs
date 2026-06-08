using System;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Claims;

internal sealed class SPClaimMigrationForTenantGroups : SPFormsClaimMigration
{
	private static readonly string s_TenantClaimProviderIssuer = "Tenant";

	private new SPClaimMigrationForTenantGroupsConfiguration Configuration => base.Configuration as SPClaimMigrationForTenantGroupsConfiguration;

	public SPClaimMigrationForTenantGroups(SPClaimMigrationForTenantGroupsConfiguration configuration)
		: base(configuration)
	{
	}

	private SPMigrateEntityCallbackResult ConvertSecurityGroupWithMappedValue2(SPClaimMigrationContext context, SPMigrationMappingData mappedValues, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(18695517u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (mappedValues == null)
		{
			ULS.SendTraceTag(18695518u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Mapping data is null.");
			throw new ArgumentNullException("mappedValues");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(18695519u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		if (!IsFormsClaimsRole(context, entity) && !IsGroupIdClaim(entity))
		{
			ULS.SendTraceTag(18695520u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The supplied 'entity' is not an expected type. Entity: '{0}'.", entity.LogString());
			throw new ArgumentException(null, "entity");
		}
		SPMigrateEntityCallbackResult sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
		if (!IsValidMappingEntity(mappedValues))
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			ULS.SendTraceTag(18695521u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Migration data for security group does not appear to be valid. {0}, {1}", entity.LogString(), mappedValues.LogString());
		}
		else if (mappedValues.MigratedNameClaim != null && mappedValues.IncludesKey && mappedValues.MigratedKeyClaim != null)
		{
			entity.MigratedName = mappedValues.MigratedName;
			if (entity.IncludesKey)
			{
				entity.MigratedKey = mappedValues.MigratedKey;
			}
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
			ULS.SendTraceTag(18695522u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Successfully migrated windows claim security group to sharepoint online role claim. {0}, {1}", entity.LogString(), mappedValues.LogString());
		}
		else if (mappedValues.MigratedNameClaim == null && mappedValues.IncludesKey && mappedValues.MigratedKeyClaim == null)
		{
			entity.MigratedName = GetEncodedGroupClaim(mappedValues.MigratedName);
			if (entity.IncludesKey)
			{
				entity.MigratedKey = GetEncodedGroupClaim(mappedValues.MigratedKey);
			}
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
			ULS.SendTraceTag(18695523u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Successfully migrated windows claim security group to sharepoint online role claim. {0}, {1}", entity.LogString(), mappedValues.LogString());
		}
		else
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			ULS.SendTraceTag(18695552u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Migration data for security group does not appear to be valid. {0}, {1}", entity.LogString(), mappedValues.LogString());
		}
		return sPMigrateEntityCallbackResult;
	}

	private string GetEncodedGroupClaim(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			ULS.SendTraceTag(18695553u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Supplied value was null or empty. Input: '{0}'.", value ?? "Null");
			throw new ArgumentNullException("value");
		}
		string text = null;
		Guid result = default(Guid);
		if (Guid.TryParse(value, out result))
		{
			SPClaim sPClaim = new SPClaim(SPClaimTypes.GroupObjectId, value, SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.ClaimProvider, s_TenantClaimProviderIssuer));
			text = sPClaim.ToEncodedString();
			ULS.SendTraceTag(18695554u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Created group ID claim from mapped value. Input: '{0}', Claim: '{1}'.", value, text);
		}
		else
		{
			SPClaim sPClaim2 = new SPClaim(SPFormsClaimProvider.FormsRoleClaimType, value, SPFormsClaimProvider.FormsRoleClaimValueType, FormsRoleOriginalIssuer);
			text = sPClaim2.ToEncodedString();
			ULS.SendTraceTag(18695555u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Created group SID claim from mapped value. Input: '{0}', Claim: '{1}'.", value, text);
		}
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(18695556u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Resulting encoded claim is null or empty. Input: '{0}', Result: '{1}'.", value, text ?? "Null");
			throw new InvalidOperationException("GetEncodedGroupClaim has a null or empty result.");
		}
		return text;
	}

	internal static string GetTenantClaimProviderIssuerName()
	{
		return s_TenantClaimProviderIssuer;
	}

	private bool IsGroupIdClaim(SPMigrationEntity entity)
	{
		if (entity == null)
		{
			ULS.SendTraceTag(18695557u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "'entity' is null.");
			throw new ArgumentNullException("entity");
		}
		bool result = false;
		if (entity.NameClaim == null)
		{
			ULS.SendTraceTag(18695558u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Supplied 'entity' has a null NameClaim member. Entity: '{0}'.", entity.LogString());
		}
		else if (!SPClaimTypes.Equals(SPClaimTypes.GroupObjectId, entity.NameClaim.ClaimType))
		{
			ULS.SendTraceTag(18695559u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Supplied 'entity' NameClaim is not a group object ID. Entity: '{0}'.", entity.LogString());
		}
		else
		{
			ULS.SendTraceTag(18695560u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Supplied 'entity' NameClaim is a group object ID. Now checking key. Entity: '{0}'.", entity.LogString());
			if (entity.IncludesKey)
			{
				if (entity.KeyClaim == null)
				{
					ULS.SendTraceTag(18695561u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Supplied 'entity' has a null KeyClaim but non-null NameClaim!");
				}
				else if (!string.Equals(entity.Name, entity.Key, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(18695562u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Name and Key are not equal!");
				}
				else
				{
					result = true;
					ULS.SendTraceTag(18695563u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Name and Key are both group object IDs.");
				}
			}
			else
			{
				result = true;
				ULS.SendTraceTag(18695564u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Supplied 'entity' does not have a key, so entity is a group object ID.");
			}
		}
		return result;
	}

	private bool IsValidSharePointOnlineGroupIdentifier(string value)
	{
		bool result = false;
		if (IsSecurityIdentifier(value) || Guid.TryParse(value, out var _))
		{
			result = true;
		}
		return result;
	}

	private bool IsSecurityIdentifier(string value)
	{
		bool flag = false;
		try
		{
			new SecurityIdentifier(value);
			return true;
		}
		catch
		{
			return false;
		}
	}

	private bool IsValidSecurityGroupClaim(SPClaim claim)
	{
		if (claim == null)
		{
			ULS.SendTraceTag(6961280u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The claim is null.");
			throw new ArgumentNullException("claim");
		}
		bool result = false;
		if (SPClaimTypes.Equals(claim.ClaimType, SPFormsClaimProvider.FormsRoleClaimType) && SPClaimValueTypes.Equals(claim.ValueType, SPFormsClaimProvider.FormsRoleClaimValueType) && SPOriginalIssuers.Equals(claim.OriginalIssuer, FormsRoleOriginalIssuer) && IsValidSharePointOnlineGroupIdentifier(claim.Value))
		{
			result = true;
		}
		else if (SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.GroupObjectId) && SPClaimValueTypes.Equals(claim.ValueType, SPClaimValueTypes.String) && SPOriginalIssuers.Equals(claim.OriginalIssuer, SPOriginalIssuers.Format(SPOriginalIssuerType.ClaimProvider, s_TenantClaimProviderIssuer)) && IsValidSharePointOnlineGroupIdentifier(claim.Value))
		{
			result = true;
			ULS.SendTraceTag(18695565u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "The claim is a group object ID. Claim: '{0}'.", claim.ToEncodedString());
		}
		return result;
	}

	private bool IsValidMappingEntity(SPMigrationMappingData mappingEntity)
	{
		if (mappingEntity == null)
		{
			throw new ArgumentNullException("mappingEntity");
		}
		bool flag = false;
		if (mappingEntity.MigratedNameClaim != null && IsValidSecurityGroupClaim(mappingEntity.MigratedNameClaim) && mappingEntity.IncludesKey && mappingEntity.MigratedKeyClaim != null && IsValidSecurityGroupClaim(mappingEntity.MigratedKeyClaim))
		{
			return true;
		}
		if (mappingEntity.MigratedNameClaim == null && IsValidSharePointOnlineGroupIdentifier(mappingEntity.MigratedName) && mappingEntity.IncludesKey && mappingEntity.MigratedKeyClaim == null && IsValidSharePointOnlineGroupIdentifier(mappingEntity.MigratedKey))
		{
			return true;
		}
		return false;
	}

	public override bool IntializaForWebApplication(SPWebApplication webApplication)
	{
		if (null == webApplication)
		{
			throw new ArgumentNullException("webApplication");
		}
		bool result = true;
		if (!base.IntializaForWebApplication(webApplication))
		{
			ULS.SendTraceTag(6961281u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Migrator initialization failed. WebApplication: '{0}'.", webApplication.Id);
		}
		else if (!webApplication.UseClaimsAuthentication)
		{
			ULS.SendTraceTag(6961282u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "WebApplication is not in claims mode. SPWebApplicaiton: '{0}'.", webApplication.Id);
			result = false;
		}
		else
		{
			ULS.SendTraceTag(6961283u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Successfully intialized for migration of web applicaiton. WebApplication: '{0}'", webApplication.Id);
			result = true;
			base.WebApplication = webApplication;
		}
		return result;
	}

	protected override bool IsAlreadyMigrated(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6961284u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6961285u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		bool flag = false;
		if (IsFormsClaimsUser(context, entity))
		{
			return true;
		}
		if (IsFormsClaimsRole(context, entity))
		{
			return false;
		}
		if (IsGroupIdClaim(entity))
		{
			return false;
		}
		return true;
	}

	protected override bool IsEntitySupportedForMigration(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		return false;
	}

	protected override bool IsEntityToBeIgnored(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6961286u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6961287u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		bool flag = false;
		if (IsFormsClaimsUser(context, entity))
		{
			return true;
		}
		if (IsFormsClaimsRole(context, entity))
		{
			return false;
		}
		return true;
	}

	protected override SPMigrateEntityCallbackResult ConvertSupportedEntity(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		ULS.SendTraceTag(6961288u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Called ConvertSupportedEntity but this migrator doesn't support migrating things.");
		throw new NotSupportedException();
	}

	protected override SPMigrateEntityCallbackResult ConvertAllUserClaim(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		return SPMigrateEntityCallbackResult.Skipped;
	}

	protected override SPMigrateEntityCallbackResult ConvertFarmClaim(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		return SPMigrateEntityCallbackResult.Skipped;
	}

	private SPMigrateEntityCallbackResult ConvertSecurityGroupWithMappedValue(SPClaimMigrationContext context, SPMigrationMappingData mappedValues, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6961289u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6961290u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		if (mappedValues == null)
		{
			throw new ArgumentNullException("mappedValues");
		}
		if (!IsFormsClaimsRole(context, entity))
		{
			throw new ArgumentException(null, "entity");
		}
		SPMigrateEntityCallbackResult sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
		if (!IsValidMappingEntity(mappedValues))
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			ULS.SendTraceTag(6961291u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Migration data for security group does not appear to be valid. {0}, {1}", entity.LogString(), mappedValues.LogString());
		}
		else if (mappedValues.MigratedNameClaim != null && mappedValues.IncludesKey && mappedValues.MigratedKeyClaim != null)
		{
			entity.MigratedName = mappedValues.MigratedName;
			if (entity.IncludesKey)
			{
				entity.MigratedKey = mappedValues.MigratedKey;
			}
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
			ULS.SendTraceTag(6961292u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Successfully migrated windows claim security group to sharepoint online role claim. {0}, {1}", entity.LogString(), mappedValues.LogString());
		}
		else if (mappedValues.MigratedNameClaim == null && mappedValues.IncludesKey && mappedValues.MigratedKeyClaim == null)
		{
			SPClaim sPClaim = new SPClaim(SPFormsClaimProvider.FormsRoleClaimType, mappedValues.MigratedName, SPFormsClaimProvider.FormsRoleClaimValueType, FormsRoleOriginalIssuer);
			entity.MigratedName = sPClaim.ToEncodedString();
			if (entity.IncludesKey)
			{
				SPClaim sPClaim2 = new SPClaim(SPFormsClaimProvider.FormsRoleClaimType, mappedValues.MigratedKey, SPFormsClaimProvider.FormsRoleClaimValueType, FormsRoleOriginalIssuer);
				entity.MigratedKey = sPClaim2.ToEncodedString();
			}
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
			ULS.SendTraceTag(6961293u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Successfully migrated windows claim security group to sharepoint online role claim. {0}, {1}", entity.LogString(), mappedValues.LogString());
		}
		else
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			ULS.SendTraceTag(6961294u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Migration data for security group does not appear to be valid. {0}, {1}", entity.LogString(), mappedValues.LogString());
		}
		return sPMigrateEntityCallbackResult;
	}

	protected override SPMigrateEntityCallbackResult ConvertMappedEntity(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6961295u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6961296u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		SPMigrateEntityCallbackResult sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
		SPMigrationMappingData mappingDataForEntity = Configuration.GetMappingDataForEntity(entity);
		if (mappingDataForEntity == null)
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			ULS.SendTraceTag(6961297u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Couldn't find mapping. {0}", entity.LogString());
		}
		else if (entity.NameClaim == null)
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			ULS.SendTraceTag(6961298u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity name claim so failing. {0}", entity.LogString());
		}
		else if (entity.IncludesKey && entity.KeyClaim == null)
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			ULS.SendTraceTag(6961299u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity key claim so failing. {0}", entity.LogString());
		}
		else if (entity.IncludesKey && entity.IncludesKey != mappingDataForEntity.IncludesKey)
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			ULS.SendTraceTag(6961300u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Entity has key data but migration data does not so can't migrate entity. {0}, {1}", entity.LogString(), mappingDataForEntity.LogString());
		}
		else if (!IsFormsClaimsRole(context, entity) && !IsGroupIdClaim(entity))
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			ULS.SendTraceTag(18695566u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Entity is neither a role nor a group ID claim. {0}, {1}", entity.LogString(), mappingDataForEntity.LogString());
		}
		else
		{
			sPMigrateEntityCallbackResult = ConvertSecurityGroupWithMappedValue2(context, mappingDataForEntity, entity);
		}
		return sPMigrateEntityCallbackResult;
	}
}
