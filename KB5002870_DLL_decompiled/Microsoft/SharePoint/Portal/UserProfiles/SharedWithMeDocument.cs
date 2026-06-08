using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Portal.UserProfiles;

[ClientCallableType(Name = "SharedWithMeDocument", ServerTypeId = "{A45DAE1F-8138-4B06-95BF-9F3395ECA469}")]
internal class SharedWithMeDocument
{
	[ClientCallableProperty(SetProperty = false)]
	public int Id { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public IEnumerable<SharedWithMeDocumentUser> Authors { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public SPContentTypeId ContentTypeId { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string DocId { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string Extension { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string FileLeafRef { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string UrlPath { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool IsContainer { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool IsMyDocument { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string ListId { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string ListItemId { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public DateTime Modified { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public DateTime CreatedDateTime { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public IEnumerable<SharedWithMeDocumentUser> Editors { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string FileRef { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string ServerRedirectedUrl { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string ServerRedirectedEmbedUrl { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string ServerRedirectedPreviewUrl { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public IEnumerable<SharedWithMeDocumentUser> SharedWithInternal { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string SiteId { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string SiteUrl { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string WebId { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string UniqueId { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string TenantId { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string ProgId { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string Title { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string TenantName { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string ClickThroughId { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public int ChildCount { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public double ItemSize { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public int? WebTemplateId { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string ParentLink { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string ParentId { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string LinkingUrl { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public int SWMSourceFlag { get; set; }

	internal IEnumerable<SharedWithMeDocumentUser> SharedBy { get; set; }

	internal DateTime SharedDateTime { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public DateTime ModifiedDateTimeUTC { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public DateTime CreatedDateTimeUTC { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public DateTime SharedDateTimeUTC { get; set; }
}
