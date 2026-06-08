using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;

namespace Microsoft.Office.Project.Server.ClientOM;

internal class TransportConverter : JavaScriptConverter
{
	private static IDictionary<string, HashSet<int>> ValidEnumValues = new Dictionary<string, HashSet<int>>
	{
		{
			"SelectionModel",
			new HashSet<int>(new int[4] { 1, 2, 3, 4 })
		},
		{
			"SelectionOptions",
			new HashSet<int>(new int[2] { 1, 2 })
		},
		{
			"SearchMode",
			new HashSet<int>(new int[2] { 1, 2 })
		},
		{
			"TabBehavior",
			new HashSet<int>(new int[2] { 1, 2 })
		},
		{
			"TextDirection",
			new HashSet<int>(new int[2] { 1, 2 })
		}
	};

	private static Dictionary<Type, Func<IDictionary<string, object>, JavaScriptSerializer, object>> _deserializeMap = new Dictionary<Type, Func<IDictionary<string, object>, JavaScriptSerializer, object>>
	{
		{
			typeof(TreePickerNode),
			TreePickerNode_Deserialize
		},
		{
			typeof(TreePickerModelNode),
			TreePickerModelNode_Deserialize
		}
	};

	private static Dictionary<Type, Func<object, JavaScriptSerializer, IDictionary<string, object>>> _serializeMap = new Dictionary<Type, Func<object, JavaScriptSerializer, IDictionary<string, object>>>
	{
		{
			typeof(TreePickerNode),
			TreePickerNode_Serialize
		},
		{
			typeof(TreePickerModelNode),
			TreePickerModelNode_Serialize
		}
	};

	public override IEnumerable<Type> SupportedTypes => _deserializeMap.Keys;

	private static IDictionary<string, object> TreePickerNode_Serialize(object obj, JavaScriptSerializer serializer)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		TreePickerNode treePickerNode = (TreePickerNode)obj;
		object displayString = treePickerNode.DisplayString;
		if (displayString != null)
		{
			dictionary["displayString"] = displayString;
		}
		displayString = treePickerNode.HasChildren;
		if (displayString != null)
		{
			dictionary["hasChildren"] = displayString;
		}
		displayString = treePickerNode.Id;
		if (displayString != null)
		{
			dictionary["id"] = displayString;
		}
		displayString = treePickerNode.ParentId;
		if (displayString != null)
		{
			dictionary["parentId"] = displayString;
		}
		displayString = treePickerNode.NamedProperties;
		if (displayString != null)
		{
			dictionary["namedProperties"] = displayString;
		}
		return dictionary;
	}

	private static IDictionary<string, object> TreePickerModelNode_Serialize(object obj, JavaScriptSerializer serializer)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		TreePickerModelNode treePickerModelNode = (TreePickerModelNode)obj;
		object node = treePickerModelNode.Node;
		if (node != null)
		{
			dictionary["node"] = node;
		}
		node = treePickerModelNode.Children;
		if (node != null)
		{
			dictionary["children"] = node;
		}
		node = treePickerModelNode.FullName;
		if (node != null)
		{
			dictionary["fullName"] = node;
		}
		return dictionary;
	}

	private static object TreePickerNode_Deserialize(IDictionary<string, object> dictionary, JavaScriptSerializer serializer)
	{
		TreePickerNode treePickerNode = new TreePickerNode();
		if (dictionary.ContainsKey("displayString"))
		{
			treePickerNode.DisplayString = serializer.ConvertToType<string>(dictionary["displayString"]);
		}
		if (dictionary.ContainsKey("hasChildren"))
		{
			treePickerNode.HasChildren = serializer.ConvertToType<bool>(dictionary["hasChildren"]);
		}
		if (dictionary.ContainsKey("id"))
		{
			treePickerNode.Id = serializer.ConvertToType<string>(dictionary["id"]);
		}
		if (dictionary.ContainsKey("parentId"))
		{
			treePickerNode.ParentId = serializer.ConvertToType<string>(dictionary["parentId"]);
		}
		if (dictionary.ContainsKey("namedProperties"))
		{
			treePickerNode.NamedProperties = serializer.ConvertToType<Dictionary<string, string>>(dictionary["namedProperties"]);
		}
		return treePickerNode;
	}

	private static object TreePickerModelNode_Deserialize(IDictionary<string, object> dictionary, JavaScriptSerializer serializer)
	{
		TreePickerModelNode treePickerModelNode = new TreePickerModelNode();
		if (dictionary.ContainsKey("node"))
		{
			treePickerModelNode.Node = serializer.ConvertToType<TreePickerNode>(dictionary["node"]);
		}
		if (dictionary.ContainsKey("children"))
		{
			treePickerModelNode.Children = serializer.ConvertToType<IList<TreePickerModelNode>>(dictionary["children"]);
		}
		if (dictionary.ContainsKey("fullName"))
		{
			treePickerModelNode.FullName = serializer.ConvertToType<string>(dictionary["fullName"]);
		}
		return treePickerModelNode;
	}

	public override object Deserialize(IDictionary<string, object> dictionary, Type type, JavaScriptSerializer serializer)
	{
		return _deserializeMap[type](dictionary, serializer);
	}

	public override IDictionary<string, object> Serialize(object obj, JavaScriptSerializer serializer)
	{
		return _serializeMap[obj.GetType()](obj, serializer);
	}
}
