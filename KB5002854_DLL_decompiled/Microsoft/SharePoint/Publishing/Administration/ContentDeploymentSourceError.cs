using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ContentDeploymentSourceError
{
	public Guid SiteId { get; internal set; }

	public Guid WebId { get; internal set; }

	public string Url { get; internal set; }

	public string Title { get; internal set; }

	public Guid FeatureId { get; internal set; }

	public string FeatureDisplayName { get; internal set; }

	public bool IsFeatureHidden { get; internal set; }

	public ContentDeploymentSourceErrorType Error { get; internal set; }

	public bool IsWebScope => WebId != Guid.Empty;

	public ContentDeploymentSourceError()
	{
	}

	public ContentDeploymentSourceError(SPSite site, SPWeb web, ContentDeploymentSourceErrorType errorType)
		: this(site, web, errorType, Guid.Empty, string.Empty, isFeatureHidden: false)
	{
	}

	public ContentDeploymentSourceError(SPSite site, SPWeb web, ContentDeploymentSourceErrorType errorType, Guid featureId, string featureDisplayName, bool isFeatureHidden)
	{
		SiteId = site.ID;
		if (web == null)
		{
			Url = site.Url;
			Title = site.RootWeb.Title;
		}
		else
		{
			WebId = web.ID;
			Url = web.Url;
			Title = web.Title;
		}
		FeatureId = featureId;
		FeatureDisplayName = featureDisplayName;
		IsFeatureHidden = isFeatureHidden;
		Error = errorType;
	}
}
