using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Microsoft.Office.Visio.Server.Model;

internal static class PropertySheet
{
	private static Dictionary<string, MetaProperty> documentPropertyTable = CreatePropertyTable(Document.MetaTypeId);

	private static Dictionary<string, MetaProperty> masterPropertyTable = CreatePropertyTable(Master.MetaTypeId);

	private static Dictionary<string, MetaProperty> stylePropertyTable = CreatePropertyTable(Style.MetaTypeId);

	private static Dictionary<string, MetaProperty> pagePropertyTable = CreatePropertyTable(Page.MetaTypeId);

	private static Dictionary<string, MetaProperty> shapePropertyTable = CreatePropertyTable(Shape.MetaTypeId);

	public static void Initialize()
	{
		RuntimeHelpers.RunClassConstructor(typeof(PropertySheet).TypeHandle);
	}

	public static bool TryResolveName(VObject vobject, string name, out TreePath path)
	{
		if (TryResolveName(vobject, name, out PositionTreePath path2))
		{
			path = new TreePath(path2.GetItems());
			return true;
		}
		path = TreePath.Empty;
		return false;
	}

	public static bool TryResolveName(VObject vobject, string name, out PositionTreePath path)
	{
		MetaProperty value = null;
		switch (vobject.GetTypeCode())
		{
		case VObject.TypeCode.Document:
			documentPropertyTable.TryGetValue(name, out value);
			break;
		case VObject.TypeCode.Master:
			masterPropertyTable.TryGetValue(name, out value);
			break;
		case VObject.TypeCode.Style:
			stylePropertyTable.TryGetValue(name, out value);
			break;
		case VObject.TypeCode.Page:
			pagePropertyTable.TryGetValue(name, out value);
			break;
		case VObject.TypeCode.Shape:
			shapePropertyTable.TryGetValue(name, out value);
			break;
		default:
			throw new ArgumentException(null, "vobject");
		}
		if (value != null)
		{
			path = value.ValuePath;
			return true;
		}
		path = PositionTreePath.Empty;
		return false;
	}

	public static FormulaBase FindFormula(VObject vobject, MetaProperty property)
	{
		if (!TryResolveName(vobject, property.Name, out PositionTreePath path))
		{
			return null;
		}
		return vobject.RetrieveFormula(path);
	}

	public static MetaProperty RetrieveProperty(VObject vobject, ITreePath treePath)
	{
		MetaType metaType = vobject.MetaType;
		int num = metaType.TypeId;
		MetaProperty metaProperty = null;
		for (int i = 0; i < treePath.Length; i = checked(i + 1))
		{
			if (num == -1)
			{
				return null;
			}
			metaType = MetaType.FromTypeId(num);
			metaProperty = metaType.TryGetProperty(treePath[i]);
			if (metaProperty == null)
			{
				return null;
			}
			num = metaProperty.MetaTypeId;
		}
		return metaProperty;
	}

	internal static string TreePathToString(VObject vobject, PositionTreePath posTreePath)
	{
		StringBuilder stringBuilder = new StringBuilder();
		MetaType metaType = vobject.MetaType;
		PositionTreePath positionTreePath = PositionTreePath.Empty;
		checked
		{
			for (int i = 0; i < posTreePath.Length; i++)
			{
				Position position = posTreePath[i];
				MetaProperty metaProperty = metaType.TryGetPropertyAtPosition(position);
				positionTreePath = positionTreePath.Append(position);
				object obj = vobject.RetrieveValue(positionTreePath);
				if (obj is INameProvider nameProvider && !string.IsNullOrEmpty(nameProvider.Name))
				{
					stringBuilder.Append(nameProvider.Name);
				}
				else if (metaProperty.IsIndexer)
				{
					stringBuilder.Append(metaProperty.Name);
					stringBuilder.Append(position.Index);
				}
				else
				{
					stringBuilder.Append(metaProperty.Name);
				}
				if (i < posTreePath.Length - 1)
				{
					stringBuilder.Append(".");
				}
				if (obj is ValueNode valueNode)
				{
					metaType = valueNode.GetMetaType();
				}
			}
			return stringBuilder.ToString();
		}
	}

	private static Dictionary<string, MetaProperty> CreatePropertyTable(int metaTypeId)
	{
		Dictionary<string, MetaProperty> dictionary = new Dictionary<string, MetaProperty>(StringComparer.OrdinalIgnoreCase);
		PopulatePropertyTable(dictionary, metaTypeId, MetaPropertyPath.Empty);
		return dictionary;
	}

	private static void PopulatePropertyTable(Dictionary<string, MetaProperty> propertyTable, int metaTypeId, MetaPropertyPath basePath)
	{
		Action<MetaProperty> action = delegate(MetaProperty property)
		{
			if (property.IsRegular)
			{
				if (property.IsComposite)
				{
					PopulatePropertyTable(propertyTable, property.MetaTypeId, basePath.Append(property));
				}
				else
				{
					propertyTable.Add(property.Name, property);
					if (property.Path == null)
					{
						property.Path = basePath.Append(property);
					}
				}
			}
		};
		MetaType.FromTypeId(metaTypeId).IterateProperties(action);
	}
}
