using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Net;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

[DataContract]
public class ContentItem : IVersionable<ContentItem>
{
	private ulong docId;

	private string id;

	[DataMember]
	[Key]
	public string Id
	{
		get
		{
			return id;
		}
		set
		{
			id = value;
			docId = ulong.Parse(value, CultureInfo.InvariantCulture);
		}
	}

	[DataMember]
	public string Title { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string Summary { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string SiteTitle { get; set; }

	[DataMember]
	public string SiteAddress { get; set; }

	[DataMember]
	[JsonConverter(typeof(StringEnumConverter))]
	public ContentItemType ItemType { get; set; }

	[DataMember]
	[JsonConverter(typeof(StringEnumConverter))]
	public ContentItemSource ItemSource { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public PreviewInfo PreviewInfo { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public TimeSpan? MediaDuration { get; set; }

	[DataMember]
	public string Address { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string RedirectAddress { get; set; }

	[DataMember(Name = "LastModified")]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public DateTime UtcLastModified => LastModified.UtcDateTime;

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public bool? LikedByMe { get; set; }

	[DataMember]
	public ActivityCounts Counts { get; set; }

	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public List<string> Tags { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public Activity Tidbit { get; set; }

	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public DateTimeOffset? FavoritedAt { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public IList<ContentItemProperty> Properties { get; set; }

	[IgnoreDataMember]
	[JsonIgnore]
	internal ActivityData InternalActivityData { get; set; }

	[IgnoreDataMember]
	[JsonIgnore]
	internal ulong DocId
	{
		get
		{
			return docId;
		}
		set
		{
			docId = value;
			id = value.ToString(CultureInfo.InvariantCulture);
		}
	}

	[IgnoreDataMember]
	[JsonIgnore]
	internal DateTimeOffset LastModified { get; set; }

	public ContentItem()
	{
		DocId = docId;
	}

	public ContentItem(ulong docId)
	{
		DocId = docId;
	}

	public ContentItem ToVersion(int version)
	{
		if (version == 1)
		{
			return this;
		}
		throw new MiddleTierException(DelveApiErrorCode.UnsupportedVersionRequested, "Unsupported version requested.", HttpStatusCode.NotAcceptable);
	}
}
