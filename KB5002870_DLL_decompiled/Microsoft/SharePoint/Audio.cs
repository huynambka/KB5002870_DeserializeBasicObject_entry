using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.SharePoint;

[DataContract]
public class Audio
{
	[JsonExtensionData]
	public Dictionary<string, object> AdditionalProperties { get; set; }

	[DataMember(Name = "albumArtist", EmitDefaultValue = false)]
	public string AlbumArtist { get; set; }

	[DataMember(Name = "albumTitle", EmitDefaultValue = false)]
	public string AlbumTitle { get; set; }

	[DataMember(Name = "artist", EmitDefaultValue = false)]
	public string[] Artist { get; set; }

	[DataMember(Name = "channelCount", EmitDefaultValue = false)]
	public uint? ChannelCount { get; set; }

	[DataMember(Name = "composer", EmitDefaultValue = false)]
	public string[] Composer { get; set; }

	[DataMember(Name = "encodingBitrate", EmitDefaultValue = false)]
	public ulong? EncodingBitrate { get; set; }

	[DataMember(Name = "format", EmitDefaultValue = false)]
	public string Format { get; set; }

	[DataMember(Name = "genre", EmitDefaultValue = false)]
	public string[] Genre { get; set; }

	[DataMember(Name = "sampleRate", EmitDefaultValue = false)]
	public uint? SampleRate { get; set; }

	[DataMember(Name = "sampleSize", EmitDefaultValue = false)]
	public uint? SampleSize { get; set; }

	[DataMember(Name = "trackNumber", EmitDefaultValue = false)]
	public uint? TrackNumber { get; set; }
}
