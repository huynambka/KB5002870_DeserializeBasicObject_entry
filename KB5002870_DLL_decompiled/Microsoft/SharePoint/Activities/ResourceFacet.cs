using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities;

[ClientCallableType(ServerTypeId = "BEDB24AF-DBDE-4F2E-B9CA-97150485711D", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal sealed class ResourceFacet
{
	[ClientCallable(Name = "serverRelativePath")]
	[DataMember]
	public SPResourcePath ServerRelativePath { get; internal set; }

	[ClientCallable(Name = "listId")]
	[DataMember]
	public string ListId { get; internal set; }

	[ClientCallable(Name = "itemId")]
	[DataMember]
	public string ItemId { get; internal set; }

	[ClientCallable(Name = "itemUniqueId")]
	[DataMember]
	public string ItemUniqueId { get; internal set; }

	[ClientCallable(Name = "fileSystemObjectType")]
	[DataMember]
	public SPFileSystemObjectType FileSystemObjectType { get; internal set; }

	[ClientCallable(Name = "fileType")]
	[DataMember]
	public string FileType { get; internal set; }

	[ClientCallable(Name = "title")]
	[DataMember]
	public string Title { get; internal set; }

	[ClientCallable(Name = "contentTypeId")]
	[DataMember]
	public string ContentTypeId { get; internal set; }

	[ClientCallable(Name = "webId")]
	[DataMember]
	public string WebId { get; internal set; }

	[ClientCallable(Name = "siteId")]
	[DataMember]
	public string SiteId { get; internal set; }

	[ClientCallable(Name = "orgId")]
	[DataMember]
	public string OrgId { get; internal set; }
}
