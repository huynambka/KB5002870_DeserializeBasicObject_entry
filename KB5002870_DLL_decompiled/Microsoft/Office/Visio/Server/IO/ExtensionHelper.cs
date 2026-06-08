using System;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.IO;

internal static class ExtensionHelper
{
	public const string ExtensionRowPropertyName = "RowEx";

	private const string ExtensionCoreRowPropertyName = "CoreEx";

	private const string SingletonExtensionRowPropertyName = "SingletonRowEx";

	private static readonly Type[] SheetCoreTypes = new Type[4]
	{
		typeof(DocumentCore),
		typeof(PageCore),
		typeof(StyleCore),
		typeof(ShapeCore)
	};

	private static readonly Type[] SheetTypes = new Type[5]
	{
		typeof(Document),
		typeof(Page),
		typeof(Master),
		typeof(Style),
		typeof(Shape)
	};

	internal static ExtensionRowInfo RegisterExtensionRow(Document document, ExtensionSectionInfo ExtensionSectionInfo)
	{
		ExtensionRowInfo result = default(ExtensionRowInfo);
		MetaType metaType;
		if (ExtensionSectionInfo.IsBuiltIn)
		{
			Type systemType = ExtensionSectionInfo.MetaType.GetPropertyAtPosition(new Position(0, 0)).SystemType;
			metaType = document.Metadata.InternalRegisterTypeEx(systemType);
			result.IsBuiltIn = true;
		}
		else
		{
			metaType = document.Metadata.InternalRegisterTypeEx();
			if (ExtensionSectionInfo.NamedSection)
			{
				MetaProperty.RegisterNameIndexerEx("RowEx", metaType.TypeId, ExtensionSectionInfo.MetaType.TypeId);
			}
			else
			{
				MetaProperty.RegisterIndexerEx("RowEx", metaType.TypeId, ExtensionSectionInfo.MetaType.TypeId);
			}
		}
		result.MetaTypeId = metaType.TypeId;
		return result;
	}

	internal static MetaType RegisterExtensionSection(Document document, string sectionName)
	{
		MetaType metaType = document.Metadata.InternalRegisterTypeEx(typeof(VObject));
		MetaType metaType2 = document.Metadata.InternalRegisterTypeEx();
		MetaProperty metaProperty = MetaProperty.RegisterEx(sectionName, metaType2.TypeId, metaType.TypeId);
		Type[] sheetTypes = SheetTypes;
		foreach (Type systemType in sheetTypes)
		{
			MetaType metaType3 = MetaType.RegisterEx(systemType);
			MetaProperty.Register(metaProperty, metaType3.TypeId);
		}
		return metaType2;
	}

	internal static int EnsureRegisterSectionExtensionCoreRow(Document document, ExtensionSectionInfo ExtensionSectionInfo)
	{
		MetaType metaType = MetaType.FromTypeId(ExtensionSectionInfo.MetaType.TypeId);
		MetaType metaType2 = document.Metadata.InternalRegisterTypeEx();
		string name = (ExtensionSectionInfo.IsGeometrySection ? "Core" : "CoreEx");
		MetaProperty metaProperty = metaType.TryGetPropertyByName(name);
		if (metaProperty == null)
		{
			MetaProperty.RegisterEx(name, metaType2.TypeId, ExtensionSectionInfo.MetaType.TypeId);
		}
		return metaType2.TypeId;
	}

	internal static int[] EnsureRegisterSingletonExtensionRows(Document document)
	{
		int[] array = new int[SheetCoreTypes.Length];
		for (int i = 0; i < SheetCoreTypes.Length; i = checked(i + 1))
		{
			MetaType metaType = document.Metadata.InternalRegisterTypeEx(SheetCoreTypes[i]);
			MetaProperty metaProperty = metaType.TryGetPropertyByName("SingletonRowEx");
			int num;
			if (metaProperty != null)
			{
				num = metaProperty.MetaTypeId;
			}
			else
			{
				MetaType metaType2 = document.Metadata.InternalRegisterTypeEx();
				num = metaType2.TypeId;
				MetaProperty.RegisterEx("SingletonRowEx", num, metaType.TypeId);
			}
			array[i] = num;
		}
		return array;
	}

	internal static ValueNode TryEnsureExtensionCoreRow(ValueNode parentNode, string cellName, ref MetaProperty property)
	{
		MetaProperty metaProperty = parentNode.GetMetaType().TryGetProperty("CoreEx");
		if (metaProperty != null)
		{
			parentNode = parentNode.EnsureNode(metaProperty);
			property = MetaType.FromTypeId(metaProperty.MetaTypeId).TryGetProperty(cellName);
		}
		return parentNode;
	}

	internal static ValueNode TryEnsureExtensionSingletonCellNode(VObject vobject, string cellName, ref MetaProperty property)
	{
		int metaTypeId;
		switch (vobject.GetTypeCode())
		{
		case VObject.TypeCode.Document:
			metaTypeId = DocumentCore.MetaTypeId;
			break;
		case VObject.TypeCode.Master:
		case VObject.TypeCode.Page:
			metaTypeId = PageCore.MetaTypeId;
			break;
		case VObject.TypeCode.Shape:
			metaTypeId = ShapeCore.MetaTypeId;
			break;
		case VObject.TypeCode.Style:
			metaTypeId = StyleCore.MetaTypeId;
			break;
		default:
			throw new ArgumentException("Invalid VObject type", "vobject");
		}
		MetaProperty metaProperty = MetaType.FromTypeId(metaTypeId).TryGetPropertyByName("SingletonRowEx");
		if (metaProperty != null)
		{
			property = MetaType.FromTypeId(metaProperty.MetaTypeId).TryGetPropertyByName(cellName);
			if (property != null)
			{
				ValueNode parent = vobject.Sheet.EnsureRoot();
				parent = parent.EnsureNodeAtPosition(Shape.CoreProperty.Position);
				return parent.EnsureNodeAtPosition(metaProperty.Position);
			}
		}
		return null;
	}

	internal static bool TryGetExtensionSectionByName(string sectionName, VObject parent, ref int metaTypeId, ref int index)
	{
		MetaType metaType = null;
		metaType = parent.GetTypeCode() switch
		{
			VObject.TypeCode.Document => MetaType.FromTypeId(Document.MetaTypeId), 
			VObject.TypeCode.Master => MetaType.FromTypeId(Master.MetaTypeId), 
			VObject.TypeCode.Page => MetaType.FromTypeId(Page.MetaTypeId), 
			VObject.TypeCode.Shape => MetaType.FromTypeId(Shape.MetaTypeId), 
			VObject.TypeCode.Style => MetaType.FromTypeId(Style.MetaTypeId), 
			_ => throw new ArgumentException("Invalid VObject type", "parent"), 
		};
		if (metaType == null)
		{
			return false;
		}
		MetaProperty metaProperty = metaType.TryGetPropertyByName(sectionName);
		if (metaProperty == null)
		{
			return false;
		}
		metaTypeId = metaProperty.MetaTypeId;
		index = metaProperty.Index;
		return true;
	}

	internal static Type ParseCellValueType(string value)
	{
		switch (value)
		{
		case "BYTE":
		case "CAL":
			return typeof(byte);
		case "CHAR":
			return typeof(char);
		case "BOOL":
			return typeof(bool);
		case "WORD":
			return typeof(ushort);
		case "SHORT":
			return typeof(short);
		case "DWORD":
			return typeof(uint);
		case "LONG":
			return typeof(int);
		case "FLOAT":
			return typeof(float);
		case "DOUBLE":
		case "UNUM":
		case "TWIPS":
		case "PCTU100_5":
			return typeof(double);
		case "PERCENT":
			return typeof(double);
		case "GUID":
			return typeof(Guid);
		case "STRING":
			return typeof(string);
		case "MULTIDIM":
		case "ANY":
			return typeof(object);
		default:
			return null;
		}
	}

	internal static Type GetBuiltInSectionType(string sectionName, ref bool namedSection)
	{
		switch (XmlNameMap.GetXmlNameID(sectionName))
		{
		case XmlNameID.Paragraph:
			namedSection = false;
			return typeof(ParagraphFormatList);
		case XmlNameID.Scratch:
			namedSection = false;
			return typeof(ScratchItemList);
		case XmlNameID.Character:
			namedSection = false;
			return typeof(CharacterFormatList);
		case XmlNameID.Field:
			namedSection = false;
			return typeof(TextFieldList);
		case XmlNameID.Layer:
			namedSection = false;
			return typeof(LayerList);
		case XmlNameID.LineGradient:
			namedSection = false;
			return typeof(LineGradientStopList);
		case XmlNameID.FillGradient:
			namedSection = false;
			return typeof(FillGradientStopList);
		case XmlNameID.Reviewer:
			namedSection = false;
			return typeof(ReviewerList);
		case XmlNameID.Annotation:
			namedSection = false;
			return typeof(AnnotationList);
		case XmlNameID.Geometry:
			namedSection = true;
			return typeof(Geometry);
		case XmlNameID.User:
			namedSection = true;
			return typeof(UserItemList);
		case XmlNameID.Property:
			namedSection = true;
			return typeof(DataItemList);
		case XmlNameID.ActionTag:
			namedSection = true;
			return typeof(ActionTagList);
		case XmlNameID.Hyperlink:
			namedSection = true;
			return typeof(HyperlinkList);
		case XmlNameID.Connection:
			return typeof(ConnectionPointList);
		case XmlNameID.Control:
			return typeof(ControlPointList);
		case XmlNameID.Actions:
			return typeof(ActionList);
		case XmlNameID.Tabs:
			return typeof(TabFormatList);
		default:
			return null;
		}
	}
}
