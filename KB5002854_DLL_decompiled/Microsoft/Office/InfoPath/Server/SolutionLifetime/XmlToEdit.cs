using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class XmlToEdit : IBinarySerializable
{
	[Flags]
	internal enum FileAttachmentAction : byte
	{
		None = 0,
		AllowAttach = 1,
		AllowRemove = 2,
		AllowDownload = 4
	}

	internal enum ComponentType
	{
		None = -1,
		Collection,
		Optional,
		Replace,
		TextList,
		Field,
		Image,
		FileAttachment,
		SharePointFileAttachment,
		SharePointAttachItem
	}

	private string _name;

	private ParsedXPath _containerXPath;

	private ParsedXPath _itemXPath;

	private string _controlName;

	private string _caption;

	private ComponentType _component;

	private int _maxLength;

	private bool _suppressAutoComplete;

	private bool _basicRichTextControl;

	private FileAttachmentAction _fileAttachmentAction;

	private List<Fragment> _fragments;

	private List<StructuralEditingContextMenu> _structuralEditingContextMenu;

	private ConverterLogLocation _converterLogLocation;

	internal ConverterLogLocation ConverterLogLocation
	{
		get
		{
			if (_converterLogLocation == null)
			{
				_converterLogLocation = ConverterLogLocation.NoInformation();
			}
			return _converterLogLocation;
		}
	}

	internal string Name => _name;

	internal ParsedXPath ContainerXPath => _containerXPath;

	internal ParsedXPath ItemXPath => _itemXPath;

	internal string ControlName
	{
		get
		{
			return _controlName;
		}
		set
		{
			_controlName = value;
		}
	}

	internal string Caption => _caption;

	internal ComponentType Component => _component;

	internal FileAttachmentAction FileAttachmentActions => _fileAttachmentAction;

	internal int MaxLength => _maxLength;

	internal bool AutoComplete => !_suppressAutoComplete;

	internal bool BasicRichTextBox => _basicRichTextControl;

	internal List<Fragment> Fragments => _fragments;

	internal List<StructuralEditingContextMenu> StructuralEditingContextMenus => _structuralEditingContextMenu;

	internal XmlToEdit()
	{
	}

	internal XmlToEdit(string name, ComponentType componentType, ParsedXPath itemXPath, string caption, string controlName)
	{
		_name = name;
		_component = componentType;
		_fragments = new List<Fragment>();
		_structuralEditingContextMenu = new List<StructuralEditingContextMenu>();
		_itemXPath = itemXPath;
		_controlName = controlName;
		_caption = caption;
	}

	internal bool Parse(XPathNavigator xmlToEditNode, XmlNamespaceManager solutionNamespaceManager, Solution solution)
	{
		XPathManager xPathManager = solution.XPathManager;
		_name = xmlToEditNode.GetAttribute("name", string.Empty);
		_name = SanitizeXmlToEditName(_name);
		_converterLogLocation = ConverterLogLocation.Manifest(xmlToEditNode);
		string text = xmlToEditNode.GetAttribute("container", string.Empty);
		if (!string.IsNullOrEmpty(text))
		{
			int num = text.IndexOf('[');
			if (num > 0 && text.EndsWith("]", StringComparison.Ordinal))
			{
				text = text.Substring(0, num);
			}
			_containerXPath = xPathManager.CreateXPath(text, XPathManager.GetNamespaceManagerFromNavigator(xmlToEditNode), ConverterLogId.ConverterXPathParsingFailedViews, ConverterLogLocation);
		}
		else
		{
			_containerXPath = null;
		}
		_controlName = xmlToEditNode.GetAttribute("viewContext", string.Empty);
		XPathNavigator xPathNavigator = xmlToEditNode.SelectSingleNode("xsf:editWith", solutionNamespaceManager);
		if (xPathNavigator != null)
		{
			_caption = xPathNavigator.GetAttribute("caption", string.Empty);
			string attribute = xPathNavigator.GetAttribute("component", string.Empty);
			_component = GetComponentTypeFromString(attribute);
			CheckComponentCompatibility(_component, solution);
			_maxLength = -1;
			string attribute2 = xPathNavigator.GetAttribute("maxLength", string.Empty);
			if (!string.IsNullOrEmpty(attribute2))
			{
				int.TryParse(attribute2, NumberStyles.Any, CultureInfo.InvariantCulture.NumberFormat, out _maxLength);
			}
			if (_component == ComponentType.FileAttachment)
			{
				string attribute3 = xPathNavigator.GetAttribute("allowedFileTypes", string.Empty);
				if (!string.IsNullOrEmpty(attribute3))
				{
					solution.ConverterLog.Add(ConverterLogId.ConverterFileAttachmentAllowableFileTypesSet, _converterLogLocation);
				}
			}
			string attribute4 = xPathNavigator.GetAttribute("autoComplete", string.Empty);
			_suppressAutoComplete = string.Equals(attribute4, "no");
		}
		if (_component != ComponentType.Replace)
		{
			string attribute5 = xmlToEditNode.GetAttribute("item", string.Empty);
			if (!string.IsNullOrEmpty(attribute5))
			{
				_itemXPath = xPathManager.CreateXPath(attribute5, XPathManager.GetNamespaceManagerFromNavigator(xmlToEditNode), ConverterLogId.ConverterXPathParsingFailedViews, ConverterLogLocation);
				if (!SupportedItemXPath(_itemXPath))
				{
					return false;
				}
			}
			else
			{
				_itemXPath = null;
			}
		}
		else
		{
			_itemXPath = xPathManager.CreateXPath(XPathManager.StaticXPath.Self);
		}
		XPathNodeIterator xPathNodeIterator = xPathNavigator.Select("xsf:fragmentToInsert/xsf:chooseFragment", solutionNamespaceManager);
		_fragments = new List<Fragment>();
		while (xPathNodeIterator.MoveNext())
		{
			Fragment fragment = new Fragment();
			fragment.Parse(xPathNodeIterator.Current, solution, this);
			_fragments.Add(fragment);
		}
		_structuralEditingContextMenu = new List<StructuralEditingContextMenu>();
		string xpath = string.Format(CultureInfo.InvariantCulture, "../../xsf:menuArea[@name='msoStructuralEditingContextMenu']/xsf:button[@xmlToEdit='{0}']", new object[1] { _name });
		XPathNodeIterator xPathNodeIterator2 = xmlToEditNode.Select(xpath, solutionNamespaceManager);
		foreach (XPathNavigator item in xPathNodeIterator2)
		{
			StructuralEditingContextMenu structuralEditingContextMenu = new StructuralEditingContextMenu();
			if (structuralEditingContextMenu.Parse(item))
			{
				_structuralEditingContextMenu.Add(structuralEditingContextMenu);
			}
			else if (_component == ComponentType.FileAttachment)
			{
				switch (item.GetAttribute("action", string.Empty))
				{
				case "xFileAttachment::attach":
					_fileAttachmentAction |= FileAttachmentAction.AllowAttach;
					break;
				case "xFileAttachment::download":
					_fileAttachmentAction |= FileAttachmentAction.AllowDownload;
					break;
				case "xFileAttachment::remove":
					_fileAttachmentAction |= FileAttachmentAction.AllowRemove;
					break;
				}
			}
		}
		return true;
	}

	internal void ParseXsf3(XPathNavigator viewNode, XmlNamespaceManager solutionNamespaceManager)
	{
		string xpath = string.Format(CultureInfo.InvariantCulture, "//xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf3:solutionDefinition/xsf3:viewsExtension/xsf3:viewExtension[@ref={0}]/xsf3:xmlToEditExtension[@ref={1}]", new object[2]
		{
			XPathPrintVisitor.EscapeQuotesForXPath(viewNode.GetAttribute("name", string.Empty)),
			XPathPrintVisitor.EscapeQuotesForXPath(_name)
		});
		XPathNavigator xPathNavigator = viewNode.SelectSingleNode(xpath, solutionNamespaceManager);
		if (xPathNavigator != null)
		{
			string attribute = xPathNavigator.GetAttribute("excludeHyperlinks", "");
			string attribute2 = xPathNavigator.GetAttribute("excludeTables", "");
			_basicRichTextControl = string.Equals(attribute, "yes", StringComparison.OrdinalIgnoreCase) && string.Equals(attribute2, "yes", StringComparison.OrdinalIgnoreCase);
		}
	}

	private static ComponentType GetComponentTypeFromString(string component)
	{
		ComponentType result = ComponentType.None;
		switch (component)
		{
		case "xCollection":
			result = ComponentType.Collection;
			break;
		case "xField":
			result = ComponentType.Field;
			break;
		case "xFileAttachment":
			result = ComponentType.FileAttachment;
			break;
		case "xImage":
			result = ComponentType.Image;
			break;
		case "xOptional":
			result = ComponentType.Optional;
			break;
		case "xReplace":
			result = ComponentType.Replace;
			break;
		case "xTextList":
			result = ComponentType.TextList;
			break;
		case "xSharePointFileAttachment":
			result = ComponentType.SharePointFileAttachment;
			break;
		case "xAttachItem":
			result = ComponentType.SharePointAttachItem;
			break;
		}
		return result;
	}

	private static void CheckComponentCompatibility(ComponentType component, Solution solution)
	{
		InfoPathResourceManager.Ids ids = InfoPathResourceManager.Ids.IDS_Null;
		switch (component)
		{
		case ComponentType.Image:
			if (solution.Information.MinimalClientToOpen < ClientVersion.InfoPath14)
			{
				ids = InfoPathResourceManager.Ids.PictureControlName;
			}
			break;
		case ComponentType.Replace:
			if (solution.Information.MinimalClientToOpen < ClientVersion.InfoPath14)
			{
				ids = InfoPathResourceManager.Ids.ChoiceControlName;
			}
			break;
		case ComponentType.TextList:
			if (solution.Information.MinimalClientToOpen < ClientVersion.InfoPath14)
			{
				ids = InfoPathResourceManager.Ids.TextListControlName;
			}
			break;
		}
		if (ids != InfoPathResourceManager.Ids.IDS_Null && solution.ConverterLog != null)
		{
			solution.ConverterLog.Add(ConverterLogId.ConverterControlUnknownControlComponent, ConverterLogLocation.NoInformation(), new StringUtils.DelayedExpansionStringId(ids));
		}
	}

	internal static string SanitizeXmlToEditName(string name)
	{
		name = Regex.Replace(name, "\\W", "_");
		return name;
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_name);
		ParsedXPath.SerializationHelper.Serialize(writer, _containerXPath);
		ParsedXPath.SerializationHelper.Serialize(writer, _itemXPath);
		writer.Write(_controlName);
		writer.Write(_caption);
		writer.Write((int)_component);
		writer.Write((byte)_fileAttachmentAction);
		writer.Write(_maxLength);
		writer.WriteObjectList(_fragments);
		writer.WriteObjectList(_structuralEditingContextMenu);
	}

	internal void Deserialize(EnhancedBinaryReader reader, Solution solution)
	{
		ParsedXPath.SerializationHelper serializationHelper = new ParsedXPath.SerializationHelper(solution.XPathManager);
		_name = reader.ReadString();
		_containerXPath = serializationHelper.Deserialize(reader);
		_itemXPath = serializationHelper.Deserialize(reader);
		_controlName = reader.ReadString();
		_caption = reader.ReadString();
		_component = (ComponentType)reader.ReadInt32();
		_fileAttachmentAction = (FileAttachmentAction)reader.ReadByte();
		_maxLength = reader.ReadInt32();
		_fragments = new List<Fragment>();
		reader.ReadObjectList(_fragments, delegate(EnhancedBinaryReader innerReader, out Fragment newObject)
		{
			newObject = new Fragment();
			newObject.Deserialize(innerReader, solution);
		});
		_structuralEditingContextMenu = new List<StructuralEditingContextMenu>();
		reader.ReadObjectList(_structuralEditingContextMenu, delegate(EnhancedBinaryReader innerReader, out StructuralEditingContextMenu newObject)
		{
			newObject = new StructuralEditingContextMenu();
			newObject.Deserialize(innerReader);
		});
	}

	private static bool SupportedItemXPath(ParsedXPath xPath)
	{
		List<AstNode> xPathSteps = xPath.GetXPathSteps();
		for (int i = 0; i < xPathSteps.Count; i++)
		{
			if (xPathSteps[i] is Axis)
			{
				Axis axis = xPathSteps[i] as Axis;
				if (axis.TypeOfAxis == Axis.AxisType.DescendantOrSelf || axis.TypeOfAxis == Axis.AxisType.Descendant)
				{
					return false;
				}
			}
		}
		return true;
	}
}
