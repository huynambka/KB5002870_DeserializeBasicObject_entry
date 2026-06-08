using System.Collections.Generic;
using System.Web.Script.Serialization;
using Microsoft.Office.Project.Server.ClientOM;

namespace Microsoft.Office.Project.Server.Library;

public class TPModelProducer
{
	private Dictionary<string, TreePickerModelNode> _dict;

	public Dictionary<string, TreePickerModelNode> Dict => _dict;

	public TPModelProducer()
	{
		_dict = new Dictionary<string, TreePickerModelNode>();
		TreePickerModelNode value = new TreePickerModelNode
		{
			Node = new TreePickerNode
			{
				DisplayString = "",
				HasChildren = false,
				Id = "",
				ParentId = ""
			},
			FullName = "",
			Children = new List<TreePickerModelNode>()
		};
		_dict[""] = value;
	}

	public void Insert(string displayString, string fullName, string id, string parentId)
	{
		Insert(displayString, fullName, id, parentId, null);
	}

	public void Insert(string displayString, string fullName, string id, string parentId, Dictionary<string, string> namedProperties)
	{
		string text = parentId;
		if (parentId == null)
		{
			text = string.Empty;
		}
		TreePickerModelNode treePickerModelNode = new TreePickerModelNode();
		treePickerModelNode.Node = new TreePickerNode();
		treePickerModelNode.Children = new List<TreePickerModelNode>();
		treePickerModelNode.Node.DisplayString = displayString;
		treePickerModelNode.Node.Id = id;
		treePickerModelNode.Node.ParentId = text;
		treePickerModelNode.FullName = fullName;
		treePickerModelNode.Node.NamedProperties = namedProperties;
		if (_dict.ContainsKey(text))
		{
			_dict[text].Node.HasChildren = true;
			_dict[text].Children.Add(treePickerModelNode);
		}
		_dict[id] = treePickerModelNode;
	}

	public string SerializeModel()
	{
		JavaScriptSerializer serializerInstance = JsApiTransportUtils.GetSerializerInstance();
		return serializerInstance.Serialize(_dict);
	}

	public string SerializeModelWithMaxJsonLength(int maxValue)
	{
		JavaScriptSerializer serializerInstance = JsApiTransportUtils.GetSerializerInstance();
		serializerInstance.MaxJsonLength = maxValue;
		return serializerInstance.Serialize(_dict);
	}
}
