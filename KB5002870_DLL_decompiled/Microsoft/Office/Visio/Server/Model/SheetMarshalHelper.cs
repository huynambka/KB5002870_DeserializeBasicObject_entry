using System;
using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal class SheetMarshalHelper
{
	internal static void ProcessEntry(Entry entry, ObjectMarshaller parentMarshaller)
	{
		_ = (IVirtualEntry)entry;
		MetaType metaType = GetMetaType(entry);
		Action<MetaProperty> action = delegate(MetaProperty property)
		{
			ProcessProperty(entry, property, parentMarshaller);
		};
		metaType?.IterateProperties(action);
	}

	internal static void ProcessProperty(Entry parentEntry, MetaProperty property, ObjectMarshaller parentMarshaller)
	{
		IVirtualEntry virtualEntry = (IVirtualEntry)parentEntry;
		List<ITreePath> propertyPaths = GetPropertyPaths(property, parentEntry);
		if (SkipProperty(property))
		{
			return;
		}
		foreach (ITreePath item in propertyPaths)
		{
			Entry entry = virtualEntry.ValueTree.RetrieveLocalEntry(item);
			if (entry != null)
			{
				if (property.IsComposite && !Entry.IsDeletedValue(entry.Value))
				{
					ProcessCompositeProperty(virtualEntry, property, item, entry, parentMarshaller);
				}
				else
				{
					ProcessLeafProperty(virtualEntry, property, item, entry, parentMarshaller);
				}
			}
		}
	}

	private static void ProcessCompositeProperty(IVirtualEntry parent, MetaProperty property, ITreePath path, Entry childEntry, ObjectMarshaller parentMarshaller)
	{
		Entry entry = new VirtualEntry(parent.ValueTree, path);
		if (IsSectionProperty(property))
		{
			int index = (property.IsIndexer ? GetIndexFromPath(path) : (-1));
			SectionMarshaller sectionMarshaller = new SectionMarshaller(index, property.Name);
			ProcessEntry(entry, sectionMarshaller);
			if (!sectionMarshaller.IsEmpty())
			{
				parentMarshaller.InsertSection(sectionMarshaller);
			}
		}
		else if (IsSectionProperty(property.OwnerProperty) || property.IsIndexer)
		{
			int num = GetIndexFromPath(path);
			string rowName = (property.IsNameIndexer ? ((ValueNode)childEntry.Value).NodeName : null);
			if (property.Name == "Command")
			{
				num = checked(num + 1);
				MetaType metaType = GetMetaType(entry);
				if (metaType != null)
				{
					rowName = GetCommandName(metaType.TypeId);
				}
			}
			RowMarshaller rowMarshaller = new RowMarshaller(num, rowName);
			ProcessEntry(entry, rowMarshaller);
			if (!rowMarshaller.IsEmpty())
			{
				parentMarshaller.InsertRow(rowMarshaller);
			}
		}
		else
		{
			ProcessEntry(entry, parentMarshaller);
		}
	}

	private static void ProcessLeafProperty(IVirtualEntry parent, MetaProperty property, ITreePath path, Entry childEntry, ObjectMarshaller parentMarshaller)
	{
		new VirtualEntry(parent.ValueTree, path);
		string text = null;
		if (childEntry.Value != null)
		{
			text = ((!(childEntry.Value is bool)) ? childEntry.Value.ToString() : (((bool)childEntry.Value) ? "1" : "0"));
		}
		if (!string.IsNullOrEmpty(text) && !Entry.IsEmptyValue(childEntry.Value) && !Entry.IsThemedValue(childEntry.Value))
		{
			string cellFormula = null;
			FormulaBase formula = childEntry.Formula;
			if (formula != null && !Entry.IsEmptyFormula(formula))
			{
				cellFormula = ((TString)(object)formula.FirstToken).Value;
			}
			CellMarshal cell = new CellMarshal(property.Name, text, cellFormula, childEntry.Token.Unit.UnitCode);
			parentMarshaller.InsertCell(cell);
		}
	}

	private static bool SkipProperty(MetaProperty property)
	{
		if (property != VObject.LayersProperty && property != VObject.HyperlinksProperty && property != VObject.ReviewersProperty && property != VObject.AnnotationsProperty)
		{
			return property == VObject.ActionTagsProperty;
		}
		return true;
	}

	private static bool IsSectionProperty(MetaProperty property)
	{
		if (property != VObject.CharactersProperty && property != VObject.CharactersProperty && property != VObject.ParagraphsProperty && property != VObject.TabsProperty && property != VObject.ScratchProperty && property != VObject.ConnectionPointsProperty && property != VObject.TextFieldsProperty && property != VObject.ControlPointsProperty && property != VObject.GeometryProperty && property != VObject.ActionsProperty && property != VObject.LayersProperty && property != VObject.UserProperty && property != VObject.DataProperty && property != VObject.LineGradientStopsProperty)
		{
			return property == VObject.FillGradientStopsProperty;
		}
		return true;
	}

	private static int GetIndexFromPath(ITreePath path)
	{
		Position position = (Position)path[checked(path.Length - 1)];
		if (!Position.IsValid(position))
		{
			return -1;
		}
		return position.Index;
	}

	private static List<ITreePath> GetPropertyPaths(MetaProperty property, Entry parentEntry)
	{
		List<ITreePath> list = new List<ITreePath>();
		ITreePath treePath = null;
		IVirtualEntry virtualEntry = (IVirtualEntry)parentEntry;
		if (!property.IsIndexer)
		{
			treePath = virtualEntry.TreePath.Append(property.Position);
			list.Add(treePath);
		}
		else
		{
			int num = virtualEntry.ValueTree.CountEntries(virtualEntry.TreePath, property.Position.Group);
			for (int i = 0; i < num; i = checked(i + 1))
			{
				treePath = ((PositionTreePath)(object)virtualEntry.TreePath).Append(new Position(property.Position.Group, i));
				list.Add(treePath);
			}
		}
		return list;
	}

	private static MetaType GetMetaType(Entry entry)
	{
		IVirtualEntry virtualEntry = (IVirtualEntry)entry;
		MetaType result = null;
		if (virtualEntry.TreePath.Length == 0)
		{
			result = virtualEntry.ValueTree.MetaType;
		}
		else if (virtualEntry.ValueTree.RetrieveValue(virtualEntry.TreePath) is ValueNode valueNode)
		{
			result = valueNode.GetMetaType();
		}
		return result;
	}

	private static string GetCommandName(int metaTypeId)
	{
		if (metaTypeId == MoveCmd.MetaTypeId)
		{
			return "MoveTo";
		}
		if (metaTypeId == LineCmd.MetaTypeId)
		{
			return "LineTo";
		}
		if (metaTypeId == EllipticalArcCmd.MetaTypeId)
		{
			return "EllipticalArcTo";
		}
		if (metaTypeId == ArcCmd.MetaTypeId)
		{
			return "ArcTo";
		}
		if (metaTypeId == InfiniteLineCmd.MetaTypeId)
		{
			return "InfiniteLine";
		}
		if (metaTypeId == EllipseCmd.MetaTypeId)
		{
			return "Ellipse";
		}
		if (metaTypeId == SplineStartCmd.MetaTypeId)
		{
			return "SplineStart";
		}
		if (metaTypeId == SplineKnotCmd.MetaTypeId)
		{
			return "SplineKnot";
		}
		if (metaTypeId == PolyLineCmd.MetaTypeId)
		{
			return "PolylineTo";
		}
		if (metaTypeId == NurbsCmd.MetaTypeId)
		{
			return "NURBSTo";
		}
		if (metaTypeId == RelativeMoveCmd.MetaTypeId)
		{
			return "RelMoveTo";
		}
		if (metaTypeId == RelativeLineCmd.MetaTypeId)
		{
			return "RelLineTo";
		}
		if (metaTypeId == RelativeEllipticalArcCmd.MetaTypeId)
		{
			return "RelEllipticalArcTo";
		}
		if (metaTypeId == RelativeCubicBezierCmd.MetaTypeId)
		{
			return "RelCubBezTo";
		}
		if (metaTypeId == RelativeQuadraticBezierCmd.MetaTypeId)
		{
			return "RelQuadBezTo";
		}
		return "";
	}
}
