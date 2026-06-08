using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Newtonsoft.Json;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "HubSiteCreationInformation", ServerTypeId = "{3E543825-FBF3-483A-BE67-55A70DD9B992}", ValueObject = true, IsBeta = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPHubSiteCreationInformation
{
	[ClientCallable(IsBeta = true)]
	[JsonProperty("Title")]
	public string Title { get; set; }

	[ClientCallableProperty(IsBeta = true)]
	[JsonProperty("SiteId")]
	public Guid SiteId { get; set; }

	[ClientCallableProperty(IsBeta = true)]
	[JsonProperty("TenantInstanceId")]
	public Guid TenantInstanceId { get; set; }

	[ClientCallableProperty(IsBeta = true)]
	[JsonProperty("SiteUrl")]
	public string SiteUrl { get; set; }

	[ClientCallableProperty(IsBeta = true)]
	[JsonProperty("LogoUrl")]
	public string LogoUrl { get; set; }

	[ClientCallableProperty(IsBeta = true)]
	[JsonProperty("Description")]
	public string Description { get; set; }

	[ClientCallableProperty(IsBeta = true)]
	[JsonProperty("Targets")]
	public string Targets { get; set; }

	[ClientCallableProperty(IsBeta = true)]
	public Guid SiteDesignId { get; set; }
}
