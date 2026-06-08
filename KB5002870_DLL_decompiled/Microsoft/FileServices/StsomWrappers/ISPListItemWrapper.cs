using System;
using System.Collections;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices.StsomWrappers;

internal interface ISPListItemWrapper : ISPFieldWrapperValueSource
{
	string ContentType { get; }

	string ContentTypeId { get; set; }

	DateTime Created { get; }

	ISPUserWrapper Creator { get; }

	string ETag { get; }

	int Id { get; }

	SPFileLevel Level { get; }

	ISPListWrapper List { get; }

	MediaServiceMetadata MediaServiceFastMetadata { get; }

	DateTime Modified { get; }

	ISPUserWrapper Modifier { get; }

	string Name { get; }

	Guid ParentUniqueId { get; }

	Hashtable Properties { get; }

	Guid UniqueId { get; }

	string Url { get; }

	ISPListItemVersionsWrapper Versions { get; }

	int VersionId { get; }

	void Delete();

	void Update(NamedClientValueCollection fieldValues = null);
}
