using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.ClientOM;

public sealed class TreePickerModelNode : IJsonSerializable
{
	public TreePickerNode Node { get; set; }

	public IList<TreePickerModelNode> Children { get; set; }

	public string FullName { get; set; }

	public string SerializeToJson()
	{
		return JsApiTransportUtils.GetSerializerInstance().Serialize(this);
	}

	public static TreePickerModelNode CreateFromJson(string json)
	{
		return JsApiTransportUtils.GetSerializerInstance().Deserialize<TreePickerModelNode>(json);
	}
}
