using System;
using System.Collections.Generic;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Calculation;

internal sealed class RecalcManager
{
	private Page page;

	private RecalcList recalcObjectCells;

	private RecalcList recalcOtherCells;

	private RecalcList recalcGeometryCells;

	private RecalcList recalcEventCells;

	private Dictionary<TreeRef, bool> unsupportedRecalcCache;

	private bool unsupportedRecalcDetected;

	[ThreadStatic]
	private static Page activePage;

	public bool UnsupportedCellRecalcDetected => unsupportedRecalcDetected;

	public static Page ActivePage
	{
		get
		{
			return activePage;
		}
		set
		{
			activePage = value;
		}
	}

	internal RecalcManager(Page page)
	{
		recalcGeometryCells = new RecalcList(page);
		recalcObjectCells = new RecalcList(page);
		recalcOtherCells = new RecalcList(page);
		recalcEventCells = new RecalcList(page);
		unsupportedRecalcCache = new Dictionary<TreeRef, bool>();
		this.page = page;
		unsupportedRecalcDetected = false;
		page.OwnerDocument.RaiseValueChangedEvent += HandleValueChanged;
	}

	public void Recalc()
	{
		ActivePage = page;
		AddTriggerCellSubscribers();
		while (recalcGeometryCells.UnsolvedCount > 0 || recalcObjectCells.UnsolvedCount > 0 || recalcOtherCells.UnsolvedCount > 0 || recalcEventCells.UnsolvedCount > 0)
		{
			recalcObjectCells.Recalc();
			recalcOtherCells.Recalc();
			recalcGeometryCells.Recalc();
			if (recalcGeometryCells.UnsolvedCount == 0 && recalcObjectCells.UnsolvedCount == 0 && recalcOtherCells.UnsolvedCount == 0)
			{
				recalcEventCells.Recalc();
			}
		}
		CheckForUnsupportedRecalc(recalcEventCells);
		CheckForUnsupportedRecalc(recalcGeometryCells);
		CheckForUnsupportedRecalc(recalcObjectCells);
		CheckForUnsupportedRecalc(recalcOtherCells);
		recalcEventCells.Clear();
		recalcGeometryCells.Clear();
		recalcObjectCells.Clear();
		recalcOtherCells.Clear();
	}

	private void CheckForUnsupportedRecalc(RecalcList recalcList)
	{
		_ = unsupportedRecalcDetected;
	}

	public void AddCellToRecalcList(VirtualEntry source, PropertyRef dependent)
	{
		if (!(source.ValueTree is VirtualValueTree virtualValueTree))
		{
			throw new ArgumentException("source is not a VirtualValueTree.", "source");
		}
		if (dependent.TreeRef.IsEmpty)
		{
			throw new ArgumentException("recalc: propertyRef is not an absolute reference.");
		}
		VirtualValueTree virtualTree = virtualValueTree.GetVirtualTree(dependent.TreeRef);
		if (virtualTree == null)
		{
			throw new ArgumentException("dependent cannot be found", "dependent");
		}
		MetaType coreMetaType = MetadataRegistry.GetCoreMetaType(virtualTree.MetaType.TypeId);
		MetaProperty metaProperty = coreMetaType.TryGetPropertyAtPosition(dependent.TreePath[0]);
		coreMetaType = MetadataRegistry.GetCoreMetaType(metaProperty.MetaTypeId);
		MetaProperty metaProperty2 = coreMetaType.TryGetPropertyAtPosition(dependent.TreePath[1]);
		coreMetaType = MetadataRegistry.GetCoreMetaType(metaProperty2.MetaTypeId);
		MetaProperty metaProperty3 = coreMetaType.TryGetPropertyAtPosition(dependent.TreePath[2]);
		int section = metaProperty?.Index ?? 255;
		int row = metaProperty2?.Index ?? (-1);
		if (IsXFormRow(section, row))
		{
			if (!IsRecalcSupported(source, dependent))
			{
				unsupportedRecalcDetected = true;
			}
			else if (!recalcEventCells.Find(dependent))
			{
				recalcObjectCells.Add(dependent);
				PositionTreePath valuePath = Events.XFModEventProperty.ValuePath;
				PropertyRefCollection dependents = virtualTree.RetrieveDependents(valuePath);
				AddDependents(new VirtualEntry(virtualTree, valuePath), dependents, recalcEventCells);
			}
		}
		else if (IsGeometrySection(section))
		{
			if (IsRecalcSupported(source, dependent))
			{
				recalcGeometryCells.Add(dependent);
			}
			else
			{
				unsupportedRecalcDetected = true;
			}
		}
		else if (IsTextSection(section, row))
		{
			if (recalcEventCells.Find(dependent))
			{
				return;
			}
			recalcOtherCells.Add(dependent);
			if (metaProperty3 == null || metaProperty3.Index != 1)
			{
				PositionTreePath valuePath2 = Events.TheTextEventProperty.ValuePath;
				PropertyRefCollection dependents2 = virtualTree.RetrieveDependents(valuePath2);
				AddDependents(new VirtualEntry(virtualTree, valuePath2), dependents2, recalcEventCells);
				if (virtualTree is Shape shape)
				{
					shape.RichText.TextHeightCached = false;
					shape.RichText.TextWidthCached = false;
				}
			}
		}
		else if (!recalcEventCells.Find(dependent))
		{
			recalcOtherCells.Add(dependent);
		}
	}

	private static bool IsXFormRow(int section, int row)
	{
		if (section == 1)
		{
			if (row != 1)
			{
				return row == 4;
			}
			return true;
		}
		return false;
	}

	private static bool IsTextSection(int section, int row)
	{
		switch (section)
		{
		case 3:
		case 4:
		case 5:
		case 8:
			return true;
		case 1:
			if (row != 12)
			{
				return row == 11;
			}
			return true;
		default:
			return false;
		}
	}

	private static bool IsEventSection(int section, int row)
	{
		if (section == 1)
		{
			return row == 5;
		}
		return false;
	}

	private static bool IsGeometrySection(int section)
	{
		if (section >= 10)
		{
			return section <= 239;
		}
		return false;
	}

	internal bool IsRecalcSupported(VirtualEntry source, PropertyRef propertyRef)
	{
		if (propertyRef.TreeRef.IsEmpty)
		{
			throw new ArgumentException("recalc: propertyRef is not an absolute reference.");
		}
		bool value = true;
		if (!unsupportedRecalcCache.TryGetValue(source.ValueTree.TreeRef, out value))
		{
			TreePath treePath = new TreePath(Shape.CoreProperty, ShapeCore.ShapeLayoutProperty, ShapeLayout.RelationshipsProperty);
			VObject vObject = (VObject)page.GetVirtualTree(source.ValueTree.TreeRef);
			switch (vObject.GetTypeCode())
			{
			case VObject.TypeCode.Style:
				return false;
			case VObject.TypeCode.Shape:
				break;
			default:
				return true;
			}
			Shape shape = (Shape)vObject;
			if (shape.HasFlags(ValueTreeFlags.DataGraphic))
			{
				return true;
			}
			while (shape.Parent.GetTypeCode() == VObject.TypeCode.Shape)
			{
				shape = (Shape)shape.Parent;
				if (shape.HasFlags(ValueTreeFlags.DataGraphic))
				{
					return true;
				}
			}
			FormulaBase formulaBase = shape.RetrieveFormula(treePath);
			value = (formulaBase == null || checked((short)(formulaBase.FormulaType & FormulaType.SheetRef)) == 0) && !page.Connects.IsConnected(shape.ID);
			unsupportedRecalcCache.Add(source.ValueTree.TreeRef, value);
		}
		return value;
	}

	internal void AddTriggerCellSubscribers()
	{
		AddTriggerCells(page.Sheet, PageProperties.RecalcNowProperty.ValuePath);
		for (Page backgroundPage = page.BackgroundPage; backgroundPage != null; backgroundPage = backgroundPage.BackgroundPage)
		{
			AddTriggerCells(backgroundPage.Sheet, PageProperties.RecalcNowProperty.ValuePath);
		}
		VirtualValueTree sheet = page.OwnerDocument.Sheet;
		AddTriggerCells(sheet, DocumentProperties.DocLastEditProperty.ValuePath);
		AddTriggerCells(sheet, DocumentProperties.DocLastSaveProperty.ValuePath);
		AddTriggerCells(sheet, DocumentProperties.DocPathProperty.ValuePath);
		AddTriggerCells(sheet, DocumentProperties.DocSummaryProperty.ValuePath);
	}

	internal void AddTriggerCells(VirtualValueTree sheet, PositionTreePath treePath)
	{
		PropertyRefCollection propertyRefCollection = sheet.RetrieveDependents(treePath);
		if (propertyRefCollection == null || propertyRefCollection.GroupCount <= 0)
		{
			return;
		}
		VirtualEntry source = new VirtualEntry(sheet, treePath);
		checked
		{
			for (int i = 0; i < propertyRefCollection.GroupCount; i++)
			{
				PropertyRefGroup propertyRefGroup = propertyRefCollection.GetGroup(i);
				TreeRef treeRef = (propertyRefGroup.TreeRef.IsEmpty ? sheet.TreeRef : propertyRefGroup.TreeRef);
				switch (treeRef.TypeCode)
				{
				case 2:
				{
					for (int j = 0; j < propertyRefGroup.TreePathCount; j++)
					{
						AddInstanceCellsToRecalcList(treeRef, propertyRefGroup.GetTreePath(j));
					}
					continue;
				}
				case 4:
					continue;
				}
				for (int k = 0; k < propertyRefGroup.TreePathCount; k++)
				{
					PropertyRef dependent = new PropertyRef(treeRef, propertyRefGroup.GetTreePath(k));
					AddCellToRecalcList(source, dependent);
				}
			}
		}
	}

	internal void HandleValueChanged(object sender, ValueChangedEventArgs args)
	{
		checked
		{
			for (int i = 0; i < args.Dependents.GroupCount; i++)
			{
				PropertyRefGroup propertyRefGroup = args.Dependents.GetGroup(i);
				TreeRef treeRef = (propertyRefGroup.TreeRef.IsEmpty ? args.Source.ValueTree.TreeRef : propertyRefGroup.TreeRef);
				switch (treeRef.TypeCode)
				{
				case 2:
				{
					for (int k = 0; k < propertyRefGroup.TreePathCount; k++)
					{
						AddInstanceCellsToRecalcList(treeRef, propertyRefGroup.GetTreePath(k));
					}
					break;
				}
				default:
				{
					for (int j = 0; j < propertyRefGroup.TreePathCount; j++)
					{
						AddCellToRecalcList(dependent: new PropertyRef(treeRef, propertyRefGroup.GetTreePath(j)), source: args.Source);
					}
					break;
				}
				case 4:
					break;
				}
			}
		}
	}

	private void AddInstanceCellsToRecalcList(TreeRef treeRef, PositionTreePath treePath)
	{
		Action<TreeRef> action = delegate(TreeRef instanceTreeRef)
		{
			if (instanceTreeRef.TypeCode == 3 && instanceTreeRef.ID1 == page.ID)
			{
				VirtualValueTree vObject2 = page.OwnerDocument.GetVObject(instanceTreeRef);
				AddCellToRecalcList(new VirtualEntry(vObject2, treePath), new PropertyRef(instanceTreeRef, treePath));
			}
		};
		VObject vObject = (VObject)page.OwnerDocument.GetVObject(treeRef);
		vObject.IterateInstanceRefs(action);
	}

	private static bool AddDependents(VirtualEntry source, PropertyRefCollection dependents, RecalcList recalcList)
	{
		checked
		{
			if (dependents != null && dependents.GroupCount > 0)
			{
				for (int i = 0; i < dependents.GroupCount; i++)
				{
					PropertyRefGroup propertyRefGroup = dependents.GetGroup(i);
					for (int j = 0; j < propertyRefGroup.TreePathCount; j++)
					{
						PropertyRef propertyRef = new PropertyRef((!propertyRefGroup.TreeRef.IsEmpty) ? propertyRefGroup.TreeRef : source.ValueTree.TreeRef, propertyRefGroup.GetTreePath(j));
						if (!recalcList.Find(propertyRef))
						{
							recalcList.Add(propertyRef);
						}
					}
				}
				return true;
			}
			return false;
		}
	}
}
