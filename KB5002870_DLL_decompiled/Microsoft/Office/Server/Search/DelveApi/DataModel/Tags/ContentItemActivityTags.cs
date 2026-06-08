using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.DelveApi.REST;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel.Tags;

[DataContract]
internal class ContentItemActivityTags : IVersionable<ContentItemActivityTags>
{
	[DataMember]
	public ulong DocumentId { get; set; }

	[DataMember]
	public IList<ActivityTag> ActivityTags { get; set; }

	public ContentItemActivityTags ToVersion(int version)
	{
		if (version == 1)
		{
			return this;
		}
		if (version >= 1 && version < 1)
		{
			ContentItemActivityTags contentItemActivityTags = new ContentItemActivityTags();
			contentItemActivityTags.DocumentId = DocumentId;
			contentItemActivityTags.ActivityTags = ActivityTags.Select((ActivityTag x) => x.ToVersion(version)).ToList();
			return contentItemActivityTags;
		}
		throw new MiddleTierException(DelveApiErrorCode.UnsupportedVersionRequested, "Unsupported version requested.", HttpStatusCode.NotAcceptable);
	}
}
