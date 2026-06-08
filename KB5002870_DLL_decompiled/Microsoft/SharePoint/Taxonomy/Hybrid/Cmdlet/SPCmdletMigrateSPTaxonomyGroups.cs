using System;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.Taxonomy;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Taxonomy.Internal.Hybrid;

namespace Microsoft.SharePoint.Taxonomy.Hybrid.Cmdlet;

[Cmdlet("Copy", "SPTaxonomyGroups")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal class SPCmdletMigrateSPTaxonomyGroups : SPCmdlet
{
	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
	public string LocalTermStoreName { get; set; }

	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
	public Uri RemoteSiteUrl { get; set; }

	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
	public Uri LocalSiteUrl { get; set; }

	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
	public string[] GroupNames { get; set; }

	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
	public PSCredential Credential { get; set; }

	[Parameter(Mandatory = false)]
	public string AuthEndpoint { get; set; }

	[Parameter(Mandatory = false)]
	public string GraphApiEndpoint { get; set; }

	protected override void InternalValidate()
	{
	}

	protected override void InternalProcessRecord()
	{
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.HybridTaxonomyMigration))
		{
			throw new NotImplementedException();
		}
		ClientContext remoteClientContext = TermStoreFactory.GetRemoteClientContext(RemoteSiteUrl, Credential.UserName, Credential.Password, isReplication: false);
		CommonUtilities.ConfirmNotNull(remoteClientContext, "clientContext");
		TermStore remoteTermStore = TermStoreFactory.GetRemoteTermStore((ClientRuntimeContext)(object)remoteClientContext);
		CommonUtilities.ConfirmNotNull(remoteTermStore, "remoteTermStore");
		TermStore localTermStore = TermStoreFactory.GetLocalTermStore(LocalSiteUrl, LocalTermStoreName);
		CommonUtilities.ConfirmNotNull(localTermStore, "localTermStore");
		TaxonomyUserPrincipalNameMapper taxonomyUserPrincipalNameMapper = new TaxonomyUserPrincipalNameMapper(LocalSiteUrl, new UserCredential
		{
			UserName = Credential.UserName,
			Password = Credential.Password
		}, AuthEndpoint, GraphApiEndpoint);
		CommonUtilities.ConfirmNotNull(taxonomyUserPrincipalNameMapper, "principalNameMapper");
		DateTime utcNow = DateTime.UtcNow;
		try
		{
			Uri endPointUrl = new Uri(RemoteSiteUrl, "/_layouts/15/WsaUpload.ashx");
			ManagedWsaClient client = new ManagedWsaClient(endPointUrl);
			TaxonomyUserEngagement.Client = client;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19256352u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Taxonomy migration: failed initial the SLAPI client in before migration: {0}", ex);
		}
		try
		{
			ITaxonomyMigrator taxonomyMigrator = new CsomTaxonomyMigrator(remoteTermStore, localTermStore, taxonomyUserPrincipalNameMapper);
			taxonomyMigrator.MigrateGroups(GroupNames);
			TaxonomyUserEngagement.WriteLog("SharePointHybridTaxonomy_MigrationSucceeded", null, (DateTime.UtcNow - utcNow).TotalMilliseconds);
		}
		catch (Exception exception)
		{
			TaxonomyUserEngagement.WriteException("SharePointHybridTaxonomy_MigrationFailed", exception, null, (DateTime.UtcNow - utcNow).TotalMilliseconds);
			throw;
		}
		finally
		{
			TaxonomyUserEngagement.Flush();
		}
	}
}
