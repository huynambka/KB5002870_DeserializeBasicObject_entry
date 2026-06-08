using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.SharePoint;

[DataContract]
internal class MediaServiceMetadata
{
	[JsonExtensionData]
	public Dictionary<string, object> AdditionalProperties { get; set; }

	[DataMember(Name = "ctag", EmitDefaultValue = false)]
	public string CTag { get; set; }

	[DataMember(Name = "generationTime", EmitDefaultValue = false)]
	public DateTime GenerationTime { get; set; }

	[DataMember(Name = "lastStreamUpdateTime", EmitDefaultValue = false)]
	public DateTime? LastStreamUpdateTime { get; set; }

	[DataMember(Name = "address", EmitDefaultValue = false)]
	public Address Address { get; set; }

	[DataMember(Name = "aipLabel", EmitDefaultValue = false)]
	public AipLabel AipLabel { get; set; }

	[DataMember(Name = "audio", EmitDefaultValue = false)]
	public Audio Audio { get; set; }

	[DataMember(Name = "faces", EmitDefaultValue = false)]
	public Face[] Faces { get; set; }

	[DataMember(Name = "imageCaption", EmitDefaultValue = false)]
	public ImageCaption ImageCaption { get; set; }

	[DataMember(Name = "lenses", EmitDefaultValue = false)]
	public Lenses Lenses { get; set; }

	[DataMember(Name = "location", EmitDefaultValue = false)]
	public Location Location { get; set; }

	[DataMember(Name = "media", EmitDefaultValue = false)]
	public Media Media { get; set; }

	[DataMember(Name = "officeBundle", EmitDefaultValue = false)]
	public OfficeBundle OfficeBundle { get; set; }

	[DataMember(Name = "photo", EmitDefaultValue = false)]
	public Photo Photo { get; set; }

	[DataMember(Name = "photoHeuristics", EmitDefaultValue = false)]
	public PhotoHeuristics PhotoHeuristics { get; set; }

	[DataMember(Name = "sha1CollisionDetected", EmitDefaultValue = false)]
	public bool? Sha1CollisionDetected { get; set; }

	[DataMember(Name = "tags", EmitDefaultValue = false)]
	public Tag[] Tags { get; set; }

	[DataMember(Name = "text", EmitDefaultValue = false)]
	public TextEntity[] Text { get; set; }

	[DataMember(Name = "video", EmitDefaultValue = false)]
	public Video Video { get; set; }

	[DataMember(Name = "wordDump", EmitDefaultValue = false)]
	public string WordDump { get; set; }

	public MediaServiceMetadata Clone()
	{
		return DeserializeMetadata(SerializeMetadata(this));
	}

	public MediaServiceMetadata FastMetadata()
	{
		MediaServiceMetadata mediaServiceMetadata = new MediaServiceMetadata();
		mediaServiceMetadata.Audio = ((Audio == null) ? null : new Audio
		{
			Format = Audio.Format
		});
		mediaServiceMetadata.Lenses = ((Lenses == null) ? null : new Lenses
		{
			OfficeLens = Lenses.OfficeLens
		});
		mediaServiceMetadata.Media = ((Media == null) ? null : new Media
		{
			Duration = Media.Duration,
			Title = Media.Title
		});
		mediaServiceMetadata.OfficeBundle = ((OfficeBundle == null) ? null : new OfficeBundle
		{
			CTag = OfficeBundle.CTag,
			FatalError = OfficeBundle.FatalError,
			ErrorInfo = OfficeBundle.ErrorInfo,
			Version = OfficeBundle.Version,
			GenerationTime = OfficeBundle.GenerationTime,
			GenerationReason = OfficeBundle.GenerationReason
		});
		mediaServiceMetadata.Photo = ((Photo == null) ? null : new Photo
		{
			HorizontalSize = Photo.HorizontalSize,
			Orientation = Photo.Orientation,
			VerticalSize = Photo.VerticalSize
		});
		mediaServiceMetadata.Sha1CollisionDetected = Sha1CollisionDetected;
		mediaServiceMetadata.Tags = Tags;
		mediaServiceMetadata.Video = ((Video == null) ? null : new Video
		{
			EncodingBitrate = Video.EncodingBitrate,
			FourCC = Video.FourCC,
			FrameHeight = Video.FrameHeight,
			FrameWidth = Video.FrameWidth,
			ManifestMetadata = Video.ManifestMetadata
		});
		return mediaServiceMetadata;
	}

	public static MediaServiceMetadata DeserializeMetadata(string fieldValue)
	{
		MediaServiceMetadata result = null;
		if (!string.IsNullOrEmpty(fieldValue))
		{
			try
			{
				result = JsonConvert.DeserializeObject<MediaServiceMetadata>(fieldValue);
			}
			catch
			{
			}
		}
		return result;
	}

	public static string SerializeMetadata(MediaServiceMetadata metadata)
	{
		return JsonConvert.SerializeObject((object)metadata);
	}
}
