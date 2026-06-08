using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Taxonomy.Cmdlet;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SiteSubscriptionMetadataSettings
{
	private Guid rawPartitionId;

	private MetadataWebServiceApplicationProxy metadataServiceProxy;

	public Uri ContentTypeSyndicationHub => metadataServiceProxy.GetContentTypeSyndicationHub(rawPartitionId);

	public bool IsSyndicationErrorReportEnabled => metadataServiceProxy.GetIsSyndicationErrorReportEnabled(rawPartitionId);

	private SiteSubscriptionMetadataSettings()
	{
	}

	internal SiteSubscriptionMetadataSettings(SPSiteSubscription siteSubscription, MetadataWebServiceApplicationProxy metadataServiceProxy)
	{
		rawPartitionId = metadataServiceProxy.GetRawPartitionId(siteSubscription);
		this.metadataServiceProxy = metadataServiceProxy;
	}
}
