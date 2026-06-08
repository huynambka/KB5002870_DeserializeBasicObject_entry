using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal class SecurityProvider : ISecurityProvider
{
	private readonly Guid partitionId;

	private SecurityProvider()
	{
		partitionId = Guid.Empty;
	}

	private SecurityProvider(Guid partitionId)
	{
		this.partitionId = partitionId;
	}

	internal static ISecurityProvider CreateDefaultSecurityProvider(Guid partitionId)
	{
		if (partitionId == Guid.Empty)
		{
			ULS.SendTraceWithCallStackTag(8982691u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "SecurityProvider.CreateDefaultSecurityProvider(): partitionId is Guid.Empty");
		}
		return new SecurityProvider(partitionId);
	}

	public TaxonomyRights GetTaxonomyRights(SPAcl<TaxonomyRights> acl)
	{
		return Security.GetTaxonomyRights(acl);
	}

	public void DeserializePermission(IDataReader dataReader, SPAcl<TaxonomyRights> acl, List<Guid> siteCollectionIds, SharedUrlStringCollection siteCollectionUrls)
	{
		ExecuteUsingClaimsOperationContextScope(delegate
		{
			Security.DeserializePermission(dataReader, acl, siteCollectionIds, siteCollectionUrls);
		});
	}

	public void DeserializePermissions(IDataReader dataReader, SPAcl<TaxonomyRights> acl)
	{
		ExecuteUsingClaimsOperationContextScope(delegate
		{
			Security.DeserializePermissions(dataReader, acl);
		});
	}

	public SPAce<TaxonomyRights> AddPermission(SPAcl<TaxonomyRights> acl, string principalName, TaxonomyRights grantedPermissions)
	{
		SPAce<TaxonomyRights> ace = null;
		ExecuteUsingClaimsOperationContextScope(delegate
		{
			ace = Security.AddPermission(acl, principalName, grantedPermissions);
		});
		return ace;
	}

	public void AddPermissions(SPAcl<TaxonomyRights> acl, ICollection<KeyValuePair<string, TaxonomyRights>> permissions)
	{
		ExecuteUsingClaimsOperationContextScope(delegate
		{
			Security.AddPermissions(acl, permissions);
		});
	}

	public void SetPermissions(string principalName, TaxonomyRights rights, bool doAppend, SPAcl<TaxonomyRights> acl)
	{
		ExecuteUsingClaimsOperationContextScope(delegate
		{
			Security.SetPermissions(principalName, rights, doAppend, acl);
		});
	}

	private void ExecuteUsingClaimsOperationContextScope(Action action)
	{
		if (partitionId == Guid.Empty)
		{
			ULS.SendTraceWithCallStackTag(8982720u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Executing unscoped AD lookup");
			action();
			return;
		}
		ULS.SendTraceTag(8982721u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Resolving ACE using partition-scoped AD lookup. PartitionId = {0}", partitionId);
		try
		{
			SPClaimsOperationContextScope val = SPClaimsOperationContextScope.Create(SPClaimsOperationContext.CreateFromSiteSubscriptionId(partitionId), (ExpFeatureId?)ExpFeatureId.TaxonomyScopedADQueries);
			try
			{
				action();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8982722u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Unable to resolve ACE using partition-scoped AD lookup. PartitionId = {0}, Exception: {1}", partitionId, ex);
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TaxonomyScopedADQueries))
			{
				throw;
			}
		}
	}
}
