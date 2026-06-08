using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Administration.Claims;

public sealed class SPClaimToSharePointOnlineMigrationConfiguration : SPFormsClaimMigrationConfiguration
{
	private static readonly Guid AuthZenMigrationAllowObjectIdMigration = new Guid("38808DD9-E62A-46FB-9F69-5C15007BD28B");

	private Guid m_TenantId;

	private bool m_MigrateWindowsUsers;

	private SPClaim m_WindowsAllUserClaim;

	private string m_TrustedLoginProviderNameForRegularUsers;

	private bool m_MigrateTrustedRegularUsers;

	private SPClaim m_TrustedRegularUsersAllUserClaim;

	private string m_TrustedLoginProviderNameForExternalUsers;

	private bool m_MigrateTrustedExternalUsers;

	private SPClaim m_TrustedExternalUsersAllUserClaim;

	private bool m_ObjectIdMode;

	public Guid TenantId => m_TenantId;

	public bool MigrateWindowsEntities
	{
		get
		{
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
			{
				ULS.SendTraceTag(8951104u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "This code is not enabled.");
				throw new InvalidOperationException();
			}
			return m_MigrateWindowsUsers;
		}
	}

	internal SPClaim WindowsAllUserClaim
	{
		get
		{
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
			{
				ULS.SendTraceTag(8951105u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "This code is not enabled.");
				throw new InvalidOperationException();
			}
			SPClaim sPClaim = null;
			if (m_WindowsAllUserClaim == null)
			{
				m_WindowsAllUserClaim = SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Windows, null);
				return m_WindowsAllUserClaim;
			}
			return m_WindowsAllUserClaim;
		}
	}

	public bool MigrateTrustedEntities
	{
		get
		{
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
			{
				ULS.SendTraceTag(8951106u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "This code is not enabled.");
				throw new InvalidOperationException();
			}
			return m_MigrateTrustedRegularUsers || m_MigrateTrustedExternalUsers;
		}
	}

	public bool MigrateTrustedRegularUsers
	{
		get
		{
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
			{
				ULS.SendTraceTag(8951107u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "This code is not enabled.");
				throw new InvalidOperationException();
			}
			return m_MigrateTrustedRegularUsers;
		}
	}

	public string TrustedLoginProviderNameForRegularUsers
	{
		get
		{
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
			{
				ULS.SendTraceTag(8951108u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "This code is not enabled.");
				throw new InvalidOperationException();
			}
			return m_TrustedLoginProviderNameForRegularUsers;
		}
	}

	internal SPClaim TrustedRegularUsersAllUserClaim
	{
		get
		{
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
			{
				ULS.SendTraceTag(8951109u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "This code is not enabled.");
				throw new InvalidOperationException();
			}
			SPClaim result = null;
			if (m_MigrateTrustedRegularUsers)
			{
				if (m_TrustedRegularUsersAllUserClaim == null)
				{
					m_TrustedRegularUsersAllUserClaim = SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Trusted, m_TrustedLoginProviderNameForRegularUsers);
					result = m_TrustedRegularUsersAllUserClaim;
				}
				else
				{
					result = m_TrustedRegularUsersAllUserClaim;
				}
			}
			return result;
		}
	}

	public bool MigrateTrustedExternalUsers
	{
		get
		{
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
			{
				ULS.SendTraceTag(8951110u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "This code is not enabled.");
				throw new InvalidOperationException();
			}
			return m_MigrateTrustedExternalUsers;
		}
	}

	public string TrustedLoginProviderNameForExternalUsers
	{
		get
		{
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
			{
				ULS.SendTraceTag(8951111u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "This code is not enabled.");
				throw new InvalidOperationException();
			}
			return m_TrustedLoginProviderNameForExternalUsers;
		}
	}

	internal SPClaim TrustedExternalUsersAllUserClaim
	{
		get
		{
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
			{
				ULS.SendTraceTag(8951112u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "This code is not enabled.");
				throw new InvalidOperationException();
			}
			SPClaim result = null;
			if (m_MigrateTrustedExternalUsers)
			{
				if (m_TrustedExternalUsersAllUserClaim == null)
				{
					m_TrustedExternalUsersAllUserClaim = SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Trusted, m_TrustedLoginProviderNameForExternalUsers);
					result = m_TrustedExternalUsersAllUserClaim;
				}
				else
				{
					result = m_TrustedExternalUsersAllUserClaim;
				}
			}
			return result;
		}
	}

	internal bool ObjectIdMode => m_ObjectIdMode;

	public SPClaimToSharePointOnlineMigrationConfiguration(Guid tenantId, Dictionary<Guid, Guid> farmIdMappings, HashSet<string> sourceEntitiesToSkip, Dictionary<string, SPMigrationMappingData> entityMappingData)
		: base("membership", "rolemanager", farmIdMappings, sourceEntitiesToSkip, entityMappingData)
	{
		if (Guid.Empty == tenantId)
		{
			throw new ArgumentException(null, "tenantId");
		}
		m_TenantId = tenantId;
		m_MigrateWindowsUsers = true;
	}

	public SPClaimToSharePointOnlineMigrationConfiguration(Guid tenantId, bool migrateWindowsUsers, string trustedLoginProviderNameForRegularUsers, string trustedLoginProviderNameForExternalUsers, Dictionary<Guid, Guid> farmIdMappings, HashSet<string> sourceEntitiesToSkip, Dictionary<string, SPMigrationMappingData> entityMappingData)
		: this(tenantId, farmIdMappings, sourceEntitiesToSkip, entityMappingData)
	{
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
		{
			ULS.SendTraceTag(8951075u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "This code is not enabled.");
			throw new InvalidOperationException();
		}
		m_MigrateWindowsUsers = migrateWindowsUsers;
		m_WindowsAllUserClaim = SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Windows, null);
		m_MigrateTrustedRegularUsers = !string.IsNullOrWhiteSpace(trustedLoginProviderNameForRegularUsers);
		m_TrustedLoginProviderNameForRegularUsers = trustedLoginProviderNameForRegularUsers;
		m_MigrateTrustedExternalUsers = !string.IsNullOrWhiteSpace(trustedLoginProviderNameForExternalUsers);
		m_TrustedLoginProviderNameForExternalUsers = trustedLoginProviderNameForExternalUsers;
	}

	public override SPMigrationMappingData GetMappingDataForEntity(SPMigrationEntity entity)
	{
		if (entity == null)
		{
			ULS.SendTraceTag(8951114u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		SPMigrationMappingData result = null;
		bool flag = false;
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
		{
			result = base.GetMappingDataForEntity(entity);
		}
		else if (entity.IncludesKey)
		{
			if (base.MappingData.ContainsKey(entity.Key))
			{
				ULS.SendTraceTag(16798423u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "The found a mapping for entity key value.");
				result = base.MappingData[entity.Key];
			}
			else if (entity.KeyClaim != null && base.MappingData.ContainsKey(entity.KeyClaim.Value))
			{
				ULS.SendTraceTag(16798424u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "The found a mapping for entity key claim value.");
				result = base.MappingData[entity.KeyClaim.Value];
			}
			else
			{
				ULS.SendTraceTag(16798425u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Did not find a mapping for entity.");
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
				ULS.SendTraceTag(16798426u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "The found a mapping for entity name value.");
				result = base.MappingData[entity.Name];
			}
			else if (entity.NameClaim != null && base.MappingData.ContainsKey(entity.NameClaim.Value))
			{
				ULS.SendTraceTag(16798427u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "The found a mapping for entity name claim value.");
				result = base.MappingData[entity.NameClaim.Value];
			}
			else
			{
				ULS.SendTraceTag(16798428u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Did not find a mapping for entity.");
				result = null;
			}
		}
		return result;
	}
}
