using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.SharePoint;

[DataContract]
public class Photo
{
	[JsonExtensionData]
	public Dictionary<string, object> AdditionalProperties { get; set; }

	[DataMember(Name = "cameraManufacturer", EmitDefaultValue = false)]
	public string CameraManufacturer { get; set; }

	[DataMember(Name = "cameraModel", EmitDefaultValue = false)]
	public string CameraModel { get; set; }

	[DataMember(Name = "dateTaken", EmitDefaultValue = false)]
	public DateTime? DateTaken { get; set; }

	[DataMember(Name = "exposureTimeNumerator", EmitDefaultValue = false)]
	public int? ExposureTimeNumerator { get; set; }

	[DataMember(Name = "exposureTimeDenominator", EmitDefaultValue = false)]
	public int? ExposureTimeDenominator { get; set; }

	[DataMember(Name = "fNumber", EmitDefaultValue = false)]
	public double? FNumber { get; set; }

	[DataMember(Name = "focalLength", EmitDefaultValue = false)]
	public double? FocalLength { get; set; }

	[DataMember(Name = "width", EmitDefaultValue = false)]
	public uint? HorizontalSize { get; set; }

	[DataMember(Name = "isAnimated", EmitDefaultValue = false)]
	public bool? IsAnimated { get; set; }

	[DataMember(Name = "isoSpeed", EmitDefaultValue = false)]
	public ushort? IsoSpeed { get; set; }

	[DataMember(Name = "lensModel", EmitDefaultValue = false)]
	public string LensModel { get; set; }

	[DataMember(Name = "orientation", EmitDefaultValue = false)]
	public short? Orientation { get; set; }

	[DataMember(Name = "height", EmitDefaultValue = false)]
	public uint? VerticalSize { get; set; }
}
