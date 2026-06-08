using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.SharePoint;

[DataContract]
public class OfficeBundle
{
	[JsonExtensionData]
	public Dictionary<string, object> AdditionalProperties { get; set; }

	[DataMember(Name = "ctag")]
	public string CTag { get; set; }

	[DataMember(Name = "fatalError", EmitDefaultValue = false)]
	public bool? FatalError { get; set; }

	[DataMember(Name = "errorInfo", EmitDefaultValue = false)]
	public string ErrorInfo { get; set; }

	[DataMember(Name = "version")]
	public string Version { get; set; }

	[DataMember(Name = "generationTime", EmitDefaultValue = false)]
	public DateTime? GenerationTime { get; set; }

	[DataMember(Name = "generationReason", EmitDefaultValue = false)]
	public string GenerationReason { get; set; }
}
