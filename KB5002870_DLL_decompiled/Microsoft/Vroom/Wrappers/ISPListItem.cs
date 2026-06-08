using System;
using System.Collections;
using Microsoft.Vroom.Models;

namespace Microsoft.Vroom.Wrappers;

internal interface ISPListItem : IHaveCTag, IHaveETag, IHaveTag, IHaveModifiedDateTime, IAmPreconditioned
{
	int ChildCount { get; }

	ISPUser CreatedBy { get; }

	DateTimeOffset? CreatedDateTime { get; }

	string Description { get; }

	int Id { get; }

	bool IsFile { get; }

	bool IsFolder { get; }

	ISPUser LastModifiedBy { get; }

	string Name { get; }

	ISPList ParentList { get; set; }

	Guid ParentUniqueId { get; }

	string ParentUrl { get; }

	string ProgId { get; set; }

	Hashtable Properties { get; }

	string ServerRedirectedUrl { get; }

	long Size { get; }

	Guid UniqueId { get; }

	string Url { get; }

	string WebDavUrl { get; }

	string WebUrl { get; }

	byte[] XorHash { get; }

	DateTimeOffset? DatePictureTaken { get; }

	bool IsDeleted { get; }

	object this[string fieldName] { get; }

	DateTime GetValueAsDateTime(string name, bool shouldThrowIfMissing = true);

	object GetValueAsObject(string name, bool shouldThrowIfMissing = true);

	string GetValueAsString(string name, bool shouldThrowIfMissing = true);

	void UpdateItem();
}
