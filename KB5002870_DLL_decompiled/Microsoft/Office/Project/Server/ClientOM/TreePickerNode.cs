using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.ClientOM;

public sealed class TreePickerNode : IJsonSerializable
{
	public string DisplayString { get; set; }

	public bool HasChildren { get; set; }

	public string Id { get; set; }

	public string ParentId { get; set; }

	public Dictionary<string, string> NamedProperties { get; set; }

	public string SerializeToJson()
	{
		return JsApiTransportUtils.GetSerializerInstance().Serialize(this);
	}

	public static TreePickerNode CreateFromJson(string json)
	{
		return JsApiTransportUtils.GetSerializerInstance().Deserialize<TreePickerNode>(json);
	}
}
