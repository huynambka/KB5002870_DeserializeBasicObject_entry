using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Serialization;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class StructuralEditingContextMenu : IBinarySerializable
{
	internal enum Action : byte
	{
		None,
		xCollectionInsertBefore,
		xCollectionInsertAfter,
		xCollectionRemove,
		xCollectionRemoveAll,
		xCollectionInsert,
		xReplace
	}

	private Action _action;

	private string _xmlToEdit;

	private string _caption;

	internal Action ButtonAction => _action;

	internal string XmlToEdit => _xmlToEdit;

	internal string Caption => _caption;

	internal StructuralEditingContextMenu()
	{
	}

	internal StructuralEditingContextMenu(Action action, string xmlToEdit, string caption)
	{
		_action = action;
		_xmlToEdit = xmlToEdit;
		_caption = caption;
	}

	internal bool Parse(XPathNavigator xsfButton)
	{
		string attribute = xsfButton.GetAttribute("action", string.Empty);
		if (string.IsNullOrEmpty(attribute))
		{
			return false;
		}
		switch (attribute)
		{
		case "xCollection::insertBefore":
			_action = Action.xCollectionInsertBefore;
			break;
		case "xCollection::insertAfter":
			_action = Action.xCollectionInsertAfter;
			break;
		case "xCollection::remove":
			_action = Action.xCollectionRemove;
			break;
		case "xCollection::removeAll":
			_action = Action.xCollectionRemoveAll;
			break;
		case "xCollection::insert":
			_action = Action.xCollectionInsert;
			break;
		case "xReplace::replace":
			_action = Action.xReplace;
			break;
		default:
			return false;
		}
		_xmlToEdit = xsfButton.GetAttribute("xmlToEdit", string.Empty);
		_caption = xsfButton.GetAttribute("caption", string.Empty);
		return true;
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write((byte)_action);
		writer.WriteStringOrNull(_xmlToEdit);
		writer.WriteStringOrNull(_caption);
	}

	internal void Deserialize(EnhancedBinaryReader reader)
	{
		_action = (Action)reader.ReadByte();
		_xmlToEdit = reader.ReadStringOrNull();
		_caption = reader.ReadStringOrNull();
	}
}
