using System;
using Newtonsoft.Json;

namespace Microsoft.Office.Compliance.Policy.DLP.XPL.Client;

[JsonObject(/*Could not decode attribute arguments.*/)]
[Serializable]
public class ComplianceItem
{
	private int _version = 1;

	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public int Version
	{
		get
		{
			return _version;
		}
		set
		{
			_version = value;
		}
	}

	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public Guid? TenantId { get; set; }

	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string[] ClassificationType { get; set; }

	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public long[] ClassificationCount { get; set; }

	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public long[] ClassificationConfidence { get; set; }
}
