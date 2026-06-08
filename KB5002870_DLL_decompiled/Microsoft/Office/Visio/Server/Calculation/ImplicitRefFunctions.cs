using System.Collections.Generic;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Calculation;

internal class ImplicitRefFunctions
{
	internal static PropertyRef[] Now(EntryContext context, FormulaToken[] args, CellRefToken lastCellRefToken)
	{
		TreePath treePath = new TreePath(Shape.CoreProperty, VObjectCore.PagePropsProperty, PageProperties.RecalcNowProperty);
		List<PropertyRef> list = new List<PropertyRef>();
		PageBase pageBase;
		if ((pageBase = Helper.GetPageBase(context.VObject)) == null)
		{
			return null;
		}
		if (!pageBase.TryResolvePath(treePath, out var resolvedTreePath))
		{
			throw new FormulaParseException("RecalcNow cell is not loaded!");
		}
		list.Add(new PropertyRef(pageBase.TreeRef, resolvedTreePath));
		return list.ToArray();
	}

	internal static PropertyRef[] Loc(EntryContext context, FormulaToken[] args, CellRefToken lastCellRefToken)
	{
		TreePath treePath = new TreePath(Shape.CoreProperty, ShapeCore.EventsProperty, Events.XFModEventProperty);
		List<PropertyRef> list = new List<PropertyRef>();
		if (!context.VObject.TryResolvePath(treePath, out var resolvedTreePath))
		{
			throw new FormulaParseException("EventXFMod cell is not loaded!");
		}
		list.Add(new PropertyRef(TreeRef.Empty, resolvedTreePath));
		if (lastCellRefToken != null && !lastCellRefToken.OwnerPropertyRef.TreeRef.IsEmpty)
		{
			VObject vObject = (VObject)context.VObject.OwnerDocument.GetVObject(lastCellRefToken.OwnerPropertyRef.TreeRef);
			if (!vObject.TryResolvePath(treePath, out resolvedTreePath))
			{
				throw new FormulaParseException("EventXFMod cell is not loaded!");
			}
			list.Add(new PropertyRef(vObject.TreeRef, resolvedTreePath));
		}
		return list.ToArray();
	}

	internal static PropertyRef[] LocToLoc(EntryContext context, FormulaToken[] args, CellRefToken lastCellRefToken)
	{
		TreePath treePath = new TreePath(Shape.CoreProperty, ShapeCore.EventsProperty, Events.XFModEventProperty);
		List<PropertyRef> list = new List<PropertyRef>();
		if (args.Length < 3)
		{
			return null;
		}
		PositionTreePath resolvedTreePath;
		if (args[1].TokenType == TokenType.CellRef)
		{
			VObject vObjectFromTreeRef = SSFUtil.GetVObjectFromTreeRef(context.VObject, ((CellRefToken)args[1]).OwnerPropertyRef.TreeRef);
			if (!vObjectFromTreeRef.TryResolvePath(treePath, out resolvedTreePath))
			{
				throw new FormulaParseException("EventXFMod cell is not loaded!");
			}
			if (vObjectFromTreeRef == context.VObject)
			{
				list.Add(new PropertyRef(TreeRef.Empty, resolvedTreePath));
			}
			else
			{
				list.Add(new PropertyRef(vObjectFromTreeRef.TreeRef, resolvedTreePath));
			}
		}
		if (args[2].TokenType == TokenType.CellRef)
		{
			VObject vObjectFromTreeRef = SSFUtil.GetVObjectFromTreeRef(context.VObject, ((CellRefToken)args[2]).OwnerPropertyRef.TreeRef);
			if (!vObjectFromTreeRef.TryResolvePath(treePath, out resolvedTreePath))
			{
				throw new FormulaParseException("EventXFMod cell is not loaded!");
			}
			if (vObjectFromTreeRef == context.VObject)
			{
				list.Add(new PropertyRef(TreeRef.Empty, resolvedTreePath));
			}
			else
			{
				list.Add(new PropertyRef(vObjectFromTreeRef.TreeRef, resolvedTreePath));
			}
		}
		return list.ToArray();
	}

	internal static PropertyRef[] DocLastEdit(EntryContext context, FormulaToken[] args, CellRefToken lastCellRefToken)
	{
		TreePath treePath = new TreePath(Shape.CoreProperty, VObjectCore.DocPropsProperty, DocumentProperties.DocLastEditProperty);
		List<PropertyRef> list = new List<PropertyRef>();
		if (!context.VObject.OwnerDocument.TryResolvePath(treePath, out var resolvedTreePath))
		{
			throw new FormulaParseException("DocLastEdit cell is not loaded!");
		}
		list.Add(new PropertyRef(context.VObject.OwnerDocument.TreeRef, resolvedTreePath));
		return list.ToArray();
	}

	internal static PropertyRef[] DocLastSave(EntryContext context, FormulaToken[] args, CellRefToken lastCellRefToken)
	{
		TreePath treePath = new TreePath(Shape.CoreProperty, VObjectCore.DocPropsProperty, DocumentProperties.DocLastSaveProperty);
		List<PropertyRef> list = new List<PropertyRef>();
		if (!context.VObject.OwnerDocument.TryResolvePath(treePath, out var resolvedTreePath))
		{
			throw new FormulaParseException("DocLastSave cell is not loaded!");
		}
		list.Add(new PropertyRef(context.VObject.OwnerDocument.TreeRef, resolvedTreePath));
		return list.ToArray();
	}

	internal static PropertyRef[] DocSummary(EntryContext context, FormulaToken[] args, CellRefToken lastCellRefToken)
	{
		TreePath treePath = new TreePath(Shape.CoreProperty, VObjectCore.DocPropsProperty, DocumentProperties.DocSummaryProperty);
		List<PropertyRef> list = new List<PropertyRef>();
		if (!context.VObject.OwnerDocument.TryResolvePath(treePath, out var resolvedTreePath))
		{
			throw new FormulaParseException("DocSummary cell is not loaded!");
		}
		list.Add(new PropertyRef(context.VObject.OwnerDocument.TreeRef, resolvedTreePath));
		return list.ToArray();
	}

	internal static PropertyRef[] DocPath(EntryContext context, FormulaToken[] args, CellRefToken lastCellRefToken)
	{
		TreePath treePath = new TreePath(Shape.CoreProperty, VObjectCore.DocPropsProperty, DocumentProperties.DocPathProperty);
		List<PropertyRef> list = new List<PropertyRef>();
		if (!context.VObject.OwnerDocument.TryResolvePath(treePath, out var resolvedTreePath))
		{
			throw new FormulaParseException("DocPath cell is not loaded!");
		}
		list.Add(new PropertyRef(context.VObject.OwnerDocument.TreeRef, resolvedTreePath));
		return list.ToArray();
	}
}
